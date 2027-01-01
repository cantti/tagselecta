# Preview changes

Use `--dry-run` to preview tag changes without writing files.

```sh
tagselecta edit song.mp3 --title "New title" --dry-run
tagselecta clear /music/album --title --dry-run --json
tagselecta embedpicture /music/album --dry-run
```

- `--json` returns changed `files` with `path`, `before`, and `after` tag data, plus an `errors` list. It requires `--dry-run` for action commands.
- `--dry-run` never saves. Rerun without `--dry-run` and `--json` to apply the changes immediately, without confirmation.
- All tag-only actions support previews, including artwork changes. `move`, `extractpicture`, and `flacsplit` do not. Dry runs are CLI-only.
- Online imports still fetch metadata and artwork. Artwork previews show descriptions, not image bytes.
- Per-file failures return a nonzero exit code. Fatal errors and cancellation use normal CLI handling.
