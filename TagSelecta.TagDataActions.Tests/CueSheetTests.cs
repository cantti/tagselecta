using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.FlacSplit;

namespace TagSelecta.TagDataActions.Tests;

public class CueSheetTests
{
    [Fact]
    public void Parse_ReadsAlbumAndTrackMetadata()
    {
        var sheet = CueSheet.Parse(
            """
            REM GENRE "Dub Reggae"
            REM DATE 1974
            REM DISCNUMBER 2
            REM TOTALDISCS 3
            PERFORMER "Various Artists"
            TITLE "Dub Album"
            SONGWRITER "Album Composer"
            FILE "album image.wav" WAVE
              TRACK 01 AUDIO
                TITLE "First Song"
                PERFORMER "First Artist"
                ISRC GBABC7400001
                INDEX 01 00:00:00
              TRACK 02 AUDIO
                TITLE "Second Song"
                SONGWRITER "Track Composer"
                INDEX 00 03:00:00
                INDEX 01 03:02:37
            """
        );

        Assert.Equal("album image.wav", sheet.FileName);
        Assert.Equal("Dub Album", Assert.Single(sheet.Album.GetValue(FieldName.Album)));
        Assert.Equal("Various Artists", Assert.Single(sheet.Album.GetValue(FieldName.AlbumArtist)));
        Assert.Equal("1974", Assert.Single(sheet.Album.GetValue(FieldName.Date)));
        Assert.Equal("Dub Reggae", Assert.Single(sheet.Album.GetValue(FieldName.Genre)));
        Assert.Equal("2", Assert.Single(sheet.Album.GetValue(FieldName.DiscNumber)));
        Assert.Equal("3", Assert.Single(sheet.Album.GetValue(FieldName.DiscTotal)));
        Assert.Equal(
            "First Artist",
            Assert.Single(sheet.Tracks[0].Tags.GetValue(FieldName.Artist))
        );
        Assert.Equal("First Song", Assert.Single(sheet.Tracks[0].Tags.GetValue(FieldName.Title)));
        Assert.Equal("GBABC7400001", Assert.Single(sheet.Tracks[0].Tags.GetValue(FieldName.Isrc)));
        Assert.Equal(
            "Track Composer",
            Assert.Single(sheet.Tracks[1].Tags.GetValue(FieldName.Composer))
        );
        Assert.Equal((3 * 60 + 2) * 75 + 37, sheet.Tracks[1].Frames);
    }

    [Theory]
    [InlineData("00:60:00")]
    [InlineData("00:00:75")]
    [InlineData("-1:00:00")]
    [InlineData("not-a-time")]
    public void Parse_RejectsInvalidTimes(string time)
    {
        Assert.Throws<TagSelectaException>(() =>
            CueSheet.Parse(
                $"""
                FILE "album.flac" WAVE
                TRACK 01 AUDIO
                INDEX 01 {time}
                """
            )
        );
    }

    [Theory]
    [InlineData("TRACK 01 AUDIO")]
    [InlineData("TRACK 02 AUDIO\nINDEX 01 00:00:00")]
    [InlineData("TRACK 01 AUDIO\nINDEX 01 00:01:00")]
    [InlineData("FILE \"other.flac\" WAVE\nTRACK 02 AUDIO\nINDEX 01 00:01:00")]
    [InlineData("TRACK 02 MODE1/2352\nINDEX 01 00:01:00")]
    [InlineData("INDEX 01 00:01:00")]
    public void Parse_RejectsMissingOrUnorderedIndicesAndMultipleFiles(string extra)
    {
        Assert.Throws<TagSelectaException>(() =>
            CueSheet.Parse(
                $"""
                FILE "album.flac" WAVE
                TRACK 01 AUDIO
                INDEX 01 00:00:00
                {extra}
                """
            )
        );
    }
}
