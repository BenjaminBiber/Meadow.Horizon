namespace Meadow.Horizon.Data;

// Herde: Stand jetzt, Verlauf, Notizen, Kennzahlen.
internal static partial class SqlTexts
{
    public const string CurrentStates = """
        SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber, a.AniName AS Name, g.GroName AS [Group],
               v.DviEndTime AS LastVisitAt, d.DevName AS LastVisitDevice, v.DviRefusal AS LastVisitRefused,
               ms.DviEndTime AS LastMilkingAt, mv.MviMilkYield AS LastMilkingKg, fv.DviEndTime AS LastFeedVisitAt,
               c.AlvRefusalsSinceSuccess AS RefusalsSinceMilking, c.AlvFailuresSinceSuccess AS FailuresSinceMilking,
               c.AlvFailureMilkYieldSinceSuccess AS FailedMilkKgSinceMilking, c.AlvNVisits AS Visits,
               c.AlvMilkInterval AS MilkInterval, c.AlvAttentionInterval AS AttentionInterval,
               c.AlvGrazingInterval AS GrazingInterval,
               m.MdpProductionDate AS MilkDate, m.MdpDayProduction AS MilkKg, m.MdpDayProductionMAvg AS MilkKgAverage
        FROM dbo.HemAnimal a
        JOIN dbo.CurAnimalLastVisit c ON c.AlvAniId = a.AniId
        LEFT JOIN dbo.HemGroup g ON g.GroId = a.AniGroId
        LEFT JOIN dbo.PrmDeviceVisit v ON v.DviId = c.AlvDviId
        LEFT JOIN dbo.DemDevice d ON d.DevId = v.DviDevId
        LEFT JOIN dbo.PrmDeviceVisit ms ON ms.DviId = c.AlvSuccessMilkDviId
        LEFT JOIN dbo.PrmMilkVisit mv ON mv.MviDviId = c.AlvSuccessMilkDviId
        LEFT JOIN dbo.PrmDeviceVisit fv ON fv.DviId = c.AlvFeedDviId
        LEFT JOIN dbo.PrmMilkDayProduction m ON m.MdpId = c.AlvMdpId
        WHERE a.AniDeleted = 0
          AND ((@animalId IS NULL AND a.AniActive = 1) OR a.AniId = @animalId)
        ORDER BY a.AniId
        """;

    public const string LocationHistory = """
        SELECT h.AlhId AS StayId, h.AlhAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               h.AlhAniLocId AS LocationId, l.LocName AS Location, h.AlhStartDate AS StartedAt, h.AlhEndDate AS EndedAt
        FROM dbo.HemAnimalLocationHistory h
        JOIN dbo.HemAnimal a ON a.AniId = h.AlhAniId
        LEFT JOIN dbo.SytLocation l ON l.LocId = h.AlhAniLocId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR h.AlhAniId = @animalId)
          AND (@from IS NULL OR h.AlhEndDate >= @from) AND (@until IS NULL OR h.AlhStartDate < @until)
        ORDER BY h.AlhStartDate DESC, h.AlhId DESC
        """;

    public const string Scores = """
        SELECT s.ScoId AS ScoreId, s.ScoAniId AS AnimalId, a.AniUserNumber AS CollarNumber, s.ScoDatetime AS Date,
               s.ScoBody AS BodyCondition, s.ScoClaw AS Claw, s.ScoBreast AS Breast, s.ScoWeight AS Weight,
               s.ScoTemperature AS Temperature, s.ScoBHB AS Bhb, c.ConName AS Person
        FROM dbo.HemScore s
        JOIN dbo.HemAnimal a ON a.AniId = s.ScoAniId
        LEFT JOIN dbo.LimContact c ON c.ConId = s.ScoConId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR s.ScoAniId = @animalId)
          AND (@from IS NULL OR s.ScoDatetime >= @from) AND (@until IS NULL OR s.ScoDatetime < @until)
        ORDER BY s.ScoDatetime DESC, s.ScoId DESC
        """;

