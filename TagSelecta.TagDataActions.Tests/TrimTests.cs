using TagLib;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.Tests.Utils;
using TagSelecta.TagDataActions.Trim;

namespace TagSelecta.TagDataActions.Tests;

public class TrimTests
{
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
