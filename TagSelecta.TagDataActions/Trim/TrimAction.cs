using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.Trim;

[TagDataActionInfo("trim")]
public class TrimAction : ITagDataAction<TrimSettings>
{
    public Task<bool> BeforeExecute(TrimSettings settings, CancellationToken token)
    {
        return Task.FromResult(true);
    }

    public Task Execute(TagDataActionExecuteContext<TrimSettings> context, CancellationToken token)
    {
        var tagData = context.Target.GetCurrentTagDataCopy();
        foreach (var field in tagData.Fields)
        {
            tagData.SetValue(field.Key, field.Text.Select(value => value.Trim()));
        }

        context.Target.UpdateTagData(tagData);
        return Task.CompletedTask;
    }
}
