# Trim whitespace

Use `:trim` to remove leading and trailing whitespace from all tag values on selected files, including custom fields:

```text
:trim
:write
```

Each value in a multi-value field is trimmed separately. Spaces, tabs, and line breaks at the beginning or end are removed. Internal spacing and line breaks, value order, duplicates, and artwork are preserved.

For example, `"  Track  Title  "` becomes `"Track  Title"`.

Changes remain pending until `:write` and can be discarded with `:undo`. Reading tags does not automatically trim them.

CLI equivalent:

```sh
tagselecta trim /music/album
```
