namespace Meadow.Horizon.Hosting;

/// <summary>Was das Tray anzeigt und /api/v1/status meldet. Wird aus mehreren Threads beschrieben.</summary>
public sealed class ServerStatus(TimeProvider time)
{
    private readonly Lock _lock = new();

    public event Action? Changed;

    /// <summary>Adresse, unter der die API lauscht; null, wenn sie nicht laeuft.</summary>
    public string? ListeningOn { get; private set; }

    /// <summary>Warum die API nicht laeuft.</summary>
    public string? ListenError { get; private set; }

    /// <summary>null, solange noch keine Abfrage gelaufen ist.</summary>
    public bool? DatabaseReachable { get; private set; }

    public string? LastError { get; private set; }

    public DateTimeOffset? LastErrorUtc { get; private set; }

    public DateTimeOffset? LastSuccessUtc { get; private set; }

    /// <summary>Letzter Aufruf mit gueltigem Schluessel - zeigt, ob Meadow ueberhaupt ankommt.</summary>
    public DateTimeOffset? LastRequestUtc { get; private set; }

    /// <summary>Adresse des Aufrufers; null, wenn der Aufruf von diesem PC kam.</summary>
    public string? LastRequestFrom { get; private set; }

    public void Listening(string address) => Update(() => (ListeningOn, ListenError) = (address, null));

    public void NotListening(string? error) => Update(() => (ListeningOn, ListenError) = (null, error));

    public void DatabaseSucceeded() => Update(() =>
    {
        DatabaseReachable = true;
        LastSuccessUtc = time.GetUtcNow();
    });

    public void DatabaseFailed(string error) => Update(() =>
    {
        DatabaseReachable = false;
        LastError = error;
        LastErrorUtc = time.GetUtcNow();
    });

    public void RequestReceived(string? from) => Update(() =>
    {
        LastRequestUtc = time.GetUtcNow();
        LastRequestFrom = from;
    });

    private void Update(Action change)
    {
        lock (_lock)
        {
            change();
        }

        Changed?.Invoke();
    }
}
