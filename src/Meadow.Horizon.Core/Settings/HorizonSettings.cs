using System.Security.Cryptography;

namespace Meadow.Horizon.Settings;

/// <summary>Alles, was sich im Einstellungsfenster aendern laesst.</summary>
public sealed record HorizonSettings
{
    public const int DefaultPort = 5760;

    /// <summary>
    /// Pooling=false ist Pflicht: jede Verbindung wechselt mit NO REVERT auf den
    /// Nur-Lese-Benutzer und laesst sich danach nicht in den Pool zuruecksetzen.
    /// </summary>
    public const string DefaultConnectionString =
        @"Server=.\T4C3;Database=Lely;Integrated Security=true;Encrypt=false;TrustServerCertificate=true;" +
        "Pooling=false;Application Name=Meadow.Horizon;Connect Timeout=15";

    public string ConnectionString { get; init; } = DefaultConnectionString;

    public int Port { get; init; } = DefaultPort;

    /// <summary>
    /// false: nur dieser PC. Erst wer die Freigabe im Fenster einschaltet, oeffnet die
    /// API fuers lokale Netz - vorher fragt auch die Windows-Firewall nichts.
    /// </summary>
    public bool AllowLan { get; init; }

    public string ApiKey { get; init; } = "";

    public int CommandTimeoutSeconds { get; init; } = 30;

    public static string NewApiKey() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));

    /// <summary>Erster Fehler in den Werten oder null.</summary>
    public string? Validate()
    {
        if (Port is < 1024 or > 65535)
        {
            return "Der Port muss zwischen 1024 und 65535 liegen.";
        }

        if (ApiKey.Length < 32)
        {
            return "Der Schlüssel muss mindestens 32 Zeichen lang sein.";
        }

        return Data.SqlHorizonDatabase.ValidateConnectionString(ConnectionString);
    }
}
