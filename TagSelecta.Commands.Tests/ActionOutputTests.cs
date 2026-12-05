using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.Trim;

namespace TagSelecta.Commands.Tests;

public class ActionOutputTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Execute_ForwardsMessagesWhenOutputIsProvided(bool withOutput)
    {
        var messages = new List<string>();
        var target = new TagDataActionTarget("file.flac", new TagData());
        var executor = new TagDataActionTargetExecutor();

        await executor.ExecuteTagDataAction(
            target,
            new PrintingAction(),
            new TrimSettings(),
            TestContext.Current.CancellationToken,
            withOutput ? messages.Add : null
        );

        Assert.Null(target.Exception);
        Assert.Equal(
            withOutput ? ["First message", "Second message"] : Array.Empty<string>(),
            messages
        );
    }

    private class PrintingAction : ITagDataAction<TrimSettings>
    {
        public Task<bool> BeforeExecute(TrimSettings settings, CancellationToken token)
        {
            return Task.FromResult(true);
        }

        public Task Execute(
            TagDataActionExecuteContext<TrimSettings> context,
            CancellationToken token
        )
        {
            context.Print("First message");
            context.Print("Second message");
            return Task.CompletedTask;
        }
    }
}
