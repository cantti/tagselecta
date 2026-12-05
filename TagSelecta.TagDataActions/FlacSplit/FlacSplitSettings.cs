using System.ComponentModel;
using Spectre.Console.Cli;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.FlacSplit;

public class FlacSplitSettings : TagDataActionSettings
{
    [CommandOption("--cue|-c")]
    [Description(
        "CUE sheet path, relative to the source file directory. By default, find a matching sidecar CUE sheet. Splitting writes files immediately."
    )]
    public string? Cue { get; set; }
}
