using TagLib;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.Clear;
using TagSelecta.TagDataActions.Tests.Utils;

namespace TagSelecta.TagDataActions.Tests;

public class ClearTests
{
    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    public async Task ClearSelection_ControlsFieldsAndPictures(
        bool title,
        bool picture,
        bool clearAll
    )
    {
        ITagDataAction action = new ClearAction();
        var settings = new ClearSettings
        {
            Title = title,
            Picture = picture,
            Yes = true,
            NoRecursive = true,
        };
        var tagData = new TagData();
        foreach (var field in FieldName.All())
        {
            tagData.SetValue(field, "Value");
        }

        tagData.SetValue("label", "Label");
        var artwork = new TagPicture(new Picture { Data = new ByteVector(1, 2, 3) });
        tagData.AddPicture(artwork);
        var item = new TestTarget("file.mp3", tagData);
        var token = TestContext.Current.CancellationToken;

        await action.BeforeExecute(new ClearSettings { Album = true }, token);
        await action.BeforeExecute(settings, token);
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            token
        );

        var current = item.GetCurrentTagDataCopy();
        foreach (var field in tagData.Fields)
        {
            if (clearAll || (title && field.Key == FieldName.Title))
            {
                Assert.Empty(current.GetValue(field.Key));
            }
            else
            {
                Assert.Equal(field.Value, current.GetValue(field.Key));
            }
        }

        if (clearAll || picture)
        {
            Assert.Empty(current.Picture);
        }
        else
        {
            Assert.Same(artwork, Assert.Single(current.Picture));
        }

        Assert.True(TagDataComparer.AreEqual(tagData, item.GetBackupTagDataCopy()));
    }

    [Fact]
    public async Task ClearMissingField_DoesNotClearEverything()
    {
        ITagDataAction action = new ClearAction();
        var settings = new ClearSettings { Key = ["missing"] };
        var tagData = new TagData();
        tagData.SetValue(FieldName.Title, "Title");
        tagData.AddPicture(new TagPicture(new Picture { Data = new ByteVector(1, 2, 3) }));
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
    public async Task ClearTest()
    {
        // Arrange
        ITagDataAction action = new ClearAction();

        var settings = new ClearSettings { Album = true, Key = ["title"] };

        var tagData = new TagData();
        tagData.SetValue(FieldName.Album, "Album");
        tagData.SetValue(FieldName.Artist, "Artist");
        tagData.SetValue(FieldName.Title, "Title");
        tagData.SetValue("label", "Label");

        var item = new TestTarget("file.mp3", tagData);

        await action.BeforeExecute(settings, CancellationToken.None);

        // Act
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item },
            CancellationToken.None
        );

        // Assert
        var currentTagData = item.GetCurrentTagDataCopy();
        Assert.Equal([], currentTagData.GetValue(FieldName.Album));
        Assert.Equal([], currentTagData.GetValue(FieldName.Title));
        Assert.Equal(["Artist"], currentTagData.GetValue(FieldName.Artist));
        Assert.Equal(["Label"], currentTagData.GetValue("label"));
    }

    [Fact]
    public void ClearSettingsContainsAllFieldNames()
    {
        var properties = typeof(ClearSettings).GetProperties();
        var propertyNames = new HashSet<string>(
            properties.Select(x => x.Name),
            StringComparer.OrdinalIgnoreCase
        );

        var missing = FieldName.All().Where(field => !propertyNames.Contains(field)).ToList();

        Assert.True(
            missing.Count == 0,
            $"ClearSettings is missing fields: {string.Join(", ", missing)}"
        );
    }
}
