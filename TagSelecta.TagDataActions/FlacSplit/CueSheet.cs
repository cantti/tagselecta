using System.Globalization;
using TagSelecta.Shared.Exceptions;
using TagSelecta.Shared.Tagging;

namespace TagSelecta.TagDataActions.FlacSplit;

public class CueSheet
{
    public string FileName { get; private set; } = "";
    public TagData Album { get; } = new();
    public List<CueTrack> Tracks { get; } = [];

    public static CueSheet Parse(string text)
    {
        var sheet = new CueSheet();
        CueTrack? track = null;
        foreach (var line in text.Split('\n'))
        {
            var (command, value) = Split(line);
            var tags = track?.Tags ?? sheet.Album;
            switch (command)
            {
                case "FILE":
                    if (sheet.FileName.Length > 0 || sheet.Tracks.Count > 0)
                    {
                        throw new TagSelectaException("Only single-file CUE sheets are supported.");
                    }
                    sheet.FileName = ReadFileName(value);
                    break;
                case "TRACK":
                    var (number, type) = Split(value);
                    if (!int.TryParse(number, out var n) || n < 1 || type != "AUDIO")
                    {
                        throw new TagSelectaException($"Invalid audio track: {value}");
                    }
                    track = new CueTrack(n);
                    sheet.Tracks.Add(track);
                    break;
                case "TITLE":
                    tags.SetValue(
                        track is null ? FieldName.Album : FieldName.Title,
                        Unquote(value)
                    );
                    break;
                case "PERFORMER":
                    tags.SetValue(
                        track is null ? FieldName.AlbumArtist : FieldName.Artist,
                        Unquote(value)
                    );
                    break;
                case "SONGWRITER":
                    tags.SetValue(FieldName.Composer, Unquote(value));
                    break;
                case "ISRC":
                    tags.SetValue(FieldName.Isrc, Unquote(value));
                    break;
                case "REM":
                    var (key, remValue) = Split(value);
                    var field = key switch
                    {
                        "DATE" => FieldName.Date,
                        "GENRE" => FieldName.Genre,
                        "DISCNUMBER" => FieldName.DiscNumber,
                        "TOTALDISCS" => FieldName.DiscTotal,
                        "COMMENT" => FieldName.Comment,
                        _ => null,
                    };
                    if (field is not null)
                    {
                        tags.SetValue(field, Unquote(remValue));
                    }
                    break;
                case "INDEX":
                    var (index, time) = Split(value);
                    if (index == "01" && track is not null)
                    {
                        if (track.Frames.HasValue)
                        {
                            throw new TagSelectaException("Duplicate INDEX 01 in CUE track.");
                        }
                        track.Frames = ParseFrames(time);
                    }
                    break;
            }
        }

        if (sheet.FileName.Length == 0 || sheet.Tracks.Count == 0)
        {
            throw new TagSelectaException("CUE sheet must contain a FILE and audio tracks.");
        }
        long previous = -1;
        var previousNumber = 0;
        foreach (var item in sheet.Tracks)
        {
            if (item.Frames is null || item.Frames <= previous || item.Number <= previousNumber)
            {
                throw new TagSelectaException(
                    "CUE tracks must have increasing track numbers and INDEX 01 positions."
                );
            }
            previous = item.Frames.Value;
            previousNumber = item.Number;
        }
        return sheet;
    }

    private static (string Command, string Value) Split(string line)
    {
        var parts = line.Trim().Split([' ', '\t', '\r'], 2, StringSplitOptions.RemoveEmptyEntries);
        return (
            parts.ElementAtOrDefault(0)?.ToUpperInvariant() ?? "",
            parts.ElementAtOrDefault(1)?.Trim() ?? ""
        );
    }

    private static string Unquote(string value)
    {
        return value.Trim().Trim('"');
    }

    private static string ReadFileName(string value)
    {
        if (value.StartsWith('"'))
        {
            var end = value.IndexOf('"', 1);
            if (end > 1)
            {
                return value[1..end];
            }
        }
        else if (value.Length > 0)
        {
            return value.Split([' ', '\t'], 2)[0];
        }
        throw new TagSelectaException("Invalid CUE FILE entry.");
    }

    private static long ParseFrames(string time)
    {
        var parts = time.Split(':');
        if (
            parts.Length == 3
            && int.TryParse(
                parts[0],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var minutes
            )
            && int.TryParse(
                parts[1],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var seconds
            )
            && int.TryParse(
                parts[2],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var frames
            )
            && seconds < 60
            && frames < 75
        )
        {
            return ((long)minutes * 60 + seconds) * 75 + frames;
        }
        throw new TagSelectaException($"Invalid CUE time: {time}");
    }
}

public class CueTrack(int number)
{
    public int Number { get; } = number;
    public long? Frames { get; set; }
    public TagData Tags { get; } = new();
}
