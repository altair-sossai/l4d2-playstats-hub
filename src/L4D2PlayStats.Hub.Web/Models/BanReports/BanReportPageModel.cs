using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Web.Models.Clips;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public class BanReportPageModel
{
    public required BanReport Report { get; init; }
    public required string Name { get; init; }
    public required string Requester { get; init; }
    public required ClipPlayerModel? Clip { get; init; }
    public required BanReportTally Tally { get; init; }
    public required PlayerEncounters Encounters { get; init; }
    public required IReadOnlyList<BanReportVoteRow>? Votes { get; init; }
    public required BanReportVote? MyVote { get; init; }
    public required string? VoteObstacle { get; init; }
    public required BanReportSettings Settings { get; init; }
    public required BanScopes Available { get; init; }
    public required long? Me { get; init; }
    public required bool Administrator { get; init; }
    public required bool Decides { get; init; }
    public required bool Reopens { get; init; }
    public required bool Requested { get; init; }
    public required bool RequesterBlocked { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
}
