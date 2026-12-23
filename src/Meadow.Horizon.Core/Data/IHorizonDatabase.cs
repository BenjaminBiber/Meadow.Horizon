namespace Meadow.Horizon.Data;

/// <summary>Der einzige Weg zur Horizon-Datenbank. Kann nur lesen.</summary>
public interface IHorizonDatabase
{
    Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters, CancellationToken cancellationToken);
}

/// <summary>Horizon ist nicht lesbar. Die Meldung ist fuer Menschen gedacht und geht an den Aufrufer.</summary>
public sealed class HorizonUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
