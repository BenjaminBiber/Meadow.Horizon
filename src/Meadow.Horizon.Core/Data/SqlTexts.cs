namespace Meadow.Horizon.Data;

/// <summary>
/// Das SQL. Nur SELECT, nur benannte Spalten. Bewusst nie gelesen werden Benutzer,
/// Tokens und die Zugangsdaten der Geraete (DevApiKey, DevUrl, DevConfigs).
/// </summary>
internal static class SqlTexts
{
    /// <summary>MAXDOP 1: Horizon laeuft auf SQL Express mit vier Kernen, die Roboter gehen vor.</summary>
    public const string Paging = """

        OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY
        OPTION (RECOMPILE, MAXDOP 1);
        """;

    public const string CountActiveAnimals =
        "SELECT COUNT(*) FROM dbo.HemAnimal WHERE AniActive = 1 AND AniDeleted = 0;";

    public const string Animals = """
        SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber, a.AniLifeNumber AS EarTag, a.AniName AS Name,
               CAST(CASE WHEN a.AniActive = 1 THEN 0 ELSE 1 END AS bit) AS IsGone,
               a.AniLocId AS LocationId, l.LocName AS Location, a.AniGroId AS GroupId, g.GroName AS [Group],
               a.AniDescription AS Description, gen.GenName AS Gender, a.AniBirthday AS BirthDate,
               rst.RstName AS ReproductionStatus, pst.PstName AS ProductionStatus,
               a.AniMotherId AS MotherId, a.AniMotherLifeNumber AS MotherEarTag,
               COALESCE(a.AniFatherLifeNumber, s.SirLifeNumber) AS FatherEarTag, s.SirName AS Sire,
               a.AniRowTimeStamp AS ChangedAt
        FROM dbo.HemAnimal a
        LEFT JOIN dbo.SytLocation l ON l.LocId = a.AniLocId
        LEFT JOIN dbo.HemGroup g ON g.GroId = a.AniGroId
        LEFT JOIN dbo.LimGender gen ON gen.GenId = a.AniGenId
        LEFT JOIN dbo.LimReproductionStatusType rst ON rst.RstId = a.AniRstId
        LEFT JOIN dbo.LimProductionStatusType pst ON pst.PstId = a.AniPstId
        LEFT JOIN dbo.LimSire s ON s.SirId = a.AnSirId
        WHERE a.AniDeleted = 0
        """;

    public const string Groups = """
        SELECT g.GroId AS GroupId, g.GroNumber AS Number, g.GroName AS Name, g.GroDescription AS Description,
               g.GroActive AS IsActive,
               (SELECT COUNT(*) FROM dbo.HemAnimal a
                WHERE a.AniGroId = g.GroId AND a.AniActive = 1 AND a.AniDeleted = 0) AS ActiveAnimals
        FROM dbo.HemGroup g
        WHERE g.GroDeleted = 0
        ORDER BY g.GroNumber, g.GroId;
        """;

    public const string Locations = """
        SELECT l.LocId AS LocationId, l.LocName AS Name,
               (SELECT COUNT(*) FROM dbo.HemAnimal a
                WHERE a.AniLocId = l.LocId AND a.AniActive = 1 AND a.AniDeleted = 0) AS ActiveAnimals
        FROM dbo.SytLocation l
        ORDER BY l.LocId;
        """;

    public const string Transfers = """
        SELECT t.TraId AS TransferId, t.TraAniId AS AnimalId, a.AniUserNumber AS CollarNumber, t.TraDate AS Date,
               tt.TrtName AS Type, COALESCE(r.TreName, r.TreDescription) AS Reason, t.TraRemarks AS Remarks
        FROM dbo.HemTransfer t
        JOIN dbo.HemAnimal a ON a.AniId = t.TraAniId
        LEFT JOIN dbo.LimTransferReasonType tt ON tt.TrtId = t.TraTrtId
        LEFT JOIN dbo.LimTransferReason r ON r.TreId = t.TraTreId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR t.TraAniId = @animalId)
          AND (@from IS NULL OR t.TraDate >= @from) AND (@until IS NULL OR t.TraDate < @until)
        ORDER BY t.TraDate DESC, t.TraId DESC
        """;

