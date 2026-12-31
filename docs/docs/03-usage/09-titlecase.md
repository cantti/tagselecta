# Convert tags to title case

```
:titlecase
```

With no field names, converts values of all fields to title case, including custom fields.

To convert only specific fields, list them like with `:clear` and `:trim`:

```text
:titlecase artist title
:titlecase artist label
```

Standard and custom field names are supported, with field-name completion. Names are case-insensitive. You can also use `:titlecase key=label`. Fields you do not select are left unchanged.

Each value in a multi-value field is converted separately, preserving value order, duplicates, and artwork. Conversion lowercases the text first, then applies invariant-culture title casing.

Run `:w` to save the changes. File and folder names are not changed.

## CLI

```sh
tagselecta titlecase /music/album
```

Use standard field flags and repeat `--key` (or `-k`) for additional fields:

```sh
tagselecta titlecase /music/album --artist --title
tagselecta titlecase /music/album --artist --key label --key customfield
```

Omit the field options to convert all fields.
