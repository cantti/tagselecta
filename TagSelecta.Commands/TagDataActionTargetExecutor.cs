using TagSelecta.Shared.IO;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.Commands;

public class TagDataActionTargetExecutor
{
    public async Task<IReadOnlyList<FileWithTagData>> ExecuteTagDataAction(
        TagDataActionTarget target,
        ITagDataAction action,
        TagDataActionSettings settings,
        CancellationToken token
    )
    {
        target.ResetError();
        var createdFiles = new List<FileWithTagData>();
        try
        {
            await action.Execute(
                new TagDataActionExecuteContext
                {
                    Settings = settings,
                    Target = target,
                    CreatedFiles = createdFiles,
                },
                token
            );
        }
        catch (Exception ex)
        {
            target.MarkError(ex);
        }

        return createdFiles;
    }
}
