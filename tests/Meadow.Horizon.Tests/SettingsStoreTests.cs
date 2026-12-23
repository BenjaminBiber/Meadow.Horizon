using Meadow.Horizon.Settings;

namespace Meadow.Horizon.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly SettingsStore _store = new(Path.Combine(Path.GetTempPath(), $"mh-{Guid.NewGuid():N}"));

    public void Dispose()
    {
        if (Directory.Exists(_store.Directory))
        {
            Directory.Delete(_store.Directory, recursive: true);
        }
    }

    [Fact]
    public void Erster_Start_erzeugt_einen_Schluessel_und_behaelt_ihn()
    {
        var (first, isFirstRun) = _store.Load();
        var (second, isSecondRun) = _store.Load();

        Assert.True(isFirstRun);
        Assert.False(isSecondRun);
        Assert.Equal(64, first.ApiKey.Length);
        Assert.Equal(first, second);
        Assert.False(first.AllowLan);
        Assert.Null(first.Validate());
    }

    [Fact]
    public void Kaputte_Datei_bleibt_liegen_statt_ueberschrieben_zu_werden()
    {
        Directory.CreateDirectory(_store.Directory);
        File.WriteAllText(_store.FilePath, "{ kaputt");

        Assert.Throws<InvalidDataException>(() => _store.Load());

        Assert.Equal("{ kaputt", File.ReadAllText(_store.FilePath));
    }

    [Fact]
    public void Validierung_nennt_den_Fehler()
    {
        var valid = new HorizonSettings { ApiKey = HorizonSettings.NewApiKey() };

        Assert.Contains("Port", (valid with { Port = 80 }).Validate());
        Assert.Contains("Schlüssel", (valid with { ApiKey = "kurz" }).Validate());
        Assert.Contains("Pooling=false", (valid with { ConnectionString = "Server=.;Database=Lely" }).Validate());
        Assert.NotNull((valid with { ConnectionString = "Unsinn=1" }).Validate());
        Assert.NotNull((valid with { ConnectionString = "" }).Validate());
    }
}
