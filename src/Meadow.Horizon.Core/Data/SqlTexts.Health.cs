namespace Meadow.Horizon.Data;

// Gesundheit: Euter, Wiederkauen, Behandlungen, Nachschlagelisten.
internal static partial class SqlTexts
{
    public const string UdderHealth = """
        SELECT u.AuhAniId AS AnimalId, a.AniUserNumber AS CollarNumber, g.GroName AS [Group], u.AuhDviendTime AS MilkedAt,
               u.AuhIsLastMilking AS IsLastMilking, u.AuhUdderHealthAtt AS UdderAlert, u.AuhIsNewAttention AS IsNew,
               u.AuhiAttCount AS AlertCount, u.AuhMilkDrop AS MilkDrop, u.AuhisCellCountUdder AS CellCountUdder,
               u.AuhisLFConductivity AS ConductivityLF, u.AuhisLRConductivity AS ConductivityLR,
               u.AuhisRFConductivity AS ConductivityRF, u.AuhisRRConductivity AS ConductivityRR,
               u.AuhisLFColorCode AS ColorLF, u.AuhisLRColorCode AS ColorLR, u.AuhisRFColorCode AS ColorRF, u.AuhisRRColorCode AS ColorRR,
               u.AuhisLFSCC AS CellCountLF, u.AuhisLRSCC AS CellCountLR, u.AuhisRFSCC AS CellCountRF, u.AuhisRRSCC AS CellCountRR
        FROM dbo.CurAnimalAttUdderHealth u
        JOIN dbo.HemAnimal a ON a.AniId = u.AuhAniId
        LEFT JOIN dbo.HemGroup g ON g.GroId = a.AniGroId
        WHERE a.AniActive = 1 AND a.AniDeleted = 0
          AND (@animalId IS NULL OR a.AniId = @animalId)
          AND (@onlyFlagged = 0 OR u.AuhUdderHealthAtt = 1 OR u.AuhiAttCount > 0)
        ORDER BY u.AuhiAttCount DESC, a.AniId
        OPTION (RECOMPILE, MAXDOP 1);
        """;

    public const string Rumination = """
        SELECT r.DrdDate AS Date, r.DrdAverageTimeBetweenBolus AS TimeBetweenBolus,
               r.DrdAverageTimeBetweenChews AS TimeBetweenChews, r.DrdMaxRuminationSessionDuration AS LongestSession
        FROM dbo.PrmDailyRuminationData r
        WHERE r.DrdAniId = @animalId AND r.DrdDate >= @from AND r.DrdDate < @until
        ORDER BY r.DrdDate DESC
        """;

    public const string RollingBehaviour = """
        SELECT t.PtrDate AS Time, t.PtrType AS Type, t.PtrRumination AS RuminationMinutes, t.PtrEating AS EatingMinutes,
               t.PtrResting AS RestingMinutes, t.PtrOther AS OtherMinutes, t.PtrActivityTrend AS ActivityTrend
        FROM dbo.PrmTagRolling t
        WHERE t.PtrAniId = @animalId AND t.PtrDate >= @from AND t.PtrDate < @until
        ORDER BY t.PtrDate DESC
        """;

    public const string Treatments = """
        SELECT x.DacId AS TreatmentId, x.DacDiaId AS DiagnosisId, d.DiaAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               dis.DisName AS Disease, t.TpaName AS Type, x.DacDate AS PlannedAt, x.DacCompleted AS IsDone,
               x.DacAppliedDate AS DoneAt, c.ConName AS Person
        FROM dbo.HemDiagnosesAction x
        JOIN dbo.HemDiagnoses d ON d.DiaId = x.DacDiaId
        JOIN dbo.HemAnimal a ON a.AniId = d.DiaAniId
        LEFT JOIN dbo.LimDisease dis ON dis.DisId = d.DiaDisId
        LEFT JOIN dbo.LimTreatmentPlanActionType t ON t.TpaId = x.DacTypeId
        LEFT JOIN dbo.LimContact c ON c.ConId = x.DacConId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR d.DiaAniId = @animalId)
          AND (@from IS NULL OR x.DacDate >= @from) AND (@until IS NULL OR x.DacDate < @until)
        ORDER BY x.DacDate DESC, x.DacId DESC
        """;

