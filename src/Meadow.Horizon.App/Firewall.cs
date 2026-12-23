using System.ComponentModel;
using System.Diagnostics;

namespace Meadow.Horizon.App;

/// <summary>Oeffnet den Port in der Windows-Firewall, und zwar nur fuer das eigene Netz.</summary>
internal static class Firewall
{
    private const string RuleName = "Meadow.Horizon";
    private const int CancelledByUser = 1223;

    /// <summary>Fragt nach Administratorrechten. false, wenn abgelehnt oder fehlgeschlagen.</summary>
    public static async Task<bool> RequestAsync(int port)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(Program.ExecutablePath, [Program.FirewallArgument, port.ToString()])
            {
                UseShellExecute = true, Verb = "runas",
            });
            if (process is null)
            {
                return false;
            }

            await process.WaitForExitAsync();
            return process.ExitCode == 0;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == CancelledByUser)
        {
            return false;
        }
    }

    /// <summary>Laeuft mit Administratorrechten im Zweitstart.</summary>
    public static int Apply(int port)
    {
        // Wer die Windows-Nachfrage einmal weggeklickt hat, hat eine Sperr-Regel fuer das Programm.
        // Sperren schlaegt Erlauben, deshalb kommen erst alle alten Regeln weg.
        Run("delete", "rule", "name=all", "dir=in", $"program={Program.ExecutablePath}");
        Run("delete", "rule", $"name={RuleName}");
        return Run("add", "rule", $"name={RuleName}", "dir=in", "action=allow", "protocol=TCP", $"localport={port}",
            "remoteip=localsubnet", $"program={Program.ExecutablePath}", "profile=any");
    }

    private static int Run(params string[] arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(
            Path.Combine(Environment.SystemDirectory, "netsh.exe"), ["advfirewall", "firewall", .. arguments])
        {
            CreateNoWindow = true, UseShellExecute = false,
        })!;
        process.WaitForExit();
        return process.ExitCode;
    }
}
