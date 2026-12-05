using TagSelecta.Shared.IO;

namespace TagSelecta.TagDataActions.Abstractions;

public class TagDataActionExecuteContext : ITagDataActionExecuteContext
{
    public required TagDataActionSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = [];
}

public class TagDataActionExecuteContext<TSettings> : ITagDataActionExecuteContext
    where TSettings : TagDataActionSettings
{
    public required TSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = new List<FileWithTagData>();
    TagDataActionSettings ITagDataActionExecuteContext.Settings => Settings;
}
