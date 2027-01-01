using TagSelecta.Shared.IO;

namespace TagSelecta.Commands.Cli.Inspect;

public class InspectionResult
{
    public List<FileWithTagData> Files { get; } = [];
    public List<string> Errors { get; } = [];
}
