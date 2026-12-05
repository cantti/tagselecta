using Microsoft.Extensions.DependencyInjection;
using TagSelecta.Commands.Tui;
using TagSelecta.Commands.Tui.TuiCommands;
using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Discogs;
using TagSelecta.TagDataActions.EmbedPicture;
using TagSelecta.TagDataActions.FlacSplit;
using TagSelecta.TagDataActions.MusicBrainz;

namespace TagSelecta.App.Config;

public static class DependencyInjection
{
    public static IServiceCollection AddSettings(
        this IServiceCollection services,
        ConfigModel configModel
    )
    {
        services.AddSingleton(new MacroConfig { Macros = configModel.Macros });
        services.AddSingleton(
            new TuiConfig
            {
                FileListRatio = configModel.General.FileListRatio,
                AutoCompletionEnabled = configModel.General.AutoCompletionEnabled,
                TreeEnabled = configModel.General.TreeEnabled,
                StartupCommand = configModel.General.StartupCommand,
                FieldIcons = configModel.FieldIcons,
                Appearance = configModel.Appearance,
            }
        );
        services.AddSingleton(CreateDiscogsConfig(configModel.Discogs));
        services.AddSingleton(CreateMusicBrainzConfig(configModel.MusicBrainz));
        services.AddSingleton(CreateTaggerConfig(configModel.General));
        services.AddSingleton(
            new EmbedPictureConfig { CoverArtPriority = configModel.General.CoverArtPriority }
        );
        services.AddSingleton(new FlacSplitConfig { FlacPath = configModel.General.FlacPath });
        return services;
    }

    private static DiscogsConfig CreateDiscogsConfig(DiscogsSection discogsSection)
    {
        return new DiscogsConfig
        {
            FieldMap = discogsSection
                .Map.Select(x => new DiscogsFieldMapEntry(x.Key, x.Value))
                .ToList(),
        };
    }

    private static MusicBrainzConfig CreateMusicBrainzConfig(MusicBrainzSection musicBrainzSection)
    {
        return new MusicBrainzConfig
        {
            FieldMap = musicBrainzSection
                .Map.Select(x => new MusicBrainzFieldMapEntry(x.Key, x.Value))
                .ToList(),
        };
    }

    private static TaggerConfig CreateTaggerConfig(GeneralSection generalSection)
    {
        return new TaggerConfig { KeepId3v1 = generalSection.KeepId3v1 };
    }
}
