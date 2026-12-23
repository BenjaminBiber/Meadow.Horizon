using Meadow.Horizon.Data;

namespace Meadow.Horizon.Tests;

/// <summary>Merkt sich die Abfragen und antwortet mit vorbereiteten Zeilen.</summary>
internal sealed class FakeDatabase : IHorizonDatabase
{
    private readonly Dictionary<Type, object> _rows = [];

    public List<(string Sql, object? Parameters)> Calls { get; } = [];

    public Exception? Error { get; set; }

    public void Returns<T>(params T[] rows) => _rows[typeof(T)] = rows;

    public object? LastParameter(string name) => 
        Calls[^1].Parameters!.GetType().GetProperty(name)!.GetValue(Calls[^1].Parameters);

    public Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters, CancellationToken cancellationToken)
    {
        lock (Calls)
        {
            Calls.Add((sql, parameters));
        }

        return Error is { } error
            ? Task.FromException<IReadOnlyList<T>>(error)
            : Task.FromResult<IReadOnlyList<T>>(_rows.TryGetValue(typeof(T), out var rows) ? (T[])rows : []);
    }
}
