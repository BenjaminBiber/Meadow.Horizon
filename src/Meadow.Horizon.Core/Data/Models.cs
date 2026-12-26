namespace Meadow.Horizon.Data;

// Zeiten sind Ortszeit des Hofs ohne Zeitzone - so speichert Horizon sie.
// LF/LR/RF/RR: links vorne, links hinten, rechts vorne, rechts hinten.

/// <summary>Eine Seite Ergebnisse. HasMore: mit groesserem offset weiterlesen.</summary>
public sealed record Page<T>(IReadOnlyList<T> Items, int Count, bool HasMore, DateOnly? From, DateOnly? To);

public sealed class Animal
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? EarTag { get; init; }
    public string? Name { get; init; }
    public bool IsGone { get; init; }
    public int? LocationId { get; init; }
    public string? Location { get; init; }
    public int? GroupId { get; init; }
    public string? Group { get; init; }
    public string? Description { get; init; }
    public string? Gender { get; init; }
    public DateOnly? BirthDate { get; init; }
    public string? ReproductionStatus { get; init; }
    public string? ProductionStatus { get; init; }
    public int? MotherId { get; init; }
    public string? MotherEarTag { get; init; }
    public string? FatherEarTag { get; init; }
    public string? Sire { get; init; }
    public DateTime? ChangedAt { get; init; }
    public string? ResponderNumber { get; init; }
    public string? Color { get; init; }
    public string? Label { get; init; }
    public bool Keep { get; init; }
    public bool UsedAsSire { get; init; }
    public string? Breed { get; init; }
}

public sealed class AnimalGroup
{
    public int GroupId { get; init; }
    public int Number { get; init; }
    public string Name { get; init; } = "";
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public int ActiveAnimals { get; init; }
    public bool IsAutomatic { get; init; }
    public int Priority { get; init; }
    public bool IsDefault { get; init; }
}

public sealed class BarnLocation
{
    public int LocationId { get; init; }
    public string? Name { get; init; }
    public int ActiveAnimals { get; init; }
    public string? Description { get; init; }
    public string? Barn { get; init; }
    public bool? IsActive { get; init; }
}

public sealed class Transfer
{
    public long TransferId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime Date { get; init; }
    public string? Type { get; init; }
    public string? Reason { get; init; }
    public string? Remarks { get; init; }
    public string? Contact { get; init; }
}

public sealed class DailyMilk
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateOnly Date { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? MilkKgAverage { get; init; }
    public int? Milkings { get; init; }
    public int? Refusals { get; init; }
    public int? Failures { get; init; }
    public decimal? FatPercent { get; init; }
    public decimal? ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public int? CellCount { get; init; }
    public decimal? WeightKg { get; init; }
    public decimal? MilkingsAverage { get; init; }
    public decimal? RefusalsAverage { get; init; }
    public decimal? FailuresAverage { get; init; }
    public decimal? Isk { get; init; }
    public decimal? SmoothedWeightKg { get; init; }
    public decimal? WeightChangeKg { get; init; }
    public decimal? WeightLossKg { get; init; }
}

