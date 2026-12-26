namespace Meadow.Horizon.Data;

// Herde: Stand jetzt, Verlauf, Notizen, Kennzahlen.

/// <summary>Der Stand eines Tiers von eben: letzter Besuch, letzte Melkung, Abweisungen seither.</summary>
public sealed class CurrentState
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? Name { get; init; }
    public string? Group { get; init; }
    public DateTime? LastVisitAt { get; init; }
    public string? LastVisitDevice { get; init; }
    public bool? LastVisitRefused { get; init; }
    public DateTime? LastMilkingAt { get; init; }
    public decimal? LastMilkingKg { get; init; }
    public DateTime? LastFeedVisitAt { get; init; }
    public int? RefusalsSinceMilking { get; init; }
    public int? FailuresSinceMilking { get; init; }
    public decimal? FailedMilkKgSinceMilking { get; init; }
    public decimal? Visits { get; init; }
    public int? MilkInterval { get; init; }
    public int? AttentionInterval { get; init; }
    public int? GrazingInterval { get; init; }
    public DateOnly? MilkDate { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? MilkKgAverage { get; init; }
}

/// <summary>Aufenthalt eines Tiers an einem Standort.</summary>
public sealed class LocationStay
{
    public int StayId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int LocationId { get; init; }
    public string? Location { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime EndedAt { get; init; }
}

/// <summary>Von Menschen vergebene Noten und Messwerte.</summary>
public sealed class Score
{
    public int ScoreId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime Date { get; init; }
    public decimal? BodyCondition { get; init; }
    public int? Claw { get; init; }
    public decimal? Breast { get; init; }
    public decimal? Weight { get; init; }
    public decimal? Temperature { get; init; }
    public decimal? Bhb { get; init; }
    public string? Person { get; init; }
}

/// <summary>Erinnerung zu einem Tier.</summary>
public sealed class Reminder
{
    public long ReminderId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateOnly Date { get; init; }
    public int? DaysBefore { get; init; }
    public string? Category { get; init; }
    public string? Text { get; init; }
    public bool? IsDone { get; init; }
}

/// <summary>Notiz zu einem Tier.</summary>
public sealed class AnimalNote
{
    public int NoteId { get; init; }
    public int? AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? Text { get; init; }
}

/// <summary>Wie Horizon ein Tier behandelt: Melkerlaubnis, Melktechnik, Fristen der Reproduktion.</summary>
public sealed class AnimalSettings
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public bool? MilksLF { get; init; }
    public bool? MilksLR { get; init; }
    public bool? MilksRF { get; init; }
    public bool? MilksRR { get; init; }
    public bool? InTraining { get; init; }
    public bool? Supervised { get; init; }
    public bool? MilkNow { get; init; }
    public int? ColostrumDays { get; init; }
    public string? MilkDestination { get; init; }
    public decimal? MinMilkingsPhase1 { get; init; }
    public decimal? MaxMilkingsPhase1 { get; init; }
    public decimal? MinYieldPhase1 { get; init; }
    public int? Phase1UntilDay { get; init; }
    public decimal? MinMilkingsPhase2 { get; init; }
    public decimal? MaxMilkingsPhase2 { get; init; }
    public decimal? MinYieldPhase2 { get; init; }
    public int? Phase2UntilDay { get; init; }
    public decimal? MinMilkingsPhase3 { get; init; }
    public decimal? MaxMilkingsPhase3 { get; init; }
    public decimal? MinYieldPhase3 { get; init; }
    public decimal? VacuumLevel { get; init; }
    public int? TakeOffLevel { get; init; }
    public int? PulsationRateLF { get; init; }
    public int? PulsationRateLR { get; init; }
    public int? PulsationRateRF { get; init; }
    public int? PulsationRateRR { get; init; }
    public int? MaxConnectionTime { get; init; }
    public int? MaxConnectionAttempts { get; init; }
    public bool? PriorityFeeding { get; init; }
    public bool? Sampling { get; init; }
    public bool? GrazingEnabled { get; init; }
    public int? WaitingPeriodHeifer { get; init; }
    public int? WaitingPeriodCow { get; init; }
    public int? PregnancyCheckDays { get; init; }
    public int? ExpectedDryOffDays { get; init; }
    public int? ExpectedCalvingDays { get; init; }
    public int? HeatCycleDays { get; init; }
    public int? FirstInseminationAge { get; init; }
}

