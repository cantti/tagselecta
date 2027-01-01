# Changelog

Short summaries from Git tags and commit history, newest first. Every existing version tag is listed.

## Unreleased

- Add a portable agent skill for inspecting and updating metadata with previews and approval before saving.
- Fix CLI `split` defaults and show the separators in the option description.
- **Breaking:** remove `--yes` and CLI save confirmations. Actions save immediately unless `--dry-run` is used.
- Add CLI dry runs for tag-only actions, including artwork changes and release imports, with shared text/JSON output and nonzero exit codes for file errors.
- Add read-only CLI metadata inspection with JSON output, artwork descriptions, and per-file error messages.
- Make `clear` remove all text fields and artwork when no fields are specified; explicit selections still affect only the selected fields.
- Add standard and custom field selection to `titlecase`, with TUI field-name completion; convert all fields when none are specified.
- Add standard and custom field selection to `trim`, with TUI field-name completion; trim all fields when none are specified.
- Add `Ctrl+F`/`Ctrl+B` cursor movement and `Ctrl+P`/`Ctrl+N` history navigation in command-input mode.
- Ignore development and prerelease tags when bumping release versions.

## 3.x

- **3.2.0**: Added `embedpicture`, `trim`, and CUE-based `flacsplit`; configurable FLAC executable, action status messages, development builds, and refreshed docs.
- **3.1.0**: Lower memory usage, startup filtering, and directory navigation shortcuts.
- **3.0.1**: Show the keymap shortcut in the default status panel.
- **3.0.0**: Redesigned TUI and refreshed file-list components.

## 2.x

- **2.6.5**: Linux Bionic ARM64 builds and minor parser improvements.
- **2.6.4**: Optional non-recursive directory scanning.
- **2.6.3**: Faster clear actions, additional tests, and maintenance.
- **2.6.2**: Performance fixes.
- **2.6.1**: Faster completion generation and improved documentation.
- **2.6.0**: Improved command help.
- **2.5.0**: Startup commands and immediate macro execution with `run`.
- **2.4.0**: Improved path handling.
- **2.3.0**: Open paths from the TUI; improved layout and command prompt.
- **2.2.0**: Added `clear` for selectively removing metadata.
- **2.1.0**: Added `clearexcept`, improved command parsing/completion, and smoother rendering.
- **2.0.1**: Documentation and help updates.
- **2.0.0**: MusicBrainz metadata/artwork and configurable release mappings. **Breaking:** unified tag storage, simpler custom fields, renamed disc/track fields, and fewer edit short flags.

## 1.x

- **1.4.0**: AUR installation docs, changelog automation, and tolerant TOML settings.
- **1.3.3**: Consistent application version formatting.
- **1.3.2**: Removed commit hashes from version-command output.
- **1.3.1**: Release automation and version-format fixes.
- **1.3.0**: Version command and configurable default tree view.
- **1.2.0**: Ogg support.
- **1.1.0**: Command-mode completion and improved multi-value splitting.
- **1.0.4**: Documentation website and commands to open artwork or documentation.
- **1.0.3**: Minor fixes.
- **1.0.2**: In-TUI artwork viewing and tilde path expansion.
- **1.0.1**: BPM key normalization and edit-action cleanup.
- **1.0.0**: Custom-field editing switched from `set` to `key`/`value` options.

## 0.11.x

