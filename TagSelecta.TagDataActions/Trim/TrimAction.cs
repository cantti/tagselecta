using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.Trim;

[TagDataActionInfo(
    "trim",
    SupportsDryRun = true,
    AllowRemainingArguments = true,
    FieldNameCompletion = FieldNameCompletion.Boolean
)]
public class TrimAction : ITagDataAction<TrimSettings>
{
    private HashSet<string> _fieldsToTrim = [];

    public Task<bool> BeforeExecute(TrimSettings settings, CancellationToken token)
    {
        _fieldsToTrim = BuildFieldsToTrim(settings);
        return Task.FromResult(true);
    }

    public Task Execute(TagDataActionExecuteContext<TrimSettings> context, CancellationToken token)
    {
        var tagData = context.Target.GetCurrentTagDataCopy();
        foreach (var field in tagData.Fields)
        {
            if (_fieldsToTrim.Count == 0 || _fieldsToTrim.Contains(field.Key))
            {
                tagData.SetValue(field.Key, field.Value.Select(TrimValue));
            }
        }

        context.Target.UpdateTagData(tagData);
        return Task.CompletedTask;
    }

    private static HashSet<string> BuildFieldsToTrim(TrimSettings settings)
    {
        var fieldsToTrim = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var settingProperties = typeof(TrimSettings)
            .GetProperties()
            .Where(x => x.PropertyType == typeof(bool))
            .ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var field in FieldName.All())
        {
            if ((bool)settingProperties[field].GetValue(settings)!)
            {
                fieldsToTrim.Add(field);
            }
        }

        foreach (var key in settings.Key)
        {
            fieldsToTrim.Add(key.NormalizeKey());
        }

        return fieldsToTrim;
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
