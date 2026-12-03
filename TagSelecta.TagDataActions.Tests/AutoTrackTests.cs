using NSubstitute;
using TagSelecta.Shared.IO;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;
using TagSelecta.TagDataActions.AutoTrack;
using TagSelecta.TagDataActions.Tests.Utils;

namespace TagSelecta.TagDataActions.Tests;

public class AutoTrackTests
{
    [Fact]
    public async Task AutoTrackTest()
    {
        // Arrange
        var audioFileScanner = Substitute.For<IAudioFileScanner>();
        audioFileScanner
            .Search(new List<string>(), true)
            .ReturnsForAnyArgs(["file1.mp3", "file2.mp3"]);

        ITagDataAction action = new AutoTrackAction(audioFileScanner);

        var settings = new AutoTrackSettings { KeepDisk = true };

        var tagData = new TagData();
        tagData.SetValue(FieldName.DiscNumber, "1");
        tagData.SetValue(FieldName.DiscTotal, "1");
        var item1 = new TestTarget("file1.mp3", tagData);
        var item2 = new TestTarget("file2.mp3", tagData);

        // Act
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item1 },
            CancellationToken.None
        );
        await action.Execute(
            new TagDataActionExecuteContext { Settings = settings, Target = item2 },
            CancellationToken.None
        );

        // Assert
        var currentTagData1 = item1.GetCurrentTagDataCopy();
        var currentTagData2 = item2.GetCurrentTagDataCopy();
        Assert.Equal(["1"], currentTagData1.GetValue(FieldName.TrackNumber));
        Assert.Equal(["2"], currentTagData1.GetValue(FieldName.TrackTotal));
        Assert.Equal(["1"], currentTagData1.GetValue(FieldName.DiscNumber));
        Assert.Equal(["1"], currentTagData1.GetValue(FieldName.DiscTotal));
        Assert.Equal(["2"], currentTagData2.GetValue(FieldName.TrackNumber));
        Assert.Equal(["2"], currentTagData2.GetValue(FieldName.TrackTotal));
        Assert.Equal(["1"], currentTagData2.GetValue(FieldName.DiscNumber));
        Assert.Equal(["1"], currentTagData2.GetValue(FieldName.DiscTotal));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AutoTrack_KeepDiskControlsDiscFields(bool keepDisk)
    {
        var scanner = Substitute.For<IAudioFileScanner>();
        scanner.Search(new List<string>(), true).ReturnsForAnyArgs(["file.mp3"]);
        ITagDataAction action = new AutoTrackAction(scanner);
        var tagData = new TagData();
        tagData.SetValue(FieldName.DiscNumber, "1");
        tagData.SetValue(FieldName.DiscTotal, "2");
        var item = new TestTarget("file.mp3", tagData);

        await action.Execute(
            new TagDataActionExecuteContext
            {
                Settings = new AutoTrackSettings { KeepDisk = keepDisk },
                Target = item,
            },
            CancellationToken.None
        );

        Assert.Equal(
            keepDisk ? ["1"] : Array.Empty<string>(),
            item.GetCurrentTagDataCopy().GetValue(FieldName.DiscNumber)
        );
        Assert.Equal(
            keepDisk ? ["2"] : Array.Empty<string>(),
            item.GetCurrentTagDataCopy().GetValue(FieldName.DiscTotal)
        );
    }
}
