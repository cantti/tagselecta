namespace TagSelecta.TagDataActions.Abstractions;

public interface ITagDataAction
{
    Task Execute(ITagDataActionExecuteContext context, CancellationToken token);

    Task<bool> BeforeExecute(TagDataActionSettings settings, CancellationToken token);
}

public interface ITagDataAction<TSettings> : ITagDataAction
    where TSettings : TagDataActionSettings
{
    Task ITagDataAction.Execute(ITagDataActionExecuteContext context, CancellationToken token)
    {
        return Execute(
            new TagDataActionExecuteContext<TSettings>
            {
                Settings = (TSettings)context.Settings,
                Target = context.Target,
                CreatedFiles = context.CreatedFiles,
                Print = context.Print,
            },
            token
        );
    }

    Task<bool> ITagDataAction.BeforeExecute(TagDataActionSettings settings, CancellationToken token)
    {
        return BeforeExecute((TSettings)settings, token);
    }

    Task<bool> BeforeExecute(TSettings settings, CancellationToken token);

    Task Execute(TagDataActionExecuteContext<TSettings> context, CancellationToken token);
}
