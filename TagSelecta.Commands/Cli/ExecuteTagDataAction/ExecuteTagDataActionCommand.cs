using System.Reflection;
using Spectre.Console;
using Spectre.Console.Cli;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.Commands.Cli.ExecuteTagDataAction;

public class ExecuteTagDataActionCommand<TSettings>(
    ITagDataAction<TSettings> action,
    IAnsiConsole console,
    IAudioFileScanner audioFileScanner,
    IFileSystem fs,
    ITagger tagger
) : AsyncCommand<TSettings>
    where TSettings : TagDataActionSettings
{
    public override ValidationResult Validate(CommandContext context, TSettings settings)
    {
        if (settings.Json && !settings.DryRun)
        {
            return ValidationResult.Error("Action JSON output requires --dry-run.");
        }

        if (
            settings.DryRun
            && action.GetType().GetCustomAttribute<TagDataActionInfoAttribute>()?.SupportsDryRun
                != true
        )
        {
            return ValidationResult.Error("This action does not support --dry-run.");
        }

        return base.Validate(context, settings);
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        TSettings settings,
        CancellationToken ct
    )
    {
        if (!await action.BeforeExecute(settings, ct))
        {
            return 0;
        }

        var files = new List<TagDataActionTarget>();
        var errors = new List<string>();
        foreach (
            var path in audioFileScanner.Search(settings.Path, !settings.NoRecursive).Distinct()
        )
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                files.Add(new TagDataActionTarget(path, tagger.ReadTags(path)));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                errors.Add($"{path}: {ex.Message}");
            }
        }

        if (!settings.Json)
        {
            console.WriteLine($"Total {files.Count} files found");
        }

        await ExecuteAction(settings, files, ct);
        errors.AddRange(
            files
                .Where(x => x.Exception is not null)
                .Select(x => $"{x.CurrentPath}: {x.Exception!.Message}")
        );

        if (settings.DryRun)
        {
            PrintPreview(files, errors, settings.Json);
            return errors.Count == 0 ? 0 : 1;
        }

        Write(files, errors, ct);
        foreach (var error in errors)
        {
            console.WriteLine($"Error: {error}");
        }

        console.WriteLine($"Completed. {errors.Count} errors.");
        return errors.Count == 0 ? 0 : 1;
    }

    private async Task ExecuteAction(
        TSettings settings,
        List<TagDataActionTarget> files,
        CancellationToken ct
    )
    {
        var executor = new TagDataActionTargetExecutor();
        async Task ExecuteFiles(ProgressTask? task)
        {
            foreach (var file in files)
            {
                ct.ThrowIfCancellationRequested();
                var createdFiles = await executor.ExecuteTagDataAction(
                    file,
                    action,
                    settings,
                    ct,
                    settings.Json ? null : message => console.WriteLine(message)
                );
                ct.ThrowIfCancellationRequested();
                if (createdFiles.Count > 0 && !settings.Json)
                {
                    console.WriteLine($"Created {createdFiles.Count} tracks on disk.");
                }

                task?.Increment(1);
            }
        }

        if (settings.Json)
        {
            await ExecuteFiles(null);
        }
        else
        {
            await console
                .Progress()
                .AutoClear(true)
                .StartAsync(ctx =>
                    ExecuteFiles(ctx.AddTask("Processing metadata...", maxValue: files.Count))
                );
        }
    }

    private void PrintPreview(List<TagDataActionTarget> files, List<string> errors, bool json)
    {
        var changed = files.Where(x => x.HasChanges && x.Exception is null).ToList();
        if (json)
        {
            CliOutput.WriteJson(
                console,
                new
                {
                    Files = changed.Select(file => new
                    {
                        Path = file.CurrentPath,
                        Before = file.GetBackupTagDataCopy(),
                        After = file.GetCurrentTagDataCopy(),
                    }),
                    Errors = errors,
                }
            );
            return;
        }

        foreach (var file in changed)
        {
            console.WriteLine(file.CurrentPath);
            console.WriteLine("Before:");
            CliOutput.WriteTagData(console, file.GetBackupTagDataCopy());
            console.WriteLine("After:");
            CliOutput.WriteTagData(console, file.GetCurrentTagDataCopy());
            console.WriteLine();
        }

        foreach (var error in errors)
        {
            console.WriteLine($"Error: {error}");
        }

        console.WriteLine($"Dry run: {changed.Count} files would change. {errors.Count} errors.");
    }

    private void Write(List<TagDataActionTarget> files, List<string> errors, CancellationToken ct)
    {
        var writer = new TagDataActionTargetWriter(fs, tagger);
        console
            .Progress()
            .AutoClear(true)
            .Start(ctx =>
            {
                var filesToWrite = files.Where(x => x.HasChanges && x.Exception is null).ToList();
                var task = ctx.AddTask("Writing files...", maxValue: filesToWrite.Count);
                foreach (var file in filesToWrite)
                {
                    ct.ThrowIfCancellationRequested();
                    writer.Write(file);
                    if (file.Exception is not null)
                    {
                        errors.Add($"{file.CurrentPath}: {file.Exception.Message}");
                    }
                    task.Increment(1);
                }
            });
    }
}
