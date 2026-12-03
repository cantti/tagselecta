namespace TagSelecta.TagDataActions.Abstractions;

public class TagDataActionExecuteContext : ITagDataActionExecuteContext
{
    public required TagDataActionSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
}

public class TagDataActionExecuteContext<TSettings> : ITagDataActionExecuteContext
    where TSettings : TagDataActionSettings
{
    public required TSettings Settings { get; init; }
    public required ITagDataActionTarget Target { get; init; }
    TagDataActionSettings ITagDataActionExecuteContext.Settings => Settings;
}
