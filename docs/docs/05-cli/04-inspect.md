# Inspect metadata

Read metadata without changing files.

```sh
tagselecta inspect /music/album
tagselecta inspect /music/album --json
```

- Directories are scanned recursively; use `--norecursive` to skip subdirectories.
- `--json` outputs `files` with paths and tag data, plus an `errors` list. Artwork descriptions are included, not image bytes.
- Check the exit code for failures.
