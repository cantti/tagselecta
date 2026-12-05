using TagSelecta.Commands.Tui;
using TagSelecta.Commands.Tui.TuiCommands;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.FlacSplit;

namespace TagSelecta.Commands.Tests;

public class CreatedFilesTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Execute_InsertsCreatedTracksWithoutLosingEditsOrFocus(bool failAfterCreating)
    {
        var source = new TagDataActionTarget("/album.flac", new TagData()) { IsSelected = true };
        var editedTags = new TagData();
        editedTags.SetValue(FieldName.Album, "Pending album edit");
        source.UpdateTagData(editedTags);
        var other = new TagDataActionTarget("/other.flac", new TagData());
        other.UpdatePath("/renamed.flac", MoveOptions.None);
        var context = new TestContext { Files = [source, other], FocusedFileIndex = 1 };
        var command = new ExecuteTagDataActionCommand(
            new TestFactory(new CreatingAction(failAfterCreating))
        );

        await command.ExecuteAsync(
            context,
            new ParsedCommand("flacsplit", []),
            Xunit.TestContext.Current.CancellationToken
        );

        var files = context.Files.ToList();
        Assert.Equal(3, files.Count);
        Assert.Same(source, files[0]);
        Assert.Equal("/album - 01.flac", files[1].CurrentPath);
        Assert.False(files[1].HasChanges);
        Assert.Same(other, files[2]);
        Assert.Same(other, context.FocusedFile);
        Assert.Equal(2, context.FocusedFileIndex);
        Assert.True(source.IsSelected);
        Assert.True(source.HasChanges);
        Assert.Equal(
            "Pending album edit",
            Assert.Single(source.GetCurrentTagDataCopy().GetValue(FieldName.Album))
        );
        Assert.True(other.HasChanges);
        Assert.Equal("/renamed.flac", other.CurrentPath);
        Assert.Equal(failAfterCreating, source.Exception is not null);
        Assert.Contains("Processing [[track]]", context.Messages);
    }

    private class TestFactory(ITagDataAction action) : ITagDataActionFactory
    {
        public ITagDataAction Create(string name)
        {
            return action;
        }
    }

    [TagDataActionInfo("flacsplit")]
    private class CreatingAction(bool failAfterCreating) : ITagDataAction<FlacSplitSettings>
    {
        public Task<bool> BeforeExecute(FlacSplitSettings settings, CancellationToken token)
        {
            return Task.FromResult(true);
        }

        public Task Execute(
            TagDataActionExecuteContext<FlacSplitSettings> context,
            CancellationToken token
        )
        {
            context.Print("Processing [track]");
            context.CreatedFiles.Add(new FileWithTagData("/album - 01.flac", new TagData()));
            if (failAfterCreating)
            {
                throw new IOException("Later track failed");
            }
            return Task.CompletedTask;
        }
    }

    private class TestContext : ITuiCommandContext
    {
        public List<string> Messages { get; } = [];
        public int FocusedFileIndex { get; set; }
        public int MetadataOffset { get; set; }
        public IEnumerable<TagDataActionTarget> Files { get; set; } = [];
        public IEnumerable<TagDataActionTarget> SelectedFiles => Files.Where(x => x.IsSelected);
        public TagDataActionTarget? FocusedFile =>
            VisibleFiles.ElementAtOrDefault(FocusedFileIndex);
        public bool TreeEnabled { get; set; }
        public bool FilterEnabled { get; set; }
        public bool CommandHelpEnabled { get; set; }
        public string HelpTopic { get; set; } = "";
        public bool FileListEnabled { get; set; }
        public bool MetadataEnabled { get; set; }
        public IEnumerable<TagDataActionTarget> VisibleFiles => Files;
        public bool PictureEnabled { get; set; }

        public void Quit() { }

        public void Print(string markupMessage)
        {
            Messages.Add(markupMessage);
        }

        public void SetCommandPromptText(string text) { }

        public void SetFiles(IEnumerable<TagDataActionTarget> files)
        {
            Files = files.ToList();
        }
    }
}
