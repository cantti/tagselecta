namespace TagSelecta.Shared.Tagging;

public class TagField
{
    public TagField(string key, IEnumerable<string> value)
    {
        Key = key;
        Value = value.ToList().AsReadOnly();
    }

    public string Key { get; }

    public IReadOnlyList<string> Value { get; }
}
