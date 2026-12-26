namespace Meadow.Horizon.Data;

// Reproduktion: Stand je Tier, Traechtigkeitsrate, Bullen.

/// <summary>Wo ein Tier im Zyklus steht und was als Naechstes erwartet wird.</summary>
public sealed class ReproductionState
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public string? Status { get; init; }
    public int? LactationNumber { get; init; }
    public int? DaysInMilk { get; init; }
    public DateOnly? LastCalving { get; init; }
    public DateOnly? PreviousCalving { get; init; }
    public int? CalvingInterval { get; init; }
    public DateTime? LastHeat { get; init; }
    public int? DaysSinceHeat { get; init; }
    public int? Inseminations { get; init; }
    public DateTime? LastInsemination { get; init; }
    public int? DaysSinceInsemination { get; init; }
    public string? Sire { get; init; }
    public string? Inseminator { get; init; }
    public string? PregnancyResult { get; init; }
    public DateTime? PregnancyCheckedAt { get; init; }
    public int? DaysPregnant { get; init; }
    public DateOnly? DryOffDate { get; init; }
    public int? DaysDry { get; init; }
    public DateOnly? ExpectedDryOff { get; init; }
    public int? DaysToDryOff { get; init; }
    public DateOnly? ExpectedCalving { get; init; }
    public int? DaysToCalving { get; init; }
    public int? ExpectedCalvingInterval { get; init; }
    public DateOnly? CalculatedAt { get; init; }
    public DateOnly? FirstHeat { get; init; }
    public DateOnly? FirstInsemination { get; init; }
    public int? DaysToFirstHeat { get; init; }
    public int? DaysToFirstInsemination { get; init; }
    public int? DaysOpen { get; init; }
}

/// <summary>Ein Brunstzeitraum der Herde.</summary>
public sealed class PregnancyRate
{
    public int PeriodId { get; init; }
    public int Number { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public int? Eligible { get; init; }
    public int? Inseminated { get; init; }
    public int? Pregnant { get; init; }
    public int? KnownOutcome { get; init; }
}

/// <summary>Bulle.</summary>
public sealed class Sire
{
    public int SireId { get; init; }
    public string? Name { get; init; }
    public string? Code { get; init; }
    public long? Number { get; init; }
    public string? EarTag { get; init; }
    public string? Description { get; init; }
    public int? AnimalId { get; init; }
    public bool OnFarm { get; init; }
    public bool IsActive { get; init; }
    public string? SexedSemen { get; init; }
    public int? Inseminations { get; init; }
}
