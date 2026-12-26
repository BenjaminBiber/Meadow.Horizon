namespace Meadow.Horizon.Data;

// Roboter: Selektion, Stillstand, Betriebsstunden, Sensoren.
internal static partial class SqlTexts
{
    public const string RoutingTasks = """
        SELECT t.RtaId AS TaskId, t.RtaName AS Name, ar.AreName AS Area, tr.RrtName AS [Trigger],
               t.RtaAniId AS AnimalId, a.AniUserNumber AS CollarNumber, t.RtaGroId AS GroupId, g.GroName AS [Group],
               t.RtaPriority AS Priority, t.RtaFromDate AS ValidFrom, t.RtaTillDate AS ValidUntil, t.RtaEndNowDate AS EndedAt,
               t.RtaWholeDay AS WholeDay, RTRIM(t.RtaActiveFrom) AS DailyFrom, RTRIM(t.RtaActiveTill) AS DailyUntil,
               t.RtaPerformTimes AS Times, t.RtaIsActive AS IsActive, t.RtaRouteAfterMilking AS AfterMilking,
               t.RtaRemarks AS Remarks
        FROM dbo.PrmRoutingTask t
        LEFT JOIN dbo.LimArea ar ON ar.AreId = t.RtaAreId
        LEFT JOIN dbo.LimRoutingTrigger tr ON tr.RrtId = t.RtaRtrId
        LEFT JOIN dbo.HemAnimal a ON a.AniId = t.RtaAniId
        LEFT JOIN dbo.HemGroup g ON g.GroId = t.RtaGroId
        WHERE ISNULL(t.RtaDeleted, 0) = 0
          AND (@animalId IS NULL OR t.RtaAniId = @animalId)
          AND (@from IS NULL OR t.RtaTillDate IS NULL OR t.RtaTillDate >= @from)
          AND (@until IS NULL OR t.RtaFromDate IS NULL OR t.RtaFromDate < @until)
        ORDER BY t.RtaId DESC
        """;

    public const string Downtimes = """
        SELECT w.DwtId AS DowntimeId, w.DwtDevId AS DeviceId, d.DevName AS Device, w.DwtCreationTime AS StartedAt,
               w.DwtDuration AS Duration, w.DwtReason AS ReasonCode, w.DwtFailureIndicationId AS MessageCode,
               i.IndDescription AS Message
        FROM dbo.DPR_BenDownTime w
        LEFT JOIN dbo.DemDevice d ON d.DevId = w.DwtDevId
        LEFT JOIN dbo.DemIndication i ON i.IndId = w.DwtFailureIndicationId
        WHERE (@deviceId IS NULL OR w.DwtDevId = @deviceId)
          AND (@from IS NULL OR w.DwtCreationTime >= @from) AND (@until IS NULL OR w.DwtCreationTime < @until)
        ORDER BY w.DwtCreationTime DESC, w.DwtId DESC
        """;

    public const string RunningHours = """
        SELECT b.BenDate AS Date, b.BenDevId AS DeviceId, d.DevName AS Device, b.BenDifSerialNumber AS SerialNumber,
               b.BenRunningHours AS RunningHours, b.BenRunningHoursPerMilk AS RunningHoursPerMilk,
               b.BenCompressorStarts AS CompressorStarts
        FROM dbo.DPR_BenDeviceInfo b
        LEFT JOIN dbo.DemDevice d ON d.DevId = b.BenDevId
        WHERE b.BenDate >= @from AND b.BenDate < @until
          AND (@deviceId IS NULL OR b.BenDevId = @deviceId)
        ORDER BY b.BenDate DESC, b.BenDeviceInfoId DESC
        """;

    public const string SensorChanges = """
        SELECT s.DscId AS ChangeId, s.DscDevId AS DeviceId, d.DevName AS Device, s.DscDate AS ChangedAt,
               s.DscTeat AS Quarter, s.DscSensorId AS SensorId
        FROM dbo.DemDeviceSensorChanged s
        LEFT JOIN dbo.DemDevice d ON d.DevId = s.DscDevId
        WHERE (@deviceId IS NULL OR s.DscDevId = @deviceId)
          AND (@from IS NULL OR s.DscDate >= @from) AND (@until IS NULL OR s.DscDate < @until)
        ORDER BY s.DscDate DESC, s.DscId DESC
        """;

    public const string Calibrations = """
        SELECT c.CcoId AS CalibrationId, c.CcoDevId AS DeviceId, d.DevName AS Device, c.CcoDate AS Date, c.CcoTeat AS Quarter,
               c.CcoType AS Type, c.CcoNrOfSamples AS Samples, c.CcokFat AS Fat, c.CcokProtein AS Protein,
               c.CcokLactose AS Lactose, c.CcokConductivitiy AS Conductivity,
               c.CcokRed AS Red, c.CcokGreen AS Green, c.CcokBlue AS Blue, c.CcokInfrared AS Infrared
        FROM dbo.PrmCalibrationConstants c
        LEFT JOIN dbo.DemDevice d ON d.DevId = c.CcoDevId
        WHERE (@deviceId IS NULL OR c.CcoDevId = @deviceId)
          AND (@from IS NULL OR c.CcoDate >= @from) AND (@until IS NULL OR c.CcoDate < @until)
        ORDER BY c.CcoDate DESC, c.CcoId DESC
        """;

    public const string UnknownTags = """
        SELECT u.UreDevId AS DeviceId, d.DevName AS Device, u.UreResponderNumber AS ResponderNumber,
               u.UreLastVisitTime AS LastVisitAt, u.UreVisitCount AS Visits
        FROM dbo.PrmUnknownResponder u
        LEFT JOIN dbo.DemDevice d ON d.DevId = u.UreDevId
        ORDER BY u.UreLastVisitTime DESC;
        """;
}
