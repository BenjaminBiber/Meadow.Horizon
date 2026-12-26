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
            .WithSummary("Ein Tier mit Laktation, Auffälligkeiten, letzter Milch, letzten Diagnosen, Reproduktion und Erinnerungen.");
        animals.MapGet("/groups", (HorizonQueries q, CancellationToken ct) => q.GetGroupsAsync(ct))
            .WithSummary("Gruppen mit Zahl der aktiven Tiere.");
        animals.MapGet("/locations", (HorizonQueries q, CancellationToken ct) => q.GetLocationsAsync(ct))
            .WithSummary("Standorte mit Zahl der aktiven Tiere.");
        animals.MapGet("/transfers", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetTransfersAsync(p.ToFilter(), ct))
            .WithSummary("Zu- und Abgänge.");
        animals.MapGet("/animals/current", (HorizonQueries q, [AsParameters] AnimalPageQuery p, CancellationToken ct) =>
                q.GetCurrentStatesAsync(p.ToFilter(), ct))
            .WithSummary("Stand jetzt je Tier: letzter Besuch, letzte Melkung, Abweisungen und Fehlmelkungen " +
                         "seither, Milch von heute.");
        animals.MapGet("/animals/location-history", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetLocationHistoryAsync(p.ToFilter(), ct))
            .WithSummary("Wann stand welches Tier an welchem Standort?");
        animals.MapGet("/animals/scores", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetScoresAsync(p.ToFilter(), ct))
            .WithSummary("Körperkondition, Klauennote, Gewicht, Temperatur und BHB, wie von Hand erfasst.");
        animals.MapGet("/animals/reminders", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetRemindersAsync(p.ToFilter(), ct))
            .WithSummary("Erinnerungen zu Tieren.");
        animals.MapGet("/animals/notes", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetNotesAsync(p.ToFilter(), ct))
            .WithSummary("Notizen zu Tieren.");
        animals.MapGet("/animals/settings", (HorizonQueries q, [AsParameters] AnimalPageQuery p, CancellationToken ct) =>
                q.GetAnimalSettingsAsync(p.ToFilter(), ct))
            .WithSummary("Einstellungen je Tier: Viertel, Melkerlaubnis je Laktationsphase, Vakuum, Pulsation, " +
                         "Weide, Fristen.");

        var herd = v1.MapGroup("").WithTags("Herde");
        herd.MapGet("/herd/daily", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetHerdDaysAsync(p.ToFilter(), ct))
            .WithSummary("Tageszahlen der Herde und je Gruppe: Milch, Melkungen, Inhaltsstoffe, Futter, Kosten " +
                         "und Erlös.");
        herd.MapGet("/herd/locations", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetLocationDaysAsync(p.ToFilter(), ct))
            .WithSummary("Tageszahlen je Standort: Kühe, Milch, Gewicht, Futter und Futterkosten.");
        herd.MapGet("/herd/kpis", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetKpisAsync(p.ToFilter(), ct))
            .WithSummary("Verlauf der Kennzahlen, die Horizon auf der Startseite zeigt.");
        herd.MapGet("/herd/tasks", (HorizonQueries q, CancellationToken ct) => q.GetFarmTasksAsync(ct))
            .WithSummary("Wiederkehrende Aufgaben mit letzter Erledigung.");
        herd.MapGet("/system", (HorizonQueries q, CancellationToken ct) => q.GetSystemInfoAsync(ct))
            .WithSummary("Horizon selbst: Version, letzte Sicherung, letzte Datenbankprüfung.");

        var milk = v1.MapGroup("/milk").WithTags("Milch");
        milk.MapGet("/daily", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDailyMilkAsync(p.ToFilter(), ct))
            .WithSummary("Tagesmilch je Tier.");
        milk.MapGet("/visits", (HorizonQueries q, [AsParameters] VisitQuery p, CancellationToken ct) =>
                q.GetMilkingsAsync(p.ToFilter(), ct))
            .WithSummary("Einzelne Melkungen mit Werten je Euterviertel.");
        milk.MapGet("/quarters", (HorizonQueries q, [AsParameters] VisitQuery p, CancellationToken ct) =>
                q.GetMilkingQuartersAsync(p.ToFilter(), ct))
            .WithSummary("Je Melkung und Euterviertel: Menge, Zeiten, Leitfähigkeit, Farbe, Zellzahl, Warnungen, " +
                         "Zitzenlage.");
        milk.MapGet("/official", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetOfficialMilkAsync(p.ToFilter(), ct))
            .WithSummary("Ergebnisse der Milchleistungsprüfung. Ohne Zeitraum die letzten 90 Tage.");
        milk.MapGet("/separations", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetSeparationsAsync(p.ToFilter(), ct))
            .WithSummary("Milchseparation: wessen Milch wann nicht in den Tank geht.");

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
        reproduction.MapGet("/current", (HorizonQueries q, [AsParameters] AnimalPageQuery p, CancellationToken ct) =>
                q.GetReproductionStatesAsync(p.ToFilter(), ct))
            .WithSummary("Stand der Reproduktion je Tier: Laktationstage, letzte Brunst und Besamung, erwartetes " +
                         "Trockenstellen und Kalben.");
        reproduction.MapGet("/pregnancy-rate", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetPregnancyRatesAsync(p.ToFilter(), ct))
            .WithSummary("Je Brunstzeitraum: wie viele Tiere besamungsfähig waren, besamt und tragend wurden.");
        reproduction.MapGet("/sires", (HorizonQueries q, CancellationToken ct) => q.GetSiresAsync(ct))
            .WithSummary("Bullen mit Zahl der Besamungen.");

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
        health.MapGet("/udder", (HorizonQueries q, CancellationToken ct, int? animalId, bool onlyFlagged = true) =>
                q.GetUdderHealthAsync(animalId, onlyFlagged, ct))
            .WithSummary("Die aktuelle Eutergesundheitsliste je Viertel.");
        health.MapGet("/rumination", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetRuminationAsync(p.ToFilter(), ct))
            .WithSummary("Kautakt und längste Wiederkauphase je Tag. animalId ist Pflicht.");
        health.MapGet("/rolling", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetRollingBehaviourAsync(p.ToFilter(), ct))
            .WithSummary("Wiederkauen, Fressen und Ruhen als gleitende Summe vom Halsband. animalId ist Pflicht.");
        health.MapGet("/treatments", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetTreatmentsAsync(p.ToFilter(), ct))
            .WithSummary("Geplante und erledigte Behandlungsschritte.");
        health.MapGet("/medicines", (HorizonQueries q, CancellationToken ct) => q.GetMedicinesAsync(ct))
            .WithSummary("Medikamentenliste mit Wartezeiten und empfohlener Dosierung.");
        health.MapGet("/diseases", (HorizonQueries q, CancellationToken ct) => q.GetDiseasesAsync(ct))
            .WithSummary("Krankheiten mit Zahl der Diagnosen.");
        health.MapGet("/treatment-plans", (HorizonQueries q, CancellationToken ct) => q.GetTreatmentPlansAsync(ct))
            .WithSummary("Behandlungspläne mit ihren Schritten.");
        health.MapGet("/incidence", (HorizonQueries q, CancellationToken ct) => q.GetSickIncidencesAsync(ct))
            .WithSummary("Erkrankungsrate der letzten 90 Tage je Kategorie mit Vergleichswert.");

        var feeding = v1.MapGroup("/feeding").WithTags("Fütterung");
        feeding.MapGet("/daily", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetDailyFeedAsync(p.ToFilter(), ct))
            .WithSummary("Kraftfutter je Tier, Tag und Futter.");
        feeding.MapGet("/visits", (HorizonQueries q, [AsParameters] VisitQuery p, CancellationToken ct) =>
                q.GetFeedVisitsAsync(p.ToFilter(), ct))
            .WithSummary("Kraftfutter je Besuch und Futter: Guthaben und Aufnahme.");
        feeding.MapGet("/feeds", (HorizonQueries q, CancellationToken ct) => q.GetFeedsAsync(ct))
            .WithSummary("Futtersorten mit Preis und Inhaltsstoffen.");
        feeding.MapGet("/prices", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetFeedPricesAsync(p.ToFilter(), ct))
            .WithSummary("Preisverlauf der Futtersorten.");
        feeding.MapGet("/table", (HorizonQueries q, CancellationToken ct) => q.GetFeedTableAsync(ct))
            .WithSummary("Futtertabellen: Menge je Laktationstag oder Milchmenge und Futter.");
        feeding.MapGet("/targets", (HorizonQueries q, [AsParameters] AnimalPageQuery p, CancellationToken ct) =>
                q.GetFeedTargetsAsync(p.ToFilter(), ct))
            .WithSummary("Aktuelle Zuteilung je Tier und Futter, feste Mengen und Grenzen je Besuch.");
        feeding.MapGet("/locations", (HorizonQueries q, [AsParameters] RangeQuery p, CancellationToken ct) =>
                q.GetLocationFeedAsync(p.ToFilter(), ct))
            .WithSummary("Futtermenge, Trockenmasse und Kosten je Standort, Tag und Futter.");
        feeding.MapGet("/advice", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetFeedAdviceAsync(p.ToFilter(), ct))
            .WithSummary("Empfehlungen der dynamischen Fütterung: Kraftfutter und Melkintervall.");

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
        robots.MapGet("/routing", (HorizonQueries q, [AsParameters] AnimalQuery p, CancellationToken ct) =>
                q.GetRoutingTasksAsync(p.ToFilter(), ct))
            .WithSummary("Selektionsaufträge: welches Tier wann in welchen Bereich geleitet wird.");
        robots.MapGet("/downtimes", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetDowntimesAsync(p.ToFilter(), ct))
            .WithSummary("Stillstände der Roboter mit auslösender Meldung.");
        robots.MapGet("/running-hours", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetRunningHoursAsync(p.ToFilter(), ct))
            .WithSummary("Betriebsstunden und Kompressorstarts.");
        robots.MapGet("/sensor-changes", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetSensorChangesAsync(p.ToFilter(), ct))
            .WithSummary("Getauschte Sensoren je Roboter und Viertel.");
        robots.MapGet("/calibrations", (HorizonQueries q, [AsParameters] DeviceQuery p, CancellationToken ct) =>
                q.GetCalibrationsAsync(p.ToFilter(), ct))
            .WithSummary("Kalibrierwerte der Milchsensoren.");
        robots.MapGet("/unknown-tags", (HorizonQueries q, CancellationToken ct) => q.GetUnknownTagsAsync(ct))
            .WithSummary("Halsbänder, die ein Gerät gelesen hat, die aber zu keinem Tier gehören.");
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
