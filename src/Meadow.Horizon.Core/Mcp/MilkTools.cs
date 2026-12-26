using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class MilkTools(HorizonQueries queries)
{
    [McpServerTool(Name = "get_milking_quarters", Title = "Melkungen je Viertel", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alles, was Horizon je Melkung und Euterviertel weiß: Menge, Blindmelkzeit, Ansetzversuche, " +
                 "Leitfähigkeit, Milchfarbe, Zellzahl, Warnungen, Zitzenlage. Vier Zeilen je Melkung.")]
    public Task<Page<MilkingQuarter>> GetMilkingQuartersAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetMilkingQuartersAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId, deviceId), cancellationToken));

    [McpServerTool(Name = "get_official_milk", Title = "Milchleistungsprüfung", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Amtliche Ergebnisse der Milchleistungsprüfung je Tier. Ohne Zeitraum die letzten 90 Tage.")]
    public Task<Page<OfficialMilk>> GetOfficialMilkAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetOfficialMilkAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));

    [McpServerTool(Name = "get_milk_separations", Title = "Milchseparation", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Wessen Milch von wann bis wann nicht in den Tank geht; isCurrent heißt gerade jetzt.")]
    public Task<Page<MilkSeparation>> GetSeparationsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetSeparationsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId), cancellationToken));
}
