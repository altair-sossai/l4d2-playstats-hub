using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Web.Models.Matches;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Models.Ranking;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class PlayerDetailsModel(
    PlayerDetails details,
    RankingModel firstPlayerRanking,
    RankingModel? secondPlayerRanking,
    IReadOnlyList<MatchCardModel> matches,
    PlayerPeriodModel period)
{
    public RankingModel FirstPlayerRanking { get; } = firstPlayerRanking;
    public RankingModel? SecondPlayerRanking { get; } = secondPlayerRanking;
    public IReadOnlyList<RankingPlayer> Players => details.Ranking;
    public IReadOnlyList<PlayerConnectionResult> RelatedPlayers => details.RelatedPlayers ?? [];
    public PlayerPeriodModel Period { get; } = period;
    public PlayerSkinsModel? FirstPlayerSkins { get; init; }
    public PlayerSkinsModel? SecondPlayerSkins { get; init; }
    public bool SkinShop { get; init; }
    public bool Administrator { get; init; }
    public PlayerPunishmentsModel FirstPlayerPunishments { get; init; } = PlayerPunishmentsModel.None;
    public PlayerPunishmentsModel SecondPlayerPunishments { get; init; } = PlayerPunishmentsModel.None;
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
    public PlayerCommunityModel? Community { get; set; }
    public PlayerSteamModel FirstPlayerSteam { get; init; } = new(null, TimeZoneInfo.Utc, DateTime.UtcNow);
    public PlayerSteamModel? SecondPlayerSteam { get; init; }
    public IReadOnlyList<MatchCardModel> LastMatches { get; } = matches;
    public IReadOnlyList<PlayerCampaignRow> Campaigns => details.Campaigns;
    public PlayerRelation? HeadToHead => details.HeadToHead;
    public IReadOnlyList<PlayerRelationRow> Relations => details.Relations;

    public DateTime LocalTime(DateTime utc)
    {
        return SiteTime.FromUtc(utc, TimeZone);
    }
}
