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
            tagData.SetValue(field.Key, field.Text.Select(TrimValue));
        }

        context.Target.UpdateTagData(tagData);
        return Task.CompletedTask;
    }

    private static string TrimValue(string value)
    {
        var start = 0;
        var end = value.Length;

        while (start < end && IsTrimCharacter(value[start]))
        {
            start++;
        }

        while (end > start && IsTrimCharacter(value[end - 1]))
        {
            end--;
        }

        return value[start..end];
    }

    private static bool IsTrimCharacter(char value)
    {
        return char.IsWhiteSpace(value) || value is '\u200b' or '\u200e' or '\u200f' or '\ufeff';
    }
}
