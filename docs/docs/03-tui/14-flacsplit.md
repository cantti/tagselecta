# Split a FLAC image

Use `:flacsplit` to split selected FLAC images into tracks using an external, single-file CUE sheet. The system `flac` executable must be on `PATH`. No other tools are required.

```text
:flacsplit
:flacsplit cue="album.cue"
```

By default, the action looks for a CUE sheet with the same basename as the image, then a unique CUE sheet referencing that image. An explicit `cue` path is relative to the source image directory. CUE `FILE` entries ending in `.wav` can match a FLAC image with the same basename.

Tracks are created next to the source as `album - 01.flac`, `album - 02.flac`, and so on. Existing files are never overwritten, and the original image and CUE sheet are kept. Rename tracks afterward with `:move` if desired.

**Splitting writes audio and metadata immediately, without `:write`, and cannot be undone with `:undo`.** Newly created tracks appear after their source in the TUI. Existing selections, focus, and pending edits are preserved without rescanning the directory. If a later track fails, successfully created tracks still appear in the list. The pending-changes filter hides these already-written tracks.

Album title, performer, songwriter, date, genre, and disc information are read from the CUE sheet. Track titles, performers, songwriters, ISRCs, track numbers, and track totals are applied to each track. Other current source tags and artwork are retained. CUE metadata takes precedence.

Splits use `INDEX 01` at sample-accurate CD-frame positions. Gaps before subsequent tracks stay with the preceding track; audio before the first track stays with the first track. Multi-file and non-audio CUE sheets are not supported.

CLI equivalent:

```sh
tagselecta flacsplit album.flac
tagselecta flacsplit album.flac --cue album.cue
```
