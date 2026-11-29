namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public class BanReportsIndexModel
{
    public required PagedListModel<BanReportRow> Open { get; init; }
    public required PagedListModel<BanReportRow> Closed { get; init; }
    public required PagedListModel<BanReportRow> Mine { get; init; }
    public required string Tab { get; init; }
    public required bool SignedIn { get; init; }
    public required string? Obstacle { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public long? Player { get; init; }
    public string? PlayerName { get; init; }
    public string? PlayerObstacle { get; init; }
}
