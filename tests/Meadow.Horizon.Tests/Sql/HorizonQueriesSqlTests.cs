using Meadow.Horizon.Data;
using Microsoft.Data.SqlClient;

namespace Meadow.Horizon.Tests.Sql;

public sealed class HorizonQueriesSqlTests : IClassFixture<HorizonFixture>
{
    private readonly HorizonFixture _horizon;

    public HorizonQueriesSqlTests(HorizonFixture fixture)
    {
        Assert.SkipUnless(HorizonFixture.IsAvailable, "HORIZON_TEST_SQL ist nicht gesetzt.");
        _horizon = fixture;
    }

    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private static readonly ListFilter All = new();
    private static readonly ListFilter Berta = new() { AnimalId = 1 };

    private HorizonQueries Queries => _horizon.Queries;

    [Fact]
    public async Task Alle_Tiere_auch_abgegangene_aber_keine_geloeschten()
    {
        var page = await Queries.GetAnimalsAsync(null, null, null, null, Ct);

        Assert.Equal([1, 2, 3], page.Items.Select(a => a.AnimalId));
        var berta = page.Items[0];
        Assert.Equal((123L, "DE 09 11111111", "Hauptstall", "Melkende", "ruhig"),
            (berta.CollarNumber, berta.EarTag, berta.Location, berta.Group, berta.Description));
        Assert.Equal(new DateOnly(2020, 5, 1), berta.BirthDate);
        Assert.Equal(("DE 77", "Testbulle"), (berta.FatherEarTag, berta.Sire));
        Assert.False(berta.IsGone);
        Assert.True(page.Items[2].IsGone);
        Assert.Null(page.Items[1].CollarNumber);
        Assert.Null(page.Items[1].BirthDate);
    }

    [Theory]
    [InlineData("123", 1)]
    [InlineData("0911111111", 1)]
    [InlineData("DE 09 1111", 1)]
    [InlineData("bert", 1)]
    [InlineData("100%", 2)]
    public async Task Suche_trifft_genau_ein_Tier(string search, int expected)
    {
        var page = await Queries.GetAnimalsAsync(null, search, null, null, Ct);

        Assert.Equal(expected, Assert.Single(page.Items).AnimalId);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("'; DROP TABLE HemAnimal; --")]
    public async Task Sonderzeichen_in_der_Suche_sind_nur_Zeichen(string search)
    {
        var page = await Queries.GetAnimalsAsync(null, search, null, null, Ct);

        Assert.DoesNotContain(page.Items, a => a.AnimalId == 1);
    }

    [Fact]
    public async Task Tiere_nach_Bestand_Gruppe_und_Standort()
    {
        Assert.Equal([1, 2], (await Queries.GetAnimalsAsync(true, null, null, null, Ct)).Items.Select(a => a.AnimalId));
        Assert.Equal([3], (await Queries.GetAnimalsAsync(false, null, null, null, Ct)).Items.Select(a => a.AnimalId));
        Assert.Equal([1], (await Queries.GetAnimalsAsync(true, null, 10, null, Ct)).Items.Select(a => a.AnimalId));
        Assert.Equal([2], (await Queries.GetAnimalsAsync(true, null, null, 2, Ct)).Items.Select(a => a.AnimalId));
        Assert.Equal(2, await Queries.CountActiveAnimalsAsync(Ct));
    }

    [Fact]
    public async Task Gruppen_Standorte_und_Abgaenge()
    {
        Assert.Equal([("Melkende", 1), ("Färsen", 1)],
            (await Queries.GetGroupsAsync(Ct)).Select(g => (g.Name, g.ActiveAnimals)));
        Assert.Equal([("Hauptstall", 1), ("Außenstall", 1)],
            (await Queries.GetLocationsAsync(Ct)).Select(l => (l.Name!, l.ActiveAnimals)));
        var transfer = Assert.Single((await Queries.GetTransfersAsync(All, Ct)).Items);
        Assert.Equal(("Abgang", "Schlachtung"), (transfer.Type, transfer.Reason));
    }

    [Fact]
    public async Task Tagesmilch_der_letzten_Woche_ohne_Milchleistungspruefung()
    {
        var page = await Queries.GetDailyMilkAsync(All, Ct);

        Assert.Equal([12.5m, 31.2m, 30.1m], page.Items.Select(m => m.MilkKg));
        Assert.Equal((new DateOnly(2026, 3, 8), new DateOnly(2026, 3, 15)), (page.From, page.To));
        Assert.Equal(new DateOnly(2026, 3, 15), page.Items[0].Date);
    }

