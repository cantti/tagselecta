using System.Text.Json;
using System.Text.Json.Serialization;
using Spectre.Console;
using Spectre.Console.Cli;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;

namespace TagSelecta.Commands.Cli.Inspect;

public class InspectCommand(IAnsiConsole console, IAudioFileScanner scanner, ITagger tagger)
    : Command<InspectSettings>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public override ValidationResult Validate(CommandContext context, InspectSettings settings)
    {
        if (context.Remaining.Parsed.Any() || context.Remaining.Raw.Any())
        {
            return ValidationResult.Error("Unknown options provided.");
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
            console.Profile.Out.Writer.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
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
            foreach (var field in file.TagData.Fields)
            {
                console.WriteLine($"  {field.Key}: {JsonSerializer.Serialize(field.Value)}");
            }

            foreach (var picture in file.TagData.Picture)
            {
                console.WriteLine(
                    $"  picture: {picture.Type}, {picture.MimeType}, {picture.SizeBytes} bytes"
                );
            }
        }

        foreach (var error in result.Errors)
        {
            console.WriteLine($"Error: {error}");
        }

        console.WriteLine($"Inspected {result.Files.Count} files. {result.Errors.Count} errors.");
    }
}
