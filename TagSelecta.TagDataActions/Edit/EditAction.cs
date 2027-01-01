using System.Reflection;
using TagLib;
using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.Http;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.Edit;

[TagDataActionInfo(
    "edit",
    "e",
    SupportsDryRun = true,
    AllowRemainingArguments = true,
    FieldNameCompletion = FieldNameCompletion.String
)]
public class EditAction(IDownloader downloader) : ITagDataAction<EditSettings>
{
    private Dictionary<string, PropertyInfo> _settingProperties = [];

    public Task<bool> BeforeExecute(EditSettings settings, CancellationToken token)
    {
        _settingProperties = typeof(EditSettings)
            .GetProperties()
            .Where(x => x.PropertyType == typeof(string))
            .ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);
        return Task.FromResult(true);
    }

    public async Task Execute(
        TagDataActionExecuteContext<EditSettings> context,
        CancellationToken token
    )
    {
        if (context.Settings.Key.Count() != context.Settings.Value.Count())
        {
            throw new TagSelectaException(
                "The number of keys does not match the number of values."
            );
        }

        var tagData = context.Target.GetCurrentTagDataCopy();
        var formatter = new TagDataFormatter(
            context.Target.GetBackupTagDataCopy(),
            context.Target.BackupPath
        );

        if (context.Settings.Clear)
        {
            tagData.Clear();
        }

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // add fields from properties
        foreach (var field in FieldName.All())
        {
            var value = _settingProperties[field].GetValue(context.Settings);

            if (value is null)
            {
                continue;
            }

            var valueStr = (string)value;

            values[field] = valueStr;
        }

        // add values from key/value pairs
        for (var i = 0; i < context.Settings.Key.Count(); i++)
        {
            var key = context.Settings.Key.ElementAt(i).NormalizeKey();
            var value = context.Settings.Value.ElementAt(i);
            values[key] = value;
        }

        foreach (var (key, value) in values)
        {
            var formattedValue = formatter.Format(value);
            tagData.SetValue(key, formattedValue.SplitTagValuesIfNeeded(key));
        }

        await SetPicture(context, tagData, token);

        context.Target.UpdateTagData(tagData);
    }

    private async Task SetPicture(
        TagDataActionExecuteContext<EditSettings> context,
        TagData tagData,
        CancellationToken token
    )
    {
        if (context.Settings.ClearPicture)
        {
            tagData.ClearPicture();
        }

        if (context.Settings.Picture is not null)
        {
            for (var i = 0; i < context.Settings.Picture.Length; i++)
            {
                var path = context.Settings.Picture[i];
                // try to find a corresponding picture type, or use first
                var typeStr =
                    context.Settings.PictureType?.ElementAtOrDefault(i)
                    ?? context.Settings.PictureType?.FirstOrDefault();

                Picture picture;

                if (path.StartsWith("http://") || path.StartsWith("https://"))
                {
                    picture = new Picture(await downloader.Download(path, token));
                }
                else
                {
                    path = PathUtils.Expand(path);
                    picture = new Picture(path);
                }

                picture.Type =
                    !string.IsNullOrEmpty(typeStr)
                    && Enum.TryParse<PictureType>(typeStr, true, out var type)
                        ? type
                        : PictureType.FrontCover;

                tagData.RemovePicture(picture.Type);
                tagData.AddPicture(new TagPicture(picture));
            }
        }
    }
}
