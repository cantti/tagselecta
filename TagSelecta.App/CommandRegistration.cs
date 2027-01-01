using Microsoft.Extensions.DependencyInjection;
using Refit;
using Spectre.Console.Cli;
using TagSelecta.Commands;
using TagSelecta.Commands.Cli.Find;
using TagSelecta.Commands.Cli.Inspect;
using TagSelecta.Commands.Tui;
using TagSelecta.TagDataActions.AutoTrack;
using TagSelecta.TagDataActions.Clear;
using TagSelecta.TagDataActions.ClearExcept;
using TagSelecta.TagDataActions.Discogs;
using TagSelecta.TagDataActions.Discogs.DiscogsApi;
using TagSelecta.TagDataActions.Edit;
using TagSelecta.TagDataActions.EmbedPicture;
using TagSelecta.TagDataActions.ExtractPicture;
using TagSelecta.TagDataActions.FlacSplit;
using TagSelecta.TagDataActions.Move;
using TagSelecta.TagDataActions.MusicBrainz;
using TagSelecta.TagDataActions.MusicBrainz.MusicBrainzApi;
using TagSelecta.TagDataActions.Split;
using TagSelecta.TagDataActions.TitleCase;
using TagSelecta.TagDataActions.Trim;

namespace TagSelecta.App;

public static class CommandRegistration
{
    public static void AddCommands(this IConfigurator configurator, IServiceCollection services)
    {
        AddEdit(configurator, services);
        AddExtractPicture(configurator, services);
        AddEmbedPicture(configurator, services);
        AddTitleCase(configurator, services);
        AddTrim(configurator, services);
        AddSplit(configurator, services);
        AddFlacSplit(configurator, services);
        AddDiscogs(configurator, services);
        AddAutoTrack(configurator, services);
        AddMove(configurator, services);
        AddFind(configurator, services);
        AddInspect(configurator, services);
        AddMusicBrainz(configurator, services);
        AddClearExcept(configurator, services);
        AddClear(configurator, services);
        AddTui(configurator, services);
    }

    private static void AddEdit(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<EditAction>(services)
            .WithDescription(
                "Edit tags (read/write). To edit any field, use the --key key1 --value value1 options."
            )
            // Basic examples
            .WithExample(
                "edit",
                "song.mp3",
                "--title",
                "'Song 1'",
                "--artist",
                "'Artist1;Artist 2'",
                "--key",
                "description",
                "--value",
                "test"
            )
            .WithExample("edit", "song.mp3", "--comment", "'url=https://github.com'")
            .WithExample(
                "edit",
                "song.mp3",
                "--artist",
                "'{{ artist | regex.replace \"^VA$\" \"Various Artists\" \"-i\" }}'"
            );
    }

    private static void AddAutoTrack(IConfigurator configurator, IServiceCollection services)
    {
        configurator.AddTagDataAction<AutoTrackAction>(services).WithDescription("Auto track.");
    }

    private static void AddDiscogs(IConfigurator configurator, IServiceCollection services)
    {
        services.AddTransient<DiscogsAuthHeaderHandler>();
        services
            .AddRefitClient<IDiscogsApi>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.discogs.com"))
            .AddHttpMessageHandler<DiscogsAuthHeaderHandler>();
        services
            .AddHttpClient<DiscogsImageDownloader>()
            .AddHttpMessageHandler<DiscogsAuthHeaderHandler>();

        configurator
            .AddTagDataAction<DiscogsAction>(services)
            .WithDescription("Update album from a Discogs release or master URL.")
            .WithExample(
                "discogs",
                ".",
                "--release",
                "https://www.discogs.com/release/4202979-King-Tubby-Dub-From-The-Roots"
            );
    }

    private static void AddExtractPicture(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<ExtractPictureAction>(services)
            .WithDescription("Extract pictures to files.");
    }

    private static void AddEmbedPicture(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<EmbedPictureAction>(services)
            .WithDescription(
                "Find and embed a local front cover using the configured cover art priority."
            );
    }

    private static void AddMove(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<MoveAction>(services)
            .WithDescription("Move (rename) files to another directory.");
    }

    private static void AddSplit(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<SplitAction>(services)
            .WithDescription("Split artists, album artists, composers and genres");
    }

    private static void AddFlacSplit(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<FlacSplitAction>(services)
            .WithDescription(
                "Split a FLAC image into tagged tracks using a CUE sheet (writes immediately)."
            );
    }

    private static void AddTitleCase(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<TitleCaseAction>(services)
            .WithDescription("Convert all fields to title case.");
    }

    private static void AddTrim(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<TrimAction>(services)
            .WithDescription("Trim leading and trailing whitespace from all tag values.");
    }

    private static void AddFind(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddCommand<FindCommand>("find")
            .WithDescription("Find files by metadata")
            .WithExample(
                "find",
                ".",
                "--query",
                "\"{{ title | string.downcase |  string.contains 'dub' }}\""
            );
    }

    private static void AddInspect(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddCommand<InspectCommand>("inspect")
            .WithDescription(
                "Inspect metadata without modifying files. Use --json for structured output."
            )
            .WithExample("inspect", ".", "--json");
    }

    private static void AddMusicBrainz(IConfigurator configurator, IServiceCollection services)
    {
        services
            .AddRefitClient<IMusicBrainzApiClient>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://musicbrainz.org/ws/2"));
        configurator
            .AddTagDataAction<MusicBrainzAction>(services)
            .WithDescription("Update album from a MusicBrainz release URL or release ID.");
    }

    private static void AddClearExcept(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<ClearExceptAction>(services)
            .WithDescription(
                "Clear all tag fields except the specified ones and optionally keep the picture."
            )
            .WithExample("clearexcept", "song.mp3", "--title", "--artist", "--picture");
    }

    private static void AddClear(IConfigurator configurator, IServiceCollection services)
    {
        configurator
            .AddTagDataAction<ClearAction>(services)
            .WithDescription("Clear specified tag fields")
            .WithExample("clear", "song.mp3", "--title", "--artist", "--picture");
    }

    private static void AddTui(IConfigurator configurator, IServiceCollection services)
    {
        configurator.AddCommand<TuiApp>("ui").WithDescription("Interactive UI (TUI)");
    }
}
