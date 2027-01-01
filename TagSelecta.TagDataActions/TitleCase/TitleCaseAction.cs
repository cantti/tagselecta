using System.Globalization;
using System.Reflection;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.TitleCase;

[TagDataActionInfo(
    "titlecase",
    SupportsDryRun = true,
    AllowRemainingArguments = true,
    FieldNameCompletion = FieldNameCompletion.Boolean
)]
public class TitleCaseAction : ITagDataAction<TitleCaseSettings>
{
    private HashSet<string> _fieldsToTitleCase = [];

    public Task<bool> BeforeExecute(TitleCaseSettings settings, CancellationToken token)
    {
        _fieldsToTitleCase = BuildFieldsToTitleCase(settings);
        return Task.FromResult(true);
    }

    public Task Execute(
        TagDataActionExecuteContext<TitleCaseSettings> context,
        CancellationToken token
    )
    {
        var tagData = context.Target.GetCurrentTagDataCopy();
        foreach (var field in tagData.Fields)
        {
            if (_fieldsToTitleCase.Count == 0 || _fieldsToTitleCase.Contains(field.Key))
            {
                tagData.SetValue(field.Key, field.Value.Select(ToTitleCase).ToList());
            }
        }

        context.Target.UpdateTagData(tagData);

        return Task.CompletedTask;
    }

    private static HashSet<string> BuildFieldsToTitleCase(TitleCaseSettings settings)
    {
        var fieldsToTitleCase = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var settingProperties = typeof(TitleCaseSettings)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(x => x.PropertyType == typeof(bool));

        foreach (var property in settingProperties)
        {
            if ((bool)property.GetValue(settings)!)
            {
                fieldsToTitleCase.Add(property.Name.NormalizeKey());
            }
        }

        foreach (var key in settings.Key)
        {
            fieldsToTitleCase.Add(key.NormalizeKey());
        }

        return fieldsToTitleCase;
    }

    private static string ToTitleCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

        var textInfo = CultureInfo.InvariantCulture.TextInfo;
        return textInfo.ToTitleCase(input.ToLowerInvariant());
    }
}
