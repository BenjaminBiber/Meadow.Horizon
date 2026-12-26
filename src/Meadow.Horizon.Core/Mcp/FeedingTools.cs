using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class FeedingTools(HorizonQueries queries)
{
    [McpServerTool(Name = "get_feed_visits", Title = "Futterbesuche", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Guthaben und Aufnahme je Besuch und Futter.")]
    public Task<Page<FeedVisit>> GetFeedVisitsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetFeedVisitsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId, deviceId), cancellationToken));

    [McpServerTool(Name = "list_feeds", Title = "Futtersorten", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Futtersorten mit Preis, Trockenmasse, Eiweiß und Energie.")]
    public Task<IReadOnlyList<Feed>> ListFeedsAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetFeedsAsync(cancellationToken));

    [McpServerTool(Name = "get_feed_prices", Title = "Futterpreise", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Wann sich Preis oder Trockenmasse einer Futtersorte geändert haben.")]
    public Task<Page<FeedPrice>> GetFeedPricesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetFeedPricesAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "get_feed_table", Title = "Futtertabellen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Futtertabellen mit Menge je Laktationstag oder Milchmenge und Futter.")]
    public Task<IReadOnlyList<FeedTableRow>> GetFeedTableAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetFeedTableAsync(cancellationToken));

    [McpServerTool(Name = "get_feed_targets", Title = "Futterzuteilung", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Aktuell berechnete Zuteilung je Tier und Futter, feste Mengen und Grenzen je Besuch.")]
    public Task<Page<FeedTarget>> GetFeedTargetsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetFeedTargetsAsync(
            HorizonMcp.Filter(null, null, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_location_feed", Title = "Futter je Standort", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Futtermenge, Trockenmasse und Kosten je Standort, Tag und Futter.")]
    public Task<Page<LocationFeed>> GetLocationFeedAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetLocationFeedAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "get_feed_advice", Title = "Futterempfehlung", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Empfehlungen der dynamischen Fütterung je Tier: Kraftfutter und Melkintervall.")]
    public Task<Page<FeedAdvice>> GetFeedAdviceAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetFeedAdviceAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));
}
