using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class ReproductionTools(HorizonQueries queries)
{
    [McpServerTool(Name = "get_reproduction_state", Title = "Stand der Reproduktion", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Je Tier: Laktationstage, letzte Brunst und Besamung, Trächtigkeit, erwartetes Trockenstellen " +
                 "und Kalben, Güstzeit. Für Fragen wie: Wer kalbt als Nächstes?")]
    public Task<Page<ReproductionState>> GetReproductionStatesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetReproductionStatesAsync(
            HorizonMcp.Filter(null, null, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_pregnancy_rate", Title = "Trächtigkeitsrate", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Je Brunstzeitraum der Herde: besamungsfähige, besamte und tragende Tiere. Rate = pregnant / " +
                 "eligible.")]
    public Task<Page<PregnancyRate>> GetPregnancyRatesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetPregnancyRatesAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));

    [McpServerTool(Name = "list_sires", Title = "Bullen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle Bullen mit Kennung und Zahl der Besamungen.")]
    public Task<IReadOnlyList<Sire>> ListSiresAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetSiresAsync(cancellationToken));
}
