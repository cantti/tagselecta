# CLI usage

CLI mode is useful for scripts and quick edits. Run an action on a file or directory:

```sh
tagselecta <command> <path> [options]
```

Examples:

```sh
tagselecta edit song.mp3 --title "Song 1" --artist "Artist 1;Artist 2"
tagselecta edit song.mp3 --key label --value "Test Label"
tagselecta edit song.mp3 --artist '{{ artist | regex.replace "^VA$" "Various Artists" "-i" }}'
tagselecta discogs . --release https://www.discogs.com/release/4202979-King-Tubby-Dub-From-The-Roots
tagselecta embedpicture . --skipifexists
tagselecta trim .
tagselecta inspect . --json
tagselecta edit song.mp3 --title "New title" --dry-run --json
tagselecta flacsplit album.flac --cue album.cue
```

Directories are scanned recursively by default; use `--norecursive` to skip subdirectories. CLI actions save immediately without confirmation. Use `--dry-run` with supported tag-only actions to preview changes instead.

The CLI-only [`find`](02-find.md) command prints paths matching a metadata query:

```sh
tagselecta find . --query "{{ title | string.downcase | string.contains 'dub' }}"
```

Run `tagselecta --help` for the command list or `tagselecta <command> --help` for options. See the [CLI reference](03-cli-commands.md) for all commands, including artwork import/extraction, FLAC splitting, trimming, tag cleanup, and release metadata imports.

Use [`inspect`](04-inspect.md) to read metadata without making changes. Its `--json` mode provides machine-readable results, artwork descriptions, and per-file errors for scripts and agents.

Use [`--dry-run`](05-dry-run.md) with tag-only actions to preview changes without saving. Add `--json` for machine-readable before/after metadata.

Want to describe changes in plain language? See the [AI agent guide](../03-ai-agents.md) for skill installation and an example workflow.

To open the TUI instead, run `tagselecta`, `tagselecta <path>`, or `tagselecta ui <path>`. TUI startup options include `--no-recursive` and `--filter`; see [getting started](../03-usage/01-get-started.md).
