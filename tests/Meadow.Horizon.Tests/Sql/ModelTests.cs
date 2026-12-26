using System.Data.Common;
using System.Reflection;
using Dapper;
using Meadow.Horizon.Data;
using Microsoft.Data.SqlClient;

namespace Meadow.Horizon.Tests.Sql;

/// <summary>
/// Dapper laesst eine Spalte ohne passende Eigenschaft stillschweigend weg. Hier faellt das auf:
/// jede Abfrage laeuft einmal, und ihre Spalten muessen genau zum Modell passen.
/// </summary>
public sealed class ModelTests : IClassFixture<HorizonFixture>
{
    private readonly HorizonFixture _horizon;

    public ModelTests(HorizonFixture fixture)
    {
        Assert.SkipUnless(HorizonFixture.IsAvailable, "HORIZON_TEST_SQL ist nicht gesetzt.");
        _horizon = fixture;
    }

    [Fact]
    public async Task Jede_Spalte_hat_ihre_Eigenschaft_und_umgekehrt()
    {
        var database = new CheckingDatabase(_horizon);
        var queries = new HorizonQueries(database, new TestTime());
        var methods = typeof(HorizonQueries).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.Name.StartsWith("Get", StringComparison.Ordinal));

        foreach (var method in methods)
        {
            await (Task)method.Invoke(queries, method.GetParameters().Select(Argument).ToArray())!;
        }

        Assert.True(database.Problems.Count == 0, string.Join(Environment.NewLine, database.Problems.Distinct()));
        var texts = typeof(SqlTexts).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.Name is not (nameof(SqlTexts.Paging) or nameof(SqlTexts.CountActiveAnimals)));
        Assert.All(texts, t => Assert.Contains(database.Sql, s => s.StartsWith((string)t.GetRawConstantValue()!, StringComparison.Ordinal)));
    }

    private static object? Argument(ParameterInfo parameter) => parameter.ParameterType switch
    {
        var t when t == typeof(ListFilter) => new ListFilter { AnimalId = 1 },
        var t when t == typeof(CancellationToken) => TestContext.Current.CancellationToken,
        var t when t == typeof(int) => 1,
        var t when t == typeof(bool) => false,
        _ => null,
    };

    private sealed class CheckingDatabase(HorizonFixture horizon) : IHorizonDatabase
    {
        public List<string> Problems { get; } = [];

        public List<string> Sql { get; } = [];

        public async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters, CancellationToken cancellationToken)
        {
            Sql.Add(sql);
            await using (var connection = new SqlConnection(horizon.Settings.ConnectionString))
            {
                await using var reader = await connection.ExecuteReaderAsync(sql, parameters);
                Check(typeof(T), await reader.GetColumnSchemaAsync(cancellationToken));
            }

            return await horizon.Database.QueryAsync<T>(sql, parameters, cancellationToken);
        }

        private void Check(Type model, IReadOnlyList<DbColumn> columns)
        {
            var properties = model.GetProperties().ToDictionary(p => p.Name);
            Problems.AddRange(columns.GroupBy(c => c.ColumnName).Where(g => g.Count() > 1).Select(g => $"{model.Name}.{g.Key}: doppelt"));
            Problems.AddRange(properties.Keys.Except(columns.Select(c => c.ColumnName)).Select(n => $"{model.Name}.{n}: keine Spalte"));
            foreach (var column in columns)
            {
                if (!properties.TryGetValue(column.ColumnName, out var property))
                {
                    Problems.Add($"{model.Name}.{column.ColumnName}: keine Eigenschaft");
                    continue;
                }

                var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                if (!Fits(column.DataType!, type))
                {
                    Problems.Add($"{model.Name}.{column.ColumnName}: {column.DataType!.Name} passt nicht in {type.Name}");
                }
            }
        }

        private static bool Fits(Type column, Type property) =>
            column == property
            || (column == typeof(DateTime) && property == typeof(DateOnly))
            || ((column == typeof(short) || column == typeof(byte)) && property == typeof(int));
    }
}
