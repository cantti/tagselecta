using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.Tests.Utils;
using TagSelecta.TagDataActions.TitleCase;

namespace TagSelecta.TagDataActions.Tests;

public class TitleCaseTests
{
    [Fact]
    public async Task TitleCaseSelectedFields()
    {
        ITagDataAction action = new TitleCaseAction();
        var settings = new TitleCaseSettings
        {
            Artist = true,
            Key = [" LABEL ", "TITLE", "missing"],
        };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Artist, ["test artist", "another artist", "test artist"]);
        tagData.SetValue(FieldName.Title, "test title");
        tagData.SetValue(FieldName.Album, "test album");
        tagData.SetValue("label", "test label");
        tagData.SetValue("catalognumber", "test catalog number");
        var item = new TestTarget("file.mp3", tagData);
        var token = TestContext.Current.CancellationToken;

        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        var current = item.GetCurrentTagDataCopy();
        Assert.Equal(
            ["Test Artist", "Another Artist", "Test Artist"],
            current.GetValue(FieldName.Artist)
        );
        Assert.Equal(["Test Title"], current.GetValue(FieldName.Title));
        Assert.Equal(["Test Label"], current.GetValue("label"));
        Assert.Equal(["test album"], current.GetValue(FieldName.Album));
        Assert.Equal(["test catalog number"], current.GetValue("catalognumber"));
        Assert.Empty(current.GetValue("missing"));
        Assert.True(TagDataComparer.AreEqual(tagData, item.GetBackupTagDataCopy()));
    }

    [Fact]
    public async Task TitleCaseMissingField_DoesNotChangeOtherFields()
    {
        ITagDataAction action = new TitleCaseAction();
        var settings = new TitleCaseSettings { Key = ["missing"] };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, "test title");
        var item = new TestTarget("file.mp3", tagData);
        var token = TestContext.Current.CancellationToken;

        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        Assert.True(TagDataComparer.AreEqual(tagData, item.GetCurrentTagDataCopy()));
    }

    [Fact]
    public async Task TitleCaseSettings_AllStandardFieldsCanBeSelected()
    {
        ITagDataAction action = new TitleCaseAction();
        var token = TestContext.Current.CancellationToken;
        foreach (var field in FieldName.All())
        {
            var settings = new TitleCaseSettings();
            var property = Assert.Single(
                typeof(TitleCaseSettings).GetProperties(),
                x => x.Name.Equals(field, StringComparison.OrdinalIgnoreCase)
            );
            Assert.Equal(typeof(bool), property.PropertyType);
            property.SetValue(settings, true);
            var tagData = new TagData();
            tagData.SetValue(field, "test value");
            tagData.SetValue("custom", "unchanged value");
            var item = new TestTarget("file.mp3", tagData);

            await action.BeforeExecute(settings, token);
            await action.Execute(
                new TagDataActionExecuteContext { Settings = settings, Target = item },
                token
            );

            Assert.Equal(["Test Value"], item.GetCurrentTagDataCopy().GetValue(field));
            Assert.Equal(["unchanged value"], item.GetCurrentTagDataCopy().GetValue("custom"));
        }
    }

    [Fact]
    public async Task TitleCaseWithoutFields_IgnoresGeneralOptionsAndResetsSelection()
    {
        ITagDataAction action = new TitleCaseAction();
        var token = TestContext.Current.CancellationToken;
        await action.BeforeExecute(new TitleCaseSettings { Artist = true }, token);
        var settings = new TitleCaseSettings { Yes = true, NoRecursive = true };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, "test title");
        tagData.SetValue("label", "test label");
        var item = new TestTarget("file.mp3", tagData);

        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        Assert.Equal(["Test Title"], item.GetCurrentTagDataCopy().GetValue(FieldName.Title));
        Assert.Equal(["Test Label"], item.GetCurrentTagDataCopy().GetValue("label"));
    }

    [Fact]
    public async Task TitleCaseTest()
    {
        // Arrange
        ITagDataAction action = new TitleCaseAction();

        var settings = new TitleCaseSettings();

        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, "test title");
        tagData.SetValue(FieldName.Artist, ["test artist"]);

        var item = new TestTarget("file.mp3", tagData);

        // Act
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            CancellationToken.None
        );

        // Assert
        var newTagData = item.GetCurrentTagDataCopy();
        Assert.Equal(["Test Title"], newTagData.GetValue(FieldName.Title));
        Assert.Equal(["Test Artist"], newTagData.GetValue(FieldName.Artist));
    }
}
