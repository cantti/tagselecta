using TagSelecta.Shared.Exceptions;
using File = TagLib.File;

namespace TagSelecta.Shared.Tagging;

public class Tagger(TaggerConfig taggerConfig) : ITagger
{
    public int GetSampleRate(string file)
    {
        using var tfile = File.Create(file);
        return tfile.Properties.AudioSampleRate;
    }

    public TagData ReadTags(string file)
    {
        using var tfile = File.Create(file);
        // taglib create id3v1 tag if it doesn't exist
        // so we need to remove tags not on disk
        tfile.RemoveTags(tfile.TagTypes & ~tfile.TagTypesOnDisk);
        var processor = CreateProcessor(tfile);
        var tagData = processor.Read();
        return tagData;
    }

    public void WriteTags(string file, TagData data)
    {
        using var tfile = File.Create(file);
        var processor = CreateProcessor(tfile);
        processor.Write(data);
        tfile.Save();
    }

    private TagDataProcessor CreateProcessor(File tfile)
    {
        var mime = tfile.MimeType.ToLowerInvariant();
        if (mime.Contains("mpeg") || mime.Contains("mp3") || mime.Contains("wav"))
        {
            return new Id3TagDataProcessor(tfile, taggerConfig);
        }

        if (mime.Contains("flac") || mime.Contains("ogg"))
        {
            return new FlacOggTagDataProcessor(tfile);
        }

        throw new TagSelectaException($"Unsupported format: {mime}");
    }
}
