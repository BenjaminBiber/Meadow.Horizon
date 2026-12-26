namespace Meadow.Horizon.Data;

// Milch: Euterviertel, Milchleistungspruefung, Separation.

/// <summary>Ein Euterviertel bei einer Melkung.</summary>
public sealed class MilkingQuarter
{
    public long VisitId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime EndedAt { get; init; }
    public string? Quarter { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? FailedMilkKg { get; init; }
    public int? MilkTimeSeconds { get; init; }
    public int? DeadMilkTime { get; init; }
    public int? AverageDeadMilkTime { get; init; }
    public int? Attachments { get; init; }
    public int? AttachmentTime { get; init; }
    public string? TakeOffReason { get; init; }
    public int? Conductivity { get; init; }
    public int? AverageConductivity { get; init; }
    public int? CellCount { get; init; }
    public int? CellCountClassLast3 { get; init; }
    public int? CellCountClassLast6 { get; init; }
    public string? Color { get; init; }
    public int? Red { get; init; }
    public int? Green { get; init; }
    public int? Blue { get; init; }
    public int? WateryMilk { get; init; }
    public bool? MastitisAlert { get; init; }
    public bool? ColorAlert { get; init; }
    public bool? ConductivityAlert { get; init; }
    public bool? DeadMilkTimeAlert { get; init; }
    public bool? YieldAlert { get; init; }
    public bool? CellCountAlert { get; init; }
    public bool? ChronicCellCountAlert { get; init; }
    public bool? TemperatureAlert { get; init; }
    public int? TeatX { get; init; }
    public int? TeatY { get; init; }
    public int? TeatZ { get; init; }
    public int? TeatWidth { get; init; }
    public int? TeatLength { get; init; }
}

/// <summary>Ergebnis der Milchleistungspruefung.</summary>
public sealed class OfficialMilk
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateOnly Date { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? FatPercent { get; init; }
    public decimal? ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public int? CellCount { get; init; }
    public string? Source { get; init; }
}

/// <summary>Zeitraum, in dem die Milch eines Tiers nicht in den Tank geht.</summary>
public sealed class MilkSeparation
{
    public int SeparationId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime EndsAt { get; init; }
    public bool EndedEarly { get; init; }
    public DateTime? EndedEarlyAt { get; init; }
    public bool IsCurrent { get; init; }
    public string? Type { get; init; }
    public string? Destination { get; init; }
    public bool? HotRinse { get; init; }
}
