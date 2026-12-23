namespace Meadow.Horizon.Data;

/// <summary>Die Filter, die fast jede Liste versteht. Tage sind einschliesslich gemeint.</summary>
public sealed record ListFilter
{
    public const int DefaultLimit = 500;
    public const int MaxLimit = 5000;

    public int? AnimalId { get; init; }
    public int? DeviceId { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public int? Limit { get; init; }
    public int? Offset { get; init; }
}

/// <summary>Die Anfrage ergibt so keinen Sinn; die Meldung geht an den Aufrufer.</summary>
public sealed class InvalidRequestException(string message) : Exception(message);
