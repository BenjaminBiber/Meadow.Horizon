namespace Meadow.Horizon.Updates;

/// <summary>
/// Tauscht die laufende EXE aus. Windows erlaubt es, eine laufende EXE umzubenennen, aber
/// nicht, sie zu ueberschreiben: deshalb weicht die alte nach *.old und wird beim naechsten
/// Start geloescht.
/// </summary>
public static class ExecutableSwap
{
    public static string DownloadPath(string executable) => executable + ".new";

    public static string BackupPath(string executable) => executable + ".old";

    /// <summary>Danach liegt die neue EXE am alten Platz. Schlaegt es fehl, steht alles wie vorher.</summary>
    public static void Apply(string executable)
    {
        var backup = BackupPath(executable);
        try
        {
            File.Delete(backup);
            File.Move(executable, backup);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new UpdateException($"Die EXE lässt sich hier nicht austauschen: {ex.Message}", ex);
        }

        try
        {
            File.Move(DownloadPath(executable), executable);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            File.Move(backup, executable);
            throw new UpdateException($"Die neue EXE ließ sich nicht einsetzen: {ex.Message}", ex);
        }
    }

    /// <summary>Zurueck zur alten EXE, wenn die neue nicht startet.</summary>
    public static void Rollback(string executable) =>
        File.Move(BackupPath(executable), executable, overwrite: true);

    /// <summary>Raeumt beim Start weg, was ein frueheres Update liegen liess.</summary>
    public static void CleanUp(string executable)
    {
        foreach (var leftover in new[] { BackupPath(executable), DownloadPath(executable) })
        {
            try
            {
                File.Delete(leftover);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Die alte Instanz beendet sich vielleicht noch; beim naechsten Start klappt es.
            }
        }
    }
}
