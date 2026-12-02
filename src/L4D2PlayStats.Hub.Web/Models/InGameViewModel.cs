using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using SiteClock = L4D2PlayStats.Hub.Core.Modules.Settings.Helpers.SiteTime;

namespace L4D2PlayStats.Hub.Web.Models;

public class InGameViewModel
{
    public string SiteName { get; init; } = null!;
    public Season Season { get; init; } = null!;
    public IReadOnlyList<RankingRow> Players { get; init; } = [];
    public RankingRow? Me { get; init; }
    public IReadOnlyList<MatchSummaryResult> Matches { get; init; } = [];
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
    public long? SteamId { get; init; }

    public DateTime SiteTime(DateTime utc)
    {
        return SiteClock.FromUtc(utc, TimeZone);
    }
}
