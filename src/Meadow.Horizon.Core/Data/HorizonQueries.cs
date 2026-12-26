namespace Meadow.Horizon.Data;

/// <summary>
/// Alle Abfragen auf Horizon. API und MCP benutzen dieselben Methoden.
///
/// Zwei Sorten Tabellen: Stammdaten (wenige tausend Zeilen) duerfen ohne Zeitraum
/// gelesen werden. Ereignisse und Tageswerte (bis 5 Mio. Zeilen) bekommen immer einen
/// Zeitraum und filtern nur ueber Spalten, auf denen ein Index liegt.
/// </summary>
public sealed class HorizonQueries(IHorizonDatabase database, TimeProvider time)
{
    /// <summary>Laengster Zeitraum fuer die ganze Herde bzw. fuer ein einzelnes Tier oder Geraet.</summary>
    public const int MaxDaysHerd = 31;
    public const int MaxDaysSingle = 366;

    private DateOnly Today => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    /// <summary>Kleinste sinnvolle Abfrage: prueft die Verbindung samt Nur-Lese-Benutzer und Schema.</summary>
    public async Task<int> CountActiveAnimalsAsync(CancellationToken cancellationToken) =>
        (await database.QueryAsync<int>(SqlTexts.CountActiveAnimals, null, cancellationToken))[0];

    // ---------- Tiere ----------

    /// <summary>Alle passenden Tiere in einer Antwort, ohne Seiten: es sind unter zweitausend.</summary>
    public async Task<Page<Animal>> GetAnimalsAsync(
        bool? active, string? search, int? groupId, int? locationId, CancellationToken cancellationToken)
    {
        var text = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var items = await database.QueryAsync<Animal>(
            SqlTexts.Animals + """

              AND (@active IS NULL OR a.AniActive = @active)
              AND (@groupId IS NULL OR a.AniGroId = @groupId)
              AND (@locationId IS NULL OR a.AniLocId = @locationId)
              AND (@text IS NULL
                   OR a.AniUserNumber = @number
                   OR REPLACE(a.AniLifeNumber, ' ', '') LIKE @compact ESCAPE '\'
                   OR a.AniName LIKE @like ESCAPE '\')
            ORDER BY a.AniId
            OPTION (RECOMPILE, MAXDOP 1);
            """,
            new
            {
                active,
                groupId,
                locationId,
                text,
                number = long.TryParse(text, out var number) ? number : (long?)null,
                compact = $"%{EscapeLike(text?.Replace(" ", ""))}%",
                like = $"%{EscapeLike(text)}%",
            },
            cancellationToken);

        return new Page<Animal>(items, items.Count, false, null, null);
    }

    public async Task<Animal?> GetAnimalAsync(int animalId, CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync<Animal>(
            SqlTexts.Animals + " AND a.AniId = @animalId;", new { animalId }, cancellationToken);
        return items.Count == 0 ? null : items[0];
    }

    public async Task<AnimalOverview?> GetAnimalOverviewAsync(int animalId, CancellationToken cancellationToken)
    {
        var animal = await GetAnimalAsync(animalId, cancellationToken);
        if (animal is null)
        {
            return null;
        }

        var one = new ListFilter { AnimalId = animalId };
        var lactations = await GetLactationsAsync(one with { Limit = 1 }, true, cancellationToken);
        var health = await GetHealthAttentionAsync(animalId, false, cancellationToken);
        var milk = await GetDailyMilkAsync(one with { From = Today.AddDays(-7) }, cancellationToken);
        var milkings = await GetMilkingsAsync(one with { From = Today.AddDays(-7), Limit = 5 }, cancellationToken);
        var diagnoses = await GetDiagnosesAsync(one with { Limit = 5 }, cancellationToken);
        var current = await GetCurrentStatesAsync(one, cancellationToken);
        var reproduction = await GetReproductionStatesAsync(one, cancellationToken);
        var reminders = await GetRemindersAsync(one, cancellationToken);

        return new AnimalOverview(
            animal, lactations.Items.FirstOrDefault(), health.Items.FirstOrDefault(),
            milk.Items, milkings.Items, diagnoses.Items,
            current.Items.FirstOrDefault(), reproduction.Items.FirstOrDefault(),
            reminders.Items.Where(r => r.IsDone is not true).ToList());
    }

    public Task<IReadOnlyList<AnimalGroup>> GetGroupsAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<AnimalGroup>(SqlTexts.Groups, null, cancellationToken);

