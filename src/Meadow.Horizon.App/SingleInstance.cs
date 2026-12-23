namespace Meadow.Horizon.App;

/// <summary>
/// Hoechstens eine Instanz je Windows-Anmeldung. Ein zweiter Start holt nur das Fenster der
/// ersten nach vorne.
/// </summary>
internal sealed class SingleInstance : IDisposable
{
    private const string MutexName = @"Local\Meadow.Horizon";
    private const string ShowName = @"Local\Meadow.Horizon.Show";
    private const string ReadyName = @"Local\Meadow.Horizon.Ready";

    private readonly EventWaitHandle _show = new(false, EventResetMode.AutoReset, ShowName);
    private Mutex? _mutex;
    private RegisteredWaitHandle? _registration;

    private SingleInstance(Mutex mutex) => _mutex = mutex;

    public static SingleInstance? TryAcquire(TimeSpan patience)
    {
        var deadline = Environment.TickCount64 + (long)patience.TotalMilliseconds;
        while (true)
        {
            // Es zaehlt nur, ob es den Mutex schon gibt. So ist egal, welcher Thread ihn freigibt.
            var mutex = new Mutex(false, MutexName, out var isNew);
            if (isNew)
            {
                return new SingleInstance(mutex);
            }

            mutex.Dispose();
            if (Environment.TickCount64 >= deadline)
            {
                return null;
            }

            Thread.Sleep(200);
        }
    }

    public static void ShowExisting()
    {
        if (EventWaitHandle.TryOpenExisting(ShowName, out var show))
        {
            using (show)
            {
                show.Set();
            }
        }
    }

    public void OnShowRequested(Action callback) => _registration = ThreadPool.RegisterWaitForSingleObject(
        _show, (_, _) => callback(), null, Timeout.Infinite, executeOnlyOnce: false);

    /// <summary>Macht fuer die neue EXE Platz; <see cref="Reacquire"/> nimmt ihn zurueck.</summary>
    public void Release()
    {
        _mutex?.Dispose();
        _mutex = null;
    }

    public void Reacquire() => _mutex ??= new Mutex(false, MutexName);

    /// <summary>Damit meldet die neue EXE der alten, dass sie laeuft.</summary>
    public static EventWaitHandle CreateReadySignal() => new(false, EventResetMode.ManualReset, ReadyName);

    public static void SignalReady()
    {
        if (EventWaitHandle.TryOpenExisting(ReadyName, out var ready))
        {
            using (ready)
            {
                ready.Set();
            }
        }
    }

    public void Dispose()
    {
        _registration?.Unregister(null);
        _show.Dispose();
        Release();
    }
}