    [Fact]
    public async Task Zeitraum_schliesst_beide_Tage_ein()
    {
        var day = new DateOnly(2026, 3, 14);

        var milk = await Queries.GetDailyMilkAsync(All with { From = day, To = day }, Ct);
        Assert.Equal(31.2m, Assert.Single(milk.Items).MilkKg);

        // Kurz vor Mitternacht gehoert noch zum letzten Tag.
        var visits = await Queries.GetRobotVisitsAsync(All with { From = day, To = day.AddDays(1) }, Ct);
        Assert.Equal([3L, 2L, 1L], visits.Items.Select(v => v.VisitId));
    }

    [Fact]
    public async Task Blaettern_liefert_jede_Zeile_genau_einmal()
    {
        var first = await Queries.GetDailyMilkAsync(All with { Limit = 2 }, Ct);
        var second = await Queries.GetDailyMilkAsync(All with { Limit = 2, Offset = 2 }, Ct);

        Assert.True(first.HasMore);
        Assert.Equal(2, first.Count);
        Assert.False(second.HasMore);
        Assert.Equal([12.5m, 31.2m, 30.1m], first.Items.Concat(second.Items).Select(m => m.MilkKg));
    }

    [Fact]
    public async Task Melkungen_mit_Viertelwerten()
    {
        var page = await Queries.GetMilkingsAsync(new ListFilter { AnimalId = 1, DeviceId = 101 }, Ct);

        Assert.Equal([3L, 1L], page.Items.Select(m => m.VisitId));
        var milking = page.Items[1];
        Assert.Equal((10.4m, "Roboter 1", "Erfolgreich", "Tank"),
            (milking.MilkKg!.Value, milking.Device, milking.Result, milking.MilkDestination));
        Assert.Equal((2.6m, 70, 55, true),
            (milking.MilkKgLF!.Value, milking.ConductivityLF!.Value, milking.CellCountLF!.Value, milking.MastitisAlertLF!.Value));
        Assert.Null(milking.MastitisAlertRR);
        Assert.Empty((await Queries.GetMilkingsAsync(new ListFilter { DeviceId = 102 }, Ct)).Items);
    }

    [Fact]
    public async Task Laktationen_kennzeichnen_die_letzte()
    {
        var all = (await Queries.GetLactationsAsync(Berta, false, Ct)).Items;
        Assert.Equal([(2, true), (1, false)], all.Select(l => (l.Number, l.IsLatest)));
        Assert.NotNull(all[0].DaysInMilk);
        Assert.Null(all[1].DaysInMilk);
        Assert.Equal((2100, 30.5m, "Leicht"), (all[0].MilkKg!.Value, all[0].MilkKgPerDay!.Value, all[0].CalvingRemark));

        var latest = (await Queries.GetLactationsAsync(All, true, Ct)).Items;
        Assert.Equal([21, 22], latest.Select(l => l.LactationId));
        // Abgegangene Tiere haben keine Melktage.
        Assert.Null(latest[1].DaysInMilk);
    }

    [Fact]
    public async Task Reproduktion()
    {
        var insemination = Assert.Single((await Queries.GetInseminationsAsync(Berta, Ct)).Items);
        Assert.Equal((1, "KB", "Testbulle"), (insemination.AnimalId, insemination.Type, insemination.Sire));
        var check = Assert.Single((await Queries.GetPregnancyChecksAsync(Berta, Ct)).Items);
        Assert.Equal(("Tragend", 1), (check.Result, check.InseminationId!.Value));
        var heat = Assert.Single((await Queries.GetHeatsAsync(Berta, Ct)).Items);
        Assert.Equal((88, "Aktivität", "Bestätigt"), (heat.ProbabilityPercent!.Value, heat.DetectionMethod, heat.Confirmation));
        Assert.Empty((await Queries.GetHeatsAsync(new ListFilter { AnimalId = 2 }, Ct)).Items);
    }

    [Fact]
    public async Task Gesundheit_eines_Tiers()
    {
        Assert.Equal([40, 35], (await Queries.GetActivityAsync(Berta, Ct)).Items.Select(a => a.Activity!.Value));
        Assert.Equal(480, Assert.Single((await Queries.GetDailyBehaviourAsync(Berta, Ct)).Items).RuminationMinutes);
        Assert.Equal(12, Assert.Single((await Queries.GetSickRiskAsync(Berta, Ct)).Items).SickChance);

        var diagnosis = Assert.Single((await Queries.GetDiagnosesAsync(Berta, Ct)).Items);
        Assert.Equal(("Mastitis", "Euter", true, false), (diagnosis.Disease, diagnosis.Category, diagnosis.LF, diagnosis.RR));
        var medication = Assert.Single((await Queries.GetMedicationsAsync(Berta, Ct)).Items);
        Assert.Equal((10.5m, "ml", "Stunde", 31.5m),
            (medication.Dosage, medication.DosageUnit, medication.IntervalUnit, medication.TotalUsed!.Value));
    }

