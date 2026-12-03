using TagSelecta.Shared.IO;

namespace TagSelecta.TagDataActions.Abstractions;

public class TagDataActionExecuteContext : ITagDataActionExecuteContext
{
    public required TagDataActionSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = [];
    TagDataActionSettings ITagDataActionExecuteContext.Settings => Settings;
}
