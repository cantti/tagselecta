# Import metadata from Discogs

Download metadata from Discogs.

```sh
:discogs release="https://www.discogs.com/release/4202979-King-Tubby-Dub-From-The-Roots"
```

`release` can point to:
- a **release** URL (`.../release/<id>`)
- a **master** URL (`.../master/<id>`): TagSelecta uses the main release

Field mapping can be customized using [settings](../06-settings.md).

## CLI

```sh
tagselecta discogs /music/album --release https://www.discogs.com/release/4202979
```
