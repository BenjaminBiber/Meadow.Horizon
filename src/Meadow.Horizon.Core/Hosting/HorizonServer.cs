using System.Net.Sockets;
using System.Text.Json.Serialization;
using Meadow.Horizon.Api;
using Meadow.Horizon.Data;
using Meadow.Horizon.Mcp;
using Meadow.Horizon.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;

namespace Meadow.Horizon.Hosting;

/// <summary>
/// API und MCP in einem Kestrel. Neue Einstellungen gelten durch Neustart des Servers
/// (nicht des Programms): so gibt es keinen halb umgestellten Zustand.
/// </summary>
public sealed class HorizonServer(
    ServerStatus status, TimeProvider time, Action<ILoggingBuilder> configureLogging,
    Func<HorizonSettings, IHorizonDatabase>? createDatabase = null) : IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private WebApplication? _app;

    public ServerStatus Status => status;

    /// <summary>
    /// Startet oder ersetzt den laufenden Server. Wirft nicht, wenn der Port belegt ist:
    /// das Tray soll dann stehen bleiben und den Grund zeigen.
    /// </summary>
    public async Task<bool> StartAsync(HorizonSettings settings)
    {
        await _gate.WaitAsync();
        try
        {
            await StopCoreAsync(null);
            if (settings.Validate() is { } invalid)
            {
                status.NotListening(invalid);
                return false;
            }

            var app = Build(settings);
            try
            {
                await app.StartAsync();
            }
            catch (Exception ex) when (ex is IOException or SocketException)
            {
                await app.DisposeAsync();
                status.NotListening($"Port {settings.Port} lässt sich nicht öffnen: {ex.Message}");
                return false;
            }

            _app = app;
            status.Listening($"http://localhost:{settings.Port}");
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task StopAsync()
    {
        await _gate.WaitAsync();
        try
        {
            await StopCoreAsync(null);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Haelt die Anzeige im Tray aktuell, auch wenn gerade niemand etwas abfragt.</summary>
    public async Task CheckDatabaseAsync(CancellationToken cancellationToken)
    {
        if (_app is not { } app)
        {
            return;
        }

        try
        {
            await app.Services.GetRequiredService<HorizonQueries>().CountActiveAnimalsAsync(cancellationToken);
        }
        catch (HorizonUnavailableException ex)
        {
            app.Logger.LogWarning("{Message}", ex.Message);
        }
        catch (ObjectDisposedException)
        {
            // Der Server wurde waehrend der Pruefung ersetzt.
        }
    }

    /// <summary>Probiert Einstellungen aus, ohne den laufenden Server anzufassen. Liefert die Zahl aktiver Tiere.</summary>
    public static Task<int> TestConnectionAsync(HorizonSettings settings, CancellationToken cancellationToken) =>
        new HorizonQueries(new SqlHorizonDatabase(settings, new ServerStatus(TimeProvider.System)), TimeProvider.System)
            .CountActiveAnimalsAsync(cancellationToken);

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        _gate.Dispose();
    }

    private async Task StopCoreAsync(string? reason)
    {
        if (_app is not { } app)
        {
            return;
        }

        _app = null;
        status.NotListening(reason);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            await app.StopAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            // Eine haengende Anfrage darf den Neustart nicht aufhalten.
        }

        await app.DisposeAsync();
    }

    private WebApplication Build(HorizonSettings settings)
    {
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions
        {
            // Beim Autostart ist das Arbeitsverzeichnis irgendeines.
            ContentRootPath = AppContext.BaseDirectory,
        });

        // Es zaehlen nur die eigenen Einstellungen - keine Umgebungsvariable und keine
        // herumliegende appsettings.json darf Port oder Adresse verbiegen.
        builder.Configuration.Sources.Clear();
        builder.Logging.ClearProviders();
        configureLogging(builder.Logging);

        builder.WebHost.ConfigureKestrel(kestrel =>
        {
            kestrel.AddServerHeader = false;
            kestrel.Limits.MaxRequestBodySize = 1024 * 1024;
            if (settings.AllowLan)
            {
                kestrel.ListenAnyIP(settings.Port);
            }
            else
            {
                kestrel.ListenLocalhost(settings.Port);
            }
        });

        builder.Services.AddSingleton(settings);
        builder.Services.AddSingleton(status);
        builder.Services.AddSingleton(time);
        builder.Services.AddSingleton(createDatabase?.Invoke(settings) ?? new SqlHorizonDatabase(settings, status));
        builder.Services.AddSingleton<HorizonQueries>();
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<HorizonExceptionHandler>();
        builder.Services.AddOpenApi();
        builder.Services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

        builder.Services
            .AddMcpServer(options =>
            {
                options.ServerInfo = new Implementation
                {
                    Name = "meadow-horizon", Title = "Lely Horizon", Version = AppVersion.Current,
                };
                options.ServerInstructions = HorizonMcp.Instructions;
            })
            .WithHttpTransport(options => options.Stateless = true)
            .WithTools<AnimalTools>(HorizonMcp.Json)
            .WithTools<HerdTools>(HorizonMcp.Json)
            .WithTools<MilkTools>(HorizonMcp.Json)
            .WithTools<FeedingTools>(HorizonMcp.Json)
            .WithTools<ReproductionTools>(HorizonMcp.Json)
            .WithTools<HealthTools>(HorizonMcp.Json)
            .WithTools<RobotTools>(HorizonMcp.Json);

        var app = builder.Build();
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseMiddleware<ApiKeyMiddleware>(settings.ApiKey);
        app.UseRouting();
        app.MapHorizonApi();
        app.MapOpenApi();
        app.MapMcp(HorizonMcp.Path);
        return app;
    }
}
