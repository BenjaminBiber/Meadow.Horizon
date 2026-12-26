namespace Meadow.Horizon.Data;

// Reproduktion: Stand je Tier, Traechtigkeitsrate, Bullen.
internal static partial class SqlTexts
{
    // VwRptCowReproduction ist Horizons eigene Berichtssicht: nur dort stehen erwartete Kalbung und Trockenstellen.
    public const string ReproductionStates = """
        SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber, s.RstName AS Status,
               r.LacNumber AS LactationNumber, r.LacDays AS DaysInMilk, r.LacCalvingDate AS LastCalving,
               r.LacPrevCalvingDate AS PreviousCalving, r.CalvingInterval AS CalvingInterval,
               r.LastHeat AS LastHeat, r.DaysSinceHeat AS DaysSinceHeat,
               r.NumberofInseminations AS Inseminations, r.InsDate AS LastInsemination, r.InseminationDays AS DaysSinceInsemination,
               r.SirNameIns AS Sire, r.InseminationControlPerson AS Inseminator, t.PtyName AS PregnancyResult,
               r.PreDate AS PregnancyCheckedAt, r.PregnancyDays AS DaysPregnant,
               r.LacDryOffDate AS DryOffDate, r.LacDryOffDays AS DaysDry,
               r.ExpectedDryOffDate AS ExpectedDryOff, r.DaysToDryOff AS DaysToDryOff,
               r.ExpectedCalvingDate AS ExpectedCalving, r.DaysToCalving AS DaysToCalving,
               r.ExpectedCalvingInterval AS ExpectedCalvingInterval,
               o.DovDate AS CalculatedAt, o.DovFirstHeatDate AS FirstHeat, o.DovFirstInseminationDate AS FirstInsemination,
               o.DovIntervalCalvingFirstSystemHeat AS DaysToFirstHeat, o.DovIntervalCalvingFirstAi AS DaysToFirstInsemination,
               o.DovIntervalCalvingConceptionDaysOpen AS DaysOpen
        FROM dbo.HemAnimal a
        LEFT JOIN dbo.LimReproductionStatusType s ON s.RstId = a.AniRstId
        LEFT JOIN dbo.VwRptCowReproduction r ON r.AniId = a.AniId
        LEFT JOIN dbo.LimPregnancyType t ON t.PtyId = r.PrePtyId
        OUTER APPLY (SELECT TOP (1) x.DovDate, x.DovFirstHeatDate, x.DovFirstInseminationDate,
                            x.DovIntervalCalvingFirstSystemHeat, x.DovIntervalCalvingFirstAi,
                            x.DovIntervalCalvingConceptionDaysOpen
                     FROM dbo.RpmDailyOverall x WHERE x.DovAniId = a.AniId ORDER BY x.DovDate DESC) o
        WHERE a.AniDeleted = 0
          AND ((@animalId IS NULL AND a.AniActive = 1) OR a.AniId = @animalId)
        ORDER BY a.AniId
        """;

    public const string PregnancyRates = """
        SELECT p.HpeId AS PeriodId, p.HpeNumOfPeriod AS Number, p.HpeStartDate AS StartDate, p.HpeEndDate AS EndDate,
               x.Eligible, x.Inseminated, x.Pregnant, x.KnownOutcome
        FROM dbo.RpmHeatPeriod p
        JOIN (SELECT n.HpaHpeId,
                     SUM(CASE WHEN n.HpaEligible = 1 THEN 1 ELSE 0 END) AS Eligible,
                     SUM(CASE WHEN n.HpaInseminated = 1 THEN 1 ELSE 0 END) AS Inseminated,
                     SUM(CASE WHEN n.HpaPregnant = 1 THEN 1 ELSE 0 END) AS Pregnant,
                     SUM(CASE WHEN n.HpaKnownOutcome = 1 THEN 1 ELSE 0 END) AS KnownOutcome
              FROM dbo.RpmHeatPeriodAnimal n GROUP BY n.HpaHpeId) x ON x.HpaHpeId = p.HpeId
        WHERE (@from IS NULL OR p.HpeEndDate >= @from) AND (@until IS NULL OR p.HpeStartDate < @until)
        ORDER BY p.HpeStartDate DESC, p.HpeId DESC
        """;

    public const string Sires = """
        SELECT s.SirId AS SireId, s.SirName AS Name, s.SirCode AS Code, s.SirNumber AS Number, s.SirLifeNumber AS EarTag,
               s.SirDescription AS Description, s.SirAniId AS AnimalId, s.SirInFarm AS OnFarm, s.SirActive AS IsActive,
               g.GtyName AS SexedSemen,
               (SELECT COUNT(*) FROM dbo.RemInsemination i WHERE i.InsSirId = s.SirId) AS Inseminations
        FROM dbo.LimSire s
        LEFT JOIN dbo.SytAnimalSexedGenderType g ON g.GtyId = s.SirSexedGenderTypeId
        WHERE s.SirDeleted = 0
        ORDER BY s.SirName, s.SirId;
        """;
}
