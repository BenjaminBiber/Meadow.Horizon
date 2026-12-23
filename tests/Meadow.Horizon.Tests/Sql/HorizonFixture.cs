using Meadow.Horizon.Data;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Microsoft.Data.SqlClient;

namespace Meadow.Horizon.Tests.Sql;

/// <summary>
/// Legt je Testlauf eine frische Datenbank mit Horizons Tabellen an. Braucht HORIZON_TEST_SQL,
/// etwa "Server=(localdb)\MSSQLLocalDB;Integrated Security=true". Nie auf den Horizon-PC zeigen lassen.
/// </summary>
public sealed class HorizonFixture : IAsyncLifetime
{
    private static readonly string? Server = Environment.GetEnvironmentVariable("HORIZON_TEST_SQL");

    public static bool IsAvailable => !string.IsNullOrWhiteSpace(Server);

    private readonly string _name = $"HorizonTest_{Guid.NewGuid():N}";

    public ServerStatus Status { get; } = new(new TestTime());

    internal HorizonSettings Settings { get; private set; } = new();

    public IHorizonDatabase Database { get; private set; } = null!;

    public HorizonQueries Queries { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        if (!IsAvailable)
        {
            return;
        }

        await ExecuteAsync("master", $"CREATE DATABASE {_name};");
        await ExecuteAsync(_name, Read("schema.sql"));
        await ExecuteAsync(_name, Read("seed.sql"));

        Settings = new HorizonSettings { ConnectionString = ConnectionString(_name), ApiKey = HorizonSettings.NewApiKey() };
        Database = new SqlHorizonDatabase(Settings, Status);
        Queries = new HorizonQueries(Database, new TestTime());
    }

    public async ValueTask DisposeAsync()
    {
        if (IsAvailable)
        {
            await ExecuteAsync("master",
                $"IF DB_ID('{_name}') IS NOT NULL BEGIN ALTER DATABASE {_name} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE {_name}; END");
        }
    }

    private static string ConnectionString(string database) => new SqlConnectionStringBuilder(Server)
    {
        InitialCatalog = database, Pooling = false, TrustServerCertificate = true,
    }.ConnectionString;

    private static async Task ExecuteAsync(string database, string sql)
    {
        await using var connection = new SqlConnection(ConnectionString(database));
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string Read(string name)
    {
        using var stream = typeof(HorizonFixture).Assembly.GetManifestResourceStream(name)!;
        return new StreamReader(stream).ReadToEnd();
    }
}
