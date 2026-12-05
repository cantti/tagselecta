# Embed a front cover

Use `:embedpicture` to find a local image beside each selected audio file and stage it as the front cover:

```text
:embedpicture
:write
```

By default, the discovered image replaces existing front covers while preserving back covers, artist pictures, and all other artwork. To leave files with an existing front cover unchanged:

```text
:embedpicture skipifexists
```

`skipifexists` checks only for a front cover: files with just a back cover or other artwork can still receive a front cover. If no matching image is found, the file is left unchanged. Invalid or unreadable images produce an error without discarding existing artwork. Changes remain pending until `:write` and can be undone with `:undo`.

## Discovery settings

Configure the search order in `config.toml`:

```toml
[general]
cover_art_priority = ["cover.*", "folder.*", "front.*", "*.jpg", "*.jpeg", "*.png"]
```

Patterns are checked from left to right. Matching is case-insensitive and supports `*` and `?`. If a pattern matches multiple images, the first filename alphabetically is used. Only JPG, JPEG, PNG, GIF, and BMP files in the audio file's directory are considered; subdirectories are not searched. Set `cover_art_priority = []` to disable discovery.

For example, the default prefers `cover.png` over `folder.jpg`, and `folder.jpg` over an otherwise named JPG. There is no `embedded` entry: keeping an existing front cover is controlled by `skipifexists`.

Use `:edit picture="path-or-url"` to import a specific image instead.

## CLI

```sh
tagselecta embedpicture /music/album
tagselecta embedpicture /music/album --skipifexists
```
