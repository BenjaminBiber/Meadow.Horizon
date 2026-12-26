namespace Meadow.Horizon.Data;

// Fuetterung: Besuche, Futtersorten, Futtertabellen, Kosten.
internal static partial class SqlTexts
{
    public const string FeedVisits = """
        SELECT v.DviId AS VisitId, v.DviAniId AS AnimalId, a.AniUserNumber AS CollarNumber, v.DviDevId AS DeviceId,
               d.DevName AS Device, v.DviStartTime AS StartedAt, v.DviEndTime AS EndedAt, f.FviFeeId AS FeedId,
               fe.FeeName AS Feed, f.FviCredit AS Credit, f.FviIntake AS Intake
        FROM dbo.PrmDeviceVisit v
        JOIN dbo.PrmFeedVisit f ON f.FviDviId = v.DviId
        JOIN dbo.HemAnimal a ON a.AniId = v.DviAniId
        LEFT JOIN dbo.DemDevice d ON d.DevId = v.DviDevId
        LEFT JOIN dbo.LimFeed fe ON fe.FeeId = f.FviFeeId
        WHERE v.DviEndTime >= @from AND v.DviEndTime < @until
          AND (@animalId IS NULL OR v.DviAniId = @animalId)
          AND (@deviceId IS NULL OR v.DviDevId = @deviceId)
        ORDER BY v.DviEndTime DESC, v.DviId DESC, f.FviFeeId
        """;

    public const string Feeds = """
        SELECT f.FeeId AS FeedId, f.FeeName AS Name, f.FeeDescription AS Description, t.FtyName AS Type,
               f.FeeActive AS IsActive, f.FeePrice AS Price, f.FeeDryMatter AS DryMatter, du.UniName AS DryMatterUnit,
               f.FeeProteinContent AS Protein, pu.UniName AS ProteinUnit, f.FeeEnergyContent AS Energy, eu.UniName AS EnergyUnit,
               f.FeeOrganicContent AS Organic, ou.UniName AS OrganicUnit, f.FeeStructure AS Structure,
               f.FeeTotalContent AS TotalContent, f.FeeAttentionLevel AS AttentionLevel, f.FeeLastFillDate AS LastFilledAt
        FROM dbo.LimFeed f
        LEFT JOIN dbo.LimFeedType t ON t.FtyId = f.FeeFtyId
        LEFT JOIN dbo.LimUnit du ON du.UniId = f.FeeDryMatterContentUniId
        LEFT JOIN dbo.LimUnit pu ON pu.UniId = f.FeeProteinContentUniId
        LEFT JOIN dbo.LimUnit eu ON eu.UniId = f.FeeEnergyContentUniId
        LEFT JOIN dbo.LimUnit ou ON ou.UniId = f.FeeOrganicContentUniId
        WHERE f.FeeDeleted = 0
        ORDER BY f.FeeId;
        """;

    public const string FeedPrices = """
        SELECT h.FdhId AS PriceId, h.FdhFeeId AS FeedId, f.FeeName AS Feed, h.FdhInserted AS ChangedAt,
               h.FdhPrice AS Price, h.FdhDryMatter AS DryMatter
        FROM dbo.LimFeedDetailHistory h
        LEFT JOIN dbo.LimFeed f ON f.FeeId = h.FdhFeeId
        WHERE (@from IS NULL OR h.FdhInserted >= @from) AND (@until IS NULL OR h.FdhInserted < @until)
        ORDER BY h.FdhInserted DESC, h.FdhId DESC
        """;

