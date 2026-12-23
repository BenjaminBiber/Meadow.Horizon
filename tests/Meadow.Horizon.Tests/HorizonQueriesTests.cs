using System.Reflection;
using System.Text.RegularExpressions;
using Meadow.Horizon.Data;

namespace Meadow.Horizon.Tests;

public sealed partial class HorizonQueriesTests
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly FakeDatabase _database = new();
    private readonly HorizonQueries _queries;

    public HorizonQueriesTests() => _queries = new HorizonQueries(_database, new TestTime());

    [Fact]
    public void SQL_enthaelt_nur_SELECT()
    {
        var texts = typeof(SqlTexts).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(f => (f.Name, Sql: (string)f.GetRawConstantValue()!)).ToList();

        Assert.NotEmpty(texts);
        Assert.All(texts, t => Assert.False(Forbidden().IsMatch(t.Sql), $"{t.Name} enthält {Forbidden().Match(t.Sql).Value}"));
        Assert.All(texts.Where(t => t.Name != nameof(SqlTexts.Paging)), t => Assert.StartsWith("SELECT", t.Sql));
    }

    [Fact]
    public async Task Ohne_Zeitraum_gelten_die_letzten_sieben_Tage()
    {
        var page = await _queries.GetDailyMilkAsync(new ListFilter(), Ct);

        Assert.Equal((new DateOnly(2026, 3, 8), new DateOnly(2026, 3, 15)), (page.From, page.To));
        Assert.Equal(new DateTime(2026, 3, 16), _database.LastParameter("until"));
        Assert.Equal(ListFilter.DefaultLimit + 1, _database.LastParameter("take"));
    }

    [Fact]
    public async Task Stammdaten_brauchen_keinen_Zeitraum()
    {
        var page = await _queries.GetDiagnosesAsync(new ListFilter(), Ct);

        Assert.Null(page.From);
        Assert.Null(_database.LastParameter("until"));
    }

    [Fact]
    public async Task Lange_Zeitraeume_nur_fuer_ein_einzelnes_Tier()
    {
        var year = new ListFilter { From = new DateOnly(2025, 3, 15), To = new DateOnly(2026, 3, 15) };

        await Assert.ThrowsAsync<InvalidRequestException>(() => _queries.GetDailyMilkAsync(year, Ct));
        await _queries.GetDailyMilkAsync(year with { AnimalId = 1 }, Ct);
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => _queries.GetDailyMilkAsync(year with { AnimalId = 1, From = new DateOnly(2024, 1, 1) }, Ct));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5001, 0)]
    [InlineData(10, -1)]
    public async Task Unsinnige_Seitenangaben_werden_abgelehnt(int limit, int offset)
    {
        await Assert.ThrowsAsync<InvalidRequestException>(
            () => _queries.GetHeatsAsync(new ListFilter { Limit = limit, Offset = offset }, Ct));
        Assert.Empty(_database.Calls);
    }

    [Fact]
    public async Task Verdrehter_Zeitraum_und_fehlendes_Tier_werden_abgelehnt()
    {
        var reversed = new ListFilter { From = new DateOnly(2026, 3, 2), To = new DateOnly(2026, 3, 1) };

        await Assert.ThrowsAsync<InvalidRequestException>(() => _queries.GetHeatsAsync(reversed, Ct));
        await Assert.ThrowsAsync<InvalidRequestException>(() => _queries.GetDailyMilkAsync(reversed, Ct));
        await Assert.ThrowsAsync<InvalidRequestException>(() => _queries.GetActivityAsync(new ListFilter(), Ct));
        Assert.Empty(_database.Calls);
    }

    [GeneratedRegex(@"\b(INSERT|UPDATE|DELETE|MERGE|EXEC|EXECUTE|INTO|DROP|ALTER|CREATE|TRUNCATE|NOLOCK|DevApiKey|DevConfigs|DevUrl|UsmUser|SytRefreshToken|SytServiceToken)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex Forbidden();
}
