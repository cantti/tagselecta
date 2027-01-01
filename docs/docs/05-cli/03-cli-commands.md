# CLI commands

<!-- start:cli-help -->
### Help command

```
USAGE:
    tagselecta [path] [OPTIONS] [COMMAND]

ARGUMENTS:
    [path]

OPTIONS:
    -h, --help            Prints help information
    -v, --version         Prints version information
        --no-recursive    Do not scan subdirectories
        --filter          Optional expression to filter files at startup

COMMANDS:
    edit <path>              Edit tags (read/write). To edit any field, use the
                             --key key1 --value value1 options
    extractpicture <path>    Extract pictures to files
    embedpicture <path>      Find and embed a local front cover using the
                             configured cover art priority
    titlecase <path>         Convert all fields to title case
    trim <path>              Trim leading and trailing whitespace from all tag
                             values
    split <path>             Split artists, album artists, composers and genres
    flacsplit <path>         Split a FLAC image into tagged tracks using a CUE
                             sheet (writes immediately)
    discogs <path>           Update album from a Discogs release or master URL
    autotrack <path>         Auto track
    move <path>              Move (rename) files to another directory
    find <path>              Find files by metadata
    inspect <path>           Inspect metadata without modifying files; supports JSON
    musicbrainz <path>       Update album from a MusicBrainz release URL or
                             release ID
    clearexcept <path>       Clear all tag fields except the specified ones and
                             optionally keep the picture
    clear <path>             Clear specified tag fields
    ui                       Interactive UI (TUI)
```

### Edit command

```
DESCRIPTION:
Edit tags (read/write). To edit any field, use the --key key1 --value value1
options

USAGE:
    tagselecta edit <path> [OPTIONS]

EXAMPLES:
    tagselecta edit song.mp3 --title 'Song 1' --artist 'Artist1;Artist 2'
--key description --value test
    tagselecta edit song.mp3 --comment 'url=https://github.com'
    tagselecta edit song.mp3 --artist '{{ artist | regex.replace "^VA$"
"Various Artists" "-i" }}'

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help            Prints help information
        --norecursive     Do not scan subdirectories
        --yes             Skip confirmation before writing changes to files
        --album           Album name
        --albumartist     One or more album artists. Multiple values can be
                          provided using a ';' separator
        --artist          One or more artists. Multiple values can be provided
                          using a ';' separator
        --bpm             Beat per minutes
        --comment         Comment or notes
        --composer        Composer
        --conductor       Conductor
        --copyright       Copyright
        --date            Release date
        --discnumber      Disc number
        --disctotal       Total number of discs
        --genre           One or more genres. Multiple values can be provided
                          using a ';' separator
        --isrc            International standard recording code
        --publisher       Publisher
        --title           Track title
        --tracknumber     Track number
        --tracktotal      Total number of tracks
    -k, --key             Extra field key. Must be used together with --value
    -v, --value           Extra field value. Must be used together with --key
        --clear           Clear all fields
        --picture         Path or url to a picture. Use this option multiple
                          times to include multiple images (e.g., -p path1 -p
                          path2)
    -P, --picturetype     Type of each picture provided. Specify multiple times
                          to match the order of the pictures. This option is
                          optional.
                          Common values: FrontCover, BackCover, Artist, Other
        --clearpicture    Clear all other pictures
```

### Move command

```
DESCRIPTION:
Move (rename) files to another directory

USAGE:
    tagselecta move <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help              Prints help information
        --norecursive       Do not scan subdirectories
        --yes               Skip confirmation before writing changes to files
    -t, --template          Template. For example: {{ tracknumber }} - {{ title
                            }}.{{ ext }}. Required
    -k, --keepemptydirs     Keep empty directories
    -d, --donotmoveother    Do not move other files
```

### Split command

```
DESCRIPTION:
Split artists, album artists, composers and genres

USAGE:
    tagselecta split <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
                         DEFAULT
    -h, --help                                  Prints help information
        --norecursive                           Do not scan subdirectories
        --yes                                   Skip confirmation before writing
                                                changes to files
    -s, --separator      [",", ";", "feat."]    Separator. Can be used multiple
                                                times
```

### FLAC split command

```
DESCRIPTION:
Split a FLAC image into tagged tracks using a CUE sheet (writes immediately)

USAGE:
    tagselecta flacsplit <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
    -c, --cue            CUE sheet path, relative to the source file directory.
                         By default, find a matching sidecar CUE sheet.
                         Splitting writes files immediately
```

### Title case command

By default, all fields are converted. Select fields with flags such as `--artist --title`, and use `--key label` for custom fields. Repeat `--key` to select multiple fields. Other fields are left unchanged. See [Convert tags to title case](../03-usage/09-titlecase.md) for examples.

```
DESCRIPTION:
Convert all fields to title case

USAGE:
    tagselecta titlecase <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
        --album
        --albumartist
        --artist
        --bpm
        --comment
        --composer
        --conductor
        --copyright
        --date
        --discnumber
        --disctotal
        --genre
        --isrc
        --publisher
        --title
        --tracknumber
        --tracktotal
    -k, --key
```

