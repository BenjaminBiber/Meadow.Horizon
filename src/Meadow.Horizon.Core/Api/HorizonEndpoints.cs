using Meadow.Horizon.Data;
using Meadow.Horizon.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace Meadow.Horizon.Api;

/// <summary>Die REST-API. Ausschliesslich GET: hier wird nichts geschrieben.</summary>
internal static class HorizonEndpoints
{
    public static void MapHorizonApi(this IEndpointRouteBuilder app)
    {
        app.MapGet(ApiKeyMiddleware.HealthPath, (ServerStatus status) =>
                new HealthResponse("ok", AppVersion.Current, status.DatabaseReachable))
            .WithTags("Status").WithSummary("Läuft die API? Ohne Schlüssel erreichbar.");

        var v1 = app.MapGroup("/api/v1");

        v1.MapGet("/status", GetStatusAsync)
            .WithTags("Status").WithSummary("Prüft die Verbindung zu Horizon.");

        var animals = v1.MapGroup("").WithTags("Tiere");
        animals.MapGet("/animals", (HorizonQueries q, CancellationToken ct,
                    bool? active, string? search, int? groupId, int? locationId) =>
                q.GetAnimalsAsync(active, search, groupId, locationId, ct))
            .WithSummary("Alle Tiere, auch abgegangene. active=true liefert nur den Bestand; " +
                         "search trifft Halsbandnummer, Ohrmarke und Name.");
        animals.MapGet("/animals/{animalId:int}",
                async Task<Results<Ok<Animal>, ProblemHttpResult>> (HorizonQueries q, int animalId, CancellationToken ct) =>
                    await q.GetAnimalAsync(animalId, ct) is { } animal ? TypedResults.Ok(animal) : NoSuchAnimal(animalId))
            .WithSummary("Ein Tier.");
        animals.MapGet("/animals/{animalId:int}/overview",
                async Task<Results<Ok<AnimalOverview>, ProblemHttpResult>> (HorizonQueries q, int animalId, CancellationToken ct) =>
                    await q.GetAnimalOverviewAsync(animalId, ct) is { } overview ? TypedResults.Ok(overview) : NoSuchAnimal(animalId))
            .WithSummary("Ein Tier mit Laktation, Auffälligkeiten, letzter Milch und letzten Diagnosen.");
        animals.MapGet("/groups", (HorizonQueries q, CancellationToken ct) => q.GetGroupsAsync(ct))
            .WithSummary("Gruppen mit Zahl der aktiven Tiere.");
        animals.MapGet("/locations", (HorizonQueries q, CancellationToken ct) => q.GetLocationsAsync(ct))
            .WithSummary("Standorte mit Zahl der aktiven Tiere.");
        animals.MapGet("/transfers", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetTransfersAsync(p.ToFilter(), ct))
            .WithSummary("Zu- und Abgänge.");

        var milk = v1.MapGroup("/milk").WithTags("Milch");
        milk.MapGet("/daily", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDailyMilkAsync(p.ToFilter(), ct))
            .WithSummary("Tagesmilch je Tier.");
        milk.MapGet("/visits", (HorizonQueries q, [AsParameters] VisitQuery p, CancellationToken ct) =>
                q.GetMilkingsAsync(p.ToFilter(), ct))
            .WithSummary("Einzelne Melkungen mit Werten je Euterviertel.");

        var reproduction = v1.MapGroup("/reproduction").WithTags("Reproduktion");
        reproduction.MapGet("/lactations",
                (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct, bool latestOnly = false) =>
                    q.GetLactationsAsync(p.ToFilter(), latestOnly, ct))
            .WithSummary("Laktationen; der Zeitraum meint das Kalbedatum.");
        reproduction.MapGet("/inseminations", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetInseminationsAsync(p.ToFilter(), ct))
            .WithSummary("Besamungen.");
        reproduction.MapGet("/pregnancies", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetPregnancyChecksAsync(p.ToFilter(), ct))
            .WithSummary("Trächtigkeitsuntersuchungen.");
        reproduction.MapGet("/heats", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetHeatsAsync(p.ToFilter(), ct))
            .WithSummary("Brunsten.");

        var health = v1.MapGroup("/health").WithTags("Gesundheit");
        health.MapGet("/attention", (HorizonQueries q, CancellationToken ct, int? animalId, bool onlyFlagged = true) =>
                q.GetHealthAttentionAsync(animalId, onlyFlagged, ct))
            .WithSummary("Die aktuelle Aufmerksamkeitsliste von Horizon.");
        health.MapGet("/activity", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetActivityAsync(p.ToFilter(), ct))
            .WithSummary("Aktivität und Wiederkauen im Zweistundentakt. animalId ist Pflicht.");
        health.MapGet("/daily", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDailyBehaviourAsync(p.ToFilter(), ct))
            .WithSummary("Wiederkauen, Fressen und Ruhen je Tag. animalId ist Pflicht.");
        health.MapGet("/risk", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetSickRiskAsync(p.ToFilter(), ct))
            .WithSummary("Verlauf der von Horizon berechneten Krankheitswahrscheinlichkeit. animalId ist Pflicht.");
        health.MapGet("/diagnoses", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDiagnosesAsync(p.ToFilter(), ct))
            .WithSummary("Diagnosen mit Wartezeiten.");
        health.MapGet("/medications", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetMedicationsAsync(p.ToFilter(), ct))
            .WithSummary("Eingesetzte Medikamente.");

        v1.MapGet("/feeding/daily", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDailyFeedAsync(p.ToFilter(), ct))
            .WithTags("Fütterung").WithSummary("Kraftfutter je Tier, Tag und Futter.");

        var robots = v1.MapGroup("/robots").WithTags("Roboter");
        robots.MapGet("", (HorizonQueries q, CancellationToken ct) => q.GetDevicesAsync(ct))
            .WithSummary("Alle Geräte mit Status und letztem Verschleißteilwechsel.");
        robots.MapGet("/performance", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetRobotPerformanceAsync(p.ToFilter(), ct))
            .WithSummary("Tagesleistung je Roboter.");
        robots.MapGet("/visits", (HorizonQueries q, [AsParameters] VisitQuery p, CancellationToken ct) =>
                q.GetRobotVisitsAsync(p.ToFilter(), ct))
            .WithSummary("Alle Besuche, auch abgewiesene und reine Futterbesuche.");
        robots.MapGet("/messages", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetRobotMessagesAsync(p.ToFilter(), ct))
            .WithSummary("Meldungen und Alarme der Geräte.");
        robots.MapGet("/tank", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetTankAnalysesAsync(p.ToFilter(), ct))
            .WithSummary("Tankmilchproben.");
    }

    /// <summary>Antwortet auch bei gestoerter Datenbank mit 200: die Stoerung ist ja die Auskunft.</summary>
    internal static async Task<StatusResponse> GetStatusAsync(
        HorizonQueries queries, ServerStatus status, CancellationToken cancellationToken)
    {
        int? animals = null;
        string? error = null;
        try
        {
            animals = await queries.CountActiveAnimalsAsync(cancellationToken);
        }
        catch (HorizonUnavailableException ex)
        {
            error = ex.Message;
        }

        return new StatusResponse(AppVersion.Current, error is null, error, animals, status.LastSuccessUtc);
    }

    private static ProblemHttpResult NoSuchAnimal(int animalId) => TypedResults.Problem(
        $"Ein Tier mit der animalId {animalId} gibt es in Horizon nicht.", statusCode: StatusCodes.Status404NotFound);
}

/// <summary>DatabaseReachable fehlt, solange noch keine Abfrage gelaufen ist.</summary>
internal sealed record HealthResponse(string Status, string Version, bool? DatabaseReachable);

internal sealed record StatusResponse(
    string Version, bool DatabaseReachable, string? Error, int? ActiveAnimals, DateTimeOffset? LastSuccessUtc);