    public Task<IReadOnlyList<BarnLocation>> GetLocationsAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<BarnLocation>(SqlTexts.Locations, null, cancellationToken);

    public Task<Page<Transfer>> GetTransfersAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Transfer>(SqlTexts.Transfers, filter, cancellationToken);

    public Task<Page<CurrentState>> GetCurrentStatesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<CurrentState>(SqlTexts.CurrentStates, filter, cancellationToken);

    public Task<Page<LocationStay>> GetLocationHistoryAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<LocationStay>(SqlTexts.LocationHistory, filter, cancellationToken);

    public Task<Page<Score>> GetScoresAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Score>(SqlTexts.Scores, filter, cancellationToken);

    public Task<Page<Reminder>> GetRemindersAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Reminder>(SqlTexts.Reminders, filter, cancellationToken);

    public Task<Page<AnimalNote>> GetNotesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<AnimalNote>(SqlTexts.Notes, filter, cancellationToken);

    public Task<Page<AnimalSettings>> GetAnimalSettingsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<AnimalSettings>(SqlTexts.AnimalSettings, filter, cancellationToken);

    public Task<Page<HerdDay>> GetHerdDaysAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<HerdDay>(SqlTexts.HerdDays, filter, true, cancellationToken);

    public Task<Page<LocationDay>> GetLocationDaysAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<LocationDay>(SqlTexts.LocationDays, filter, true, cancellationToken);

    public Task<Page<KpiValue>> GetKpisAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<KpiValue>(SqlTexts.Kpis, filter, true, cancellationToken);

    public Task<IReadOnlyList<FarmTask>> GetFarmTasksAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<FarmTask>(SqlTexts.FarmTasks, null, cancellationToken);

    public async Task<SystemInfo> GetSystemInfoAsync(CancellationToken cancellationToken) =>
        (await database.QueryAsync<SystemInfo>(SqlTexts.SystemInfo, null, cancellationToken)).FirstOrDefault() ?? new SystemInfo();

    // ---------- Milch ----------

    public Task<Page<DailyMilk>> GetDailyMilkAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<DailyMilk>(SqlTexts.DailyMilk, filter, filter.AnimalId is not null, cancellationToken);

    public Task<Page<Milking>> GetMilkingsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<Milking>(SqlTexts.Milkings, filter, filter.AnimalId is not null, cancellationToken);

    public Task<Page<MilkingQuarter>> GetMilkingQuartersAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<MilkingQuarter>(SqlTexts.MilkingQuarters, filter, filter.AnimalId is not null, cancellationToken);

    /// <summary>Die Pruefung kommt nur etwa einmal im Monat, eine Woche waere meist leer.</summary>
    public Task<Page<OfficialMilk>> GetOfficialMilkAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<OfficialMilk>(SqlTexts.OfficialMilk, filter, true, cancellationToken, defaultDays: 90);

    public Task<Page<MilkSeparation>> GetSeparationsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<MilkSeparation>(SqlTexts.Separations, filter, cancellationToken);

    // ---------- Reproduktion ----------

    public Task<Page<Lactation>> GetLactationsAsync(
        ListFilter filter, bool latestOnly, CancellationToken cancellationToken) =>
        MasterAsync<Lactation>(SqlTexts.Lactations, filter, cancellationToken, latestOnly);

    public Task<Page<Insemination>> GetInseminationsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Insemination>(SqlTexts.Inseminations, filter, cancellationToken);

    public Task<Page<PregnancyCheck>> GetPregnancyChecksAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<PregnancyCheck>(SqlTexts.PregnancyChecks, filter, cancellationToken);

    public Task<Page<Heat>> GetHeatsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Heat>(SqlTexts.Heats, filter, cancellationToken);

    public Task<Page<ReproductionState>> GetReproductionStatesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<ReproductionState>(SqlTexts.ReproductionStates, filter, cancellationToken);

    public Task<Page<PregnancyRate>> GetPregnancyRatesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<PregnancyRate>(SqlTexts.PregnancyRates, filter, cancellationToken);

    public Task<IReadOnlyList<Sire>> GetSiresAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<Sire>(SqlTexts.Sires, null, cancellationToken);

    // ---------- Gesundheit ----------

    public Task<Page<ActivitySample>> GetActivityAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<ActivitySample>(SqlTexts.Activity, RequireAnimal(filter), true, cancellationToken);

    public Task<Page<DailyBehaviour>> GetDailyBehaviourAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<DailyBehaviour>(SqlTexts.DailyBehaviour, RequireAnimal(filter), true, cancellationToken);

