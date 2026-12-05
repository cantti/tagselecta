# Getting started

Great way to get started is to use the interactive UI (TUI). Open directory with album (audio files) and run:

```sh
tagselecta
```

This opens the current directory. Use `tagselecta <path>` or `tagselecta ui <path>` to open a specific file or directory.
If a path has the same name as a command, prefix it with `./`, for example `tagselecta ./edit`.

>Important: Do not run it from the root of your music library, because it will scan all files in the directory!

The explorer shows your files, the metadata panel shows the focused file, and the status panel shows messages and shortcuts. The metadata count includes the path and picture entries.

Press `m` or run `:togglemetadata` to hide or show the metadata panel. Metadata is visible by default; hiding it gives the explorer the full available height. Press `e` to toggle the explorer independently.

## Filter files at startup

Use `--filter` to load only files matching a [Scriban template](../05-template-fields.md). The template must render exactly `true` after trimming whitespace:

```sh
tagselecta ui . --filter "{{ genre == 'Reggae' }}"
```

Omitting `--filter` or passing an empty value loads all files. If no files match, the status panel displays a message. This filter only applies at startup, not to files loaded later with `:open`.

## Navigation

Navigate through files using arrow keys or vim bindings (`jk`). Use `J` and `K` (Shift+j/k) to jump to the next and previous directory. Use `Ctrl+d` and `Ctrl+u`, or `PageDown` and `PageUp`, to scroll metadata one field at a time. The metadata position resets when you switch files.
Use `tab` or `space` to select a file, `esc` to close help or pictures (or clear the selection when neither is open), and `q` to exit.

Use `:help` (or `:h`) to show command help, `:help edit` for the edit command and standard tag fields, `:help templates` for template examples, or `:help keymap` for shortcuts. The `h` key also opens general help.

General help groups tag and file actions separately from TUI commands for selection, saving, macros, and session controls.

## Edit tags

Commands are executed using command mode (`:`). All command have the following format: `:command <option>=<value>`.
Value can be in double quotes if it contains spaces. 
Boolean options can be specified as just the option name (e.g., `option` instead of `option=true`).
Some commands accept positional arguments instead, such as `:macro <name>`, `:run <name>`, `:help <topic>`, and `:open <path>`.

Try running `:edit genre=Reggae`. This will edit genre field for selected files.
Use `tab` for inserting autocomplete suggestions. Use `ctrl+space` to trigger completion.

Update multiple fields at once: `:edit genre=Reggae albumartist="King Tubby"`.

Format field values using Scriban template engine:

```sh
# Lowercase genre
:edit genre="{{ genre | string.downcase }}"

# Set artist from albumartist
:edit artist="{{ albumartist  }}"

# Set title from filename
:edit title="{{ filename }}"
```

Other commands are implemented using the same format.

## Move files

Very useful command is `move` (`mv`) to rename and move files.

Example:
```sh
:move template="../{{ date }} - {{ album }}/{{ pad(tracknumber) }}. {{ title }}.{{ext}}"
```

## Saving and undo

Tag edits, artwork changes, and moves are staged so you can review them before applying them. Use `:write` (`:w`) to save all pending changes, or `:undo` to discard changes to selected files (or the focused file if none are selected).

Exceptions: `:flacsplit` creates tagged audio files immediately, and `:extractpicture` writes picture files immediately. These file creations cannot be undone with `:undo`.

## Aliases

Most command and option have aliases. For example, `:e` is an alias for `:edit`, `:mv t=` is an alias for `:move template=` and so on.

## Completion

Completion suggests command names, tag action options, macro names, and help topics. It does not complete option values or paths. Use `ctrl+space` to trigger (and cycle through) completion.
Use `tab` to select completion.
