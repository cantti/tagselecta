using TagSelecta.Shared.IO;

namespace TagSelecta.TagDataActions.Abstractions;

public class TagDataActionExecuteContext : TagDataActionExecuteContext<TagDataActionSettings> { }

public class TagDataActionExecuteContext<TSettings>
    where TSettings : TagDataActionSettings
{
    public required TSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    public ICollection<FileWithTagData> CreatedFiles { get; init; } = [];
    public Action<string> Print { get; init; } = _ => { };
}
