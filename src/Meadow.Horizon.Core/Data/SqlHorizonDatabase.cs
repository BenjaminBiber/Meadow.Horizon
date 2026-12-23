using System.Data.Common;
using Dapper;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Microsoft.Data.SqlClient;

namespace Meadow.Horizon.Data;

/// <summary>
/// Liest aus der Horizon-Datenbank. Zwei Dinge sind hier nicht verhandelbar:
///
/// 1. Nie schreiben. Jeder lokale Windows-Benutzer ist auf diesem Server db_owner (guest).
///    Jede Verbindung wechselt deshalb als ERSTES und ohne Rueckweg auf den
///    Nur-Lese-Benutzer und prueft, ob das gegriffen hat.
/// 2. Horizon nicht ausbremsen. Daran haengen die Melkroboter: hoechstens zwei Abfragen
///    gleichzeitig, ein Kern je Abfrage, kurze Sperr-Wartezeit, und bei einem Deadlock
///    gibt immer diese Seite nach.
/// </summary>
public sealed class SqlHorizonDatabase(HorizonSettings settings, ServerStatus status) : IHorizonDatabase
{
    public const string ReadOnlyUser = "BenchmarkReadOnly";

    private const int MaxConcurrentQueries = 2;

    private readonly SemaphoreSlim _gate = new(MaxConcurrentQueries, MaxConcurrentQueries);

    static SqlHorizonDatabase() => DateOnlyHandler.Register();

    /// <summary>Fehlermeldung oder null.</summary>
    public static string? ValidateConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return "Die Datenbankverbindung ist nicht eingetragen.";
        }

        try
        {
            return new SqlConnectionStringBuilder(connectionString).Pooling
                ? "Die Datenbankverbindung muss 'Pooling=false' enthalten."
                : null;
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or KeyNotFoundException)
        {
            return $"Die Datenbankverbindung ist ungültig: {ex.Message}";
        }
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string sql, object? parameters, CancellationToken cancellationToken)
    {
        if (ValidateConnectionString(settings.ConnectionString) is { } invalid)
        {
            throw Failed(invalid, null);
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            await using var connection = new SqlConnection(settings.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await SwitchToReadOnlyUserAsync(connection, cancellationToken);

            var rows = await connection.QueryAsync<T>(new CommandDefinition(
                sql, parameters, commandTimeout: settings.CommandTimeoutSeconds, cancellationToken: cancellationToken));

            status.DatabaseSucceeded();
            return rows.AsList();
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            // SqlClient meldet einen Abbruch als SqlException, nicht als OperationCanceledException.
            throw new OperationCanceledException(cancellationToken);
        }
        catch (DbException ex)
        {
            throw Failed(Describe(ex), ex);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task SwitchToReadOnlyUserAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"EXECUTE AS USER = '{ReadOnlyUser}' WITH NO REVERT;";
        await command.ExecuteNonQueryAsync(cancellationToken);

        command.CommandText = "SELECT USER_NAME();";
        var user = (string?)await command.ExecuteScalarAsync(cancellationToken);
        if (!string.Equals(user, ReadOnlyUser, StringComparison.OrdinalIgnoreCase))
        {
            throw Failed(
                $"Die Nur-Lese-Absicherung greift nicht (angemeldet als '{user}'). Es wurde nichts gelesen.", null);
        }

        command.CommandText = "SET DEADLOCK_PRIORITY LOW; SET LOCK_TIMEOUT 5000;";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private HorizonUnavailableException Failed(string message, Exception? inner)
    {
        status.DatabaseFailed(message);
        return new HorizonUnavailableException(message, inner);
    }

    private static string Describe(DbException exception) => (exception as SqlException)?.Number switch
    {
        // Nach einem Horizon-Update koennen Tabellen oder Spalten anders heissen.
        207 or 208 => $"Das Horizon-Schema passt nicht zu dieser Version: {exception.Message}",
        1222 => "Horizon sperrt die Daten gerade. Bitte gleich noch einmal versuchen.",
        -2 => "Horizon hat nicht rechtzeitig geantwortet.",
        15517 => $"Der Nur-Lese-Benutzer {ReadOnlyUser} fehlt in der Horizon-Datenbank.",
        _ => $"Horizon ist nicht erreichbar: {exception.Message}",
    };
}
