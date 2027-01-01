using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.FlacSplit;

[TagDataActionInfo("flacsplit")]
public class FlacSplitAction(ITagger tagger, IFileSystem fs, FlacSplitConfig config)
    : ITagDataAction<FlacSplitSettings>
{
    public Task<bool> BeforeExecute(FlacSplitSettings settings, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(config.FlacPath))
        {
            throw new TagSelectaException("general.flac_path must not be empty.");
        }
        return Task.FromResult(true);
    }

    public async Task Execute(
        TagDataActionExecuteContext<FlacSplitSettings> context,
        CancellationToken token
    )
    {
        var source = PathUtils.GetFullPath(context.Target.BackupPath);
        if (!PathUtils.GetExtension(source).Equals(".flac", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var directory = PathUtils.GetDirectoryName(source)!;
        var cuePath = FindCue(source, context.Settings.Cue);
        var sheet = CueSheet.Parse(await fs.ReadAllTextAsync(cuePath, token));
        if (!MatchesSource(sheet, source))
        {
            throw new TagSelectaException("CUE FILE does not match the selected FLAC image.");
        }

        var outputs = sheet
            .Tracks.Select(track =>
                PathUtils.Combine(
                    directory,
                    $"{PathUtils.GetFileNameWithoutExtension(source)} - {track.Number:D2}.flac"
                )
            )
            .ToList();
        foreach (var output in outputs)
        {
            if (fs.Exists(output))
            {
                throw new TagSelectaException($"Output already exists: {output}");
            }
        }

        var sampleRate = tagger.GetSampleRate(source);
        if (sampleRate <= 0)
        {
            throw new TagSelectaException("Could not determine the FLAC sample rate.");
        }

        for (var i = 0; i < sheet.Tracks.Count; i++)
        {
            token.ThrowIfCancellationRequested();
            var track = sheet.Tracks[i];
            var tags = context.Target.GetCurrentTagDataCopy();
            foreach (var field in sheet.Album.Fields)
            {
                tags.SetValue(field.Key, field.Value);
            }
            // default track artist to album performer; track metadata overrides it below
            if (sheet.Album.GetValue(FieldName.AlbumArtist).Count > 0)
            {
                tags.SetValue(FieldName.Artist, sheet.Album.GetValue(FieldName.AlbumArtist));
            }
            tags.RemoveField(FieldName.Title);
            tags.RemoveField(FieldName.Isrc);
            tags.RemoveField("cuesheet");
            tags.RemoveField("replaygain_track_gain");
            tags.RemoveField("replaygain_track_peak");
            foreach (var field in track.Tags.Fields)
            {
                tags.SetValue(field.Key, field.Value);
            }
            tags.SetValue(
                FieldName.TrackNumber,
                track.Number.ToString(CultureInfo.InvariantCulture)
            );
            tags.SetValue(
                FieldName.TrackTotal,
                sheet.Tracks.Count.ToString(CultureInfo.InvariantCulture)
            );

            var temporary = PathUtils.Combine(directory, $".tagselecta-{Guid.NewGuid():N}.flac");
            try
            {
                var start = i == 0 ? 0 : track.Frames!.Value * sampleRate / 75;
                long? end =
                    i + 1 < sheet.Tracks.Count
                        ? sheet.Tracks[i + 1].Frames!.Value * sampleRate / 75
                        : null;
                context.Print(
                    $"Splitting track {i + 1} of {sheet.Tracks.Count}: {PathUtils.GetFileName(outputs[i])}"
                );
                await Split(source, temporary, start, end, token);
                tagger.WriteTags(temporary, tags);
                fs.Move(temporary, outputs[i]);
                context.CreatedFiles.Add(new FileWithTagData(outputs[i], tags));
            }
            finally
            {
                fs.DeleteFile(temporary);
            }
        }
    }

    private string FindCue(string source, string? cue)
    {
        var directory = PathUtils.GetDirectoryName(source)!;
        if (!string.IsNullOrWhiteSpace(cue))
        {
            return PathUtils.GetFullPath(cue, directory);
        }

        var candidates = fs.GetFiles(directory)
            .Where(x =>
                PathUtils.GetExtension(x).Equals(".cue", StringComparison.OrdinalIgnoreCase)
            )
            .ToList();
        var sidecar = candidates.FirstOrDefault(x =>
            PathUtils
                .GetFileNameWithoutExtension(x)
                .Equals(
                    PathUtils.GetFileNameWithoutExtension(source),
                    StringComparison.OrdinalIgnoreCase
                )
        );
        if (sidecar is not null)
        {
            return sidecar;
        }

        var matches = candidates
            .Where(x => MatchesSource(CueSheet.Parse(fs.ReadAllText(x)), source))
            .ToList();
        if (matches.Count == 1)
        {
            return matches[0];
        }
        throw new TagSelectaException(
            "Could not find a unique matching CUE sheet. Specify cue=<path>."
        );
    }

    private static bool MatchesSource(CueSheet sheet, string source)
    {
        var fileName = PathUtils.GetFileName(sheet.FileName.Replace('\\', '/'));
        return PathUtils
            .GetFileNameWithoutExtension(fileName)
            .Equals(
                PathUtils.GetFileNameWithoutExtension(source),
                StringComparison.OrdinalIgnoreCase
            );
    }

    private async Task Split(
        string source,
        string output,
        long start,
        long? end,
        CancellationToken token
    )
    {
        var executable = PathUtils.Expand(config.FlacPath);
        var info = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        info.ArgumentList.Add("--silent");
        info.ArgumentList.Add($"--skip={start.ToString(CultureInfo.InvariantCulture)}");
        if (end.HasValue)
        {
            info.ArgumentList.Add($"--until={end.Value.ToString(CultureInfo.InvariantCulture)}");
        }
        info.ArgumentList.Add("--output-name=" + output);
        info.ArgumentList.Add("--");
        info.ArgumentList.Add(source);
        using var process = new Process { StartInfo = info };
        try
        {
            process.Start();
        }
        catch (Win32Exception ex)
        {
            throw new TagSelectaException(
                $"Could not start FLAC executable '{executable}': {ex.Message}"
            );
        }
        var error = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(token);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited)
            {
                process.Kill(true);
            }
            await process.WaitForExitAsync(CancellationToken.None);
            await error;
            throw;
        }
        var message = await error;
        if (process.ExitCode != 0)
        {
            throw new TagSelectaException($"flac failed: {message.Trim()}");
        }
    }
}
