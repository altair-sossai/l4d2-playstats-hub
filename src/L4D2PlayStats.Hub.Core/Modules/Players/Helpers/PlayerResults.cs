using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

public static class PlayerResults
{
    public static PlayerReferenceResult Reference(long communityId, string name)
    {
        return new PlayerReferenceResult
        {
            CommunityId = communityId.ToString(CultureInfo.InvariantCulture),
            SteamId = SteamIds.SteamId(communityId),
            Name = name,
            AvatarUrl = $"{AppConsts.PlayerAvatarUrl}{communityId}",
            ProfileUrl = SteamIds.ProfileUrl(communityId)
        };
    }

    public static PlayerReferenceResult Reference(RankingPlayer player)
    {
        return Reference(player.CommunityId, player.MainName);
    }

    public static PreviousNameResult PreviousName(PreviousName name)
    {
        return new PreviousNameResult { Name = name.Name, TimesUsed = name.TimesUsed };
    }

    public static PlayerCampaignResult Campaign(string name, PlayerCampaign campaign)
    {
        return new PlayerCampaignResult
        {
            Name = name,
            Games = campaign.Games,
            Wins = campaign.Wins,
            Losses = campaign.Loss,
            Draws = campaign.Draws,
            RageQuits = campaign.RageQuit,
            WinRate = ResultNumbers.Rate(campaign.WinRate)
        };
    }

    public static PlayerCampaignComparisonResult CampaignComparison(PlayerCampaignRow row)
    {
        return new PlayerCampaignComparisonResult
        {
            Name = row.Name,
            First = row.First == null ? null : Campaign(row.Name, row.First),
            Second = row.Second == null ? null : Campaign(row.Name, row.Second)
        };
    }

    public static PlayerRecordResult Together(PlayerRelation? relation)
    {
        return Record(relation?.TogetherWins ?? 0, relation?.TogetherLosses ?? 0, relation?.TogetherWinRate ?? 0);
    }

    public static PlayerRecordResult Against(PlayerRelation? relation)
    {
        return Record(relation?.AgainstWins ?? 0, relation?.AgainstLosses ?? 0, relation?.AgainstWinRate ?? 0);
    }

    public static PlayerRelationResult Relation(PlayerRelationRow row)
    {
        return new PlayerRelationResult
        {
            Player = Reference(row.CommunityId, row.Name),
            Position = row.Player?.Position,
            Together = Together(row.First),
            Against = Against(row.First)
        };
    }

    public static PlayerHeadToHeadResult HeadToHead(PlayerRelation relation)
    {
        return new PlayerHeadToHeadResult { Together = Together(relation), Against = Against(relation) };
    }

    public static PlayerRecentMatchResult RecentMatch(Match match)
    {
        return new PlayerRecentMatchResult
        {
            Id = match.Id,
            Campaign = match.Campaign,
            StartedAt = Utc(match.StartedAtUtc),
            EndedAt = Utc(match.EndedAtUtc),
            MapCount = match.MapCount,
            TeamAScore = match.TeamAScore,
            TeamBScore = match.TeamBScore,
            Url = $"{AppConsts.MatchDetailsUrl}{match.Id}"
        };
    }

    public static PlayerRelatedAccountResult RelatedAccount(PlayerConnectionResult connection)
    {
        return new PlayerRelatedAccountResult
        {
            Player = Reference(long.Parse(connection.CommunityId, CultureInfo.InvariantCulture), connection.Name),
            LastConnectedAt = DateTime.SpecifyKind(connection.LastConnectedAtUtc, DateTimeKind.Utc),
            ConnectionCount = connection.ConnectionCount
        };
    }

    private static PlayerRecordResult Record(int wins, int losses, decimal winRate)
    {
        return new PlayerRecordResult { Games = wins + losses, Wins = wins, Losses = losses, WinRate = ResultNumbers.Rate(winRate) };
    }

    private static DateTime? Utc(DateTime? value)
    {
        return value == null ? null : DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
    }
}
