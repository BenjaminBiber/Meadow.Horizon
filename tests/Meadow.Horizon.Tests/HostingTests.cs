using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Microsoft.Extensions.Logging;

namespace Meadow.Horizon.Tests;

public sealed class HostingTests
{
    [Fact]
    public void Kopiertexte_enthalten_Adresse_und_Schluessel()
    {
        var settings = new HorizonSettings { Port = 6000, ApiKey = "abc" };

        Assert.Equal(["HORIZON_URL=http://stall-pc:6000", "HORIZON_KEY=abc"],
            ConnectionHints.ForMeadow(settings, "stall-pc").Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        Assert.Equal("claude mcp add --transport http horizon http://stall-pc:6000/mcp --header \"Authorization: Bearer abc\"",
            ConnectionHints.ForClaude(settings, "stall-pc"));
        Assert.Equal("localhost", ConnectionHints.Host(settings));
    }

    [Fact]
    public void Fehlerliste_fasst_Wiederholungen_zusammen_und_bleibt_klein()
    {
        var errors = new RecentErrors(new TestTime());

        errors.LogInformation("unwichtig");
        errors.LogWarning("Horizon steht");
        errors.LogWarning("Horizon steht");
        Assert.Equal(["15.03. 12:00  Horizon steht"], errors.Entries);

        for (var i = 0; i < 100; i++)
        {
            errors.LogError("Fehler {Number}", i);
        }

        Assert.Equal(50, errors.Entries.Count);
        Assert.EndsWith("Fehler 99", errors.Entries[0]);
    }
}