- **0.11.17**: Initialize missing configuration files with defaults.
- **0.11.16**: Cleaner command prompt, shared execution/writing infrastructure, and CLI confirmation control.
- **0.11.15**: Layout fixes, configuration cleanup, and better template errors.
- **0.11.14**: Toggle file-list visibility and improve selection handling.
- **0.11.13**: Import artwork from URLs and report action errors in progress.
- **0.11.12**: Command parsing and TUI execution refactoring.
- **0.11.11**: Internal cleanup and minor improvements.
- **0.11.10**: Better macros and tag-option syntax; moves use pending metadata.
- **0.11.9**: Configurable debug mode.
- **0.11.8**: TOML configuration, macro management, and improved hotkey handling.
- **0.11.7**: Zero-padded disc/track formatting and hotkey improvements.
- **0.11.6**: Internal refactoring.
- **0.11.5**: Same source as 0.11.4.
- **0.11.4**: Settings creation and minor fixes.
- **0.11.3**: Faster metadata rendering and UI fixes.
- **0.11.2**: File-list, Discogs, and CLI fixes; more tests.
- **0.11.1**: Cancellable scanning, improved moves, and tree-view fixes.
- **0.11.0**: CLI execution writes pending changes to files.

## 0.10.x

- **0.10.28**: Discogs fixes and more consistent error handling.
- **0.10.27**: README generation updates.
- **0.10.26**: Added `move`, stronger settings validation, and command scheduling fixes.
- **0.10.25**: Full command-driven TUI with undo, selection, history, and cancellation.
- **0.10.24**: Tree view and separate interactive/bulk metadata writers.
- **0.10.23**: Improved navigation, rendering, and operation status handling.
- **0.10.22**: Version reporting and release publishing fixes.
- **0.10.21**: Display the application version derived from Git tags.
- **0.10.20**: Faster filtering.
- **0.10.19**: Interactive change filtering; write only modified files.
- **0.10.18**: Parallel metadata processing with progress reporting.
- **0.10.17**: Added `--yes` to skip confirmation prompts.
- **0.10.16**: Better errors, command ordering, and custom-field handling.
- **0.10.15**: Renamed `write` to `edit`.
- **0.10.14**: Improved custom arguments and values containing spaces.
- **0.10.13**: Refactored file scanning and metadata search.
- **0.10.12**: Core architecture restructuring.
- **0.10.11**: Installation script and internal cleanup.
- **0.10.10**: Improved artwork and custom-field handling.
- **0.10.9**: Artwork extraction and template-formatting help.
- **0.10.8**: Restored the `TAGSELECTA_NOANSI` environment variable.
- **0.10.7**: Removed the custom no-color flag.
- **0.10.6**: Tagging improvements and custom-field ordering.
- **0.10.5**: Same source as 0.10.4.
- **0.10.4**: Same source as 0.10.3.
- **0.10.3**: Same source as 0.10.2.
- **0.10.2**: Minor fixes and documentation updates.
- **0.10.1**: Build and release fixes.
- **0.10.0**: Custom tags and Discogs improvements; removed the old `clean` action.

## 0.1-0.9

- **0.9.4**: Bug fixes, corrected examples, and internal cleanup.
- **0.9.3**: Internal refactoring and tests.
- **0.9.2**: Argument handling fix.
- **0.9.1**: Discogs fixes and documentation updates.
- **0.9.0**: Scriban templates, initial metadata search, and improved errors.
- **0.8.0**: Title-case conversion, Discogs improvements, and clearer output.
- **0.7.1**: Bug fixes and cleanup.
- **0.7.0**: Split multi-value metadata fields.
- **0.6.0**: Discogs metadata import.
- **0.5.2**: Internal cleanup and documentation updates.
- **0.5.1**: Improved metadata display.
- **0.5.0**: Improved metadata display.
- **0.4.3**: Same source as 0.4.0.
- **0.4.0**: Improved the original metadata-cleaning action.
- **0.3.3**: README-generation workflow fixes.
- **0.3.2**: README-generation workflow fixes.
- **0.3.1**: Write-action fix and documentation tooling updates.
- **0.3.0**: Automatically generated CLI documentation.
- **0.2.2**: Project configuration fix.
- **0.2.1**: Template-based file/directory renaming, more tags, and confirmations.
- **0.1.1**: Release workflow, album-command fixes, and project renaming.
- **0.1.0**: Initial tagging CLI with metadata reading/writing, cleanup, and automatic track numbering.
