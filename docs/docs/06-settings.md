# Settings

On Unix, the config file is at:

```
~/.config/tagselecta/config.toml
```

If `XDG_CONFIG_HOME` is set, it is at `$XDG_CONFIG_HOME/tagselecta/config.toml` instead. On Windows, it is at `%APPDATA%\tagselecta\config.toml`.

Below is an example of the config file with comments.

```toml
[general]
# debug mode
debug = false

# file list ratio in ui
file_list_ratio = 0.3

# auto completion
auto_completion_enabled = true

# enable tree view by default
tree_enabled = true

# preserve id3v1 tags
keep_id3v1 = false

# local cover filename patterns, tried in order by embedpicture
cover_art_priority = ["cover.*", "folder.*", "front.*", "*.jpg", "*.jpeg", "*.png"]

# flac executable name on path, or a custom executable path
flac_path = "flac"

# command to run automatically on startup
startup_command = "selectall && run reggae"

[appearance]
# show metadata icons when using a nerd font
field_icons_enabled = false

# symbols used in the explorer and metadata comparisons
selection_symbol = "✓"
change_symbol = "→"

# colors in hexadecimal format
text_fg = "#D9E0EB"
accent_fg = "#B2CDE3"
muted_fg = "#92A0B2"
success_fg = "#86EFAC"
danger_fg = "#FB7185"
focused_bg = "#334155"
border = "#AD97C2"
command_border = "#D4A35F"

[field_icons]
# example overrides for metadata field icons
artist = "@"
picture = "*"

[macros]
# example of macro. You can add as many as you want similarly.
reggae="edit genre=\"Reggae\""

[discogs.map]
# override built-in genre mapping (styles -> genres fallback)
genre = "{{ if release.styles && release.styles.size > 0; release.styles | joined; else; release.genres | joined; end }}"

# add or override any tag field
label = "{{ release.labels | array.map 'name' | joined }}"
country = "{{ release.country }}"
discogs_release_id = "{{ release.id }}"

[musicbrainz.map]
# override built-in genre mapping
genre = "{{ release.releasegroup.genres | array.map 'name' | joined }}"

# add or override any tag field
label = "{{ release.labelinfo | array.map 'label' | array.map 'name' | joined }}"
barcode = "{{ release.barcode }}"
musicbrainz_album_id = "{{ release.id }}"
```

Customize colors and selection and change symbols in `[appearance]`. See [field icons](04-field-icons.md) for icon settings.

If you have an existing config, move `selection_symbol`, `change_symbol`, and `field_icons_enabled` from `[general]` to `[appearance]` and rename `[color_scheme]` to `[appearance]`. Old settings in those locations are ignored.

The old `header_visible` setting has been removed. The status panel now shows common shortcuts.

`discogs.map` customizes how `:discogs` writes tags.

`musicbrainz.map` customizes how `:musicbrainz` (or `:mb`) writes tags.

Each key is a target tag field name, and each value is a template.

`general.cover_art_priority` controls how [`:embedpicture`](03-usage/14-embedpicture.md) finds local front covers. It is an array of filename patterns, not paths. Patterns support `*` and `?` and are matched case-insensitively. The first alphabetical match for the first matching pattern is used. Search is limited to the audio file's directory and supports JPG, JPEG, PNG, GIF, and BMP images. An empty array disables discovery. The action replaces only front covers and preserves other artwork; use `skipifexists` to keep existing front covers. There is no `embedded` priority entry.

`general.flac_path` sets the executable used by [`:flacsplit`](03-usage/14-flacsplit.md#flac-executable). The default `"flac"` uses `PATH` lookup. Set a full path if FLAC is installed elsewhere; paths with spaces and `~/` home expansion are supported.
