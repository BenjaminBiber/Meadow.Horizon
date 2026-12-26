using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using Meadow.Horizon.Data;
using Meadow.Horizon.Hosting;
using Meadow.Horizon.Settings;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Meadow.Horizon.Tests;

/// <summary>Startet den echten Server auf einem freien Port und spricht ihn ueber HTTP an.</summary>
public sealed class HorizonServerTests : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly FakeDatabase _database = new();
    private readonly HorizonSettings _settings = new() { Port = FreePort(), ApiKey = HorizonSettings.NewApiKey() };
    private readonly HorizonServer _server;
    private readonly HttpClient _anonymous;
    private readonly HttpClient _client;

    public HorizonServerTests()
    {
        _server = Server();
        _anonymous = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{_settings.Port}") };
        _client = new HttpClient { BaseAddress = _anonymous.BaseAddress };
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
    }

    public async ValueTask InitializeAsync() =>
        Assert.True(await _server.StartAsync(_settings), _server.Status.ListenError);

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        _anonymous.Dispose();
        await _server.DisposeAsync();
    }

    [Theory]
    [InlineData("/api/v1/animals")]
    [InlineData("/api/v1/status")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/mcp")]
    [InlineData("/api/health/")]
    [InlineData("/api/health/x")]
    [InlineData("/gibt-es-nicht")]
    public async Task Ohne_Schluessel_geht_nichts(string path)
    {
        using var response = await _anonymous.GetAsync(path, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(_database.Calls);
    }

    [Fact]
    public async Task Falscher_Schluessel_wird_abgelehnt_und_zaehlt_nicht_als_Aufruf()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/animals");
        request.Headers.Add("X-Api-Key", _settings.ApiKey[..^1]);

        using var response = await _anonymous.SendAsync(request, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(_server.Status.LastRequestUtc);
    }

    [Fact]
    public async Task Health_ist_offen_und_verraet_nichts_ueber_die_Herde()
    {
        var health = await _anonymous.GetFromJsonAsync<JsonElement>("/api/health", Ct);

        Assert.Equal("ok", health.GetProperty("status").GetString());
        Assert.Equal(["status", "version"], health.EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task Tiere_kommen_so_an_wie_Meadow_sie_liest()
    {
        _database.Returns(new Animal { AnimalId = 7, CollarNumber = 123, EarTag = "DE 1", IsGone = true, Location = "Stall", Group = "A" });
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/animals");
        request.Headers.Add("X-Api-Key", _settings.ApiKey);

        using var response = await _anonymous.SendAsync(request, Ct);
        var animal = (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("items")[0];

        Assert.Equal(7, animal.GetProperty("animalId").GetInt32());
        Assert.Equal(123, animal.GetProperty("collarNumber").GetInt64());
        Assert.Equal("DE 1", animal.GetProperty("earTag").GetString());
        Assert.True(animal.GetProperty("isGone").GetBoolean());
        Assert.Equal("Stall", animal.GetProperty("location").GetString());
        Assert.Equal("A", animal.GetProperty("group").GetString());
        Assert.False(animal.TryGetProperty("name", out _));
        Assert.NotNull(_server.Status.LastRequestUtc);
    }

    [Theory]
    [InlineData("/api/v1/milk/daily?limit=0", "limit")]
    [InlineData("/api/v1/milk/daily?from=2020-01-01", "Zeitraum")]
    [InlineData("/api/v1/health/activity", "animalId")]
    public async Task Unsinnige_Anfragen_nennen_den_Grund(string path, string expected)
    {
        using var response = await _client.GetAsync(path, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(expected, (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("/api/v1/milk/daily?from=gestern", HttpStatusCode.BadRequest)]
    [InlineData("/api/v1/animals/1", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/animals/1/overview", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/animals/1%20OR%201=1", HttpStatusCode.NotFound)]
    public async Task Fehlerhafte_Pfade_und_Werte(string path, HttpStatusCode expected)
    {
        using var response = await _client.GetAsync(path, Ct);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Gestoerte_Datenbank_ergibt_503_und_im_Status_den_Grund()
    {
        _database.Error = new HorizonUnavailableException("Horizon ist aus.");

        using var response = await _client.GetAsync("/api/v1/animals", Ct);
        var status = await _client.GetFromJsonAsync<JsonElement>("/api/v1/status", Ct);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.False(status.GetProperty("databaseReachable").GetBoolean());
        Assert.Equal("Horizon ist aus.", status.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Unerwartete_Fehler_verraten_keine_Einzelheiten()
    {
        _database.Error = new InvalidOperationException("geheim");

        using var response = await _client.GetAsync("/api/v1/animals", Ct);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("geheim", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task Es_gibt_nur_GET_und_jeder_Endpunkt_antwortet()
    {
        var api = await _client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", Ct);
        var paths = api.GetProperty("paths").EnumerateObject().ToList();

        Assert.True(paths.Count >= 60, $"Nur {paths.Count} Endpunkte.");
        _database.Returns(1);
        foreach (var path in paths)
        {
            Assert.Equal(["get"], path.Value.EnumerateObject().Select(m => m.Name));

            using var ok = await _client.GetAsync(path.Name.Replace("{animalId}", "1") + "?animalId=1", Ct);
            Assert.True(ok.IsSuccessStatusCode || path.Name.Contains("{animalId}"), $"{path.Name}: {ok.StatusCode}");

            using var post = await _client.PostAsync(path.Name.Replace("{animalId}", "1"), null, Ct);
            Assert.Equal(HttpStatusCode.MethodNotAllowed, post.StatusCode);
        }
    }

    [Fact]
    public async Task MCP_bietet_nur_lesende_Werkzeuge()
    {
        await using var mcp = await ConnectMcpAsync();

        var tools = await mcp.ListToolsAsync(cancellationToken: Ct);

        Assert.True(tools.Count >= 55, $"Nur {tools.Count} Werkzeuge.");
        Assert.All(tools, t => Assert.True(t.ProtocolTool.Annotations?.ReadOnlyHint, t.Name));
        Assert.All(tools, t => Assert.False(string.IsNullOrWhiteSpace(t.Description), t.Name));
        Assert.DoesNotContain(tools, t => t.JsonSchema.GetRawText().Contains("sql", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("animalId", mcp.ServerInstructions);
    }

    [Fact]
    public async Task Jedes_MCP_Werkzeug_laesst_sich_aufrufen()
    {
        _database.Returns(new Animal { AnimalId = 1, Name = "Größe" });
        await using var mcp = await ConnectMcpAsync();

        foreach (var tool in await mcp.ListToolsAsync(cancellationToken: Ct))
        {
            var needsAnimal = tool.JsonSchema.GetProperty("properties").TryGetProperty("animalId", out _);
            var result = await mcp.CallToolAsync(tool.Name,
                needsAnimal ? new Dictionary<string, object?> { ["animalId"] = 1 } : [], cancellationToken: Ct);
            Assert.True(result.IsError is not true, $"{tool.Name}: {Text(result)}");
        }
    }

    [Fact]
    public async Task MCP_blaettert_und_nennt_Fehler_im_Klartext()
    {
        _database.Returns(new Animal { AnimalId = 1, Name = "Größe" }, new Animal { AnimalId = 2 }, new Animal { AnimalId = 3 });
        await using var mcp = await ConnectMcpAsync();

        var page = Text(await mcp.CallToolAsync("find_animals", new Dictionary<string, object?> { ["limit"] = 1 }, cancellationToken: Ct));
        Assert.Contains("Größe", page);
        Assert.Contains("\"hasMore\":true", page);

        var tooLong = await mcp.CallToolAsync("get_daily_milk", new Dictionary<string, object?> { ["from"] = "2020-01-01" }, cancellationToken: Ct);
        Assert.True(tooLong.IsError);
        Assert.Contains("Zeitraum", Text(tooLong));
    }

    [Fact]
    public async Task Belegter_Port_wird_gemeldet_statt_abzustuerzen()
    {
        await using var second = Server();

        Assert.False(await second.StartAsync(_settings));

        Assert.Contains(_settings.Port.ToString(), second.Status.ListenError);
        Assert.Null(second.Status.ListeningOn);
    }

    [Fact]
    public async Task Neue_Einstellungen_gelten_sofort()
    {
        var changed = _settings with { ApiKey = HorizonSettings.NewApiKey() };
        Assert.True(await _server.StartAsync(changed), _server.Status.ListenError);

        using var old = await _client.GetAsync("/api/v1/animals", Ct);
        Assert.Equal(HttpStatusCode.Unauthorized, old.StatusCode);

        await _server.StopAsync();
        Assert.Null(_server.Status.ListeningOn);
        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetAsync("/api/health", Ct));
    }

    [Fact]
    public async Task Ohne_Freigabe_lauscht_nur_dieser_PC()
    {
        var address = (await Dns.GetHostAddressesAsync(Dns.GetHostName(), AddressFamily.InterNetwork, Ct))
            .FirstOrDefault(a => !IPAddress.IsLoopback(a));
        Assert.SkipWhen(address is null, "Dieser Rechner hat keine LAN-Adresse.");
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var url = $"http://{address}:{_settings.Port}/api/health";

        await Assert.ThrowsAnyAsync<Exception>(() => client.GetAsync(url, Ct));

        Assert.True(await _server.StartAsync(_settings with { AllowLan = true }), _server.Status.ListenError);
        using var response = await client.GetAsync(url, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private HorizonServer Server() =>
        new(new ServerStatus(new TestTime()), new TestTime(), logging => logging.SetMinimumLevel(LogLevel.None), _ => _database);

    private Task<McpClient> ConnectMcpAsync() => McpClient.CreateAsync(
        new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(_client.BaseAddress!, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp,
            AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {_settings.ApiKey}" },
        }), cancellationToken: Ct);

    private static string Text(CallToolResult result) =>
        string.Concat(result.Content.OfType<TextContentBlock>().Select(b => b.Text));

    private static int FreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
