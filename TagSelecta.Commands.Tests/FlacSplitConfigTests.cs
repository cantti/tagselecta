using Microsoft.Extensions.DependencyInjection;
using TagSelecta.App.Config;
using TagSelecta.TagDataActions.FlacSplit;
using Tomlyn;

namespace TagSelecta.Commands.Tests;

public class FlacSplitConfigTests
{
    [Theory]
    [InlineData("flac")]
    [InlineData("/opt/homebrew/bin/flac")]
    [InlineData("~/tools/flac")]
    [InlineData(@"C:\Program Files\FLAC\flac.exe")]
    public void ConfiguredExecutableIsPassedToAction(string path)
    {
        var model = Toml.ToModel<ConfigModel>(
            $"""
            [general]
            flac_path = '{path}'
            """
        );
        using var services = new ServiceCollection().AddSettings(model).BuildServiceProvider();

        Assert.Equal(path, services.GetRequiredService<FlacSplitConfig>().FlacPath);
    }

    [Fact]
    public void DefaultExecutableUsesPathLookup()
    {
        var model = Toml.ToModel<ConfigModel>("");
        using var services = new ServiceCollection().AddSettings(model).BuildServiceProvider();

        Assert.Equal("flac", services.GetRequiredService<FlacSplitConfig>().FlacPath);
    }
}
