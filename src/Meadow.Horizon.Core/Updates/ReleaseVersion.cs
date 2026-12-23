namespace Meadow.Horizon.Updates;

/// <summary>Versionen der Form 1.2.3. Alles andere (etwa 0.0.0-dev) ist kein Release.</summary>
public static class ReleaseVersion
{
    public static Version? Parse(string? text)
    {
        var trimmed = text?.Trim().TrimStart('v', 'V');
        return Version.TryParse(trimmed, out var version) && version is { Build: >= 0, Revision: -1 } ? version : null;
    }
}
