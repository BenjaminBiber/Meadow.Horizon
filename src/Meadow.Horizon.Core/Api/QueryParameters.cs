using System.ComponentModel;
using Meadow.Horizon.Data;

namespace Meadow.Horizon.Api;

// Je Endpunkt nur die Filter, die er wirklich beachtet - so steht nichts Falsches in der OpenAPI-Beschreibung.

internal record PageQuery
{
    [Description("Höchstzahl Zeilen, 1 bis 5000. Ohne Angabe 500.")]
    public int? Limit { get; init; }

    [Description("So viele Zeilen überspringen - zum Weiterblättern, solange hasMore gesetzt ist.")]
    public int? Offset { get; init; }

    public virtual ListFilter ToFilter() => new() { Limit = Limit, Offset = Offset };
}

/// <summary>Fuer den Stand von jetzt: ein Zeitraum haette hier keine Wirkung.</summary>
internal record AnimalPageQuery : PageQuery
{
    [Description("Nur dieses Tier (animalId aus /api/v1/animals, nicht die Halsbandnummer). Ohne Angabe der Bestand.")]
    public int? AnimalId { get; init; }

    public override ListFilter ToFilter() => base.ToFilter() with { AnimalId = AnimalId };
}

internal record RangeQuery : PageQuery
{
    [Description("Erster Tag, einschließlich (JJJJ-MM-TT).")]
    public DateOnly? From { get; init; }

    [Description("Letzter Tag, einschließlich (JJJJ-MM-TT).")]
    public DateOnly? To { get; init; }

    public override ListFilter ToFilter() => base.ToFilter() with { From = From, To = To };
}

internal record AnimalQuery : RangeQuery
{
    [Description("Nur dieses Tier (animalId aus /api/v1/animals, nicht die Halsbandnummer).")]
    public int? AnimalId { get; init; }

    public override ListFilter ToFilter() => base.ToFilter() with { AnimalId = AnimalId };
}

internal record DeviceQuery : RangeQuery
{
    [Description("Nur dieses Gerät (deviceId aus /api/v1/robots).")]
    public int? DeviceId { get; init; }

    public override ListFilter ToFilter() => base.ToFilter() with { DeviceId = DeviceId };
}

internal record VisitQuery : AnimalQuery
{
    [Description("Nur dieses Gerät (deviceId aus /api/v1/robots).")]
    public int? DeviceId { get; init; }

    public override ListFilter ToFilter() => base.ToFilter() with { DeviceId = DeviceId };
}
