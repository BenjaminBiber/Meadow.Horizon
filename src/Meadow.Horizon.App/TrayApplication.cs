using System.Diagnostics;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Meadow.Horizon.Updates;
using Microsoft.Extensions.Logging;

namespace Meadow.Horizon.App;

/// <summary>Haelt Server, Symbol, Fenster und Updates zusammen. Laeuft ganz auf dem UI-Thread.</summary>
internal sealed class TrayApplication : ApplicationContext
{
    private const string Title = "Meadow.Horizon";

    private readonly SettingsStore _store;
    private readonly ILogger _logger;
    private readonly SingleInstance _instance;
    private readonly SynchronizationContext _ui;
    private readonly HorizonServer _server;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(10) };
    private readonly UpdateChecker _updates;
    private readonly CancellationTokenSource _stopping = new();
    private readonly NotifyIcon _icon;
    private readonly ToolStripMenuItem _statusItem = new() { Enabled = false };
    private readonly ToolStripMenuItem _updateItem = new() { Visible = false };
    private readonly System.Windows.Forms.Timer _databaseTimer = new() { Interval = (int)TimeSpan.FromMinutes(5).TotalMilliseconds };
    private readonly System.Windows.Forms.Timer _updateTimer = new() { Interval = (int)TimeSpan.FromHours(12).TotalMilliseconds };
    private SettingsWindow? _window;
    private bool _isUpdating;

    public TrayApplication(
        SettingsStore store, HorizonSettings settings, RecentErrors errors, ILogger logger,
        Action<ILoggingBuilder> configureLogging, SingleInstance instance, bool showWindow, bool isFirstRun, bool isUpdate)
    {
        // Muss stehen, bevor irgendetwas awaitet: sonst kaeme die Fortsetzung auf einem fremden Thread an.
        _ui = new WindowsFormsSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(_ui);

        _store = store;
        Settings = settings;
        Errors = errors;
        _logger = logger;
        _instance = instance;
        _server = new HorizonServer(new ServerStatus(TimeProvider.System), TimeProvider.System, configureLogging);
        _updates = new UpdateChecker(_http);

        var menu = new ContextMenuStrip();
        menu.Items.Add(_statusItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Einstellungen öffnen", null, (_, _) => ShowWindow()) { Font = new Font(menu.Font, FontStyle.Bold) });
        menu.Items.Add("MCP-Befehl kopieren", null, (_, _) => Guard(() => CopyAsync(
            ConnectionHints.ForClaude(Settings, ConnectionHints.Host(Settings)), "Der MCP-Befehl liegt in der Zwischenablage.")));
        menu.Items.Add(_updateItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Beenden", null, (_, _) => Guard(QuitAsync));
        _updateItem.Click += (_, _) => Guard(InstallUpdateAsync);

        _icon = new NotifyIcon { ContextMenuStrip = menu, Icon = TrayIcons.For(TrayState.Starting), Text = Title, Visible = true };
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowWindow();
            }
        };

        Status.Changed += () => _ui.Post(_ => Refresh(), null);
        Errors.Changed += () => _ui.Post(_ => _window?.RefreshErrors(), null);
        _instance.OnShowRequested(() => _ui.Post(_ => ShowWindow(), null));
        _databaseTimer.Tick += (_, _) => Guard(CheckDatabaseAsync, isBackground: true);
        _updateTimer.Tick += (_, _) => Guard(() => CheckForUpdateAsync(isManual: false), isBackground: true);

        Refresh();
        Guard(() => StartAsync(isFirstRun, isUpdate), isBackground: true);
        if (showWindow)
        {
            ShowWindow();
        }
    }

    public HorizonSettings Settings { get; private set; }

    public RecentErrors Errors { get; }

    public ServerStatus Status => _server.Status;

    public string LogDirectory => _store.LogDirectory;

    public AvailableUpdate? Update { get; private set; }

    public TrayState State => Status switch
    {
        { ListenError: not null } or { DatabaseReachable: false } => TrayState.Error,
        { ListeningOn: not null, DatabaseReachable: true } => TrayState.Ok,
        _ => TrayState.Starting,
    };

    /// <summary>Kurz genug fuer den Tooltip (127 Zeichen).</summary>
    public string StateText => State switch
    {
        TrayState.Ok => "Läuft, Horizon ist verbunden",
        TrayState.Error when Status.ListenError is not null => "Die API läuft nicht",
        TrayState.Error => "Keine Verbindung zu Horizon",
        _ => "Startet …",
    };

    public Task CheckDatabaseAsync() => _server.CheckDatabaseAsync(_stopping.Token);

    /// <summary>Speichert und startet die API neu. false, wenn sie danach nicht laeuft.</summary>
    public async Task<bool> ApplyAsync(HorizonSettings settings)
    {
        _store.Save(settings);
        Settings = settings;
        _logger.LogInformation("Einstellungen geändert: Port {Port}, Netz {AllowLan}", settings.Port, settings.AllowLan);
        if (!await _server.StartAsync(settings))
        {
            return false;
        }

        await CheckDatabaseAsync();
        return true;
    }

    public async Task CheckForUpdateAsync(bool isManual)
    {
        try
        {
            var update = await _updates.CheckAsync(AppVersion.Current, _stopping.Token);
            var isNews = update is not null && update.Version != Update?.Version;
            Update = update;
            _updateItem.Visible = update is not null;
            _updateItem.Text = $"Update auf {update?.Version} installieren";
            _window?.RefreshUpdate();
            if (isNews && !isManual)
            {
                _icon.ShowBalloonTip(10_000, Title,
                    $"Version {update!.Version} ist da. Installieren über das Menü.", ToolTipIcon.Info);
            }
        }
        catch (UpdateException ex) when (!isManual)
        {
            // Der Horizon-PC hat vielleicht gar kein Internet. Das ist kein Fehler, den jemand beheben muesste.
            _logger.LogInformation("Suche nach Updates übersprungen: {Message}", ex.Message);
        }
    }

    public async Task InstallUpdateAsync()
    {
        if (Update is not { } update || _isUpdating)
        {
            return;
        }

        _isUpdating = true;
        try
        {
            var executable = Program.ExecutablePath;
            _logger.LogInformation("Update auf {Version} beginnt", update.Version);
            _icon.ShowBalloonTip(5_000, Title, $"Version {update.Version} wird geladen …", ToolTipIcon.Info);
            await _updates.DownloadAsync(update, ExecutableSwap.DownloadPath(executable), _stopping.Token);
            ExecutableSwap.Apply(executable);
            await HandOverAsync(executable);
        }
        finally
        {
            _isUpdating = false;
        }
    }

    /// <summary>Startet die neue EXE und geht erst, wenn sie laeuft. Sonst kommt die alte zurueck.</summary>
    private async Task HandOverAsync(string executable)
    {
        using var ready = SingleInstance.CreateReadySignal();
        await _server.StopAsync();
        _instance.Release();

        Process? process = null;
        try
        {
            process = Process.Start(new ProcessStartInfo(executable, [Program.UpdatedArgument]) { UseShellExecute = false });
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            _logger.LogError(ex, "Die neue Version ließ sich nicht starten");
        }

        // Beim ersten Start entpackt sich die EXE; auf einem alten PC dauert das.
        for (var waited = 0; process is { HasExited: false } && waited < 90 && !ready.WaitOne(0); waited++)
        {
            await Task.Delay(1000);
        }

        if (process is { HasExited: false })
        {
            process.Dispose();
            Close();
            return;
        }

        process?.Dispose();
        ExecutableSwap.Rollback(executable);
        _instance.Reacquire();
        await _server.StartAsync(Settings);
        await CheckDatabaseAsync();
        throw new UpdateException("Die neue Version startet auf diesem PC nicht. Die bisherige läuft weiter.");
    }

    private async Task StartAsync(bool isFirstRun, bool isUpdate)
    {
        ExecutableSwap.CleanUp(Program.ExecutablePath);
        if (isFirstRun)
        {
            Autostart.Set(true);
        }
        else
        {
            Autostart.RepairPath();
        }

        await _server.StartAsync(Settings);
        SingleInstance.SignalReady();
        _databaseTimer.Start();
        _updateTimer.Start();
        if (isUpdate)
        {
            _icon.ShowBalloonTip(5_000, Title, $"Aktualisiert auf Version {AppVersion.Current}.", ToolTipIcon.Info);
        }

        await CheckDatabaseAsync();
        await CheckForUpdateAsync(isManual: false);
    }

    /// <summary>Jeder Klick und jeder Takt laeuft hier durch: ein Fehler wird gezeigt, nicht verschluckt.</summary>
    public async void Guard(Func<Task> action, bool isBackground = false)
    {
        try
        {
            await action();
        }
        catch (OperationCanceledException) when (_stopping.IsCancellationRequested)
        {
            // Beim Beenden.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktion fehlgeschlagen");
            if (isBackground)
            {
                // Am Stall-PC sitzt oft niemand: ein Dialog bliebe tagelang stehen.
                _icon.ShowBalloonTip(5_000, Title, ex.Message, ToolTipIcon.Warning);
                return;
            }

            MessageBox.Show(_window, ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public Task CopyAsync(string text, string confirmation)
    {
        Clipboard.SetText(text);
        _icon.ShowBalloonTip(3_000, Title, confirmation, ToolTipIcon.Info);
        return Task.CompletedTask;
    }

    private void ShowWindow()
    {
        if (_window is null)
        {
            _window = new SettingsWindow(this);
            _window.FormClosed += (_, _) => _window = null;
            _window.Show();
        }

        if (_window.WindowState == FormWindowState.Minimized)
        {
            _window.WindowState = FormWindowState.Normal;
        }

        _window.Activate();
    }

    private void Refresh()
    {
        if (_stopping.IsCancellationRequested)
        {
            return;
        }

        _icon.Icon = TrayIcons.For(State);
        _icon.Text = $"{Title} – {StateText}";
        _statusItem.Text = StateText;
        _window?.RefreshStatus();
    }

    private async Task QuitAsync()
    {
        await _server.StopAsync();
        Close();
    }

    private void Close()
    {
        _stopping.Cancel();
        _icon.Visible = false;
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _databaseTimer.Dispose();
            _updateTimer.Dispose();
            _icon.Dispose();
            _http.Dispose();
        }

        base.Dispose(disposing);
    }
}
