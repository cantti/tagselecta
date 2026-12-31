# Clear fields

Clear the tag fields you specify. This is useful when you want to remove a few fields without touching the rest.

**With no fields specified, `:clear` removes all text fields, including custom fields, and all artwork:**

```text
:clear
```

Example:

```
:clear title artist picture
```

Explicit selections leave everything else unchanged. For example, `:clear picture` removes only artwork, and `:clear title` removes only the title.

Run `:w` to save the changes.

## CLI

```sh
tagselecta clear /music/album --title --artist --picture
```

Omit the field options to clear all text fields and artwork:

```sh
tagselecta clear /music/album
```
