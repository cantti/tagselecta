# Trim whitespace

Use `:trim` to remove leading and trailing whitespace and selected invisible characters from all tag values on selected files, including custom fields:

```text
:trim
```

With no field names, all fields are trimmed. To trim only specific fields, list them like with `:clear`:

```text
:trim artist title
:trim artist label
```

Standard and custom field names are supported, with field-name completion. Names are case-insensitive. You can also use `:trim key=label`. Fields you do not select are left unchanged.

Each value in a multi-value field is trimmed separately. The following characters are removed only from the beginning and end:

- Whitespace, including spaces, tabs, and line breaks
- Zero-width space (`U+200B`)
- Left-to-right mark (`U+200E`) and right-to-left mark (`U+200F`)
- Byte order mark (`U+FEFF`)

Internal characters, spacing and line breaks, value order, duplicates, and artwork are preserved. Other formatting characters, such as zero-width joiners and non-joiners, are not removed. Values that become empty are removed; fields with no remaining values are removed too.

For example:

- `"  Track  Title  "` becomes `"Track  Title"`.
- `"Reggae George \u200E"` becomes `"Reggae George"`. Here, `\u200E` represents an invisible left-to-right mark after the space. Ordinary whitespace trimming would leave both the mark and the space intact.

Reading tags does not automatically trim them.

Run `:w` to save the changes. Trimming changes tag values only, not file or folder names.

## CLI

```sh
tagselecta trim /music/album
```

Use standard field flags and repeat `--key` (or `-k`) for additional fields:

```sh
tagselecta trim /music/album --artist --title
tagselecta trim /music/album --artist --key label --key catalognumber
```

Omit the field options to trim all fields.
