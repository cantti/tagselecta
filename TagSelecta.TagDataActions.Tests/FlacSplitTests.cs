using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using NSubstitute;
using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.FlacSplit;
using TagSelecta.TagDataActions.Tests.Utils;

namespace TagSelecta.TagDataActions.Tests;

public class FlacSplitTests : IDisposable
{
    private readonly IFileSystem _fs = new FileSystem();
    private readonly string _directory = PathUtils.Combine(
        PathUtils.GetTempPath(),
        $"tagselecta-{Guid.NewGuid():N}"
    );

    public FlacSplitTests()
    {
        _fs.CreateDirectory(_directory);
    }

    [Fact]
    public async Task Execute_RefusesToOverwriteExistingTracks()
    {
        var token = TestContext.Current.CancellationToken;
        var source = PathUtils.Combine(_directory, "album.flac");
        await _fs.WriteAllTextAsync(
            PathUtils.Combine(_directory, "album.cue"),
            """
            FILE "album.wav" WAVE
            TRACK 01 AUDIO
            INDEX 01 00:00:00
            """,
            token
        );
        var output = PathUtils.Combine(_directory, "album - 01.flac");
        await _fs.WriteAllTextAsync(output, "existing file", token);
        var context = new TagDataActionExecuteContext<FlacSplitSettings>
        {
            Settings = new FlacSplitSettings(),
            Target = new TestTarget(source, new TagData()),
        };

        var action = new FlacSplitAction(
            new Tagger(new TaggerConfig()),
            _fs,
            new FlacSplitConfig { FlacPath = "flac" }
        );
        await Assert.ThrowsAsync<TagSelectaException>(() => action.Execute(context, token));

        Assert.Equal("existing file", await _fs.ReadAllTextAsync(output, token));
        Assert.Empty(context.CreatedFiles);
    }

