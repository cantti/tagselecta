using System.ComponentModel;
using Spectre.Console.Cli;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.Commands.Cli.Inspect;

public class InspectSettings : TagDataActionSettings
{
    [CommandOption("--json")]
    [Description("Output JSON without console formatting.")]
    public bool Json { get; set; }
}
