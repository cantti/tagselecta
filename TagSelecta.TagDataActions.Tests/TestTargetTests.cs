using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Tests.Utils;

namespace TagSelecta.TagDataActions.Tests;

public class TestTargetTests
{
    [Fact]
    public void TestTargetClonesTagData()
    {
        var tags = new TagData();
        tags.SetValue(FieldName.Title, "Original");
        var item = new TestTarget("file.mp3", tags);

        tags.SetValue(FieldName.Title, "Changed input");
        item.GetCurrentTagDataCopy().SetValue(FieldName.Title, "Changed current copy");
        item.GetBackupTagDataCopy().SetValue(FieldName.Title, "Changed backup copy");

        Assert.Equal(["Original"], item.GetCurrentTagDataCopy().GetValue(FieldName.Title));
        Assert.Equal(["Original"], item.GetBackupTagDataCopy().GetValue(FieldName.Title));

        var updated = item.GetCurrentTagDataCopy();
        updated.SetValue(FieldName.Title, "Updated");
        item.UpdateTagData(updated);
        updated.SetValue(FieldName.Title, "Changed after update");

        Assert.Equal(["Updated"], item.GetCurrentTagDataCopy().GetValue(FieldName.Title));
        Assert.Equal(["Original"], item.GetBackupTagDataCopy().GetValue(FieldName.Title));
    }
}
