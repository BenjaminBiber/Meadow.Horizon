using System.Net;
using System.Security.Cryptography;
using System.Text;
using Meadow.Horizon.Updates;

namespace Meadow.Horizon.Tests;

public sealed class UpdateTests : IDisposable
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private static readonly byte[] NewExe = Encoding.UTF8.GetBytes("neu");

    private readonly string _directory = Directory.CreateTempSubdirectory("mh-").FullName;

    private string Exe => Path.Combine(_directory, "Meadow.Horizon.exe");

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Theory]
    [InlineData("0.1.0", true)]
    [InlineData("0.2.0", false)]
    [InlineData("0.10.0", false)]
    [InlineData("0.0.0-dev", false)]
    public async Task Meldet_nur_neuere_Versionen(string current, bool expected)
    {
        var update = await Checker(Release()).CheckAsync(current, Ct);

        Assert.Equal(expected, update is not null);
    }

    [Theory]
    [InlineData("\"digest\":null", null)]
    [InlineData(null, "https://example.com/Meadow.Horizon.exe")]
    public async Task Ohne_Pruefsumme_oder_von_fremder_Adresse_gibt_es_kein_Update(string? digest, string? url)
    {
        Assert.Null(await Checker(Release(digest, url)).CheckAsync("0.1.0", Ct));
    }

    [Fact]
    public async Task Laden_tauschen_und_aufraeumen()
    {
        await File.WriteAllTextAsync(Exe, "alt", Ct);
        var checker = Checker(Release());
        var update = (await checker.CheckAsync("0.1.0", Ct))!;

        await checker.DownloadAsync(update, ExecutableSwap.DownloadPath(Exe), Ct);
        ExecutableSwap.Apply(Exe);

        Assert.Equal("neu", await File.ReadAllTextAsync(Exe, Ct));
        Assert.Equal("alt", await File.ReadAllTextAsync(ExecutableSwap.BackupPath(Exe), Ct));

        ExecutableSwap.CleanUp(Exe);
        Assert.Equal([Exe], Directory.GetFiles(_directory));
    }

    [Fact]
    public async Task Falsche_Pruefsumme_laesst_nichts_liegen()
    {
        var target = ExecutableSwap.DownloadPath(Exe);
        var update = new AvailableUpdate(new Version(0, 2, 0),
            new Uri("https://github.com/BenjaminBiber/Meadow.Horizon/releases/download/v0.2.0/Meadow.Horizon.exe"),
            new string('0', 64), NewExe.Length, new Uri("https://github.com"));

        await Assert.ThrowsAsync<UpdateException>(() => Checker("").DownloadAsync(update, target, Ct));

        Assert.False(File.Exists(target));
    }

    [Fact]
    public void Fehlt_die_neue_Datei_bleibt_die_alte()
    {
        File.WriteAllText(Exe, "alt");

        Assert.Throws<UpdateException>(() => ExecutableSwap.Apply(Exe));

        Assert.Equal("alt", File.ReadAllText(Exe));
    }

    [Fact]
    public void Rueckweg_stellt_die_alte_EXE_wieder_her()
    {
        File.WriteAllText(Exe, "alt");
        File.WriteAllText(ExecutableSwap.DownloadPath(Exe), "neu");
        ExecutableSwap.Apply(Exe);

        ExecutableSwap.Rollback(Exe);

        Assert.Equal("alt", File.ReadAllText(Exe));
    }

    [Fact]
    public async Task GitHub_nicht_erreichbar_ist_ein_lesbarer_Fehler()
    {
        var checker = new UpdateChecker(new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.Forbidden))));

        await Assert.ThrowsAsync<UpdateException>(() => checker.CheckAsync("0.1.0", Ct));
    }

    private static UpdateChecker Checker(string release) => new(new HttpClient(new Handler(request =>
        new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = request.RequestUri!.Host == "api.github.com"
                ? new StringContent(release, Encoding.UTF8, "application/json")
                : new ByteArrayContent(NewExe),
        })));

    private static string Release(string? digest = null, string? url = null) => $$"""
        {"tag_name":"v0.2.0","draft":false,"prerelease":false,"assets":[{"name":"Meadow.Horizon.exe","size":{{NewExe.Length}},
        {{digest ?? $"\"digest\":\"sha256:{Convert.ToHexStringLower(SHA256.HashData(NewExe))}\""}},
        "browser_download_url":"{{url ?? "https://github.com/BenjaminBiber/Meadow.Horizon/releases/download/v0.2.0/Meadow.Horizon.exe"}}"}]}
        """;

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