    public const string DailyMilk = """
        SELECT m.MdpAniId AS AnimalId, a.AniUserNumber AS CollarNumber, m.MdpProductionDate AS Date,
               m.MdpDayProduction AS MilkKg, m.MdpDayProductionMAvg AS MilkKgAverage,
               m.MdpMilkings AS Milkings, m.MdpRefusals AS Refusals, m.MdpFailures AS Failures,
               m.MdpFatPercentage AS FatPercent, m.MdpProteinPercentage AS ProteinPercent,
               m.MdpLactosePercentage AS LactosePercent, m.MdpSCC AS CellCount, m.MdpAverageWeight AS WeightKg
        FROM dbo.PrmMilkDayProduction m
        JOIN dbo.HemAnimal a ON a.AniId = m.MdpAniId
        WHERE m.MdpOfficial = 0
          AND m.MdpProductionDate >= @from AND m.MdpProductionDate < @until
          AND (@animalId IS NULL OR m.MdpAniId = @animalId)
        ORDER BY m.MdpProductionDate DESC, m.MdpAniId
        """;

    // Tier, Geraet und Zeit stehen nur im uebergeordneten PrmDeviceVisit.
    public const string Milkings = """
        SELECT v.DviId AS VisitId, v.DviAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               v.DviDevId AS DeviceId, d.DevName AS Device, v.DviStartTime AS StartedAt, v.DviEndTime AS EndedAt,
               v.DviFailure AS Failed, res.MrtExplanation AS Result, dst.MdeName AS MilkDestination,
               m.MviMilkYield AS MilkKg, m.MviMilkYieldExp AS ExpectedMilkKg, m.MviMilkDuration AS DurationSeconds,
               m.MviMilkSpeedMax AS MaxSpeed, m.MviMilkTemperature AS TemperatureCelsius, m.MviWeight AS WeightKg,
               m.MviMilkFat AS FatPercent, m.MviMilkProtein AS ProteinPercent, m.MviMilkLactose AS LactosePercent,
               m.MviCellCountUdder AS CellCount,
               m.MviLFMilkYield AS MilkKgLF, m.MviLRMilkYield AS MilkKgLR,
               m.MviRFMilkYield AS MilkKgRF, m.MviRRMilkYield AS MilkKgRR,
               m.MviLFConductivity AS ConductivityLF, m.MviLRConductivity AS ConductivityLR,
               m.MviRFConductivity AS ConductivityRF, m.MviRRConductivity AS ConductivityRR,
               m.MviLFSCC AS CellCountLF, m.MviLRSCC AS CellCountLR,
               m.MviRFSCC AS CellCountRF, m.MviRRSCC AS CellCountRR,
               m.MviLFMastitisAtt AS MastitisAlertLF, m.MviLRMastitisAtt AS MastitisAlertLR,
               m.MviRFMastitisAtt AS MastitisAlertRF, m.MviRRMastitisAtt AS MastitisAlertRR
        FROM dbo.PrmDeviceVisit v
        JOIN dbo.PrmMilkVisit m ON m.MviDviId = v.DviId
        JOIN dbo.HemAnimal a ON a.AniId = v.DviAniId
        LEFT JOIN dbo.DemDevice d ON d.DevId = v.DviDevId
        LEFT JOIN dbo.LimMilkVisitResultType res ON res.MrtId = m.MviMrtId
        LEFT JOIN dbo.LimMilkDestination dst ON dst.MdeId = m.MviMilkDestination
        WHERE v.DviEndTime >= @from AND v.DviEndTime < @until
          AND (@animalId IS NULL OR v.DviAniId = @animalId)
          AND (@deviceId IS NULL OR v.DviDevId = @deviceId)
        ORDER BY v.DviEndTime DESC, v.DviId DESC
        """;

