using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Tests.Utils;

namespace TagSelecta.TagDataActions.Tests;

public class TestTargetTests
{
    [Fact]
    public void Constructor_ClonesInputTags()
    {
        var tags = new TagData();
        tags.SetValue(FieldName.Title, "Original");
        var target = new TestTarget("file.mp3", tags);

        tags.SetValue(FieldName.Title, "Changed");

        Assert.Equal(["Original"], target.CurrentTagData.GetValue(FieldName.Title));
        Assert.Equal(["Original"], target.BackupTagData.GetValue(FieldName.Title));
    }

    [Fact]
    public void Getters_ReturnIndependentClones()
    {
        var tags = new TagData();
        tags.SetValue(FieldName.Title, "Original");
        var target = new TestTarget("file.mp3", tags);

        target.CurrentTagData.SetValue(FieldName.Title, "Changed current");
        target.BackupTagData.SetValue(FieldName.Title, "Changed backup");

        Assert.Equal(["Original"], target.CurrentTagData.GetValue(FieldName.Title));
        Assert.Equal(["Original"], target.BackupTagData.GetValue(FieldName.Title));
    }

    [Fact]
    public void UpdateTagData_ClonesInputAndPreservesBackup()
    {
        var tags = new TagData();
        tags.SetValue(FieldName.Title, "Original");
        var target = new TestTarget("file.mp3", tags);
        var updated = target.CurrentTagData;
        updated.SetValue(FieldName.Title, "Updated");

        target.UpdateTagData(updated);
        updated.SetValue(FieldName.Title, "Changed afterward");

        Assert.Equal(["Updated"], target.CurrentTagData.GetValue(FieldName.Title));
        Assert.Equal(["Original"], target.BackupTagData.GetValue(FieldName.Title));
        Assert.Equal(["Original"], tags.GetValue(FieldName.Title));
    }
}
