namespace Meadow.Horizon.Tests;

/// <summary>Sonntag, 15.03.2026, 12 Uhr.</summary>
internal sealed class TestTime : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(2026, 3, 15, 12, 0, 0, TimeSpan.Zero);
}