    public const string Lactations = """
        SELECT l.LacId AS LactationId, l.LacAniId AS AnimalId, a.AniUserNumber AS CollarNumber, l.LacNumber AS Number,
               l.LacCalvingDate AS CalvingDate, l.LacDryOffDate AS DryOffDate, l.LacColostrumDate AS ColostrumUntil,
               CAST(CASE WHEN newer.Id IS NULL THEN 1 ELSE 0 END AS bit) AS IsLatest,
               CASE WHEN newer.Id IS NULL AND l.LacDryOffDate IS NULL AND a.AniActive = 1
                    THEN DATEDIFF(day, l.LacCalvingDate, GETDATE()) END AS DaysInMilk,
               l.LacNoOfCalves AS Calves, l.LacCalf1 AS Calf1Id, l.LacCalf2 AS Calf2Id, l.LacCalf3 AS Calf3Id,
               br.BreDescription AS CalvingRemark, l.LacRemarks AS Remarks,
               p.MlpMilkProduction AS MilkKg, p.MlpMilkProductionAvg AS MilkKgPerDay,
               p.Mlp305DayRealizedProduction AS MilkKg305Realized, p.Mlp305DayEstimatedProduction AS MilkKg305Estimated,
               p.MlpFatPercentage AS FatPercent, p.MlpProteinPercentage AS ProteinPercent
        FROM dbo.RemLactation l
        JOIN dbo.HemAnimal a ON a.AniId = l.LacAniId
        LEFT JOIN dbo.LimBirthRemark br ON br.BreId = l.LacBreId
        LEFT JOIN dbo.PrmMilkLactationProduction p ON p.MlpLacId = l.LacId
        OUTER APPLY (SELECT TOP (1) n.LacId AS Id FROM dbo.RemLactation n
                     WHERE n.LacAniId = l.LacAniId AND n.LacNumber > l.LacNumber) newer
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR l.LacAniId = @animalId)
          AND (@latestOnly = 0 OR newer.Id IS NULL)
          AND (@from IS NULL OR l.LacCalvingDate >= @from) AND (@until IS NULL OR l.LacCalvingDate < @until)
        ORDER BY l.LacCalvingDate DESC, l.LacId DESC
        """;

    public const string Inseminations = """
        SELECT i.InsId AS InseminationId, l.LacAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               l.LacId AS LactationId, i.InsDate AS Date, i.InsNumber AS Number, t.ItyName AS Type,
               s.SirName AS Sire, s.SirCode AS SireCode, i.InsChargeNumber AS Charge, i.InsRemarks AS Remarks
        FROM dbo.RemInsemination i
        JOIN dbo.RemLactation l ON l.LacId = i.InsLacId
        JOIN dbo.HemAnimal a ON a.AniId = l.LacAniId
        LEFT JOIN dbo.LimInseminationType t ON t.ItyId = i.InsItyId
        LEFT JOIN dbo.LimSire s ON s.SirId = i.InsSirId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR l.LacAniId = @animalId)
          AND (@from IS NULL OR i.InsDate >= @from) AND (@until IS NULL OR i.InsDate < @until)
        ORDER BY i.InsDate DESC, i.InsId DESC
        """;

    public const string PregnancyChecks = """
        SELECT p.PreId AS PregnancyCheckId, l.LacAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               l.LacId AS LactationId, p.PreDate AS Date, t.PtyName AS Result, p.PreInsId AS InseminationId,
               p.PreMultipleBirth AS MultipleBirth, p.PreRemark AS Remarks
        FROM dbo.RemPregnancy p
        JOIN dbo.RemLactation l ON l.LacId = p.PreLacId
        JOIN dbo.HemAnimal a ON a.AniId = l.LacAniId
        LEFT JOIN dbo.LimPregnancyType t ON t.PtyId = p.PrePtyId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR l.LacAniId = @animalId)
          AND (@from IS NULL OR p.PreDate >= @from) AND (@until IS NULL OR p.PreDate < @until)
        ORDER BY p.PreDate DESC, p.PreId DESC
        """;

