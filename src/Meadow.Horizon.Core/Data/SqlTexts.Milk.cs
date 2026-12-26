namespace Meadow.Horizon.Data;

// Milch: Euterviertel, Milchleistungspruefung, Separation.
internal static partial class SqlTexts
{
    /// <summary>Eine Zeile je Melkung und Viertel. PrmMilkVisit fuehrt dieselben Spalten viermal nebeneinander.</summary>
    public const string MilkingQuarters = """
        SELECT v.DviId AS VisitId, v.DviAniId AS AnimalId, a.AniUserNumber AS CollarNumber, v.DviEndTime AS EndedAt, q.Quarter,
               q.MilkKg, q.FailedMilkKg, q.MilkTimeSeconds, q.DeadMilkTime, q.AverageDeadMilkTime,
               q.Attachments, q.AttachmentTime, t.MtoName AS TakeOffReason,
               q.Conductivity, q.AverageConductivity, q.CellCount, q.CellCountClassLast3, q.CellCountClassLast6,
               q.Color, q.Red, q.Green, q.Blue, q.WateryMilk,
               q.MastitisAlert, q.ColorAlert, q.ConductivityAlert, q.DeadMilkTimeAlert, q.YieldAlert,
               q.CellCountAlert, q.ChronicCellCountAlert, q.TemperatureAlert,
               q.TeatX, q.TeatY, q.TeatZ, q.TeatWidth, q.TeatLength
        FROM dbo.PrmDeviceVisit v
        JOIN dbo.PrmMilkVisit m ON m.MviDviId = v.DviId
        JOIN dbo.HemAnimal a ON a.AniId = v.DviAniId
        CROSS APPLY (VALUES
            ('LF', m.MviLFMilkYield, m.MviLFFailedMilkYield, m.MviLFMilkTime, m.MviLFDeadMilkTime, m.MviLFDeadMilkTimeMAvg,
             m.MviLFAttachments, m.MviLFAttachmentTime, m.MviLFCupTakeOffReason, m.MviLFConductivity, m.MviLFConductivityMAvg,
             m.MviLFSCC, m.MviLFSCCCatSumLast3, m.MviLFSCCCatSumLast6, m.MviLFColourCodeName,
             m.MviLFRedReflection, m.MviLFGreenReflection, m.MviLFiBlueReflection, m.MviLFWateryMilk,
             m.MviLFMastitisAtt, m.MviLFColourAlert, m.MviLFECAlert, m.MviLFDMTAlert, m.MviLFYieldPercAlert,
             m.MviLFSccAtt, m.MviLFAttSCCChr, m.MviLFMilkTemperatureAttention,
             m.MviLFXPosition, m.MviLFYPosition, m.MviLFZPosition, m.MviLFTeatWidth, m.MviLFTeatLength),
            ('LR', m.MviLRMilkYield, m.MviLRFailedMilkYield, m.MviLRMilkTime, m.MviLRDeadMilkTime, m.MviLRDeadMilkTimeMAvg,
             m.MviLRAttachments, m.MviLRAttachmentTime, m.MviLRCupTakeOffReason, m.MviLRConductivity, m.MviLRConductivityMAvg,
             m.MviLRSCC, m.MviLRSCCCatSumLast3, m.MviLRSCCCatSumLast6, m.MviLRColourCodeName,
             m.MviLRRedReflection, m.MviLRGreenReflection, m.MviLRiBlueReflection, m.MviLRWateryMilk,
             m.MviLRMastitisAtt, m.MviLRColourAlert, m.MviLRECAlert, m.MviLRDMTAlert, m.MviLRYieldPercAlert,
             m.MviLRSccAtt, m.MviLRAttSCCChr, m.MviLRMilkTemperatureAttention,
             m.MviLRXPosition, m.MviLRYPosition, m.MviLRZPosition, m.MviLRTeatWidth, m.MviLRTeatLength),
            ('RF', m.MviRFMilkYield, m.MviRFFailedMilkYield, m.MviRFMilkTime, m.MviRFDeadMilkTime, m.MviRFDeadMilkTimeMAvg,
             m.MviRFAttachments, m.MviRFAttachmentTime, m.MviRFCupTakeOffReason, m.MviRFConductivity, m.MviRFConductivityMAvg,
             m.MviRFSCC, m.MviRFSCCCatSumLast3, m.MviRFSCCCatSumLast6, m.MviRFColourCodeName,
             m.MviRFRedReflection, m.MviRFGreenReflection, m.MviRFiBlueReflection, m.MviRFWateryMilk,
             m.MviRFMastitisAtt, m.MviRFColourAlert, m.MviRFECAlert, m.MviRFDMTAlert, m.MviRFYieldPercAlert,
             m.MviRFSccAtt, m.MviRFAttSCCChr, m.MviRFMilkTemperatureAttention,
             m.MviRFXPosition, m.MviRFYPosition, m.MviRFZPosition, m.MviRFTeatWidth, m.MviRFTeatLength),
            ('RR', m.MviRRMilkYield, m.MviRRFailedMilkYield, m.MviRRMilkTime, m.MviRRDeadMilkTime, m.MviRRDeadMilkTimeMAvg,
             m.MviRRAttachments, m.MviRRAttachmentTime, m.MviRRCupTakeOffReason, m.MviRRConductivity, m.MviRRConductivityMAvg,
             m.MviRRSCC, m.MviRRSCCCatSumLast3, m.MviRRSCCCatSumLast6, m.MviRRColourCodeName,
             m.MviRRRedReflection, m.MviRRGreenReflection, m.MviRRiBlueReflection, m.MviRRWateryMilk,
             m.MviRRMastitisAtt, m.MviRRColourAlert, m.MviRRECAlert, m.MviRRDMTAlert, m.MviRRYieldPercAlert,
             m.MviRRSccAtt, m.MviRRAttSCCChr, m.MviRRMilkTemperatureAttention,
             m.MviRRXPosition, m.MviRRYPosition, m.MviRRZPosition, m.MviRRTeatWidth, m.MviRRTeatLength)
        ) q (Quarter, MilkKg, FailedMilkKg, MilkTimeSeconds, DeadMilkTime, AverageDeadMilkTime,
             Attachments, AttachmentTime, TakeOffId, Conductivity, AverageConductivity,
             CellCount, CellCountClassLast3, CellCountClassLast6, Color,
             Red, Green, Blue, WateryMilk,
             MastitisAlert, ColorAlert, ConductivityAlert, DeadMilkTimeAlert, YieldAlert,
             CellCountAlert, ChronicCellCountAlert, TemperatureAlert,
             TeatX, TeatY, TeatZ, TeatWidth, TeatLength)
        LEFT JOIN dbo.PrmMilkVisitTakeOffResult t ON t.MtoId = q.TakeOffId
        WHERE v.DviEndTime >= @from AND v.DviEndTime < @until
          AND (@animalId IS NULL OR v.DviAniId = @animalId)
          AND (@deviceId IS NULL OR v.DviDevId = @deviceId)
        ORDER BY v.DviEndTime DESC, v.DviId DESC, q.Quarter
        """;

