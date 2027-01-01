using Spectre.Console;
using Spectre.Console.Cli;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;

namespace TagSelecta.Commands.Cli.Inspect;

public class InspectCommand(IAnsiConsole console, IAudioFileScanner scanner, ITagger tagger)
    : Command<InspectSettings>
{
    public override ValidationResult Validate(CommandContext context, InspectSettings settings)
    {
        if (settings.DryRun)
        {
            return ValidationResult.Error(
                "Inspect is already read-only; --dry-run is for metadata actions."
            );
        }

        return base.Validate(context, settings);
    }

    public override int Execute(
        CommandContext context,
        InspectSettings settings,
        CancellationToken ct
    )
    {
        var result = new InspectionResult();

        var paths = scanner.Search(settings.Path, !settings.NoRecursive).Distinct();
        foreach (var path in paths)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                result.Files.Add(new FileWithTagData(path, tagger.ReadTags(path)));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                result.Errors.Add($"{path}: {ex.Message}");
            }
        }

        if (settings.Json)
        {
            CliOutput.WriteJson(console, result);
        }
        else
        {
            Print(result);
        }

        return result.Errors.Count == 0 ? 0 : 1;
    }

    private void Print(InspectionResult result)
    {
        foreach (var file in result.Files)
        {
            console.WriteLine(file.Path);
            CliOutput.WriteTagData(console, file.TagData);
            console.WriteLine();
        }

        foreach (var error in result.Errors)
        {
            console.WriteLine($"Error: {error}");
        }

        console.WriteLine($"Inspected {result.Files.Count} files. {result.Errors.Count} errors.");
    }
}