    public const string Heats = """
        SELECT h.HeaId AS HeatId, l.LacAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               l.LacId AS LactationId, h.HeaDate AS Date, m.HdmName AS DetectionMethod, c.HcoName AS Confirmation,
               h.HeaProbability AS ProbabilityPercent, h.HeaRemarks AS Remarks
        FROM dbo.RemHeat h
        JOIN dbo.RemLactation l ON l.LacId = h.HeaLacId
        JOIN dbo.HemAnimal a ON a.AniId = l.LacAniId
        LEFT JOIN dbo.HeatDetectionMethod m ON m.HdmId = h.HeaDetectionMethod
        LEFT JOIN dbo.HeatConfirmation c ON c.HcoId = h.HeaConfirmationId
        WHERE a.AniDeleted = 0 AND h.HeaDeleted = 0
          AND (@animalId IS NULL OR l.LacAniId = @animalId)
          AND (@from IS NULL OR h.HeaDate >= @from) AND (@until IS NULL OR h.HeaDate < @until)
        ORDER BY h.HeaDate DESC, h.HeaId DESC
        """;

    public const string Activity = """
        SELECT s.AscCellTime AS Time, s.AscActivity AS Activity, s.AscActivityChange AS ActivityChange,
               s.AscRuminationMinutes AS RuminationMinutes, s.AscHeatSickChange100 AS HeatOrSickIndicator,
               s.AscHealthIndex100 AS HealthIndex, s.AscCalvingDistressAlertProbability AS CalvingAlertProbability
        FROM dbo.PrmActivityScr s
        WHERE s.AscAniId = @animalId AND s.AscCellTime >= @from AND s.AscCellTime < @until
        ORDER BY s.AscCellTime DESC
        """;

    public const string DailyBehaviour = """
        SELECT t.PtdDate AS Date, t.PtdRumination AS RuminationMinutes, t.PtdEating AS EatingMinutes,
               t.PtdResting AS RestingMinutes, t.PtdOther AS OtherMinutes, t.PtdActivityTrend AS ActivityTrend
        FROM dbo.PrmTagDaily t
        WHERE t.PtdAniId = @animalId AND t.PtdDate >= @from AND t.PtdDate < @until
        ORDER BY t.PtdDate DESC
        """;

    // PrmCowHealth hat nur den Index auf der Id. Die Ids steigen mit der Zeit, deshalb
    // reicht das Ende der Tabelle: 250.000 Zeilen sind bei rund 600 am Tag ueber ein Jahr.
    public const string SickRisk = """
        SELECT h.PchCalculationDate AS CalculatedAt, h.PchSickChance AS SickChance
        FROM dbo.PrmCowHealth h
        WHERE h.PchId > (SELECT MAX(x.PchId) - 250000 FROM dbo.PrmCowHealth x)
          AND h.PchAniId = @animalId AND h.PchCalculationDate >= @from AND h.PchCalculationDate < @until
        ORDER BY h.PchCalculationDate DESC, h.PchId DESC
        """;

