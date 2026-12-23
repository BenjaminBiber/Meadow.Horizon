using System.Text.Json;

namespace Meadow.Horizon.Settings;

/// <summary>Liest und schreibt settings.json im Benutzerprofil.</summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public SettingsStore(string directory)
    {
        Directory = directory;
        FilePath = Path.Combine(directory, "settings.json");
    }

    public string Directory { get; }

    public string FilePath { get; }

    public string LogDirectory => Path.Combine(Directory, "logs");

    /// <summary>%LOCALAPPDATA%\Meadow.Horizon; MEADOW_HORIZON_DATA sticht (fuer Tests).</summary>
    public static SettingsStore Default()
    {
        var overridden = Environment.GetEnvironmentVariable("MEADOW_HORIZON_DATA");
        return new SettingsStore(string.IsNullOrWhiteSpace(overridden)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Meadow.Horizon")
            : overridden);
    }

    /// <summary>
    /// Laedt die Einstellungen. Beim ersten Start - und nur dann - entstehen Datei und
    /// Schluessel. Eine unlesbare Datei wird NICHT ueberschrieben: sonst waere der
    /// Schluessel weg, den Meadow und Claude benutzen.
    /// </summary>
    public (HorizonSettings Settings, bool IsFirstRun) Load()
    {
        if (!File.Exists(FilePath))
        {
            var created = new HorizonSettings { ApiKey = HorizonSettings.NewApiKey() };
            Save(created);
            return (created, true);
        }

        HorizonSettings? settings;
        try
        {
            settings = JsonSerializer.Deserialize<HorizonSettings>(File.ReadAllText(FilePath), Json);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{FilePath} ist kein gültiges JSON: {ex.Message}", ex);
        }

        if (settings is null)
        {
            throw new InvalidDataException($"{FilePath} ist leer.");
        }

        if (string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            settings = settings with { ApiKey = HorizonSettings.NewApiKey() };
            Save(settings);
        }

        return (settings, false);
    }

    public void Save(HorizonSettings settings)
    {
        System.IO.Directory.CreateDirectory(Directory);
        // Erst daneben schreiben, dann tauschen: ein Absturz mittendrin laesst die alte Datei stehen.
        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(settings, Json));
        File.Move(temp, FilePath, overwrite: true);
    }
}
