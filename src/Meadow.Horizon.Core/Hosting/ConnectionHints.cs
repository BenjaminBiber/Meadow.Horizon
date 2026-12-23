using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Meadow.Horizon.Settings;

namespace Meadow.Horizon.Hosting;

/// <summary>Fertige Texte zum Einfuegen, damit niemand Adresse und Schluessel von Hand zusammensetzt.</summary>
public static class ConnectionHints
{
    /// <summary>Zeilen fuer die .env neben Meadows docker-compose.yml.</summary>
    public static string ForMeadow(HorizonSettings settings, string host) =>
        $"HORIZON_URL={BaseUrl(settings, host)}{Environment.NewLine}HORIZON_KEY={settings.ApiKey}{Environment.NewLine}";

    /// <summary>Befehl, der den MCP-Server in Claude Code eintraegt.</summary>
    public static string ForClaude(HorizonSettings settings, string host) =>
        $"claude mcp add --transport http horizon {BaseUrl(settings, host)}/mcp --header \"Authorization: Bearer {settings.ApiKey}\"";

    /// <summary>Adresse dieses PCs im lokalen Netz, solange er freigegeben ist; sonst localhost.</summary>
    public static string Host(HorizonSettings settings) =>
        (settings.AllowLan ? LanAddress()?.ToString() : null) ?? "localhost";

    private static string BaseUrl(HorizonSettings settings, string host) => $"http://{host}:{settings.Port}";

    /// <summary>Der Anschluss mit Gateway ist der ins Hofnetz - nicht der zu den Robotern oder zu einer VM.</summary>
    private static IPAddress? LanAddress() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .Select(n => n.GetIPProperties())
        .Where(p => p.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork
                                                && !g.Address.Equals(IPAddress.Any)))
        .SelectMany(p => p.UnicastAddresses)
        .Select(a => a.Address)
        .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
}
