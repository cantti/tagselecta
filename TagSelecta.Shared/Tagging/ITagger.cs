namespace TagSelecta.Shared.Tagging;

public interface ITagger
{
    int GetSampleRate(string file);
    TagData ReadTags(string file);
    void WriteTags(string file, TagData data);
}