public sealed class Milking
{
    public long VisitId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime EndedAt { get; init; }
    public bool Failed { get; init; }
    public string? Result { get; init; }
    public string? MilkDestination { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? ExpectedMilkKg { get; init; }
    public int? DurationSeconds { get; init; }
    public decimal? MaxSpeed { get; init; }
    public decimal? TemperatureCelsius { get; init; }
    public int? WeightKg { get; init; }
    public decimal? FatPercent { get; init; }
    public decimal? ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public int? CellCount { get; init; }
    public decimal? MilkKgLF { get; init; }
    public decimal? MilkKgLR { get; init; }
    public decimal? MilkKgRF { get; init; }
    public decimal? MilkKgRR { get; init; }
    public int? ConductivityLF { get; init; }
    public int? ConductivityLR { get; init; }
    public int? ConductivityRF { get; init; }
    public int? ConductivityRR { get; init; }
    public int? CellCountLF { get; init; }
    public int? CellCountLR { get; init; }
    public int? CellCountRF { get; init; }
    public int? CellCountRR { get; init; }
    public bool? MastitisAlertLF { get; init; }
    public bool? MastitisAlertLR { get; init; }
    public bool? MastitisAlertRF { get; init; }
    public bool? MastitisAlertRR { get; init; }
    public int? Interval { get; init; }
    public decimal? MilkKgAverage { get; init; }
    public int? Attachments { get; init; }
    public int? ConsecutiveFailures { get; init; }
    public string? MilkDestinationReason { get; init; }
    public int? BottleNumber { get; init; }
    public int? PreTreatmentTime { get; init; }
    public int? ConnectTime { get; init; }
    public int? MilkTimeSeconds { get; init; }
    public int? PostTreatmentTime { get; init; }
    public decimal? VacuumLevel { get; init; }
    public int? WeightKgAverage { get; init; }
    public int? WeightDeviationKg { get; init; }
    public bool? MilkAlert { get; init; }
    public bool? TemperatureAlert { get; init; }
    public bool? MilkDropAlert { get; init; }
    public int? CellCountMean { get; init; }
    public decimal? ChronicCellCountPercent { get; init; }
    public bool? ChronicCellCountAlert { get; init; }
    public decimal? CellCountHerdImpact { get; init; }
}

public sealed class Lactation
{
    public int LactationId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int Number { get; init; }
    public DateOnly CalvingDate { get; init; }
    public DateOnly? DryOffDate { get; init; }
    public DateOnly? ColostrumUntil { get; init; }
    public bool IsLatest { get; init; }
    public int? DaysInMilk { get; init; }
    public int Calves { get; init; }
    public int? Calf1Id { get; init; }
    public int? Calf2Id { get; init; }
    public int? Calf3Id { get; init; }
    public string? CalvingRemark { get; init; }
    public string? Remarks { get; init; }
    public int? MilkKg { get; init; }
    public decimal? MilkKgPerDay { get; init; }
    public decimal? MilkKg305Realized { get; init; }
    public decimal? MilkKg305Estimated { get; init; }
    public decimal? FatPercent { get; init; }
    public decimal? ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public decimal? FatKg { get; init; }
    public decimal? ProteinKg { get; init; }
    public decimal? LactoseKg { get; init; }
    public int? SeparatedMilkKg { get; init; }
    public decimal? MilkKgUntilDryOffEstimated { get; init; }
    public int? LactationValue { get; init; }
    public decimal? MilkingsPerDay { get; init; }
    public decimal? RefusalsPerDay { get; init; }
    public decimal? FailuresPerDay { get; init; }
    public int? TotalFailures { get; init; }
    public decimal? MilkSpeed { get; init; }
    public int? TotalFeed { get; init; }
    public decimal? FeedPerDay { get; init; }
    public int? RestFeed { get; init; }
    public string? CalfRemarks { get; init; }
    public string? DryOffPerson { get; init; }
}

public sealed class Insemination
{
    public int InseminationId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int LactationId { get; init; }
    public DateTime Date { get; init; }
    public int Number { get; init; }
    public string? Type { get; init; }
    public string? Sire { get; init; }
    public string? SireCode { get; init; }
    public string? Charge { get; init; }
    public string? Remarks { get; init; }
    public int SequenceNumber { get; init; }
    public int? DaysInMilk { get; init; }
    public string? Person { get; init; }
}

public sealed class PregnancyCheck
{
    public int PregnancyCheckId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int LactationId { get; init; }
    public DateTime Date { get; init; }
    public string? Result { get; init; }
    public int? InseminationId { get; init; }
    public bool MultipleBirth { get; init; }
    public string? Remarks { get; init; }
    public string? Person { get; init; }
}

public sealed class Heat
{
    public int HeatId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int LactationId { get; init; }
    public DateTime Date { get; init; }
    public string? DetectionMethod { get; init; }
    public string? Confirmation { get; init; }
    public int? ProbabilityPercent { get; init; }
    public string? Remarks { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? EndsAt { get; init; }
    public DateTime? ConfirmedAt { get; init; }
}

public sealed class ActivitySample
{
    public DateTime Time { get; init; }
    public int? Activity { get; init; }
    public int? ActivityChange { get; init; }
    public int? RuminationMinutes { get; init; }
    public int? HeatOrSickIndicator { get; init; }
    public int? HealthIndex { get; init; }
    public int? CalvingAlertProbability { get; init; }
    public int? AttentionValue { get; init; }
    public int? RuminationMinutesAverage { get; init; }
    public int? RuminationMinutesDeviation { get; init; }
    public int? RuminationChange { get; init; }
    public int? RuminationEightHours { get; init; }
    public int? RuminationEightHoursAverage { get; init; }
}

public sealed class DailyBehaviour
{
    public DateOnly Date { get; init; }
    public int? RuminationMinutes { get; init; }
    public int? EatingMinutes { get; init; }
    public int? RestingMinutes { get; init; }
    public int? OtherMinutes { get; init; }
    public int? ActivityTrend { get; init; }
}

public sealed class SickRisk
{
    public DateTime CalculatedAt { get; init; }
    public int SickChance { get; init; }
}

/// <summary>Die Aufmerksamkeitsliste, wie Horizon sie gerade vorberechnet hat.</summary>
public sealed class HealthAttention
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? EarTag { get; init; }
    public string? Group { get; init; }
    public int? SickChance { get; init; }
    public bool AcuteAttention { get; init; }
    public bool TooLateForMilking { get; init; }
    public bool FailedMilking { get; init; }
    public bool MilkDrop { get; init; }
    public bool Conductivity { get; init; }
    public bool MilkColor { get; init; }
    public bool CellCount { get; init; }
    public bool ChronicCellCount { get; init; }
    public bool InHeat { get; init; }
    public bool Inseminate { get; init; }
    public bool NoHeat { get; init; }
    public bool PregnancyCheckDue { get; init; }
    public bool CalvingExpected { get; init; }
    public bool DryOffExpected { get; init; }
    public int? RuminationMinutes { get; init; }
    public bool? FirstHeatExpected { get; init; }
    public DateOnly? ExpectedFirstHeat { get; init; }
    public decimal? MilkInterval { get; init; }
    public decimal? AttentionInterval { get; init; }
    public decimal? LowMilkKg { get; init; }
    public decimal? LowMilkKgAverage { get; init; }
    public DateTime? ActivityMeasuredAt { get; init; }
    public int? Activity { get; init; }
    public decimal? ActivityAverage { get; init; }
    public decimal? ActivityDeviation { get; init; }
    public int? HeatProbability { get; init; }
    public int? MaxHeatProbability { get; init; }
    public DateTime? MaxHeatProbabilityAt { get; init; }
    public int? EatingMinutes { get; init; }
    public int? RestingMinutes { get; init; }
    public int? InactiveMinutes { get; init; }
    public decimal? RuminationReference { get; init; }
    public decimal? EatingReference { get; init; }
    public decimal? RestingReference { get; init; }
    public int? HealthChance { get; init; }
    public int? AcuteInactiveDuration { get; init; }
    public string? SickSignals { get; init; }
    public string? SickSignalValues { get; init; }
    public string? SickSignalLines { get; init; }
    public string? SickSignalUnits { get; init; }
    public DateTime? TagHeatAt { get; init; }
    public int? TagHeat { get; init; }
    public int? InseminationWindow { get; init; }
    public DateTime? HealthIndexAt { get; init; }
    public decimal? HealthIndex { get; init; }
    public int? Distress { get; init; }
    public int? DistressType { get; init; }
    public DateTime? DistressSince { get; init; }
    public int? SuspectedAbortion { get; init; }
    public string? TagType { get; init; }
    public string? TagSoftwareVersion { get; init; }
    public DateTime? TagUpdatedAt { get; init; }
    public string? TagMaintenance { get; init; }
    public string? TagMaintenanceAction { get; init; }
}

public sealed class Diagnosis
{
    public int DiagnosisId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime Date { get; init; }
    public string? Disease { get; init; }
    public string? Category { get; init; }
    public bool LF { get; init; }
    public bool LR { get; init; }
    public bool RF { get; init; }
    public bool RR { get; init; }
    public DateTime? MilkWithholdUntil { get; init; }
    public DateTime? MeatWithholdUntil { get; init; }
    public string? TreatmentPlan { get; init; }
    public string? Remarks { get; init; }
    public string? OfficialCode { get; init; }
    public string? PrescriptionNumber { get; init; }
    public string? Person { get; init; }
}

public sealed class Medication
{
    public int MedicationId { get; init; }
    public int DiagnosisId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? Medicine { get; init; }
    public decimal Dosage { get; init; }
    public string? DosageUnit { get; init; }
    public int Interval { get; init; }
    public string? IntervalUnit { get; init; }
    public int Times { get; init; }
    public decimal? TotalUsed { get; init; }
    public string? Route { get; init; }
    public string? Teat { get; init; }
    public DateTime StartedAt { get; init; }
    public string? BatchNumber { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public bool IsCommitted { get; init; }
    public DateTime? MilkWithholdUntil { get; init; }
    public DateTime? MeatWithholdUntil { get; init; }
}

public sealed class DailyFeed
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateOnly Date { get; init; }
    public int? FeedId { get; init; }
    public string? Feed { get; init; }
    public decimal? CalculatedAmount { get; init; }
    public decimal? TotalAmount { get; init; }
    public int? Intake { get; init; }
    public int? RestFeed { get; init; }
    public decimal? Price { get; init; }
    public int? LeftOver { get; init; }
    public int? TakeOver { get; init; }
}

public sealed class Device
{
    public int DeviceId { get; init; }
    public string Name { get; init; } = "";
    public string? Description { get; init; }
    public string? Type { get; init; }
    public string? Category { get; init; }
    public string? Location { get; init; }
    public string? Status { get; init; }
    public bool IsActive { get; init; }
    public string? SerialNumber { get; init; }
    public string? SoftwareVersion { get; init; }
    public DateTime? LastLinerChange { get; init; }
    public DateTime? LastBrushChange { get; init; }
    public DateTime? LastSleeveChange { get; init; }
    public DateTime? LastPumpChange { get; init; }
    public string? Family { get; init; }
    public string? ModelNumber { get; init; }
    public int Address { get; init; }
    public int LastMessageCode { get; init; }
    public string? LinerType { get; init; }
    public int? LinerMaxMilkings { get; init; }
    public int? MilkMeter { get; init; }
    public DateTime? MilkMeterAt { get; init; }
}

public sealed class RobotPerformance
{
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateOnly Date { get; init; }
    public int? Cows { get; init; }
    public int? Milkings { get; init; }
    public decimal? MilkingsPerCow { get; init; }
    public int? Failures { get; init; }
    public int? Refusals { get; init; }
    public decimal? MilkKg { get; init; }
    public decimal? SeparatedMilkKg { get; init; }
    public decimal? MilkKgPerCow { get; init; }
    public decimal? MilkKgPerMilking { get; init; }
    public decimal? MilkSpeed { get; init; }
    public decimal? MilkingPercent { get; init; }
    public decimal? FreePercent { get; init; }
    public int? BoxTimeSeconds { get; init; }
    public int? ConnectTimeSeconds { get; init; }
    public decimal? MilkKgAverage { get; init; }
    public decimal? MilkKgDeviation { get; init; }
    public decimal? MaxMilkSpeed { get; init; }
    public decimal? MilkPerBoxTime { get; init; }
    public int? TimeMilking { get; init; }
    public int? TimeFree { get; init; }
    public int? TimeRefusing { get; init; }
    public int? TimeAccustomizing { get; init; }
    public int? TimeCleaning { get; init; }
    public int? PreTreatmentTime { get; init; }
    public int? MilkDuration { get; init; }
    public int? PostTreatmentTime { get; init; }
    public int? TreatmentTime { get; init; }
    public decimal? UdderScans { get; init; }
    public decimal? FrontScans { get; init; }
    public decimal? RearScans { get; init; }
    public int? CowsFed { get; init; }
    public int? FeedVisits { get; init; }
    public decimal? Feed1 { get; init; }
    public decimal? Feed2 { get; init; }
    public decimal? Feed3 { get; init; }
    public decimal? Feed4 { get; init; }
    public decimal? Feed5 { get; init; }
    public decimal? MilkTimeLF { get; init; }
    public decimal? MilkTimeLR { get; init; }
    public decimal? MilkTimeRF { get; init; }
    public decimal? MilkTimeRR { get; init; }
    public decimal? DeadMilkTimeLF { get; init; }
    public decimal? DeadMilkTimeLR { get; init; }
    public decimal? DeadMilkTimeRF { get; init; }
    public decimal? DeadMilkTimeRR { get; init; }
    public int? ConductivityLF { get; init; }
    public int? ConductivityLR { get; init; }
    public int? ConductivityRF { get; init; }
    public int? ConductivityRR { get; init; }
}

public sealed class RobotVisit
{
    public long VisitId { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime EndedAt { get; init; }
    public bool Milked { get; init; }
    public bool Fed { get; init; }
    public bool Routed { get; init; }
    public bool Refused { get; init; }
    public bool Failed { get; init; }
    public string? RefusalReason { get; init; }
    public int? Interval { get; init; }
    public bool? Accustomizing { get; init; }
    public int? RoutedTo { get; init; }
}

public sealed class RobotMessage
{
    public int MessageId { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? EndedAt { get; init; }
    public DateTime? ResetAt { get; init; }
    public int? Code { get; init; }
    public string? Type { get; init; }
    public string? Text { get; init; }
    public string? LocalText { get; init; }
    public int? Parameter1 { get; init; }
    public int? Parameter2 { get; init; }
    public int? Parameter3 { get; init; }
    public int? Parameter4 { get; init; }
}

public sealed class TankAnalysis
{
    public int AnalysisId { get; init; }
    public DateTime? CollectedAt { get; init; }
    public decimal FatPercent { get; init; }
    public decimal ProteinPercent { get; init; }
    public decimal? LactosePercent { get; init; }
    public int? CellCount { get; init; }
    public decimal? FreeFattyAcids { get; init; }
}

/// <summary>Alles Wichtige zu einem Tier in einem Aufruf.</summary>
public sealed record AnimalOverview(
    Animal Animal,
    Lactation? Lactation,
    HealthAttention? Health,
    IReadOnlyList<DailyMilk> DailyMilk,
    IReadOnlyList<Milking> LastMilkings,
    IReadOnlyList<Diagnosis> LastDiagnoses,
    CurrentState? Current,
    ReproductionState? Reproduction,
    IReadOnlyList<Reminder> OpenReminders);
