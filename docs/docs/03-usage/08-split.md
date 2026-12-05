# Split multi-value fields

Split artists, album artists, composers, genres.

Example:

```
:split separator=";" separator="," 
```

Options:

- `separator` (`s`):  Separator. Can be used multiple times. Default: , ; feat.

## CLI

```sh
tagselecta split /music/album --separator ";" --separator ","
```
