using TagSelecta.Shared.IO;

namespace TagSelecta.TagDataActions.Abstractions;

public interface ITagDataActionExecuteContext
{
    ITagDataActionTarget Target { get; }

    TagDataActionSettings Settings { get; }

    ICollection<FileWithTagData> CreatedFiles { get; }

    Action<string> Print { get; }
}