    public const string HealthAttention = """
        SELECT q.* FROM (
            SELECT a.AniId AS AnimalId, a.AniUserNumber AS CollarNumber, a.AniLifeNumber AS EarTag, g.GroName AS [Group],
                   r.AhrSickChance AS SickChance,
                   CAST(ISNULL(r.AhrAcuteAttention, 0) AS bit) AS AcuteAttention,
                   CAST(ISNULL(t.AalAttTooLate, 0) AS bit) AS TooLateForMilking,
                   CAST(ISNULL(t.AalFailedMilkingAtt, 0) AS bit) AS FailedMilking,
                   CAST(ISNULL(t.AalAttTooLow, 0) AS bit) AS MilkDrop,
                   CAST(ISNULL(t.AalAttConductivity, 0) AS bit) AS Conductivity,
                   CAST(ISNULL(t.AalAttColor, 0) AS bit) AS MilkColor,
                   CAST(ISNULL(t.AalAttSCC, 0) AS bit) AS CellCount,
                   CAST(ISNULL(t.AalAttSCCChr, 0) AS bit) AS ChronicCellCount,
                   CAST(ISNULL(t.AalInHeatAtt, 0) AS bit) AS InHeat,
                   CAST(CASE WHEN t.AalInseminateAtt = 1 OR t.AalInseminateVirginAtt = 1 THEN 1 ELSE 0 END AS bit) AS Inseminate,
                   CAST(ISNULL(t.AalNoHeatAtt, 0) AS bit) AS NoHeat,
                   CAST(ISNULL(t.AalPregnancyCheckAtt, 0) AS bit) AS PregnancyCheckDue,
                   CAST(ISNULL(t.AalExpectedCalvingAtt, 0) AS bit) AS CalvingExpected,
                   CAST(ISNULL(t.AalExpectedDryOffAtt, 0) AS bit) AS DryOffExpected,
                   t.AalRuminationMinutes AS RuminationMinutes
            FROM dbo.HemAnimal a
            LEFT JOIN dbo.HemGroup g ON g.GroId = a.AniGroId
            LEFT JOIN dbo.CurAnimalAttentionList t ON t.AalAniId = a.AniId
            OUTER APPLY (SELECT TOP (1) h.AhrSickChance, h.AhrAcuteAttention FROM dbo.CurAnimalHealthReport h
                         WHERE h.AhrAniId = a.AniId ORDER BY h.AhrId DESC) r
            WHERE a.AniActive = 1 AND a.AniDeleted = 0
              AND (@animalId IS NULL OR a.AniId = @animalId)
        ) q
        WHERE @onlyFlagged = 0
           OR 1 IN (q.AcuteAttention, q.TooLateForMilking, q.FailedMilking, q.MilkDrop, q.Conductivity, q.MilkColor,
                    q.CellCount, q.ChronicCellCount, q.InHeat, q.Inseminate, q.NoHeat, q.PregnancyCheckDue,
                    q.CalvingExpected, q.DryOffExpected)
        ORDER BY q.SickChance DESC, q.AnimalId
        OPTION (RECOMPILE, MAXDOP 1);
        """;

    public const string Diagnoses = """
        SELECT x.DiaId AS DiagnosisId, x.DiaAniId AS AnimalId, a.AniUserNumber AS CollarNumber, x.DiaDate AS Date,
               dis.DisName AS Disease, cat.DcaName AS Category,
               x.DiaLocationLF AS LF, x.DiaLocationLR AS LR, x.DiaLocationRF AS RF, x.DiaLocationRR AS RR,
               x.DiaWithMilk AS MilkWithholdUntil, x.DiaWithMeat AS MeatWithholdUntil,
               tp.TplName AS TreatmentPlan, x.DiaRemarks AS Remarks
        FROM dbo.HemDiagnoses x
        JOIN dbo.HemAnimal a ON a.AniId = x.DiaAniId
        LEFT JOIN dbo.LimDisease dis ON dis.DisId = x.DiaDisId
        LEFT JOIN dbo.LimDiseaseCategory cat ON cat.DcaId = dis.DisDcaId
        LEFT JOIN dbo.LimTreatmentPlan tp ON tp.TplId = x.DiaTplId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR x.DiaAniId = @animalId)
          AND (@from IS NULL OR x.DiaDate >= @from) AND (@until IS NULL OR x.DiaDate < @until)
        ORDER BY x.DiaDate DESC, x.DiaId DESC
        """;

