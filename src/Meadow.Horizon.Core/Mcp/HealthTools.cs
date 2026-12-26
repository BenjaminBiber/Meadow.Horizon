using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class HealthTools(HorizonQueries queries)
{
    [McpServerTool(Name = "get_attention_list", Title = "Aufmerksamkeitsliste", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Welche Tiere Horizon gerade für auffällig hält: krank, Melkung überfällig, Brunst, Kalbung, Trockenstellen.")]
    public Task<Page<HealthAttention>> GetAttentionListAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description("false: auch unauffällige Tiere.")] bool onlyFlagged = true) =>
        HorizonMcp.RunAsync(() => queries.GetHealthAttentionAsync(animalId, onlyFlagged, cancellationToken));

    [McpServerTool(Name = "get_activity", Title = "Aktivität", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Aktivität und Wiederkauen eines Tiers im Zweistundentakt (12 Zeilen je Tag).")]
    public Task<Page<ActivitySample>> GetActivityAsync(
        [Description(Descriptions.AnimalId)] int animalId,
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetActivityAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_daily_behaviour", Title = "Verhalten je Tag", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Minuten Wiederkauen, Fressen und Ruhen eines Tiers je Tag.")]
    public Task<Page<DailyBehaviour>> GetDailyBehaviourAsync(
        [Description(Descriptions.AnimalId)] int animalId,
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetDailyBehaviourAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_sick_risk", Title = "Krankheitsrisiko", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Verlauf der von Horizon berechneten Krankheitswahrscheinlichkeit eines Tiers.")]
    public Task<Page<SickRisk>> GetSickRiskAsync(
        [Description(Descriptions.AnimalId)] int animalId,
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetSickRiskAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_diagnoses", Title = "Diagnosen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Diagnosen mit betroffenen Vierteln und Wartezeiten für Milch und Fleisch, neueste zuerst.")]
    public Task<Page<Diagnosis>> GetDiagnosesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetDiagnosesAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_medications", Title = "Medikamente", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Eingesetzte Medikamente mit Dosierung, neueste zuerst.")]
    public Task<Page<Medication>> GetMedicationsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetMedicationsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_lactations", Title = "Laktationen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Laktationen mit Kalbung, Trockenstellen und Leistung. Der Zeitraum meint das Kalbedatum.")]
    public Task<Page<Lactation>> GetLactationsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description("true: nur die jeweils letzte Laktation je Tier.")] bool latestOnly = false,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetLactationsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), latestOnly, cancellationToken));

    [McpServerTool(Name = "get_inseminations", Title = "Besamungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Besamungen mit Bulle, neueste zuerst.")]
    public Task<Page<Insemination>> GetInseminationsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetInseminationsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_pregnancy_checks", Title = "Trächtigkeitsuntersuchungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Trächtigkeitsuntersuchungen mit Ergebnis, neueste zuerst.")]
    public Task<Page<PregnancyCheck>> GetPregnancyChecksAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetPregnancyChecksAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_heats", Title = "Brunsten", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Brunsten mit Erkennungsart und Bestätigung, neueste zuerst.")]
    public Task<Page<Heat>> GetHeatsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetHeatsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_udder_health", Title = "Eutergesundheit", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Welche Tiere und Viertel Horizon gerade am Euter für auffällig hält: Leitfähigkeit, Farbe, " +
                 "Zellzahl, Milchrückgang.")]
    public Task<Page<UdderAttention>> GetUdderHealthAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description("false: auch unauffällige Tiere.")] bool onlyFlagged = true) =>
        HorizonMcp.RunAsync(() => queries.GetUdderHealthAsync(animalId, onlyFlagged, cancellationToken));

    [McpServerTool(Name = "get_rumination_details", Title = "Wiederkauen im Detail", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Abstand der Bissen und Kauschläge und längste Wiederkauphase eines Tiers je Tag.")]
    public Task<Page<RuminationDay>> GetRuminationAsync(
        [Description(Descriptions.AnimalId)] int animalId,
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRuminationAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_rolling_behaviour", Title = "Verhalten gleitend", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Wiederkauen, Fressen und Ruhen eines Tiers als gleitende Summe vom Halsband.")]
    public Task<Page<RollingBehaviour>> GetRollingBehaviourAsync(
        [Description(Descriptions.AnimalId)] int animalId,
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRollingBehaviourAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_treatments", Title = "Behandlungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Geplante und erledigte Behandlungsschritte zu den Diagnosen; isDone heißt erledigt.")]
    public Task<Page<Treatment>> GetTreatmentsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetTreatmentsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "list_medicines", Title = "Medikamentenliste", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle hinterlegten Medikamente mit Wartezeiten für Milch und Fleisch und empfohlener Dosierung.")]
    public Task<IReadOnlyList<Medicine>> ListMedicinesAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetMedicinesAsync(cancellationToken));

    [McpServerTool(Name = "list_diseases", Title = "Krankheiten", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle hinterlegten Krankheiten mit Kategorie und Zahl der Diagnosen.")]
    public Task<IReadOnlyList<Disease>> ListDiseasesAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetDiseasesAsync(cancellationToken));

    [McpServerTool(Name = "list_treatment_plans", Title = "Behandlungspläne", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Behandlungspläne mit Tag, Medikament und Dosierung je Schritt.")]
    public Task<IReadOnlyList<TreatmentPlanStep>> ListTreatmentPlansAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetTreatmentPlansAsync(cancellationToken));

    [McpServerTool(Name = "get_sick_incidence", Title = "Erkrankungsrate", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Erkrankungsrate der letzten 90 Tage je Krankheitskategorie mit Vergleichswert.")]
    public Task<IReadOnlyList<SickIncidence>> GetSickIncidencesAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetSickIncidencesAsync(cancellationToken));
}