    public const string Reminders = """
        SELECT r.RemId AS ReminderId, r.RemAniId AS AnimalId, a.AniUserNumber AS CollarNumber, r.RemDays AS Date,
               r.RemBeforeDays AS DaysBefore, c.RcaName AS Category, r.RemComment AS Text, r.RemEndNow AS IsDone
        FROM dbo.LimReminder r
        JOIN dbo.HemAnimal a ON a.AniId = r.RemAniId
        LEFT JOIN dbo.LimReminderCategory c ON c.RcaId = r.RemRcaId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR r.RemAniId = @animalId)
          AND (@from IS NULL OR r.RemDays >= @from) AND (@until IS NULL OR r.RemDays < @until)
        ORDER BY r.RemDays DESC, r.RemId DESC
        """;

    // Nur Notizen zu einem Tier. Die uebrigen sind persoenliche Zettel einzelner Benutzer.
    public const string Notes = """
        SELECT n.NwiId AS NoteId, n.NwiAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               n.NwiCreationDate AS CreatedAt, n.NwiContent AS Text
        FROM dbo.SytNoteWidget n
        JOIN dbo.HemAnimal a ON a.AniId = n.NwiAniId
        WHERE a.AniDeleted = 0 AND n.NwiDeleted = 0
          AND (@animalId IS NULL OR n.NwiAniId = @animalId)
          AND (@from IS NULL OR n.NwiCreationDate >= @from) AND (@until IS NULL OR n.NwiCreationDate < @until)
        ORDER BY n.NwiCreationDate DESC, n.NwiId DESC
        """;

    public const string AnimalSettings = """
        SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               g.MgsMilkTeatLF AS MilksLF, g.MgsMilkTeatLR AS MilksLR, g.MgsMilkTeatRF AS MilksRF, g.MgsMilkTeatRR AS MilksRR,
               g.MgsTrainingPeriod AS InTraining, g.MgsMilkUnderSupervision AS Supervised, g.MgsMilkNow AS MilkNow,
               g.MgsColostrum AS ColostrumDays, dst.MdeName AS MilkDestination,
               c.MasMinMilkings_0 AS MinMilkingsPhase1, c.MasMaxMilkings_0 AS MaxMilkingsPhase1, c.MasMinExpectedYield_0 AS MinYieldPhase1,
               c.MasLactationBorder1 AS Phase1UntilDay,
               c.MasMinMilkings_1 AS MinMilkingsPhase2, c.MasMaxMilkings_1 AS MaxMilkingsPhase2, c.MasMinExpectedYield_1 AS MinYieldPhase2,
               c.MasLactationBorder2 AS Phase2UntilDay,
               c.MasMinMilkings_2 AS MinMilkingsPhase3, c.MasMaxMilkings_2 AS MaxMilkingsPhase3, c.MasMinExpectedYield_2 AS MinYieldPhase3,
               u.MdrVacuumLevel AS VacuumLevel, u.MdsTakeOff AS TakeOffLevel,
               u.MdsPulsationRateLF AS PulsationRateLF, u.MdsPulsationRateLR AS PulsationRateLR,
               u.MdsPulsationRateRF AS PulsationRateRF, u.MdsPulsationRateRR AS PulsationRateRR,
               p.MprMaxConnectionTime AS MaxConnectionTime, p.MprMaxConnectionIterations AS MaxConnectionAttempts,
               o.MpoPriorityFeeding AS PriorityFeeding, o.MpoSampling AS Sampling, r.RasGrazingEnabled AS GrazingEnabled,
               l.LseVoluntaryWaitingPeriod1 AS WaitingPeriodHeifer, l.LseVoluntaryWaitingPeriod2 AS WaitingPeriodCow,
               l.LsePregnancyCheck AS PregnancyCheckDays, l.LseExpectedDryOff AS ExpectedDryOffDays,
               l.LseExpectedCalving AS ExpectedCalvingDays, l.LseHeatCycle AS HeatCycleDays,
               l.LseAgeFirstInsemination AS FirstInseminationAge
        FROM dbo.HemAnimal a
        LEFT JOIN dbo.PrmMilkGeneralSettingFlat g ON g.MgsAniId = a.AniId
        LEFT JOIN dbo.LimMilkDestination dst ON dst.MdeId = g.MgsMilkDestination
        LEFT JOIN dbo.PrmMilkAccessSettingFlat c ON c.MasAniId = a.AniId
        LEFT JOIN dbo.PrmMilkDuringSettingFlat u ON u.MdsAniId = a.AniId
        LEFT JOIN dbo.PrmMilkPreSettingFlat p ON p.MprAniId = a.AniId
        LEFT JOIN dbo.PrmMilkPostSettingFlat o ON o.MpoAniId = a.AniId
        LEFT JOIN dbo.PrmRoutingAutomaticSettingFlat r ON r.RasAniId = a.AniId
        LEFT JOIN dbo.RemLactationSettingFlat l ON l.LseAniId = a.AniId
        WHERE a.AniDeleted = 0
          AND ((@animalId IS NULL AND a.AniActive = 1) OR a.AniId = @animalId)
        ORDER BY a.AniId
        """;

