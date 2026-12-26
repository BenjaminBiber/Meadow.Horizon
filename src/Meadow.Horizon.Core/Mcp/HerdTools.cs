using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class HerdTools(HorizonQueries queries)
{
    [McpServerTool(Name = "get_current_state", Title = "Stand jetzt", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Letzter Besuch, letzte Melkung, Abweisungen und Fehlmelkungen seither und Milch des laufenden " +
                 "Tages je Tier im Bestand.")]
    public Task<Page<CurrentState>> GetCurrentStatesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetCurrentStatesAsync(
            HorizonMcp.Filter(null, null, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_location_history", Title = "Standortverlauf", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Wann stand welches Tier an welchem Standort, neueste zuerst.")]
    public Task<Page<LocationStay>> GetLocationHistoryAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetLocationHistoryAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_scores", Title = "Noten und Messwerte", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Von Hand erfasste Körperkondition, Klauennote, Gewicht, Temperatur und BHB (Ketose), neueste " +
                 "zuerst.")]
    public Task<Page<Score>> GetScoresAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetScoresAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_reminders", Title = "Erinnerungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Erinnerungen zu Tieren mit Tag und Text; isDone heißt erledigt.")]
    public Task<Page<Reminder>> GetRemindersAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRemindersAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_animal_notes", Title = "Notizen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Notizen zu Tieren, neueste zuerst.")]
    public Task<Page<AnimalNote>> GetNotesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetNotesAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_animal_settings", Title = "Einstellungen je Tier", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Was in Horizon je Tier eingestellt ist: gemolkene Viertel, Melkerlaubnis je Laktationsphase, " +
                 "Vakuum, Pulsation, Weide, Reproduktionsfristen.")]
    public Task<Page<AnimalSettings>> GetAnimalSettingsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetAnimalSettingsAsync(
            HorizonMcp.Filter(null, null, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_herd_days", Title = "Herde je Tag", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Tageszahlen der ganzen Herde und je Gruppe: Kühe, Milch, Melkungen, Inhaltsstoffe, " +
                 "Kraftfutter, Futterkosten, Milcherlös. Bester Einstieg für Fragen zur Herde insgesamt. " +
                 "isGroup=false ist die Herde.")]
    public Task<Page<HerdDay>> GetHerdDaysAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetHerdDaysAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "get_location_days", Title = "Standorte je Tag", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Tageszahlen je Standort: Kühe, Milch, Gewicht, Wiederkauen, Futter und Futterkosten.")]
    public Task<Page<LocationDay>> GetLocationDaysAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetLocationDaysAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "get_kpis", Title = "Kennzahlen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Verlauf der von Horizon berechneten Kennzahlen mit Durchschnitt; isAttention heißt auffällig.")]
    public Task<Page<KpiValue>> GetKpisAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetKpisAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "list_farm_tasks", Title = "Hofaufgaben", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Wiederkehrende Aufgaben mit Abstand in Tagen und letzter Erledigung.")]
    public Task<IReadOnlyList<FarmTask>> ListFarmTasksAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetFarmTasksAsync(cancellationToken));

    [McpServerTool(Name = "get_system_info", Title = "Horizon-System", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Betrieb, Horizon-Version, letzte Datensicherung und letzte Datenbankprüfung.")]
    public Task<SystemInfo> GetSystemInfoAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetSystemInfoAsync(cancellationToken));
}
