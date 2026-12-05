# Extract pictures

Use `:extractpicture` to save embedded artwork beside the source audio files:

```text
:extractpicture
:extractpicture type=FrontCover output=cover limit=1
```

By default, all pictures are extracted using their picture type as the filename and an extension detected from their contents. Existing files are kept by adding a numeric suffix; use `override` to overwrite them.

Options:

- `type` (`t`): Picture types to extract, separated by semicolons, such as `FrontCover;BackCover`.
- `output` (`o`): Output filename. If no extension is supplied, it is detected from the image data.
- `limit` (`l`): Maximum number of pictures to extract per audio file.
- `override`: Overwrite existing output files.

Picture files are written immediately and cannot be removed with `:undo`. Embedded artwork is left unchanged.

CLI equivalent:

```sh
tagselecta extractpicture /music/album --type FrontCover --output cover --limit 1
```
