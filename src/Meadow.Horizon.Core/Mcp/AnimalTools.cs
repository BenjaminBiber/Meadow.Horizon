using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class AnimalTools(HorizonQueries queries)
{
    [McpServerTool(Name = "find_animals", Title = "Tiere suchen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Sucht Tiere nach Halsbandnummer, Ohrmarke oder Name und liefert ihre animalId samt Stammdaten.")]
    public async Task<Page<Animal>> FindAnimalsAsync(
        CancellationToken cancellationToken,
        [Description("Ganze Halsbandnummer oder ein Teil von Ohrmarke oder Name. Leer: alle.")] string? search = null,
        [Description("true: nur Tiere im Bestand, false: nur abgegangene. Leer: alle.")] bool? active = true,
        [Description("Nur diese Gruppe (groupId aus list_groups).")] int? groupId = null,
        [Description("Nur dieser Standort (locationId aus list_locations).")] int? locationId = null,
        [Description(Descriptions.Limit)] int limit = HorizonMcp.DefaultLimit,
        [Description(Descriptions.Offset)] int offset = 0)
    {
        if (limit is < 1 or > ListFilter.MaxLimit || offset < 0)
        {
            throw new McpException($"limit muss zwischen 1 und {ListFilter.MaxLimit} liegen, offset darf nicht negativ sein.");
        }

        var all = await HorizonMcp.RunAsync(
            () => queries.GetAnimalsAsync(active, search, groupId, locationId, cancellationToken));
        var items = all.Items.Skip(offset).Take(limit).ToList();
        return new Page<Animal>(items, items.Count, all.Count > offset + items.Count, null, null);
    }

    [McpServerTool(Name = "get_animal", Title = "Tier im Überblick", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Ein Tier mit aktueller Laktation, Auffälligkeiten, Milch der letzten sieben Tage und letzten Diagnosen.")]
    public async Task<AnimalOverview> GetAnimalAsync(
        [Description(Descriptions.AnimalId)] int animalId, CancellationToken cancellationToken) =>
        await HorizonMcp.RunAsync(() => queries.GetAnimalOverviewAsync(animalId, cancellationToken))
        ?? throw new McpException(
            $"Ein Tier mit der animalId {animalId} gibt es nicht. Ist das die Halsbandnummer? Dann zuerst find_animals.");

    [McpServerTool(Name = "list_groups", Title = "Gruppen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle Gruppen mit Zahl der aktiven Tiere.")]
    public Task<IReadOnlyList<AnimalGroup>> ListGroupsAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetGroupsAsync(cancellationToken));

    [McpServerTool(Name = "list_locations", Title = "Standorte", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle Standorte mit Zahl der aktiven Tiere.")]
    public Task<IReadOnlyList<BarnLocation>> ListLocationsAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetLocationsAsync(cancellationToken));

    [McpServerTool(Name = "get_transfers", Title = "Zu- und Abgänge", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Zu- und Abgänge mit Art und Grund, neueste zuerst.")]
    public Task<Page<Transfer>> GetTransfersAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetTransfersAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_daily_milk", Title = "Tagesmilch", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Milchmenge, Melkungen und Inhaltsstoffe je Tier und Tag. Höchstens 31 Tage für die Herde, 366 für ein Tier.")]
    public Task<Page<DailyMilk>> GetDailyMilkAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetDailyMilkAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_milkings", Title = "Melkungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Einzelne Melkungen mit Menge, Dauer, Leitfähigkeit und Zellzahl je Euterviertel.")]
    public Task<Page<Milking>> GetMilkingsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetMilkingsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId, deviceId), cancellationToken));

    [McpServerTool(Name = "get_daily_feed", Title = "Kraftfutter", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Zugeteiltes und gefressenes Kraftfutter je Tier, Tag und Futter.")]
    public Task<Page<DailyFeed>> GetDailyFeedAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetDailyFeedAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));
}