    [Fact]
    public async Task Aufmerksamkeitsliste_nimmt_den_neuesten_Bericht()
    {
        var flagged = Assert.Single((await Queries.GetHealthAttentionAsync(null, true, Ct)).Items);
        Assert.Equal((1, 12, true, false), (flagged.AnimalId, flagged.SickChance!.Value, flagged.InHeat, flagged.AcuteAttention));
        Assert.Equal(2, (await Queries.GetHealthAttentionAsync(null, false, Ct)).Count);
        Assert.Equal(2, Assert.Single((await Queries.GetHealthAttentionAsync(2, false, Ct)).Items).AnimalId);
    }

    [Fact]
    public async Task Futter_und_Roboter()
    {
        var feed = Assert.Single((await Queries.GetDailyFeedAsync(All, Ct)).Items);
        Assert.Equal(("Kraftfutter", 4800), (feed.Feed, feed.Intake!.Value));

        var device = Assert.Single(await Queries.GetDevicesAsync(Ct));
        Assert.Equal(("Astronaut", "Milking", "OK", new DateTime(2026, 3, 1)),
            (device.Type, device.Category, device.Status, device.LastLinerChange!.Value));

        var performance = Assert.Single((await Queries.GetRobotPerformanceAsync(new ListFilter { DeviceId = 101 }, Ct)).Items);
        Assert.Equal((160, 12.34m), (performance.Milkings!.Value, performance.FreePercent!.Value));

        var messages = (await Queries.GetRobotMessagesAsync(All, Ct)).Items;
        Assert.Equal([(999, null), (500, "Reinigung nötig")], messages.Select(m => (m.Code!.Value, m.Text)));

        Assert.Equal(4.1m, Assert.Single((await Queries.GetTankAnalysesAsync(All, Ct)).Items).FatPercent);

        var refusal = (await Queries.GetRobotVisitsAsync(Berta, Ct)).Items.Single(v => v.Refused);
        Assert.Equal("Zu früh", refusal.RefusalReason);
    }

    [Fact]
    public async Task Ueberblick_fasst_ein_Tier_zusammen()
    {
        var overview = await Queries.GetAnimalOverviewAsync(1, Ct);

        Assert.NotNull(overview);
        Assert.Equal(2, overview.Lactation!.Number);
        Assert.True(overview.Health!.InHeat);
        Assert.Equal((3, 2, 1), (overview.DailyMilk.Count, overview.LastMilkings.Count, overview.LastDiagnoses.Count));
        Assert.Null(await Queries.GetAnimalOverviewAsync(4711, Ct));
    }

    /// <summary>Der wichtigste Test: selbst als sa angemeldet laesst sich ueber diesen Weg nichts schreiben.</summary>
    [Theory]
    [InlineData("UPDATE dbo.HemAnimal SET AniName = 'x'; SELECT 1;")]
    [InlineData("DELETE FROM dbo.HemTransfer; SELECT 1;")]
    [InlineData("CREATE TABLE dbo.Neu (Id int); SELECT 1;")]
    [InlineData("REVERT; UPDATE dbo.HemAnimal SET AniName = 'x'; SELECT 1;")]
    public async Task Schreiben_ist_unmoeglich(string sql)
    {
        await Assert.ThrowsAsync<HorizonUnavailableException>(() => _horizon.Database.QueryAsync<int>(sql, null, Ct));

        Assert.Equal("Berta", (await Queries.GetAnimalAsync(1, Ct))!.Name);
        Assert.Single((await Queries.GetTransfersAsync(All, Ct)).Items);
    }

    [Fact]
    public async Task Ohne_Nur_Lese_Benutzer_wird_nichts_gelesen()
    {
        // tempdb hat den Benutzer nicht - wie eine Horizon-Datenbank, in der er geloescht wurde.
        var settings = _horizon.Settings with
        {
            ConnectionString = new SqlConnectionStringBuilder(_horizon.Settings.ConnectionString) { InitialCatalog = "tempdb" }.ConnectionString,
        };
        var status = new Hosting.ServerStatus(new TestTime());

        var error = await Assert.ThrowsAsync<HorizonUnavailableException>(
            () => new SqlHorizonDatabase(settings, status).QueryAsync<int>("SELECT 1;", null, Ct));

        Assert.Contains("BenchmarkReadOnly", error.Message);
        Assert.False(status.DatabaseReachable);
    }
}