    [Fact]
    public async Task Execute_UsesConfiguredExecutablePath()
    {
        var token = TestContext.Current.CancellationToken;
        var source = PathUtils.Combine(_directory, "album.flac");
        var executable = PathUtils.Combine(_directory, "missing flac executable");
        await _fs.WriteAllTextAsync(
            PathUtils.Combine(_directory, "album.cue"),
            """
            FILE "album.flac" WAVE
            TRACK 01 AUDIO
            INDEX 01 00:00:00
            """,
            token
        );
        var tagger = Substitute.For<ITagger>();
        tagger.GetSampleRate(source).Returns(44100);
        var action = new FlacSplitAction(
            tagger,
            _fs,
            new FlacSplitConfig { FlacPath = executable }
        );
        var context = new TagDataActionExecuteContext<FlacSplitSettings>
        {
            Settings = new FlacSplitSettings(),
            Target = new TestTarget(source, new TagData()),
        };

        var error = await Assert.ThrowsAsync<TagSelectaException>(() =>
            action.Execute(context, token)
        );

        Assert.Contains($"Could not start FLAC executable '{executable}'", error.Message);
        Assert.Empty(context.CreatedFiles);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task BeforeExecute_RejectsBlankExecutable(string executable)
    {
        var action = new FlacSplitAction(
            new Tagger(new TaggerConfig()),
            _fs,
            new FlacSplitConfig { FlacPath = executable }
        );

        await Assert.ThrowsAsync<TagSelectaException>(() =>
            action.BeforeExecute(new FlacSplitSettings(), TestContext.Current.CancellationToken)
        );
    }

    [Fact(SkipUnless = nameof(HasFlac), Skip = "Requires flac on PATH.")]
    public async Task Execute_SplitsAtCueFramesAndWritesMetadata()
    {
        var token = TestContext.Current.CancellationToken;
        var wave = PathUtils.Combine(_directory, "album image.wav");
        WriteWave(wave);
        var source = PathUtils.Combine(_directory, "album image.flac");
        using (
            var process = Process.Start(
                new ProcessStartInfo("flac")
                {
                    UseShellExecute = false,
                    ArgumentList = { "--silent", "--output-name=" + source, "--", wave },
                }
            )!
        )
        {
            await process.WaitForExitAsync(token);
            Assert.Equal(0, process.ExitCode);
        }
        await _fs.WriteAllTextAsync(
            PathUtils.Combine(_directory, "album image.cue"),
            """
            PERFORMER "Album Artist"
            TITLE "Album"
            REM DATE 2001
            FILE "album image.wav" WAVE
            TRACK 01 AUDIO
            TITLE "First"
            INDEX 01 00:00:00
            TRACK 02 AUDIO
            TITLE "Second"
            PERFORMER "Guest"
            INDEX 00 00:00:74
            INDEX 01 00:01:01
            """,
            token
        );
        var tagger = new Tagger(new TaggerConfig());
        var tags = new TagData();
        tags.SetValue(FieldName.Genre, "Dub");
        var messages = new List<string>();
        var context = new TagDataActionExecuteContext
        {
            Settings = new FlacSplitSettings(),
            Target = new TestTarget(source, tags),
            Print = messages.Add,
        };
        ITagDataAction action = new FlacSplitAction(
            tagger,
            _fs,
            new FlacSplitConfig { FlacPath = "flac" }
        );

        await action.Execute(context, token);

        var created = context.CreatedFiles.ToList();
        Assert.Equal(2, created.Count);
        Assert.Equal(
            [
                "Splitting track 1 of 2: album image - 01.flac",
                "Splitting track 2 of 2: album image - 02.flac",
            ],
            messages
        );
        Assert.True(_fs.Exists(source));
        for (var i = 0; i < created.Count; i++)
        {
            var actual = tagger.ReadTags(created[i].Path);
            Assert.Equal(
                i == 0 ? "First" : "Second",
                Assert.Single(actual.GetValue(FieldName.Title))
            );
            Assert.Equal(
                i == 0 ? "Album Artist" : "Guest",
                Assert.Single(actual.GetValue(FieldName.Artist))
            );
            Assert.Equal("Album Artist", Assert.Single(actual.GetValue(FieldName.AlbumArtist)));
            Assert.Equal("Album", Assert.Single(actual.GetValue(FieldName.Album)));
            Assert.Equal("2001", Assert.Single(actual.GetValue(FieldName.Date)));
            Assert.Equal("Dub", Assert.Single(actual.GetValue(FieldName.Genre)));
            Assert.Equal((i + 1).ToString(), Assert.Single(actual.GetValue(FieldName.TrackNumber)));
            Assert.Equal("2", Assert.Single(actual.GetValue(FieldName.TrackTotal)));
            var expectedSamples = i == 0 ? 76 * 588 : 74 * 588;
            Assert.Equal(expectedSamples, ReadSampleCount(created[i].Path));
        }
        Assert.DoesNotContain(
            _fs.GetFiles(_directory),
            x => PathUtils.GetFileName(x).StartsWith(".tagselecta-")
        );
    }

    public static bool HasFlac
    {
        get
        {
            try
            {
                using var process = Process.Start(
                    new ProcessStartInfo("flac", "--version")
                    {
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                    }
                )!;
                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch (Win32Exception)
            {
                return false;
            }
        }
    }

    private void WriteWave(string path)
    {
        const int sampleCount = 44100 * 2;
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + sampleCount * 2);
        writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(44100);
        writer.Write(88200);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(sampleCount * 2);
        for (var i = 0; i < sampleCount; i++)
        {
            writer.Write((short)(Math.Sin(i * 0.1) * 1000));
        }
        writer.Flush();
        _fs.WriteAllBytes(path, stream.ToArray());
    }

    private long ReadSampleCount(string path)
    {
        var bytes = _fs.ReadAllBytes(path);
        long count = bytes[21] & 0x0f;
        for (var i = 22; i < 26; i++)
        {
            count = (count << 8) | bytes[i];
        }
        return count;
    }

    public void Dispose()
    {
        _fs.DeleteDirectory(_directory, true);
    }
}