    // Horizon kennt zwei gleich gebaute Tabellen. Eine Zeile je Stufe und Futter.
    public const string FeedTable = """
        SELECT x.Kind, x.TableId, x.TableName, x.GroupId, x.AnimalId, x.RowId, x.ParentRowId, dt.DtyName AS DayType,
               x.Day, x.MilkKg, x.IsHidden, x.FeedId, f.FeeName AS Feed, x.Amount
        FROM (
            SELECT 'main' AS Kind, t.AftId AS TableId, t.AftName AS TableName, t.AftGroId AS GroupId, t.AftAniId AS AnimalId,
                   d.AfdId AS RowId, d.AfdAfdId AS ParentRowId, d.AfdDtyId AS DayTypeId, d.AfdDay AS Day,
                   d.AfdMilkyield AS MilkKg, d.AfdHiddenRecord AS IsHidden, s.AfsFeeId AS FeedId, i.AfiValue AS Amount
            FROM dbo.PrmAFeedTable t
            JOIN dbo.PrmAFeedTableDetail d ON d.AfdAftId = t.AftId
            LEFT JOIN dbo.PrmAFeedTableFeedSettingIndex i ON i.AfiAfdId = d.AfdId
            LEFT JOIN dbo.PrmAFeedTableFeedSetting s ON s.AfsId = i.AfiAfsId
            UNION ALL
            SELECT 'additional', t.AftId, t.AftName, t.AftGroId, t.AftAniId,
                   d.AfdId, d.AfdAfdId, d.AfdDtyId, d.AfdDay, d.AfdMilkyield, d.AfdHiddenRecord, s.AfsFeeId, i.AfiValue
            FROM dbo.FeedAdditionalTable t
            JOIN dbo.FeedAdditionalTableDetail d ON d.AfdAftId = t.AftId
            LEFT JOIN dbo.FeedAdditionalTableSettingIndex i ON i.AfiAfdId = d.AfdId
            LEFT JOIN dbo.FeedAdditionalTableSetting s ON s.AfsId = i.AfiAfsId
        ) x
        LEFT JOIN dbo.LimDayType dt ON dt.DtyId = x.DayTypeId
        LEFT JOIN dbo.LimFeed f ON f.FeeId = x.FeedId
        ORDER BY x.Kind DESC, x.TableId, x.RowId, x.FeedId;
        """;

    public const string FeedTargets = """
        SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber, f.FeeId AS FeedId, f.FeeName AS Feed,
               c.AfcAmountBeforeCorrection AS CalculatedAmount, c.AfcLastUpdated AS CalculatedAt,
               x.FesFeedAmount AS FixedAmount, x.FesUntilDate AS FixedUntil,
               s.FfsMinVisitAmount AS MinPerVisit, s.FfsMaxVisitAmount AS MaxPerVisit, s.FfsFeedSpeed AS FeedSpeed,
               s.FfsMaxIncreasePerDay AS MaxIncreasePerDay, s.FfsMaxDecreasePerDay AS MaxDecreasePerDay
        FROM dbo.HemAnimal a
        CROSS JOIN dbo.LimFeed f
        LEFT JOIN dbo.CurAnimalFeedCalculationResult c ON c.AfcAniId = a.AniId AND c.AfcFeeId = f.FeeId
        OUTER APPLY (SELECT TOP (1) e.FesFeedAmount, e.FesUntilDate FROM dbo.PrmFeedFixedSetting e
                     WHERE e.FesAniId = a.AniId AND e.FesFeeId = f.FeeId ORDER BY e.FesId DESC) x
        LEFT JOIN dbo.PrmFeedFeedTypeSettingFlat s ON s.FfsAniId = a.AniId AND s.FfsFeeId = f.FeeId
        WHERE a.AniDeleted = 0 AND f.FeeDeleted = 0
          AND (c.AfcAniId IS NOT NULL OR x.FesFeedAmount IS NOT NULL)
          AND ((@animalId IS NULL AND a.AniActive = 1) OR a.AniId = @animalId)
        ORDER BY a.AniId, f.FeeId
        """;

    public const string LocationFeed = """
        SELECT d.IfdDate AS Date, d.IfdLocId AS LocationId, l.LocName AS Location, d.IfdFeeId AS FeedId, f.FeeName AS Feed,
               d.IfdNrOfCows AS Cows, d.IfdFeedAmount AS Amount, d.IfdFeedDryMatter AS DryMatter, d.IfdFeedCost AS Costs
        FROM dbo.PrmIndividualFeedingDailyData d
        LEFT JOIN dbo.SytLocation l ON l.LocId = d.IfdLocId
        LEFT JOIN dbo.LimFeed f ON f.FeeId = d.IfdFeeId
        WHERE d.IfdDate >= @from AND d.IfdDate < @until
        ORDER BY d.IfdDate DESC, d.IfdLocId, d.IfdFeeId, d.IfdId
        """;

    public const string FeedAdvice = """
        SELECT v.AdvAniId AS AnimalId, a.AniUserNumber AS CollarNumber, v.AdvDate AS Date, v.AdvMilkPrice AS MilkPrice,
               v.AdvCOpt AS OptimalConcentrate, v.AdvIOpt AS OptimalInterval,
               v.AdvCPractical AS PracticalConcentrate, v.AdvIPractical AS PracticalInterval
        FROM dbo.DlmAdvice v
        JOIN dbo.HemAnimal a ON a.AniId = v.AdvAniId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR v.AdvAniId = @animalId)
          AND (@from IS NULL OR v.AdvDate >= @from) AND (@until IS NULL OR v.AdvDate < @until)
        ORDER BY v.AdvDate DESC, v.AdvAniId
        """;
}
