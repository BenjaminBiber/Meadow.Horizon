namespace Meadow.Horizon.Data;

// Gesundheit: Euter, Wiederkauen, Behandlungen, Nachschlagelisten.

/// <summary>Auffaelligkeiten am Euter, wie Horizon sie gerade vorberechnet hat.</summary>
public sealed class UdderAttention
{
    public int? AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? Group { get; init; }
    public DateTime? MilkedAt { get; init; }
    public bool? IsLastMilking { get; init; }
    public bool? UdderAlert { get; init; }
    public bool? IsNew { get; init; }
    public int? AlertCount { get; init; }
    public bool? MilkDrop { get; init; }
    public bool? CellCountUdder { get; init; }
    public bool? ConductivityLF { get; init; }
    public bool? ConductivityLR { get; init; }
    public bool? ConductivityRF { get; init; }
    public bool? ConductivityRR { get; init; }
    public bool? ColorLF { get; init; }
    public bool? ColorLR { get; init; }
    public bool? ColorRF { get; init; }
    public bool? ColorRR { get; init; }
    public bool? CellCountLF { get; init; }
    public bool? CellCountLR { get; init; }
    public bool? CellCountRF { get; init; }
    public bool? CellCountRR { get; init; }
}

/// <summary>Wie ein Tier an einem Tag wiedergekaut hat.</summary>
public sealed class RuminationDay
{
    public DateOnly Date { get; init; }
    public int? TimeBetweenBolus { get; init; }
    public int? TimeBetweenChews { get; init; }
    public int? LongestSession { get; init; }
}

/// <summary>Gleitende Summen vom Halsband.</summary>
public sealed class RollingBehaviour
{
    public DateTime Time { get; init; }
    public int Type { get; init; }
    public int? RuminationMinutes { get; init; }
    public int? EatingMinutes { get; init; }
    public int? RestingMinutes { get; init; }
    public int? OtherMinutes { get; init; }
    public int? ActivityTrend { get; init; }
}

/// <summary>Schritt eines Behandlungsplans bei einem Tier.</summary>
public sealed class Treatment
{
    public int TreatmentId { get; init; }
    public int DiagnosisId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? Disease { get; init; }
    public string? Type { get; init; }
    public DateTime PlannedAt { get; init; }
    public bool IsDone { get; init; }
    public DateTime? DoneAt { get; init; }
    public string? Person { get; init; }
}

/// <summary>Medikament mit Wartezeiten.</summary>
public sealed class Medicine
{
    public int MedicineId { get; init; }
    public string? Name { get; init; }
    public string? Brand { get; init; }
    public string? Category { get; init; }
    public string? RegistrationCode { get; init; }
    public bool IsActive { get; init; }
    public decimal MilkWithhold { get; init; }
    public string? MilkWithholdUnit { get; init; }
    public decimal MeatWithhold { get; init; }
    public string? MeatWithholdUnit { get; init; }
    public decimal? AdvisedDosage { get; init; }
    public string? AdvisedDosageUnit { get; init; }
    public int? Treatments { get; init; }
    public int? Interval { get; init; }
    public string? IntervalUnit { get; init; }
    public string? Route { get; init; }
    public int? StorageDays { get; init; }
}

/// <summary>Krankheit aus der Liste des Betriebs.</summary>
public sealed class Disease
{
    public int DiseaseId { get; init; }
    public string? Name { get; init; }
    public string? Category { get; init; }
    public string? Description { get; init; }
    public string? OfficialCode { get; init; }
    public int? CurePeriod { get; init; }
    public bool IsActive { get; init; }
    public int? Diagnoses { get; init; }
}

/// <summary>Ein Schritt eines Behandlungsplans.</summary>
public sealed class TreatmentPlanStep
{
    public int PlanId { get; init; }
    public string? Name { get; init; }
    public string? Type { get; init; }
    public string? Disease { get; init; }
    public bool IsActive { get; init; }
    public string? Advice { get; init; }
    public string? Continuation { get; init; }
    public string? Remarks { get; init; }
    public int? Day { get; init; }
    public int? Hour { get; init; }
    public string? Action { get; init; }
    public string? Medicine { get; init; }
    public decimal? Dosage { get; init; }
    public string? DosageUnit { get; init; }
    public int? Interval { get; init; }
    public string? IntervalUnit { get; init; }
    public int? Times { get; init; }
    public string? Route { get; init; }
}

/// <summary>Haeufigkeit einer Krankheitskategorie.</summary>
public sealed class SickIncidence
{
    public int CategoryId { get; init; }
    public string? Category { get; init; }
    public int? Last90Days { get; init; }
    public int? Reference { get; init; }
}
