namespace Meadow.Horizon.Data;

// Roboter: Selektion, Stillstand, Betriebsstunden, Sensoren.

/// <summary>Auftrag, ein Tier oder eine Gruppe in einen Bereich zu leiten.</summary>
public sealed class RoutingTask
{
    public int TaskId { get; init; }
    public string? Name { get; init; }
    public string? Area { get; init; }
    public string? Trigger { get; init; }
    public int? AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int? GroupId { get; init; }
    public string? Group { get; init; }
    public int? Priority { get; init; }
    public DateTime? ValidFrom { get; init; }
    public DateTime? ValidUntil { get; init; }
    public DateTime? EndedAt { get; init; }
    public bool WholeDay { get; init; }
    public string? DailyFrom { get; init; }
    public string? DailyUntil { get; init; }
    public int? Times { get; init; }
    public bool IsActive { get; init; }
    public bool? AfterMilking { get; init; }
    public string? Remarks { get; init; }
}

/// <summary>Stillstand eines Roboters.</summary>
public sealed class Downtime
{
    public int DowntimeId { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime StartedAt { get; init; }
    public int Duration { get; init; }
    public int ReasonCode { get; init; }
    public int MessageCode { get; init; }
    public string? Message { get; init; }
}

/// <summary>Betriebsstunden der Vakuumpumpen und Kompressoren.</summary>
public sealed class DeviceRunningHours
{
    public DateTime Date { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public string? SerialNumber { get; init; }
    public int? RunningHours { get; init; }
    public int? RunningHoursPerMilk { get; init; }
    public int? CompressorStarts { get; init; }
}

/// <summary>Tausch eines Sensors.</summary>
public sealed class SensorChange
{
    public int ChangeId { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime ChangedAt { get; init; }
    public string? Quarter { get; init; }
    public int SensorId { get; init; }
}

/// <summary>Kalibrierung der Milchsensoren.</summary>
public sealed class Calibration
{
    public int CalibrationId { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime Date { get; init; }
    public string? Quarter { get; init; }
    public int Type { get; init; }
    public int Samples { get; init; }
    public decimal Fat { get; init; }
    public decimal Protein { get; init; }
    public decimal Lactose { get; init; }
    public decimal Conductivity { get; init; }
    public decimal Red { get; init; }
    public decimal Green { get; init; }
    public decimal Blue { get; init; }
    public decimal Infrared { get; init; }
}

/// <summary>Halsband, das kein Tier hat.</summary>
public sealed class UnknownTag
{
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public string? ResponderNumber { get; init; }
    public DateTime LastVisitAt { get; init; }
    public long Visits { get; init; }
}
