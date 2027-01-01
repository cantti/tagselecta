using System.Text.Json;
using System.Text.Json.Serialization;
using Spectre.Console;
using TagSelecta.Shared.Tagging;

namespace TagSelecta.Commands.Cli;

public static class CliOutput
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static void WriteJson(IAnsiConsole console, object value)
    {
        console.Profile.Out.Writer.WriteLine(JsonSerializer.Serialize(value, JsonOptions));
    }

    public static void WriteTagData(IAnsiConsole console, TagData tags)
    {
        foreach (var field in tags.Fields)
        {
            console.WriteLine($"  {field.Key}: {JsonSerializer.Serialize(field.Value)}");
        }

        foreach (var picture in tags.Picture)
        {
            console.WriteLine(
                $"  picture: {picture.Type}, {picture.MimeType}, {picture.SizeBytes} bytes"
            );
        }
    }
}
