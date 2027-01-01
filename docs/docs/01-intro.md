---
slug: /
---

# Intro

![TagSelecta screenshot](../static/tagselecta.png)

TagSelecta is a cross-platform, opinionated command-line tool for managing audio file metadata (tags).

The tool supports two modes: interactive UI (TUI) and command-line interface (CLI).

Prefer plain-language requests? Use the optional [AI agent skill](03-ai-agents.md) to inspect metadata, suggest corrections, and preview changes before saving.

Run `tagselecta` to open the TUI in the current directory, or `tagselecta <path>` to open a file or directory. `tagselecta ui <path>` also works.

To execute commands from the CLI, run `tagselecta <command> <path>`.

`Path` can be a single file or a directory (recursive).

The CLI-only `find` command searches files by metadata. The CLI-only [`inspect`](05-cli/04-inspect.md) command reads metadata without changes and supports JSON output for scripts and agents.

The CLI is built using [Spectre.Console](https://github.com/spectreconsole/spectre.console) for rich command-line output and [TagLibSharp](https://github.com/mono/taglib-sharp) for tag manipulation.

## TUI vs CLI

The program is primarily designed for use in TUI mode. However, the CLI mode is particularly useful for scripting and automating tasks.

## Features

- CLI and TUI modes
- Agent skill for natural-language metadata cleanup with previews and approval
- `:edit` command to read and write tags
- `:move` command to move and rename files
- `:embedpicture` to find and embed local front covers using configurable filename priorities
- `:extractpicture` command to extract pictures to files
- `:titlecase` command to convert all fields to title case
- `:trim` to remove leading and trailing whitespace and selected invisible characters from all tag values
- `:split` command to split artists, album artists, composers and genres
- `:flacsplit` command to split FLAC images into tagged tracks using a CUE sheet and the system `flac` executable (writes immediately)
- `:autotrack` command to set track number and track total based on file position in the directory
- `:discogs` command to update album metadata from Discogs release
- `:musicbrainz` command to update album metadata from Musicbrainz release
- `:clear` command to clear specified tag fields
- `:clearexcept` command to clear all tag fields except the ones explicitly kept
- Proper support for multi-value fields (`artist`, `albumartist`, `composer`, `genre`) across tag formats
- Recursive directory scanning
- Macros for reusable command sequences
- Preview and undo pending tag and path changes before saving
- Tree view of files
- Metadata scrolling, configurable colors, and Nerd Font icons
- Command history and autocompletion
- Startup command that runs automatically when the TUI starts
