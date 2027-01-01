# TagSelecta

Website and documentation: [cantti.github.io/tagselecta](https://cantti.github.io/tagselecta)

<img width="1820" height="947" alt="TagSelecta TUI" src="./docs/static/tagselecta.png" />

TagSelecta is a cross-platform, opinionated command-line tool for managing audio file metadata (tags).

The tool supports two modes: interactive UI (TUI) and command-line interface (CLI).

**AI-assisted tagging:** use your AI agent to inspect metadata, suggest corrections, and preview changes before saving. See the [AI agent guide](docs/docs/03-ai-agents.md).

Run `tagselecta` to open the TUI in the current directory, or `tagselecta <path>` to open a file or directory. `tagselecta ui <path>` also works.

To execute commands from the CLI, run `tagselecta <command> <path>`.

`Path` can be a single file or a directory (recursive).

CLI-only commands include `find` to find files by metadata and `inspect` to read metadata without changes, with optional JSON output for scripts and agents.

The CLI is built using [Spectre.Console](https://github.com/spectreconsole/spectre.console) for rich command-line output
and [TagLibSharp](https://github.com/mono/taglib-sharp) for tag manipulation.

## Features

- CLI and TUI modes
- Agent skill for natural-language metadata cleanup with previews and approval
- `:edit` command to read and write tags
- `:move` command to move and rename files
- `:embedpicture` to find and embed local front covers using configurable filename priorities
- `:extractpicture` command to extract pictures to files
- `:titlecase` command to convert all fields to title case
- `:trim` to remove leading and trailing whitespace, zero-width spaces (U+200B), directional marks (U+200E/U+200F), and BOM characters (U+FEFF) from all tag values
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

## TUI vs CLI

The program is primarily designed for use in TUI mode. However, the CLI mode is particularly useful for scripting and
automating tasks.

## Install

You can install TagSelecta in one of these ways:

1. **Homebrew tap:** install via Homebrew from `cantti/homebrew-tagselecta`.
2. **AUR package (Arch Linux):** install `tagselecta-bin` with an AUR helper like `yay` or `paru`.
3. **Install script (automatic):** use the provided script to download and install the latest release.
4. **Download release (manual):** download from GitHub Releases and place the binary in your `PATH`.

### Option 1. Install via Homebrew

If you use Homebrew, install TagSelecta from the tap:

```sh
brew tap cantti/tagselecta
brew install tagselecta
```

### Option 2. Install from AUR (Arch Linux)

If you use Arch Linux (or an Arch-based distro), you can install the AUR package:

```sh
yay -S tagselecta-bin
```

Or with `paru`:

```sh
paru -S tagselecta-bin
```

### Option 3. Install via Script (Automatic Install)

> Tip: the same script can be used to update the installed version.

You can install the latest release automatically using the provided installer script (review the script before running
it):

```sh
wget -qO- https://raw.githubusercontent.com/cantti/tagselecta/main/install.sh | bash
```

This installs to `$HOME/.local/bin` by default.

To install the latest development build from `main`, add `--dev`:

```sh
wget -qO- https://raw.githubusercontent.com/cantti/tagselecta/main/install.sh | bash -s -- --dev
```

Development builds are published automatically after successful builds on every push to `main`,
and are available on the [Development build release page](https://github.com/cantti/tagselecta/releases/tag/dev).
They may be unstable and replace the installed version. Run the default command again to return to stable.

For system-wide install:

```sh
wget -qO- https://raw.githubusercontent.com/cantti/tagselecta/main/install.sh | sudo bash -s -- --system
```

Use `--dev --system` to install the development build system-wide.

### Option 4. Download Release (Manual Install)

1. Go to the **[Releases page](https://github.com/cantti/tagselecta/releases)**
2. Download the latest archive for your system
3. Extract it
4. Move the binary into your preferred location (for example):

```sh
mv tagselecta "$HOME/.local/bin"
```

Ensure `"$HOME/.local/bin"` is in your `PATH`.


## Getting started

Great way to get started is to use the interactive UI (TUI). Open directory with album (audio files) and run:

```sh
tagselecta
```

> Important: Do not run it from the root of your music library, because it will scan all files in the directory!

Conceptually, the UI is divided into two parts: top panel with list of files and bottom panel with file details.

**Navigation**

Navigate through files using arrow keys or vim bindings (`jk`). Use `Shift+J` and `Shift+K` to scroll metadata.
Press `m` (or run `:togglemetadata`) to hide or show the metadata panel and `e` to toggle the explorer. Hiding metadata gives the explorer the full available height.
Use `tab` or `space` to select a file, `esc` to close help or pictures (or clear the selection when neither is open), and `q` to exit.

**Edit tags**

Commands are executed using command mode (`:`). All command have the following format: `:command <option>=<value>`.
Value can be in double quotes if it contains spaces.
Boolean options can be specified as just the option name (e.g., `option` instead of `option=true`).
Exception is `:macro` (`:m`) command which has just one argument: `:macro <macro_name>`.

Try running `:edit genre=Reggae`. This will edit genre field for selected files.

No changes are applied until you _write_ them. To write changes to files use `:write` (`:w`) command.

Update multiple fields at once: `:edit genre=Reggae albumartist="King Tubby"`.

Format field values using Scriban template engine:

```sh
# Lowercase genre
:edit genre="{{ genre | string.downcase }}"

# Set artist from albumartist
:edit artist="{{ albumartist  }}"

# Set artist from albumartist
:edit artist="{{ albumartist  }}"

# Set title from filename
:edit title="{{ filename }}"
```

Other commands are implemented using the same format.

**Move files**

Very useful command is `move` (`mv`) to rename and move files.

Example:

```sh
:move template="../{{ date }} - {{ album }}/{{ pad(tracknumber) }}. {{ title }}.{{ext}}"
```

Explore other commands on the [official website](https://cantti.github.io/tagselecta/).

**Notes**

Most commands and options have aliases. For example, `:e` is an alias for `:edit`, `:mv t=` is an alias for
`:move template=` and so on.

## CLI Usage

CLI mode is useful for scripts and quick edits.

CLI actions save immediately without confirmation. Use `--dry-run` with supported actions to preview changes instead.

Read metadata without making changes:

```sh
tagselecta inspect /music/album --json
```

See the [inspection reference](docs/docs/05-cli/04-inspect.md) for the JSON response and error handling.

Preview tag changes without saving:

```sh
tagselecta edit song.mp3 --title "New title" --dry-run --json
```

Tag-only actions support [dry-run previews](docs/docs/05-cli/05-dry-run.md), including artwork updates and release imports.

Basic syntax:

```
USAGE:
    tagselecta.dll [path] [OPTIONS] [COMMAND]

EXAMPLES:
    tagselecta.dll edit song.mp3 --title 'Song 1' --artist 'Artist1;Artist 2' --key description --value test
    tagselecta.dll edit song.mp3 --comment 'url=https://github.com'
    tagselecta.dll edit song.mp3 --artist '{{ artist | regex.replace "^VA$" "Various Artists" "-i" }}'
    tagselecta.dll discogs . --release https://www.discogs.com/release/4202979-King-Tubby-Dub-From-The-Roots
    tagselecta.dll find . --query "{{ title | string.downcase |  string.contains 'dub' }}"

OPTIONS:
    -h, --help       Prints help information
    -v, --version    Prints version information

COMMANDS:
    edit <path>              Edit tags (read/write). To edit any field, use the --key key1 --value value1 options
    extractpicture <path>    Extract pictures to files
    titlecase <path>         Convert all fields to title case
    split <path>             Split artists, album artists, composers and genres
    discogs <path>           Update album from a Discogs release or master URL
    autotrack <path>         Auto track
    move <path>              Move (rename) files to another directory
    find <path>              Find files by metadata
    inspect <path>           Inspect metadata without modifying files; supports JSON
    musicbrainz <path>       Update album from a MusicBrainz release URL or release ID
    ui <path>                Interactive UI (TUI)
```

## AI agents

The optional [TagSelecta skill](skills/tagselecta/SKILL.md) teaches agents to inspect metadata, preview changes, ask for approval, and verify saved results.

```sh
npx skills add cantti/tagselecta --skill tagselecta -g
```

Install TagSelecta separately. The skill installer requires Node.js.

See the [AI agent guide](docs/docs/03-ai-agents.md) for setup and an example request.

## Read More

[Official website](https://cantti.github.io/tagselecta)

## Roadmap

See `ROADMAP.md` for planned improvements