/// <summary>Tageszahlen der ganzen Herde oder einer Gruppe.</summary>
public sealed class HerdDay
{
    public DateOnly Date { get; init; }
    public int HerdOrGroupId { get; init; }
    public string? Name { get; init; }
    public bool? IsGroup { get; init; }
    public int? Cows { get; init; }
    public int? MilkingCows { get; init; }
    public int? AverageDaysInMilk { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? MilkKgPerCow { get; init; }
    public decimal? ExpectedMilkKgPerCow { get; init; }
    public decimal? SeparatedMilkKg { get; init; }
    public decimal? Milkings { get; init; }
    public decimal? Refusals { get; init; }
    public decimal? Failures { get; init; }
    public decimal? FatPercent { get; init; }
    public decimal? ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public decimal? FatProteinRatio { get; init; }
    public decimal? CellCount { get; init; }
    public decimal? WeightKg { get; init; }
    public int? RuminationMinutes { get; init; }
    public decimal? ChewsPerBolus { get; init; }
    public decimal? Isk { get; init; }
    public decimal? ConcentratePerCow { get; init; }
    public decimal? RestFeedPerCow { get; init; }
    public decimal? TotalFeed { get; init; }
    public decimal? FeedIntake { get; init; }
    public decimal? TotalRestFeed { get; init; }
    public decimal? ConcentratePerKgMilk { get; init; }
    public decimal? ConcentratePrice { get; init; }
    public decimal? ConcentrateCosts { get; init; }
    public decimal? MilkPrice { get; init; }
    public decimal? MilkReturn { get; init; }
    public decimal? Balance { get; init; }
    public int? PasturePercent { get; init; }
}

/// <summary>Tageszahlen eines Standorts.</summary>
public sealed class LocationDay
{
    public DateOnly Date { get; init; }
    public int LocationId { get; init; }
    public string? Location { get; init; }
    public int? Cows { get; init; }
    public long? TotalMilk { get; init; }
    public long? TotalCorrectedMilk { get; init; }
    public int? AverageDaysInMilk { get; init; }
    public int? RuminationMinutes { get; init; }
    public decimal? WeightKg { get; init; }
    public int? Age { get; init; }
    public int? Concentrate { get; init; }
    public int? Roughage { get; init; }
    public int? Mineral { get; init; }
    public int? Water { get; init; }
    public int? ConcentrateDryMatter { get; init; }
    public int? RoughageDryMatter { get; init; }
    public int? MineralDryMatter { get; init; }
    public decimal? ConcentrateCosts { get; init; }
    public decimal? RoughageCosts { get; init; }
    public decimal? MineralCosts { get; init; }
}

/// <summary>Eine von Horizon berechnete Kennzahl zu einem Zeitpunkt.</summary>
public sealed class KpiValue
{
    public DateTime CalculatedAt { get; init; }
    public int KpiId { get; init; }
    public string? Kpi { get; init; }
    public string? Unit { get; init; }
    public int EntityType { get; init; }
    public int EntityId { get; init; }
    public decimal Value { get; init; }
    public decimal Average { get; init; }
    public bool IsAttention { get; init; }
}

/// <summary>Wiederkehrende Aufgabe auf dem Hof.</summary>
public sealed class FarmTask
{
    public int TaskId { get; init; }
    public string? Name { get; init; }
    public string? Type { get; init; }
    public bool IsActive { get; init; }
    public int? IntervalDays { get; init; }
    public int? Priority { get; init; }
    public DateTime? LastCompletedAt { get; init; }
}

/// <summary>Horizon selbst: Version, letzte Sicherung, letzte Datenbankpruefung.</summary>
public sealed class SystemInfo
{
    public string? Farm { get; init; }
    public string? Herd { get; init; }
    public string? HorizonVersion { get; init; }
    public DateTime? HorizonVersionSince { get; init; }
    public DateTime? LastBackupAt { get; init; }
    public DateTime? LastDatabaseCheckAt { get; init; }
    public bool? LastDatabaseCheckOk { get; init; }
}