    public const string OfficialMilk = """
        SELECT m.MdpAniId AS AnimalId, a.AniUserNumber AS CollarNumber, m.MdpProductionDate AS Date,
               m.MdpDayProduction AS MilkKg, m.MdpFatPercentage AS FatPercent, m.MdpProteinPercentage AS ProteinPercent,
               m.MdpLactosePercentage AS LactosePercent, m.MdpSCC AS CellCount, p.DprName AS Source
        FROM dbo.PrmMilkDayProduction m
        JOIN dbo.HemAnimal a ON a.AniId = m.MdpAniId
        LEFT JOIN dbo.LimDataProvider p ON p.DprId = m.MdpDprId
        WHERE m.MdpOfficial = 1
          AND m.MdpProductionDate >= @from AND m.MdpProductionDate < @until
          AND (@animalId IS NULL OR m.MdpAniId = @animalId)
        ORDER BY m.MdpProductionDate DESC, m.MdpAniId
        """;

    public const string Separations = """
        SELECT s.MseId AS SeparationId, s.MseAniId AS AnimalId, a.AniUserNumber AS CollarNumber,
               s.MseStartDate AS StartedAt, s.MseEndDate AS EndsAt, s.MseEndNow AS EndedEarly, s.MseEndNowDate AS EndedEarlyAt,
               s.MseCurrent AS IsCurrent, t.StyName AS Type, e.SenName AS Destination, s.MseHotRinse AS HotRinse
        FROM dbo.PrmMilkSeparation s
        JOIN dbo.HemAnimal a ON a.AniId = s.MseAniId
        LEFT JOIN dbo.LimSeparationType t ON t.StyId = s.MseStyId
        LEFT JOIN dbo.LimSettingEnum e ON e.SenId = s.MseSenId
        WHERE a.AniDeleted = 0
          AND (@animalId IS NULL OR s.MseAniId = @animalId)
          AND (@from IS NULL OR s.MseEndDate >= @from) AND (@until IS NULL OR s.MseStartDate < @until)
        ORDER BY s.MseStartDate DESC, s.MseId DESC
        """;
}