    // Horizons eigene Berichtstabelle: eine Zeile je Tag fuer die Herde und je Gruppe.
    public const string HerdDays = """
        SELECT h.ProductionDate AS Date, h.HerId AS HerdOrGroupId, h.HerName AS Name,
               CAST(CASE WHEN h.IsGroup = 0 THEN 0 ELSE 1 END AS bit) AS IsGroup,
               h.NumberOfCows AS Cows, h.MilkingCows AS MilkingCows, h.LacAvgDays AS AverageDaysInMilk,
               h.MilkTotalAmount AS MilkKg, h.DayProduction AS MilkKgPerCow, h.ExpectedDailyYield AS ExpectedMilkKgPerCow,
               h.SeparationMilk AS SeparatedMilkKg, h.NumberOfMilkings AS Milkings, h.NumberOfRefusals AS Refusals,
               h.NumberOfFailures AS Failures, h.FatPercentage AS FatPercent, h.ProteinPercentage AS ProteinPercent,
               h.LactosePercentage AS LactosePercent, h.FatProteinRatio AS FatProteinRatio,
               h.AverageCellCountUdder AS CellCount, h.MdpAverageWeight AS WeightKg,
               h.Ruminationminute AS RuminationMinutes, h.HerdAvgChewsPerBolus AS ChewsPerBolus, h.ISKAverage AS Isk,
               h.ConcentratesAverage AS ConcentratePerCow, h.RestFeedAverage AS RestFeedPerCow,
               h.TotalFeed AS TotalFeed, h.FeedTotalIntake AS FeedIntake, h.TotalRestFeed AS TotalRestFeed,
               h.KgConcentrates_KgMilk AS ConcentratePerKgMilk, h.Concentrate_Price AS ConcentratePrice,
               h.Concentrate_costs AS ConcentrateCosts, h.MilkPrice AS MilkPrice, h.Milk_return AS MilkReturn,
               h.Balance AS Balance, h.PercentageInPasture AS PasturePercent
        FROM dbo.RptHerdOverviewData h
        WHERE h.MdpOfficial = 0 AND h.ProductionDate >= @from AND h.ProductionDate < @until
        ORDER BY h.ProductionDate DESC, h.IsGroup, h.HerId
        """;