    public Task<Page<SickRisk>> GetSickRiskAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<SickRisk>(SqlTexts.SickRisk, RequireAnimal(filter), true, cancellationToken);

    public async Task<Page<HealthAttention>> GetHealthAttentionAsync(
        int? animalId, bool onlyFlagged, CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync<HealthAttention>(
            SqlTexts.HealthAttention, new { animalId, onlyFlagged }, cancellationToken);
        return new Page<HealthAttention>(items, items.Count, false, null, null);
    }

    public Task<Page<Diagnosis>> GetDiagnosesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Diagnosis>(SqlTexts.Diagnoses, filter, cancellationToken);

    public Task<Page<Medication>> GetMedicationsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Medication>(SqlTexts.Medications, filter, cancellationToken);

    public async Task<Page<UdderAttention>> GetUdderHealthAsync(
        int? animalId, bool onlyFlagged, CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync<UdderAttention>(
            SqlTexts.UdderHealth, new { animalId, onlyFlagged }, cancellationToken);
        return new Page<UdderAttention>(items, items.Count, false, null, null);
    }

    public Task<Page<RuminationDay>> GetRuminationAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<RuminationDay>(SqlTexts.Rumination, RequireAnimal(filter), true, cancellationToken);

    public Task<Page<RollingBehaviour>> GetRollingBehaviourAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<RollingBehaviour>(SqlTexts.RollingBehaviour, RequireAnimal(filter), true, cancellationToken);

    public Task<Page<Treatment>> GetTreatmentsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Treatment>(SqlTexts.Treatments, filter, cancellationToken);

    public Task<IReadOnlyList<Medicine>> GetMedicinesAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<Medicine>(SqlTexts.Medicines, null, cancellationToken);

    public Task<IReadOnlyList<Disease>> GetDiseasesAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<Disease>(SqlTexts.Diseases, null, cancellationToken);

    public Task<IReadOnlyList<TreatmentPlanStep>> GetTreatmentPlansAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<TreatmentPlanStep>(SqlTexts.TreatmentPlans, null, cancellationToken);

    public Task<IReadOnlyList<SickIncidence>> GetSickIncidencesAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<SickIncidence>(SqlTexts.SickIncidences, null, cancellationToken);

    // ---------- Fuetterung ----------

    public Task<Page<DailyFeed>> GetDailyFeedAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<DailyFeed>(SqlTexts.DailyFeed, filter, filter.AnimalId is not null, cancellationToken);

    public Task<Page<FeedVisit>> GetFeedVisitsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<FeedVisit>(SqlTexts.FeedVisits, filter, filter.AnimalId is not null, cancellationToken);

    public Task<IReadOnlyList<Feed>> GetFeedsAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<Feed>(SqlTexts.Feeds, null, cancellationToken);

    public Task<Page<FeedPrice>> GetFeedPricesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<FeedPrice>(SqlTexts.FeedPrices, filter, cancellationToken);

    public Task<IReadOnlyList<FeedTableRow>> GetFeedTableAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<FeedTableRow>(SqlTexts.FeedTable, null, cancellationToken);

    public Task<Page<FeedTarget>> GetFeedTargetsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<FeedTarget>(SqlTexts.FeedTargets, filter, cancellationToken);

    public Task<Page<LocationFeed>> GetLocationFeedAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<LocationFeed>(SqlTexts.LocationFeed, filter, true, cancellationToken);

    public Task<Page<FeedAdvice>> GetFeedAdviceAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<FeedAdvice>(SqlTexts.FeedAdvice, filter, cancellationToken);

    // ---------- Roboter ----------

    public Task<IReadOnlyList<Device>> GetDevicesAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<Device>(SqlTexts.Devices, null, cancellationToken);

