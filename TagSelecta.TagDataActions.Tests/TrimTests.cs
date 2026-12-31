using TagLib;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.Tests.Utils;
using TagSelecta.TagDataActions.Trim;

namespace TagSelecta.TagDataActions.Tests;

public class TrimTests
{
    [Fact]
    public async Task TrimSelectedFields()
    {
        ITagDataAction action = new TrimAction();
        var settings = new TrimSettings { Artist = true, Key = [" LABEL ", "TITLE", "missing"] };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Artist, [" Reggae George \u200e", " Another Artist "]);
        tagData.SetValue(FieldName.Title, " Title ");
        tagData.SetValue(FieldName.Album, " Album ");
        tagData.SetValue("label", " Label ");
        tagData.SetValue("catalognumber", " Catalog Number ");
        var item = new TestTarget("file.mp3", tagData);
        var token = TestContext.Current.CancellationToken;

        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        var current = item.GetCurrentTagDataCopy();
        Assert.Equal(["Reggae George", "Another Artist"], current.GetValue(FieldName.Artist));
        Assert.Equal(["Title"], current.GetValue(FieldName.Title));
        Assert.Equal(["Label"], current.GetValue("label"));
        Assert.Equal([" Album "], current.GetValue(FieldName.Album));
        Assert.Equal([" Catalog Number "], current.GetValue("catalognumber"));
        Assert.Empty(current.GetValue("missing"));
        Assert.True(TagDataComparer.AreEqual(tagData, item.GetBackupTagDataCopy()));
    }

    [Fact]
    public async Task TrimMissingField_DoesNotTrimOtherFields()
    {
        ITagDataAction action = new TrimAction();
        var settings = new TrimSettings { Key = ["missing"] };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, " Title ");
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
    public async Task TrimSettings_AllStandardFieldsCanBeSelected()
    {
        ITagDataAction action = new TrimAction();
        var token = TestContext.Current.CancellationToken;
        foreach (var field in FieldName.All())
        {
            var settings = new TrimSettings();
            var property = Assert.Single(
                typeof(TrimSettings).GetProperties(),
                x => x.Name.Equals(field, StringComparison.OrdinalIgnoreCase)
            );
            Assert.Equal(typeof(bool), property.PropertyType);
            property.SetValue(settings, true);
            var tagData = new TagData();
            tagData.SetValue(field, " Value ");
            tagData.SetValue("custom", " Unchanged ");
            var item = new TestTarget("file.mp3", tagData);

            await action.BeforeExecute(settings, token);
            await action.Execute(
                new TagDataActionExecuteContext { Settings = settings, Target = item },
                token
            );

            Assert.Equal(["Value"], item.GetCurrentTagDataCopy().GetValue(field));
            Assert.Equal([" Unchanged "], item.GetCurrentTagDataCopy().GetValue("custom"));
        }
    }

    [Theory]
    [InlineData("Reggae George \u200e", "Reggae George")]
    [InlineData("\u200e Artist \u200e", "Artist")]
    [InlineData("\u200f Artist \u200f", "Artist")]
    [InlineData("\u200b Artist \u200b", "Artist")]
    [InlineData("\ufeff Artist \ufeff", "Artist")]
    [InlineData("\t\u200e \u200b\u00a0Artist\ufeff \u200f\r\n", "Artist")]
    [InlineData(" Artist \u200e Name ", "Artist \u200e Name")]
    [InlineData(" Artist\u200fName ", "Artist\u200fName")]
    [InlineData(" Artist\u200bName ", "Artist\u200bName")]
    [InlineData(" Artist\ufeffName ", "Artist\ufeffName")]
    [InlineData("\u200cArtist\u200d", "\u200cArtist\u200d")]
    [InlineData("Artist", "Artist")]
    [InlineData("\u200e \u200f\u200b\ufeff", "")]
    public async Task TrimInvisibleEdgeCharacters(string value, string expected)
    {
        ITagDataAction action = new TrimAction();
        var tagData = new TagData();
        tagData.SetValue(FieldName.Artist, value);
        var item = new TestTarget("file.mp3", tagData);

        await action.Execute(
            new TagDataActionExecuteContext { Settings = new TrimSettings(), Target = item },
            TestContext.Current.CancellationToken
        );

        var actual = item.GetCurrentTagDataCopy().GetValue(FieldName.Artist);
        if (expected.Length == 0)
        {
            Assert.Empty(actual);
        }
        else
        {
            Assert.Equal(expected, Assert.Single(actual));
        }

        Assert.Equal([value], item.GetBackupTagDataCopy().GetValue(FieldName.Artist));
    }

    [Fact]
    public async Task TrimTest()
    {
        // arrange
        ITagDataAction action = new TrimAction();
        var settings = new TrimSettings();
        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, " \tTrack  Title\r\n");
        tagData.SetValue(FieldName.Artist, [" Artist One ", "\tArtist Two\n", " Artist One "]);
        tagData.SetValue(FieldName.Genre, "Dub");
        tagData.SetValue(FieldName.Comment, "\nFirst line\n  Second line\n");
        tagData.SetValue("label", "\u00a0Test Label\u00a0");
        var picture = new TagPicture(new Picture { Data = new ByteVector(1, 2, 3) });
        tagData.AddPicture(picture);
        var item = new TestTarget("file.mp3", tagData);

        // act
        var token = TestContext.Current.CancellationToken;
        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        // assert
        var current = item.GetCurrentTagDataCopy();
        Assert.Equal(["Track  Title"], current.GetValue(FieldName.Title));
        Assert.Equal(
            ["Artist One", "Artist Two", "Artist One"],
            current.GetValue(FieldName.Artist)
        );
        Assert.Equal(["Dub"], current.GetValue(FieldName.Genre));
        Assert.Equal(["First line\n  Second line"], current.GetValue(FieldName.Comment));
        Assert.Equal(["Test Label"], current.GetValue("label"));
        Assert.Same(picture, Assert.Single(current.Picture));
        Assert.Equal(
            [" \tTrack  Title\r\n"],
            item.GetBackupTagDataCopy().GetValue(FieldName.Title)
        );
        Assert.True(TagDataComparer.AreEqual(tagData, item.GetBackupTagDataCopy()));
    }
}