    public const string LocationDays = """
        SELECT d.LdaDate AS Date, d.LdaLocId AS LocationId, l.LocName AS Location, d.LdaNrOfCows AS Cows,
               d.LdaTotalMilkProduced AS TotalMilk, d.LdaTotalFPCM AS TotalCorrectedMilk,
               d.LdaAvgLactationDays AS AverageDaysInMilk, d.LdaAvgRuminationMinutes AS RuminationMinutes,
               d.LdaAvgWeight AS WeightKg, d.LdaAge AS Age,
               d.LdaFeedConcentrate AS Concentrate, d.LdaFeedRoughage AS Roughage, d.LdaFeedMineral AS Mineral,
               d.LdaFeedWater AS Water, d.LdaFeedDMConcentrate AS ConcentrateDryMatter,
               d.LdaFeedDMRoughage AS RoughageDryMatter, d.LdaFeedDMMineral AS MineralDryMatter,
               d.LdaFeedCostConcentrate AS ConcentrateCosts, d.LdaFeedCostRoughage AS RoughageCosts,
               d.LdaFeedCostMineral AS MineralCosts
        FROM dbo.PrmLocationDailyData d
        LEFT JOIN dbo.SytLocation l ON l.LocId = d.LdaLocId
        WHERE d.LdaDate >= @from AND d.LdaDate < @until
        ORDER BY d.LdaDate DESC, d.LdaLocId, d.LdaId
        """;

    public const string Kpis = """
        SELECT h.KdhLastUpdateDateTime AS CalculatedAt, h.KdhKpiId AS KpiId, k.KpiName AS Kpi, u.UniName AS Unit,
               h.KdhKpiEntity AS EntityType, h.KdhKpiEntityId AS EntityId,
               h.KdhKpiValue AS Value, h.KdhKpiAvg AS Average, h.KdhKpiIsAttention AS IsAttention
        FROM dbo.RptKpiAllDataHistory h
        LEFT JOIN dbo.RptKPI k ON k.KpiId = h.KdhKpiId
        LEFT JOIN dbo.LimUnit u ON u.UniId = k.KpiUniId
        WHERE h.KdhLastUpdateDateTime >= @from AND h.KdhLastUpdateDateTime < @until
        ORDER BY h.KdhLastUpdateDateTime DESC, h.KdhId DESC
        """;

    public const string FarmTasks = """
        SELECT t.TasId AS TaskId, t.TasName AS Name, y.TtyName AS Type, t.TasIsActive AS IsActive,
               t.TasIntervalDay AS IntervalDays, t.TasPriority AS Priority,
               (SELECT MAX(g.TloCompleteDateTime) FROM dbo.TamTaskLog g
                JOIN dbo.TamTaskShift s ON s.TshId = g.TloTshId WHERE s.TshTasId = t.TasId) AS LastCompletedAt
        FROM dbo.TamTask t
        LEFT JOIN dbo.TamTaskType y ON y.TtyId = t.TasTtyId
        ORDER BY t.TasPriority, t.TasId;
        """;

    public const string SystemInfo = """
        SELECT (SELECT TOP (1) f.FarName FROM dbo.SytFarm f ORDER BY f.FarId) AS Farm,
               (SELECT TOP (1) h.HerName FROM dbo.HemHerd h WHERE h.HerDeleted = 0 ORDER BY h.HerId) AS Herd,
               (SELECT TOP (1) v.VsyVersion FROM dbo.SytVersionSystem v ORDER BY v.VsyId DESC) AS HorizonVersion,
               (SELECT TOP (1) v.VsyDate FROM dbo.SytVersionSystem v ORDER BY v.VsyId DESC) AS HorizonVersionSince,
               (SELECT MAX(b.BacDatetime) FROM dbo.SytBackup b WHERE ISNULL(b.BacIsBackup, 1) = 1) AS LastBackupAt,
               (SELECT TOP (1) c.ScdDateTime FROM dbo.SytCheckDB c ORDER BY c.ScdDateTime DESC) AS LastDatabaseCheckAt,
               (SELECT TOP (1) c.ScdIsSuccess FROM dbo.SytCheckDB c ORDER BY c.ScdDateTime DESC) AS LastDatabaseCheckOk;
        """;
}
