using Microsoft.Win32;

namespace Meadow.Horizon.App;

/// <summary>Start mit der Windows-Anmeldung, nur fuer diesen Benutzer und ohne Administratorrechte.</summary>
internal static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "Meadow.Horizon";

    private static string Command => $"\"{Program.ExecutablePath}\" {Program.TrayArgument}";

    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is string;
        }
    }

    public static void Set(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled)
        {
            key.SetValue(ValueName, Command);
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }

    /// <summary>Wurde die EXE verschoben, zeigt der Eintrag sonst ins Leere.</summary>
    public static void RepairPath()
    {
        if (IsEnabled)
        {
            Set(true);
        }
    }
}
