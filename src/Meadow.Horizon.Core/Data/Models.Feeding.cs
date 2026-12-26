namespace Meadow.Horizon.Data;

// Fuetterung: Besuche, Futtersorten, Futtertabellen, Kosten.

/// <summary>Futter bei einem Besuch.</summary>
public sealed class FeedVisit
{
    public long VisitId { get; init; }
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int DeviceId { get; init; }
    public string? Device { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime EndedAt { get; init; }
    public int FeedId { get; init; }
    public string? Feed { get; init; }
    public int? Credit { get; init; }
    public int? Intake { get; init; }
}

/// <summary>Futtersorte mit Preis und Inhaltsstoffen.</summary>
public sealed class Feed
{
    public int FeedId { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Type { get; init; }
    public bool IsActive { get; init; }
    public decimal? Price { get; init; }
    public decimal? DryMatter { get; init; }
    public string? DryMatterUnit { get; init; }
    public decimal? Protein { get; init; }
    public string? ProteinUnit { get; init; }
    public decimal? Energy { get; init; }
    public string? EnergyUnit { get; init; }
    public decimal? Organic { get; init; }
    public string? OrganicUnit { get; init; }
    public int? Structure { get; init; }
    public int? TotalContent { get; init; }
    public int? AttentionLevel { get; init; }
    public DateTime? LastFilledAt { get; init; }
}

/// <summary>Fruehere und heutige Preise einer Futtersorte.</summary>
public sealed class FeedPrice
{
    public int PriceId { get; init; }
    public int FeedId { get; init; }
    public string? Feed { get; init; }
    public DateTime ChangedAt { get; init; }
    public decimal? Price { get; init; }
    public decimal? DryMatter { get; init; }
}

/// <summary>Eine Stufe der Futtertabelle.</summary>
public sealed class FeedTableRow
{
    public string? Kind { get; init; }
    public int TableId { get; init; }
    public string? TableName { get; init; }
    public int? GroupId { get; init; }
    public int? AnimalId { get; init; }
    public int RowId { get; init; }
    public int? ParentRowId { get; init; }
    public string? DayType { get; init; }
    public int? Day { get; init; }
    public decimal? MilkKg { get; init; }
    public bool IsHidden { get; init; }
    public int? FeedId { get; init; }
    public string? Feed { get; init; }
    public decimal? Amount { get; init; }
}

/// <summary>Was ein Tier von einem Futter bekommen soll.</summary>
public sealed class FeedTarget
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public int FeedId { get; init; }
    public string? Feed { get; init; }
    public decimal? CalculatedAmount { get; init; }
    public DateTime? CalculatedAt { get; init; }
    public decimal? FixedAmount { get; init; }
    public DateTime? FixedUntil { get; init; }
    public decimal? MinPerVisit { get; init; }
    public decimal? MaxPerVisit { get; init; }
    public int? FeedSpeed { get; init; }
    public decimal? MaxIncreasePerDay { get; init; }
    public decimal? MaxDecreasePerDay { get; init; }
}

/// <summary>Futter eines Standorts an einem Tag.</summary>
public sealed class LocationFeed
{
    public DateOnly? Date { get; init; }
    public int? LocationId { get; init; }
    public string? Location { get; init; }
    public int? FeedId { get; init; }
    public string? Feed { get; init; }
    public int? Cows { get; init; }
    public long? Amount { get; init; }
    public long? DryMatter { get; init; }
    public decimal? Costs { get; init; }
}

/// <summary>Empfehlung von Horizons dynamischer Fuetterung.</summary>
public sealed class FeedAdvice
{
    public int AnimalId { get; init; }
    public long? CollarNumber { get; init; }
    public DateOnly Date { get; init; }
    public decimal? MilkPrice { get; init; }
    public decimal? OptimalConcentrate { get; init; }
    public decimal? OptimalInterval { get; init; }
    public decimal? PracticalConcentrate { get; init; }
    public decimal? PracticalInterval { get; init; }
}
