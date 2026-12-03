using System.ComponentModel;
using Spectre.Console.Cli;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.EmbedPicture;

public class EmbedPictureSettings : TagDataActionSettings
{
    [CommandOption("--skipifexists")]
    [Description(
        "Skip files that already have an embedded front cover. By default, replace only the front cover and preserve other pictures."
    )]
    public bool SkipIfExists { get; set; }
}