    public const string Medications = """
        SELECT m.MusId AS MedicationId, m.MusDiaId AS DiagnosisId, x.DiaAniId AS AnimalId,
               a.AniUserNumber AS CollarNumber, med.MedName AS Medicine, m.MusDosage AS Dosage, du.UniName AS DosageUnit,
               m.MusInterval AS Interval, iu.UniName AS IntervalUnit, m.MusAmountofTimes AS Times,
               m.TotalMedicineUsed AS TotalUsed, r.MrtName AS Route, m.MusAppliedTeat AS Teat,
               m.MusStartTreatmentDate AS StartedAt, m.MusBatchNumber AS BatchNumber
        FROM dbo.HemMedicationUsed m
        JOIN dbo.HemDiagnoses x ON x.DiaId = m.MusDiaId
        JOIN dbo.HemAnimal a ON a.AniId = x.DiaAniId
        LEFT JOIN dbo.LimMedicine med ON med.MedId = m.MusMedId
        LEFT JOIN dbo.LimUnit du ON du.UniId = m.MusDosageUniId
        LEFT JOIN dbo.LimUnit iu ON iu.UniId = m.MusIntervalTimeUniId
        LEFT JOIN dbo.LimMedicineRouteType r ON r.MrtId = m.MusMrtId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR x.DiaAniId = @animalId)
          AND (@from IS NULL OR m.MusStartTreatmentDate >= @from)
          AND (@until IS NULL OR m.MusStartTreatmentDate < @until)
        ORDER BY m.MusStartTreatmentDate DESC, m.MusId DESC
        """;

    public const string DailyFeed = """
        SELECT f.FadAniId AS AnimalId, a.AniUserNumber AS CollarNumber, f.FadDate AS Date, f.FadFeeId AS FeedId,
               fe.FeeName AS Feed, f.FadCalculatedAmount AS CalculatedAmount, f.FadTotalAmount AS TotalAmount,
               f.FadTotalItake AS Intake, f.FadRestFeed AS RestFeed, f.FadPrice AS Price
        FROM dbo.PrmFeedAppliedDaily f
        JOIN dbo.HemAnimal a ON a.AniId = f.FadAniId
        LEFT JOIN dbo.LimFeed fe ON fe.FeeId = f.FadFeeId
        WHERE f.FadDate >= @from AND f.FadDate < @until
          AND (@animalId IS NULL OR f.FadAniId = @animalId)
        ORDER BY f.FadDate DESC, f.FadAniId, f.FadFeeId
        """;

    public const string Devices = """
        SELECT d.DevId AS DeviceId, d.DevName AS Name, d.DevDescription AS Description, t.DtyName AS Type,
               c.DtcDeviceTypeCategory AS Category, l.LocName AS Location, s.DstMessage AS Status,
               d.DevActive AS IsActive, d.DevSerialNumber AS SerialNumber, d.DevVersion AS SoftwareVersion,
               r.AstLastLinerChange AS LastLinerChange, r.AstLastBrushChange AS LastBrushChange,
               r.AstLastSleeveChange AS LastSleeveChange, r.AstLastPumpChange AS LastPumpChange
        FROM dbo.DemDevice d
        LEFT JOIN dbo.DemDeviceType t ON t.DtyId = d.DevDtyId
        LEFT JOIN dbo.DemDeviceTypeCategory c ON c.DtcId = t.DtyDtcId
        LEFT JOIN dbo.SytLocation l ON l.LocId = d.DevLocId
        LEFT JOIN dbo.DemDeviceStatus s ON s.DstId = d.DevDstId
        LEFT JOIN dbo.DemAstronaut r ON r.AstDevId = d.DevId
        WHERE d.DevDeleted = 0
        ORDER BY d.DevId;
        """;

