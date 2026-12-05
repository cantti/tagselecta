using TagSelecta.Shared.IO;

namespace TagSelecta.TagDataActions.Abstractions;

public class TagDataActionExecuteContext : ITagDataActionExecuteContext
{
    public required TagDataActionSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = [];
    public Action<string> Print { get; init; } = _ => { };
}

public class TagDataActionExecuteContext<TSettings> : ITagDataActionExecuteContext
    where TSettings : TagDataActionSettings
{
    public required TSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = new List<FileWithTagData>();
    public Action<string> Print { get; init; } = _ => { };
    TagDataActionSettings ITagDataActionExecuteContext.Settings => Settings;
}
