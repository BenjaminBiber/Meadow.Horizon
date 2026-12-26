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
        Assert.Equal((10.4m, 275), (overview.Current!.LastMilkingKg!.Value, overview.Reproduction!.DaysToCalving!.Value));
        Assert.Equal("Klaue ansehen", Assert.Single(overview.OpenReminders).Text);
        Assert.Null(await Queries.GetAnimalOverviewAsync(4711, Ct));
    }

    [Fact]
    public async Task Herde_Stand_Verlauf_und_Notizen()
    {
        var animal = await Queries.GetAnimalAsync(1, Ct);
        Assert.Equal("Holstein 75 %, Jersey 25 %", animal!.Breed);
        Assert.Equal(("Boxenlaufstall", true), ((await Queries.GetLocationsAsync(Ct))[0].Barn, (await Queries.GetLocationsAsync(Ct))[0].IsActive));

        var current = Assert.Single((await Queries.GetCurrentStatesAsync(All, Ct)).Items);
        Assert.Equal((true, 10.4m, 12.5m, 1),
            (current.LastVisitRefused!.Value, current.LastMilkingKg!.Value, current.MilkKg!.Value, current.RefusalsSinceMilking!.Value));

        // Der Zeitraum trifft auch Aufenthalte, die vorher begonnen haben.
        var stays = await Queries.GetLocationHistoryAsync(Berta with { From = new DateOnly(2026, 3, 1), To = new DateOnly(2026, 3, 2) }, Ct);
        Assert.Equal("Hauptstall", Assert.Single(stays.Items).Location);

        var score = Assert.Single((await Queries.GetScoresAsync(Berta, Ct)).Items);
        Assert.Equal((3.25m, "Tierärztin"), (score.BodyCondition!.Value, score.Person));
        Assert.Equal(["Klaue ansehen", "Erledigt"], (await Queries.GetRemindersAsync(Berta, Ct)).Items.Select(r => r.Text));
        Assert.False((await Queries.GetAnimalSettingsAsync(Berta, Ct)).Items[0].MilksRR);
    }

    [Fact]
    public async Task Persoenliche_und_geloeschte_Notizen_bleiben_verborgen()
    {
        Assert.Equal("Schlägt beim Melken", Assert.Single((await Queries.GetNotesAsync(All, Ct)).Items).Text);
    }

    [Fact]
    public async Task Zahlen_der_Herde_und_des_Systems()
    {
        var days = (await Queries.GetHerdDaysAsync(All, Ct)).Items;
        Assert.Equal([("Herde", false, 1850.5m), ("Melkende", true, 1700m)], days.Select(d => (d.Name!, d.IsGroup!.Value, d.MilkKg!.Value)));
        Assert.Equal(60, Assert.Single((await Queries.GetLocationDaysAsync(All, Ct)).Items).Cows);
        Assert.Equal("Melkungen je Kuh", Assert.Single((await Queries.GetKpisAsync(All, Ct)).Items).Kpi);
        Assert.Equal(new DateTime(2026, 3, 14, 7, 0, 0), Assert.Single(await Queries.GetFarmTasksAsync(Ct)).LastCompletedAt);

        var system = await Queries.GetSystemInfoAsync(Ct);
        Assert.Equal(("Testhof", "2.0", new DateTime(2026, 3, 14, 2, 0, 0), true),
            (system.Farm, system.HorizonVersion, system.LastBackupAt!.Value, system.LastDatabaseCheckOk!.Value));
    }

    [Fact]
    public async Task Melkung_je_Viertel_hat_vier_Zeilen()
    {
        var quarters = (await Queries.GetMilkingQuartersAsync(Berta, Ct)).Items;

        Assert.Equal(8, quarters.Count);
        var first = quarters.Where(q => q.VisitId == 1).ToList();
        Assert.Equal(["LF", "LR", "RF", "RR"], first.Select(q => q.Quarter));
        Assert.Equal((2.6m, "Fertig gemolken", 70), (first[0].MilkKg!.Value, first[0].TakeOffReason, first[0].Conductivity!.Value));
        Assert.Equal((2.2m, "Blut"), (first[3].MilkKg!.Value, first[3].Color));
    }

    [Fact]
    public async Task Milchleistungspruefung_und_Separation()
    {
        var official = await Queries.GetOfficialMilkAsync(All, Ct);
        Assert.Equal(29.0m, Assert.Single(official.Items).MilkKg);
        Assert.Equal(new DateOnly(2025, 12, 15), official.From);

        var separation = Assert.Single((await Queries.GetSeparationsAsync(All, Ct)).Items);
        Assert.Equal(("Behandlung", true), (separation.Type, separation.IsCurrent));
    }

    [Fact]
    public async Task Fuetterung_im_Einzelnen()
    {
        Assert.Equal([1200, 1400], (await Queries.GetFeedVisitsAsync(Berta, Ct)).Items.Select(v => v.Intake!.Value));
        Assert.Equal("Kraftfutter", Assert.Single(await Queries.GetFeedsAsync(Ct)).Name);
        Assert.Equal([0.29m, 0.31m], (await Queries.GetFeedPricesAsync(All, Ct)).Items.Select(p => p.Price!.Value));
        Assert.Equal([("main", 2.5m), ("main", 6m), ("additional", null)],
            (await Queries.GetFeedTableAsync(Ct)).Select(r => (r.Kind!, r.Amount)));
        var target = Assert.Single((await Queries.GetFeedTargetsAsync(All, Ct)).Items);
        Assert.Equal((5.5m, 6m), (target.CalculatedAmount!.Value, target.FixedAmount!.Value));
        Assert.Equal(250000, Assert.Single((await Queries.GetLocationFeedAsync(All, Ct)).Items).Amount);
        Assert.Equal(6.5m, Assert.Single((await Queries.GetFeedAdviceAsync(All, Ct)).Items).OptimalConcentrate);
    }

    [Fact]
    public async Task Stand_der_Reproduktion_und_Traechtigkeitsrate()
    {
        var states = (await Queries.GetReproductionStatesAsync(All, Ct)).Items;
        Assert.Equal([1, 2], states.Select(s => s.AnimalId));
        Assert.Equal((new DateOnly(2026, 12, 15), "Tragend", 68),
            (states[0].ExpectedCalving!.Value, states[0].PregnancyResult, states[0].DaysToFirstInsemination!.Value));
        Assert.Null(states[1].ExpectedCalving);

        var rate = Assert.Single((await Queries.GetPregnancyRatesAsync(All, Ct)).Items);
        Assert.Equal((3, 2, 1), (rate.Eligible, rate.Inseminated, rate.Pregnant));
        Assert.Equal(1, Assert.Single(await Queries.GetSiresAsync(Ct)).Inseminations);
    }

    [Fact]
    public async Task Euter_Wiederkauen_und_Behandlungen()
    {
        // Abgegangene Tiere stehen nicht mehr auf der Liste.
        Assert.Equal(1, Assert.Single((await Queries.GetUdderHealthAsync(null, true, Ct)).Items).AnimalId);
        Assert.Equal(2, (await Queries.GetUdderHealthAsync(null, false, Ct)).Count);
        Assert.Equal(55, Assert.Single((await Queries.GetRuminationAsync(Berta, Ct)).Items).TimeBetweenBolus);
        Assert.Equal(500, Assert.Single((await Queries.GetRollingBehaviourAsync(Berta, Ct)).Items).RuminationMinutes);
        var treatment = Assert.Single((await Queries.GetTreatmentsAsync(Berta, Ct)).Items);
        Assert.Equal(("Mastitis", "Medikament", true), (treatment.Disease, treatment.Type, treatment.IsDone));
        Assert.Equal("Testmittel", Assert.Single(await Queries.GetMedicinesAsync(Ct)).Name);
        Assert.Equal(1, Assert.Single(await Queries.GetDiseasesAsync(Ct)).Diagnoses);
        Assert.Equal(("Testmittel", "ml"),
            (Assert.Single(await Queries.GetTreatmentPlansAsync(Ct)).Medicine, (await Queries.GetTreatmentPlansAsync(Ct))[0].DosageUnit));
        Assert.Equal(12, Assert.Single(await Queries.GetSickIncidencesAsync(Ct)).Last90Days);
    }

    [Fact]
    public async Task Technik_der_Roboter()
    {
        var task = Assert.Single((await Queries.GetRoutingTasksAsync(Berta, Ct)).Items);
        Assert.Equal(("Klauenpflege", "Selektion", "08:00"), (task.Name, task.Area, task.DailyFrom));
        var downtime = Assert.Single((await Queries.GetDowntimesAsync(new ListFilter { DeviceId = 101 }, Ct)).Items);
        Assert.Equal((25, "Reinigung nötig"), (downtime.Duration, downtime.Message));
        Assert.Empty((await Queries.GetDowntimesAsync(new ListFilter { DeviceId = 102 }, Ct)).Items);
        Assert.Equal(21000, Assert.Single((await Queries.GetRunningHoursAsync(All, Ct)).Items).RunningHours);
        Assert.Equal("LF", Assert.Single((await Queries.GetSensorChangesAsync(All, Ct)).Items).Quarter);
        Assert.Equal(1.02m, Assert.Single((await Queries.GetCalibrationsAsync(All, Ct)).Items).Fat);
        Assert.Equal("999888", Assert.Single(await Queries.GetUnknownTagsAsync(Ct)).ResponderNumber);

        // Der Meldungstext kommt in der Sprache des Hofs, nicht in der ersten besten.
        Assert.Equal("Reinigung erforderlich", (await Queries.GetRobotMessagesAsync(All, Ct)).Items.Single(m => m.Code == 500).LocalText);
        Assert.Equal(3600, (await Queries.GetRobotPerformanceAsync(All, Ct)).Items[0].TimeCleaning);
        Assert.Equal(2, (await Queries.GetRobotVisitsAsync(Berta, Ct)).Items.Single(v => v.VisitId == 1).RoutedTo);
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