    public const string RobotPerformance = """
        SELECT p.RpeDevId AS DeviceId, d.DevName AS Device, p.RpeDate AS Date, p.RpeNumberOfCows AS Cows,
               p.RpeNumberOfMilkings AS Milkings, p.RpeMilkingsPerCow AS MilkingsPerCow,
               p.RpeNumberOfFailures AS Failures, p.RpeNumberOfRefusals AS Refusals,
               p.RpeTotalMilkWithFailed AS MilkKg, p.RpeTotalMilkSeparated AS SeparatedMilkKg,
               p.RpeMilkPerCow AS MilkKgPerCow, p.RpeMilkPerMilking AS MilkKgPerMilking, p.RpeMilkSpeed AS MilkSpeed,
               p.RpePercMilking AS MilkingPercent, p.RpePercFree AS FreePercent,
               p.RpeBoxTime AS BoxTimeSeconds, p.RpeConnectTime AS ConnectTimeSeconds
        FROM dbo.PrmRobotPerformance p
        JOIN dbo.DemDevice d ON d.DevId = p.RpeDevId
        WHERE p.RpeDate >= @from AND p.RpeDate < @until
          AND (@deviceId IS NULL OR p.RpeDevId = @deviceId)
        ORDER BY p.RpeDate DESC, p.RpeDevId
        """;

    public const string RobotVisits = """
        SELECT v.DviId AS VisitId, v.DviDevId AS DeviceId, d.DevName AS Device, v.DviAniId AS AnimalId,
               a.AniUserNumber AS CollarNumber, v.DviStartTime AS StartedAt, v.DviEndTime AS EndedAt,
               v.DviMilkVisit AS Milked, v.DviFeedVisit AS Fed, v.DviRoutingVisit AS Routed,
               v.DviRefusal AS Refused, v.DviFailure AS Failed, r.DrttExplanation AS RefusalReason
        FROM dbo.PrmDeviceVisit v
        JOIN dbo.HemAnimal a ON a.AniId = v.DviAniId
        LEFT JOIN dbo.DemDevice d ON d.DevId = v.DviDevId
        LEFT JOIN dbo.LimDeviceVisitRefusalType r ON r.DrtId = v.DviDrtId
        WHERE v.DviEndTime >= @from AND v.DviEndTime < @until
          AND (@animalId IS NULL OR v.DviAniId = @animalId)
          AND (@deviceId IS NULL OR v.DviDevId = @deviceId)
        ORDER BY v.DviEndTime DESC, v.DviId DESC
        """;

    // Der Index beginnt mit dem Geraet, deshalb ueber die acht Geraete einsteigen.
    public const string RobotMessages = """
        SELECT i.DinId AS MessageId, d.DevId AS DeviceId, d.DevName AS Device, i.DinCreationTime AS CreatedAt,
               i.DinEndTime AS EndedAt, i.DinResetTime AS ResetAt, i.DinIndicationId AS Code,
               t.ItyName AS Type, x.IndDescription AS Text
        FROM dbo.DemDevice d
        JOIN dbo.DemDeviceIndication i ON i.DinDevId = d.DevId
        LEFT JOIN dbo.DemIndication x ON x.IndId = i.DinIndicationId
        LEFT JOIN dbo.DemIndicationType t ON t.ItyId = x.IndItyId
        WHERE i.DinCreationTime >= @from AND i.DinCreationTime < @until
          AND (@deviceId IS NULL OR d.DevId = @deviceId)
        ORDER BY i.DinCreationTime DESC, i.DinId DESC
        """;

    public const string TankAnalyses = """
        SELECT b.BtaId AS AnalysisId, b.BtaTankCollection AS CollectedAt, b.BtaFat AS FatPercent,
               b.BtaProtein AS ProteinPercent, b.BtaLactose AS LactosePercent, b.BtaSCC AS CellCount,
               b.BtaFFA AS FreeFattyAcids
        FROM dbo.PrmBulkTank b
        WHERE (@from IS NULL OR b.BtaTankCollection >= @from) AND (@until IS NULL OR b.BtaTankCollection < @until)
        ORDER BY b.BtaTankCollection DESC, b.BtaId DESC
        """;
}
