using Microsoft.Extensions.Logging;

namespace Meadow.Horizon.Hosting;

/// <summary>Die letzten Warnungen und Fehler fuers Einstellungsfenster. Ausfuehrlich steht alles im Protokoll.</summary>
public sealed class RecentErrors(TimeProvider time) : ILoggerProvider, ILogger
{
    private const int Capacity = 50;

    private readonly Lock _lock = new();
    private readonly Queue<string> _entries = new();
    private string? _lastMessage;

    public event Action? Changed;

    /// <summary>Neueste zuerst.</summary>
    public IReadOnlyList<string> Entries
    {
        get
        {
            lock (_lock)
            {
                return [.. _entries.Reverse()];
            }
        }
    }

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel is >= LogLevel.Warning and < LogLevel.None;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        var message = formatter(state, exception);
        if (exception is not null)
        {
            message += $" ({exception.Message})";
        }

        lock (_lock)
        {
            // Steht Horizon laenger, soll nicht fuenfzigmal dasselbe dastehen.
            if (message == _lastMessage)
            {
                return;
            }

            _lastMessage = message;
            _entries.Enqueue($"{time.GetLocalNow():dd.MM. HH:mm}  {message}");
            if (_entries.Count > Capacity)
            {
                _entries.Dequeue();
            }
        }

        Changed?.Invoke();
    }

    public void Dispose()
    {
    }
}
