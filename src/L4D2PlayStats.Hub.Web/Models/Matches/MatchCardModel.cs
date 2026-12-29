using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Matches;

public class MatchCardModel
{
    public required MatchResult Match { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public required DateTime Today { get; init; }
    public required string CampaignImage { get; init; }
    public bool ShowDetailsButton { get; init; } = true;
    public bool ShowServer { get; init; }
    public string? PlayerPeriod { get; init; }
    public MatchVideo? Video { get; init; }

    public DateTime MatchStart => Match.MatchStartIsUtc ? MatchDisplay.SiteTime(Match.MatchStart, TimeZone) : Match.MatchStart;
    public string DetailsUrl => MatchLinks.Page(Match.Id);

    public string PlayerUrl(long communityId)
    {
        return PlayerUrls.Details(communityId, null, PlayerPeriod);
    }
}
