using System.IO.Enumeration;
using TagLib;
using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.EmbedPicture;

[TagDataActionInfo("embedpicture", SupportsDryRun = true)]
public class EmbedPictureAction(IFileSystem fs, EmbedPictureConfig config)
    : ITagDataAction<EmbedPictureSettings>
{
    private static readonly string[] _extensions = [".jpg", ".jpeg", ".png", ".gif", ".bmp"];

    public Task<bool> BeforeExecute(EmbedPictureSettings settings, CancellationToken token)
    {
        return Task.FromResult(true);
    }

    public Task Execute(
        TagDataActionExecuteContext<EmbedPictureSettings> context,
        CancellationToken token
    )
    {
        var tags = context.Target.GetCurrentTagDataCopy();
        if (
            context.Settings.SkipIfExists && tags.Picture.Any(x => x.Type == PictureType.FrontCover)
        )
        {
            return Task.CompletedTask;
        }

        var patterns = config.CoverArtPriority;
        if (!patterns.Any())
        {
            return Task.CompletedTask;
        }

        var directory = PathUtils.GetDirectoryName(
            PathUtils.GetFullPath(context.Target.BackupPath)
        )!;
        var files = fs.GetFiles(directory)
            .Where(path =>
                _extensions.Contains(PathUtils.GetExtension(path), StringComparer.OrdinalIgnoreCase)
            )
            .OrderBy(PathUtils.GetFileName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(PathUtils.GetFileName, StringComparer.Ordinal)
            .ToList();

        foreach (var pattern in patterns)
        {
            var file = files.FirstOrDefault(path =>
                FileSystemName.MatchesSimpleExpression(
                    pattern,
                    PathUtils.GetFileName(path),
                    ignoreCase: true
                )
            );
            if (file is null)
            {
                continue;
            }

            var picture = ReadPicture(file);
            tags.RemovePicture(PictureType.FrontCover);
            tags.AddPicture(picture);
            context.Target.UpdateTagData(tags);
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }

    private TagPicture ReadPicture(string file)
    {
        var picture = new Picture(new ByteVector(fs.ReadAllBytes(file)));
        var extension = Picture.GetExtensionFromData(picture.Data);
        if (extension is null)
        {
            throw new TagSelectaException($"Unsupported or invalid cover image: {file}");
        }
        picture.Type = PictureType.FrontCover;
        picture.MimeType = Picture.GetMimeFromExtension(extension);
        picture.Filename = PathUtils.GetFileName(file);
        picture.Description = picture.Filename;
        return new TagPicture(picture);
    }
}