    /// <summary>Eine Zeile je Roboter und Tag, deshalb gilt immer der lange Zeitraum.</summary>
    public Task<Page<RobotPerformance>> GetRobotPerformanceAsync(
        ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<RobotPerformance>(SqlTexts.RobotPerformance, filter, true, cancellationToken);

    public Task<Page<RobotVisit>> GetRobotVisitsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<RobotVisit>(SqlTexts.RobotVisits, filter, filter.AnimalId is not null, cancellationToken);

    public Task<Page<RobotMessage>> GetRobotMessagesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<RobotMessage>(SqlTexts.RobotMessages, filter, false, cancellationToken);

    public Task<Page<TankAnalysis>> GetTankAnalysesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<TankAnalysis>(SqlTexts.TankAnalyses, filter, cancellationToken);

    public Task<Page<RoutingTask>> GetRoutingTasksAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<RoutingTask>(SqlTexts.RoutingTasks, filter, cancellationToken);

    public Task<Page<Downtime>> GetDowntimesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Downtime>(SqlTexts.Downtimes, filter, cancellationToken);

    public Task<Page<DeviceRunningHours>> GetRunningHoursAsync(ListFilter filter, CancellationToken cancellationToken) =>
        EventsAsync<DeviceRunningHours>(SqlTexts.RunningHours, filter, true, cancellationToken);

    public Task<Page<SensorChange>> GetSensorChangesAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<SensorChange>(SqlTexts.SensorChanges, filter, cancellationToken);

    public Task<Page<Calibration>> GetCalibrationsAsync(ListFilter filter, CancellationToken cancellationToken) =>
        MasterAsync<Calibration>(SqlTexts.Calibrations, filter, cancellationToken);

    public Task<IReadOnlyList<UnknownTag>> GetUnknownTagsAsync(CancellationToken cancellationToken) =>
        database.QueryAsync<UnknownTag>(SqlTexts.UnknownTags, null, cancellationToken);

    // ---------- Gemeinsames ----------

    /// <summary>Kleine Tabelle: ohne Angabe wird alles gelesen.</summary>
    private Task<Page<T>> MasterAsync<T>(
        string sql, ListFilter filter, CancellationToken cancellationToken, bool latestOnly = false)
    {
        CheckOrder(filter.From, filter.To);
        return PageAsync<T>(sql, filter, filter.From, filter.To, latestOnly, cancellationToken);
    }

    /// <summary>Grosse Tabelle: ohne Angabe die letzten Tage (meist sieben), und nie mehr als erlaubt.</summary>
    private Task<Page<T>> EventsAsync<T>(
        string sql, ListFilter filter, bool isSingle, CancellationToken cancellationToken, int defaultDays = 7)
    {
        var to = filter.To ?? (filter.From is { } start && start > Today ? start : Today);
        var from = filter.From ?? to.AddDays(-defaultDays);
        CheckOrder(from, to);

        var max = isSingle ? MaxDaysSingle : MaxDaysHerd;
        if (to.DayNumber - from.DayNumber > max)
        {
            throw new InvalidRequestException(
                $"Der Zeitraum ist zu lang: höchstens {max} Tage. Bitte from und to enger setzen" +
                (isSingle ? "." : " oder nach einem Tier filtern."));
        }

        return PageAsync<T>(sql, filter, from, to, false, cancellationToken);
    }

    private async Task<Page<T>> PageAsync<T>(
        string sql, ListFilter filter, DateOnly? from, DateOnly? to, bool latestOnly, CancellationToken cancellationToken)
    {
        var limit = filter.Limit ?? ListFilter.DefaultLimit;
        var offset = filter.Offset ?? 0;
        if (limit is < 1 or > ListFilter.MaxLimit)
        {
            throw new InvalidRequestException($"limit muss zwischen 1 und {ListFilter.MaxLimit} liegen.");
        }

        if (offset < 0)
        {
            throw new InvalidRequestException("offset darf nicht negativ sein.");
        }

        var parameters = new
        {
            animalId = filter.AnimalId,
            deviceId = filter.DeviceId,
            from = from?.ToDateTime(TimeOnly.MinValue),
            // Halboffen: "bis einschliesslich 5." heisst "vor dem 6.".
            until = to?.AddDays(1).ToDateTime(TimeOnly.MinValue),
            offset,
            // Eine Zeile mehr als verlangt verraet, ob es weitergeht.
            take = limit + 1,
            // Nur die Laktationen fragen danach.
            latestOnly,
        };

        var rows = await database.QueryAsync<T>(sql + SqlTexts.Paging, parameters, cancellationToken);
        var hasMore = rows.Count > limit;
        var items = hasMore ? rows.Take(limit).ToList() : rows;
        return new Page<T>(items, items.Count, hasMore, from, to);
    }

    private static ListFilter RequireAnimal(ListFilter filter) => filter.AnimalId is not null
        ? filter
        : throw new InvalidRequestException("animalId ist hier Pflicht.");

    private static void CheckOrder(DateOnly? from, DateOnly? to)
    {
        if (from > to)
        {
            throw new InvalidRequestException("from liegt nach to.");
        }
    }

    private static string? EscapeLike(string? value) => value?
        .Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");
}