### Trim command

Removes whitespace and selected invisible characters from the edges of each tag value, preserving interior text. See [Trim whitespace](../03-usage/15-trim.md) for the supported characters and examples.

By default, all fields are trimmed. Select fields with flags such as `--artist --title`, and use `--key label` for custom fields. Repeat `--key` to select multiple fields. Other fields are left unchanged.

```
DESCRIPTION:
Trim leading and trailing whitespace from all tag values

USAGE:
    tagselecta trim <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
        --album
        --albumartist
        --artist
        --bpm
        --comment
        --composer
        --conductor
        --copyright
        --date
        --discnumber
        --disctotal
        --genre
        --isrc
        --publisher
        --title
        --tracknumber
        --tracktotal
    -k, --key
```

### Auto Track command

```
DESCRIPTION:
Auto track

USAGE:
    tagselecta autotrack <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
        --keepdisk       Keep disc number and disc total
```

### Find command

```
DESCRIPTION:
Find files by metadata

USAGE:
    tagselecta find <path> [OPTIONS]

EXAMPLES:
    tagselecta find . --query "{{ title | string.downcase |  string.contains
'dub' }}"

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
    -q, --query          Find query
```

### Inspect command

Read metadata without modifying files. See [Inspect metadata](04-inspect.md) for examples.

```text
DESCRIPTION:
Inspect metadata without modifying files. Use --json for structured output

USAGE:
    tagselecta inspect <path> [OPTIONS]

EXAMPLES:
    tagselecta inspect . --json

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help            Prints help information
        --norecursive     Do not scan subdirectories
        --yes             Skip confirmation before writing changes to files
        --json            Output JSON without console formatting
```

### Discogs command

```
DESCRIPTION:
Update album from a Discogs release or master URL

USAGE:
    tagselecta discogs <path> [OPTIONS]

EXAMPLES:
    tagselecta discogs . --release
https://www.discogs.com/release/4202979-King-Tubby-Dub-From-The-Roots

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
    -r, --release        Discogs release or master URL. Required
```

### MusicBrainz command

```
DESCRIPTION:
Update album from a MusicBrainz release URL or release ID

USAGE:
    tagselecta musicbrainz <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
    -r, --release        MusicBrainz release URL or release id. Required
```

### Clear command

With no field options, removes all text fields, including custom fields, and all artwork. Explicit selections affect only the selected fields: `--picture` alone removes only artwork, and `--title` alone removes only the title. See [Clear fields](../03-usage/04-clear.md) for examples.

```
DESCRIPTION:
Clear specified tag fields

USAGE:
    tagselecta clear <path> [OPTIONS]

EXAMPLES:
    tagselecta clear song.mp3 --title --artist --picture

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
        --album
        --albumartist
        --artist
        --bpm
        --comment
        --composer
        --conductor
        --copyright
        --date
        --discnumber
        --disctotal
        --genre
        --isrc
        --publisher
        --title
        --tracknumber
        --tracktotal
    -k, --key
        --picture
```

### ClearExcept command

```
DESCRIPTION:
Clear all tag fields except the specified ones and optionally keep the picture

USAGE:
    tagselecta clearexcept <path> [OPTIONS]

EXAMPLES:
    tagselecta clearexcept song.mp3 --title --artist --picture

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
        --album
        --albumartist
        --artist
        --bpm
        --comment
        --composer
        --conductor
        --copyright
        --date
        --discnumber
        --disctotal
        --genre
        --isrc
        --publisher
        --title
        --tracknumber
        --tracktotal
    -k, --key
        --picture
```

### Extract Picture command

```
DESCRIPTION:
Extract pictures to files

USAGE:
    tagselecta extractpicture <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help           Prints help information
        --norecursive    Do not scan subdirectories
        --yes            Skip confirmation before writing changes to files
    -t, --type           Types of pictures to extract. Multiple entries can be
                         provided using a ';' separator.
                         Common types: FrontCover, BackCover, Artist, Other
    -o, --output         Output file name
        --override       Override files
    -l, --limit          Limit number of files to be extracted
```

### Embed Picture command

```
DESCRIPTION:
Find and embed a local front cover using the configured cover art priority

USAGE:
    tagselecta embedpicture <path> [OPTIONS]

ARGUMENTS:
    <path>

OPTIONS:
    -h, --help            Prints help information
        --norecursive     Do not scan subdirectories
        --yes             Skip confirmation before writing changes to files
        --skipifexists    Skip files that already have an embedded front cover.
                          By default, replace only the front cover and preserve
                          other pictures
```

### TUI command

```
DESCRIPTION:
Interactive UI (TUI)

USAGE:
    tagselecta ui [path] [OPTIONS]

ARGUMENTS:
    [path]

OPTIONS:
    -h, --help            Prints help information
        --no-recursive    Do not scan subdirectories
        --filter          Optional expression to filter files at startup
```


<!-- end:cli-help -->