    public const string Medicines = """
        SELECT m.MedId AS MedicineId, m.MedName AS Name, m.MedBrandName AS Brand, c.McaName AS Category,
               m.MedRegistrationCode AS RegistrationCode, m.MedActive AS IsActive,
               m.MedMilkWithhold AS MilkWithhold, mu.UniName AS MilkWithholdUnit,
               m.MedMeatWithhold AS MeatWithhold, fu.UniName AS MeatWithholdUnit,
               m.MedAdviseTreatmentDosage AS AdvisedDosage, du.UniName AS AdvisedDosageUnit, m.MedNrOfTreatments AS Treatments,
               m.MedInterval AS Interval, iu.UniName AS IntervalUnit, r.MrtName AS Route, m.MedStorageDays AS StorageDays
        FROM dbo.LimMedicine m
        LEFT JOIN dbo.LimMedicineCategory c ON c.McaId = m.MedMcaId
        LEFT JOIN dbo.LimUnit mu ON mu.UniId = m.MedMilkWithholdUniId
        LEFT JOIN dbo.LimUnit fu ON fu.UniId = m.MedMeatWithholdUniId
        LEFT JOIN dbo.LimUnit du ON du.UniId = m.MedAdviseTreatmentDosageUnit
        LEFT JOIN dbo.LimUnit iu ON iu.UniId = m.MedIntervalUnitId
        LEFT JOIN dbo.LimMedicineRouteType r ON r.MrtId = m.MedMrtId
        ORDER BY m.MedName, m.MedId;
        """;

    public const string Diseases = """
        SELECT d.DisId AS DiseaseId, d.DisName AS Name, c.DcaName AS Category, d.DisDescription AS Description,
               d.DisOfficialCode AS OfficialCode, d.DisCurePeriod AS CurePeriod, d.DisActive AS IsActive,
               (SELECT COUNT(*) FROM dbo.HemDiagnoses x WHERE x.DiaDisId = d.DisId) AS Diagnoses
        FROM dbo.LimDisease d
        LEFT JOIN dbo.LimDiseaseCategory c ON c.DcaId = d.DisDcaId
        ORDER BY c.DcaName, d.DisName, d.DisId;
        """;

    // Eine Zeile je Plan und Medikament; Plaene ohne Medikament haben eine Zeile ohne.
    public const string TreatmentPlans = """
        SELECT p.TplId AS PlanId, p.TplName AS Name, t.TptName AS Type, d.DisName AS Disease, p.TplActive AS IsActive,
               p.TplAdvice AS Advice, p.TplContinuation AS Continuation, p.TplRemark AS Remarks,
               x.TpmDay AS Day, x.TpmHour AS Hour, y.TpaName AS Action, m.MedName AS Medicine,
               x.TpmDosage AS Dosage, du.UniName AS DosageUnit, x.TpmInterval AS Interval, iu.UniName AS IntervalUnit,
               x.TpmAmountofTimes AS Times, r.MrtName AS Route
        FROM dbo.LimTreatmentPlan p
        LEFT JOIN dbo.LimTreatmentPlanType t ON t.TptId = p.TplTptId
        LEFT JOIN dbo.LimDisease d ON d.DisId = p.TplDisId
        LEFT JOIN dbo.LimTreatPlanMedicine x ON x.TpmTplId = p.TplId
        LEFT JOIN dbo.LimTreatmentPlanActionType y ON y.TpaId = x.TpmTpaId
        LEFT JOIN dbo.LimMedicine m ON m.MedId = x.TpmMedId
        LEFT JOIN dbo.LimUnit du ON du.UniId = x.TpmDosageUniId
        LEFT JOIN dbo.LimUnit iu ON iu.UniId = x.TpmIntervalTimeUniId
        LEFT JOIN dbo.LimMedicineRouteType r ON r.MrtId = x.TpmMrtId
        WHERE p.TplIsDeleted = 0
        ORDER BY p.TplId, x.TpmDay, x.TpmHour, x.TpmId;
        """;

    public const string SickIncidences = """
        SELECT v.dcaid AS CategoryId, v.CategoryName AS Category, v.CurrentToLast90Days AS Last90Days, v.Reference AS Reference
        FROM dbo.vwsickincidences v
        ORDER BY v.dcaid;
        """;
}
