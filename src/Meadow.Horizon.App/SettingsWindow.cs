using System.Diagnostics;
using Meadow.Horizon.Data;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;

namespace Meadow.Horizon.App;

/// <summary>Das einzige Fenster. Zwei Reiter, damit es auch auf einen kleinen Bildschirm am Stall-PC passt.</summary>
internal sealed class SettingsWindow : Form
{
    private readonly TrayApplication _app;

    private readonly Label _state = new() { AutoSize = true, Font = new Font(DefaultFont.FontFamily, 12f, FontStyle.Bold) };
    // Platz fuer eine lange SQL-Meldung: die kommt oft erst, wenn das Fenster seine Groesse schon hat.
    private readonly Label _details = new() { AutoSize = true, MinimumSize = new Size(620, 110), MaximumSize = new Size(620, 0) };
    private readonly TextBox _connection = new() { Dock = DockStyle.Fill, Multiline = true, Height = 56 };
    private readonly NumericUpDown _port = new() { Minimum = 1024, Maximum = 65535, Width = 90 };
    private readonly CheckBox _allowLan = new() { AutoSize = true, Text = "Im lokalen Netz freigeben (nötig, wenn Meadow auf einem anderen Rechner läuft)" };
    private readonly TextBox _apiKey = new() { Dock = DockStyle.Fill, ReadOnly = true, UseSystemPasswordChar = true };
    private readonly CheckBox _autostart = new() { AutoSize = true, Text = "Mit Windows starten" };
    private readonly Label _version = new() { AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 7, 12, 3) };
    private readonly Button _update;
    private readonly ListBox _errors = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true, IntegralHeight = false, Height = 230 };
    private readonly TabControl _tabs = new() { Margin = new Padding(0, 0, 0, 6) };
    private string _newApiKey;

    public SettingsWindow(TrayApplication app)
    {
        _app = app;
        _newApiKey = app.Settings.ApiKey;
        _update = Button("Nach Updates suchen", () => app.Update is null ? CheckForUpdateAsync() : app.InstallUpdateAsync());

        Text = "Meadow.Horizon";
        Icon = TrayIcons.App;
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Padding = new Padding(12);

        AddTab("Zustand", Group("Dienst",
            _state,
            _details,
            Row(Button("Jetzt prüfen", app.CheckDatabaseAsync), Button("Protokolle öffnen", OpenLogsAsync))),
            Group("Letzte Fehler", _errors),
            Group("Version", Row(_version, _update)));
        AddTab("Einstellungen", Group("Verbindung zur Horizon-Datenbank",
            _connection,
            Row(Button("Verbindung testen", TestConnectionAsync))),
            Group("Zugriff",
            Row(new Label { Text = "Port", AutoSize = true, Margin = new Padding(3, 6, 3, 3) }, _port),
            _allowLan,
            new Label { Text = "API-Schlüssel (für Meadow und Claude)", AutoSize = true, Margin = new Padding(3, 8, 3, 0) },
            _apiKey,
            Row(Button("Schlüssel kopieren", () => app.CopyAsync(app.Settings.ApiKey, "Der Schlüssel liegt in der Zwischenablage.")),
                Button("Neuen Schlüssel erzeugen", RegenerateKeyAsync)),
            Row(Button("Meadow-Einstellungen kopieren", () => app.CopyAsync(
                    ConnectionHints.ForMeadow(app.Settings, ConnectionHints.Host(app.Settings)),
                    app.Settings.AllowLan
                        ? "Kopiert. Gehört in die .env neben Meadows docker-compose.yml."
                        : "Kopiert. Ohne Freigabe im Netz erreicht Meadow diesen PC aber nur lokal.")),
                Button("MCP-Befehl für Claude kopieren", () => app.CopyAsync(
                    ConnectionHints.ForClaude(app.Settings, ConnectionHints.Host(app.Settings)),
                    "Der MCP-Befehl liegt in der Zwischenablage.")))),
            Group("Programm", _autostart, Row(Button("Speichern", SaveAsync))));

        var close = new Button { Text = "Schließen", AutoSize = true };
        close.Click += (_, _) => Close();
        close.Anchor = AnchorStyles.Right;
        // Kein Dock: ein AutoSize-Fenster uebersieht sonst die Breite des Inhalts.
        var page = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Location = new Point(12, 12) };
        page.Controls.Add(_tabs);
        page.Controls.Add(close);
        Controls.Add(page);
        CancelButton = close;

        ShowSettings();
        RefreshStatus();
        RefreshUpdate();
        RefreshErrors();
    }

    /// <summary>Erst hier steht die Schriftgroesse des Bildschirms fest, und damit der Platzbedarf der Reiter.</summary>
    protected override void OnLoad(EventArgs e)
    {
        var frame = _tabs.Size - _tabs.DisplayRectangle.Size;
        var contents = _tabs.TabPages.Cast<TabPage>().Select(t => t.Controls[0].GetPreferredSize(Size.Empty)).ToList();
        _tabs.Size = new Size(contents.Max(c => c.Width), contents.Max(c => c.Height)) + frame + new Size(16, 16);
        base.OnLoad(e);
        CenterToScreen();
    }

    public void RefreshStatus()
    {
        var status = _app.Status;
        _state.Text = _app.StateText;
        _state.ForeColor = TrayIcons.ColorFor(_app.State);
        var lines = new List<string>
        {
            status.ListeningOn is { } address
                ? $"API: {address}{(_app.Settings.AllowLan ? ", auch im lokalen Netz" : ", nur auf diesem PC")}"
                : $"API: {status.ListenError ?? "startet"}",
            status.DatabaseReachable switch
            {
                true => $"Horizon: verbunden, zuletzt gelesen {Time(status.LastSuccessUtc)}",
                false => $"Horizon: {status.LastError}",
                null => "Horizon: noch nicht geprüft",
            },
            status.LastRequestUtc is { } request
                ? $"Letzter Abruf: {Time(request)} von {status.LastRequestFrom ?? "diesem PC"}"
                : "Letzter Abruf: noch keiner seit dem Start",
        };
        _details.Text = string.Join(Environment.NewLine, lines);
    }

    public void RefreshUpdate()
    {
        _version.Text = $"Version {AppVersion.Current}";
        _update.Text = _app.Update is { } update ? $"Update auf {update.Version} installieren" : "Nach Updates suchen";
    }

    public void RefreshErrors()
    {
        _errors.BeginUpdate();
        _errors.Items.Clear();
        _errors.Items.AddRange([.. _app.Errors.Entries]);
        _errors.EndUpdate();
    }

    private void ShowSettings()
    {
        _connection.Text = _app.Settings.ConnectionString;
        _port.Value = Math.Clamp(_app.Settings.Port, (int)_port.Minimum, (int)_port.Maximum);
        _allowLan.Checked = _app.Settings.AllowLan;
        _newApiKey = _app.Settings.ApiKey;
        _apiKey.Text = _newApiKey;
        _autostart.Checked = Autostart.IsEnabled;
    }

    private HorizonSettings Entered() => _app.Settings with
    {
        ConnectionString = _connection.Text.Trim(),
        Port = (int)_port.Value,
        AllowLan = _allowLan.Checked,
        ApiKey = _newApiKey,
    };

    private async Task SaveAsync()
    {
        var current = _app.Settings;
        var entered = Entered();
        if (entered.Validate() is { } invalid)
        {
            throw new InvalidOperationException(invalid);
        }

        // Erst die Firewall, dann lauschen: sonst fragt Windows selbst nach und legt eigene Regeln an.
        if (entered.AllowLan && (!current.AllowLan || entered.Port != current.Port)
            && !await Firewall.RequestAsync(entered.Port))
        {
            _allowLan.Checked = current.AllowLan;
            _port.Value = current.Port;
            throw new InvalidOperationException(
                "Die Firewall-Regel wurde nicht angelegt, deshalb bleibt die Freigabe unverändert. " +
                "Dafür braucht es einmal Administratorrechte.");
        }

        Autostart.Set(_autostart.Checked);
        if (entered != current && !await _app.ApplyAsync(entered))
        {
            throw new InvalidOperationException(_app.Status.ListenError ?? "Die API ließ sich nicht starten.");
        }

        if (!IsDisposed)
        {
            ShowSettings();
            RefreshStatus();
            MessageBox.Show(this, "Gespeichert.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async Task TestConnectionAsync()
    {
        try
        {
            var animals = await HorizonServer.TestConnectionAsync(Entered(), CancellationToken.None);
            MessageBox.Show(this, $"Die Verbindung steht: {animals} aktive Tiere.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (HorizonUnavailableException ex)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private Task RegenerateKeyAsync()
    {
        if (MessageBox.Show(this,
                "Der bisherige Schlüssel gilt nach dem Speichern nicht mehr. Meadow und Claude brauchen dann den neuen.",
                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
        {
            _newApiKey = HorizonSettings.NewApiKey();
            _apiKey.Text = _newApiKey;
        }

        return Task.CompletedTask;
    }

    private async Task CheckForUpdateAsync()
    {
        await _app.CheckForUpdateAsync(isManual: true);
        if (_app.Update is null && !IsDisposed)
        {
            MessageBox.Show(this, "Es gibt keine neuere Version.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private Task OpenLogsAsync()
    {
        Directory.CreateDirectory(_app.LogDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", [_app.LogDirectory]))?.Dispose();
        return Task.CompletedTask;
    }

    private void AddTab(string title, params Control[] groups)
    {
        var column = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Location = new Point(4, 4) };
        column.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 660));
        column.Controls.AddRange(groups);
        var tab = new TabPage(title) { UseVisualStyleBackColor = true, AutoScroll = true };
        tab.Controls.Add(column);
        _tabs.TabPages.Add(tab);
    }

    /// <summary>Knopf, der waehrend seiner Aktion gesperrt ist - kein doppeltes Speichern.</summary>
    private Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(4, 1, 4, 1) };
        button.Click += (_, _) => _app.Guard(async () =>
        {
            button.Enabled = false;
            try
            {
                await action();
            }
            finally
            {
                button.Enabled = true;
            }
        });
        return button;
    }

    private static FlowLayoutPanel Row(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        row.Controls.AddRange(controls);
        return row;
    }

    private static GroupBox Group(string title, params Control[] controls)
    {
        var body = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Top, ColumnCount = 1, Padding = new Padding(4) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.Controls.AddRange(controls);
        var group = new GroupBox { Text = title, AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(8, 4, 8, 6) };
        group.Controls.Add(body);
        return group;
    }

    private static string Time(DateTimeOffset? time) => time?.ToLocalTime().ToString("dd.MM.yyyy HH:mm") ?? "–";
}
