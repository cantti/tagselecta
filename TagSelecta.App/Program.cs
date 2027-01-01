using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;
using TagSelecta.App.Config;
using TagSelecta.Commands;
using TagSelecta.Commands.Tui;
using TagSelecta.Shared;

namespace TagSelecta.App;

internal class Program
{
    private static int Main(string[] args)
    {
        var cst = new CancellationTokenSource();
        SetAnsiSupport();
        ConfigureCancel(cst);

        var services = new ServiceCollection();

        var appConfig = ConfigReader.Read();
        services.AddSettings(appConfig);

        services.AddCommandServices().AddSharedServices();

        var app = new CommandApp(new TypeRegistrar(services));
        app.Configure(config =>
        {
            // todo: valiadate if we need it
            // config.Settings.StrictParsing = true;

            if (appConfig.General.Debug)
            {
                config.PropagateExceptions();
            }

            config.AddCommands(services);
            config.CancellationExitCode(130);
            config.SetApplicationVersion(AppVersion.Get());
        });
        app.SetDefaultCommand<TuiApp>();
        return app.Run(args, cst.Token);
    }

    private static void SetAnsiSupport()
    {
        var noAnsi = Environment.GetEnvironmentVariable("TAGSELECTA_NOANSI") == "1";
        AnsiConsole.Profile.Capabilities.Ansi = !noAnsi;
    }

    private static void ConfigureCancel(CancellationTokenSource cst)
    {
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cst.Cancel();
            Console.Error.WriteLine("Cancellation requested...");
        };
    }
}
