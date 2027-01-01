using System.ComponentModel;
using Spectre.Console.Cli;

namespace TagSelecta.TagDataActions.Abstractions;

public abstract class TagDataActionSettings : CommandSettings
{
    [CommandArgument(0, "<path>")]
    public string[] Path { get; set; } = [];

    [CommandOption("--norecursive")]
    [Description("Do not scan subdirectories.")]
    public bool NoRecursive { get; set; }

    [CommandOption("--dry-run")]
    [Description("Preview tag changes without writing files (supported actions only).")]
    public bool DryRun { get; set; }

    [CommandOption("--json")]
    [Description("Output JSON (inspect or with --dry-run).")]
    public bool Json { get; set; }
}
