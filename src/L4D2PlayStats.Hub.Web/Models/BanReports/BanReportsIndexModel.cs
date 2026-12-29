using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public class BanReportsIndexModel
{
    public required Page<BanReportRow> Open { get; init; }
    public required Page<BanReportRow> Closed { get; init; }
    public required Page<BanReportRow> Mine { get; init; }
    public required bool SignedIn { get; init; }
    public required string? Obstacle { get; init; }
    public bool Asking { get; init; }
    public long? Player { get; init; }
    public string? PlayerName { get; init; }
    public int? ClipId { get; init; }
    public string? PlayerObstacle { get; init; }
}
