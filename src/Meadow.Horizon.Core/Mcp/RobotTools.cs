using System.ComponentModel;
using Meadow.Horizon.Data;
using ModelContextProtocol.Server;

namespace Meadow.Horizon.Mcp;

[McpServerToolType]
internal sealed class RobotTools(HorizonQueries queries)
{
    [McpServerTool(Name = "list_robots", Title = "Roboter und Geräte", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle Geräte mit deviceId, Status, Softwarestand und letztem Verschleißteilwechsel.")]
    public Task<IReadOnlyList<Device>> ListRobotsAsync(
        CancellationToken cancellationToken) =>
        HorizonMcp.RunAsync(() => queries.GetDevicesAsync(cancellationToken));

    [McpServerTool(Name = "get_robot_performance", Title = "Roboterleistung", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Tagesleistung je Roboter: Melkungen, Milch, Auslastung, Abweisungen, Fehlmelkungen.")]
    public Task<Page<RobotPerformance>> GetRobotPerformanceAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRobotPerformanceAsync(
            HorizonMcp.Filter(from, to, limit, offset, deviceId: deviceId), cancellationToken));

    [McpServerTool(Name = "get_robot_visits", Title = "Roboterbesuche", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Alle Besuche an den Geräten, auch abgewiesene mit Grund.")]
    public Task<Page<RobotVisit>> GetRobotVisitsAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.AnimalFilter)] int? animalId = null,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRobotVisitsAsync(
            HorizonMcp.Filter(from, to, limit, offset, animalId, deviceId), cancellationToken));

    [McpServerTool(Name = "get_robot_messages", Title = "Robotermeldungen", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Meldungen und Alarme der Geräte, neueste zuerst. Höchstens 31 Tage am Stück.")]
    public Task<Page<RobotMessage>> GetRobotMessagesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.DeviceFilter)] int? deviceId = null,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetRobotMessagesAsync(
            HorizonMcp.Filter(from, to, limit, offset, deviceId: deviceId), cancellationToken));

    [McpServerTool(Name = "get_tank_analyses", Title = "Tankmilchproben", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Fett, Eiweiß, Zellzahl und mehr aus den Tankmilchproben, neueste zuerst.")]
    public Task<Page<TankAnalysis>> GetTankAnalysesAsync(
        CancellationToken cancellationToken,
        [Description(Descriptions.From)] DateOnly? from = null,
        [Description(Descriptions.To)] DateOnly? to = null,
        [Description(Descriptions.Limit)] int? limit = null,
        [Description(Descriptions.Offset)] int? offset = null) =>
        HorizonMcp.RunAsync(() => queries.GetTankAnalysesAsync(
            HorizonMcp.Filter(from, to, limit, offset), cancellationToken));
}
