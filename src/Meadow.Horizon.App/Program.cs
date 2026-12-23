using System.Diagnostics;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace Meadow.Horizon.App;

internal static class Program
{
    /// <summary>Start mit Windows: nur das Symbol, kein Fenster.</summary>
    public const string TrayArgument = "--tray";

    /// <summary>Start durch die alte EXE nach einem Update.</summary>
    public const string UpdatedArgument = "--updated";

    /// <summary>Erhoehter Zweitstart, der nur die Firewall-Regel setzt.</summary>
    public const string FirewallArgument = "--firewall";

    [STAThread]
    private static int Main(string[] args)
    {
        if (args is [FirewallArgument, var port] && int.TryParse(port, out var number))
        {
            return Firewall.Apply(number);
        }

        ApplicationConfiguration.Initialize();

        var isUpdate = args.Contains(UpdatedArgument);
        // Nach einem Update raeumt die alte Instanz gerade noch auf.
        using var instance = SingleInstance.TryAcquire(isUpdate ? TimeSpan.FromSeconds(30) : TimeSpan.Zero);
        if (instance is null)
        {
            SingleInstance.ShowExisting();
            return 0;
        }

        var store = SettingsStore.Default();
        HorizonSettings settings;
        bool isFirstRun;
        try
        {
            (settings, isFirstRun) = store.Load();
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                $"Die Einstellungen lassen sich nicht lesen.\n\n{ex.Message}\n\nDatei reparieren oder löschen, dann neu starten. " +
                "Beim Löschen entsteht ein neuer Schlüssel.",
                "Meadow.Horizon", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        using var file = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("ModelContextProtocol", LogEventLevel.Warning)
            .WriteTo.File(Path.Combine(store.LogDirectory, "meadow-horizon-.log"),
                rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14, fileSizeLimitBytes: 10_000_000,
                formatProvider: System.Globalization.CultureInfo.InvariantCulture)
            .CreateLogger();
        var errors = new RecentErrors(TimeProvider.System);
        using var loggers = LoggerFactory.Create(Configure);
        var logger = loggers.CreateLogger("Meadow.Horizon");

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => logger.LogError(e.Exception, "Unerwarteter Fehler");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            file.Fatal(e.ExceptionObject as Exception, "Absturz");
            file.Dispose();
        };

        logger.LogInformation("Meadow.Horizon {Version} startet", AppVersion.Current);
        using var tray = new TrayApplication(
            store, settings, errors, logger, Configure, instance,
            showWindow: isFirstRun || !(isUpdate || args.Contains(TrayArgument)), isFirstRun, isUpdate);
        Application.Run(tray);
        logger.LogInformation("Meadow.Horizon beendet");
        return 0;

        void Configure(ILoggingBuilder logging) => logging.AddSerilog(file).AddProvider(errors);
    }

    /// <summary>Pfad der EXE, nicht der des Ordners, in den sie sich entpackt.</summary>
    public static string ExecutablePath { get; } =
        Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule!.FileName;
}
