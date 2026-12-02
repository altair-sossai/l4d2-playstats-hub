using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;

public static class PlayerComparisons
{
    public static PlayerRelation? HeadToHead(RankingPlayer first, RankingPlayer? second)
    {
        return second == null ? null : first.Relations.GetValueOrDefault(second.CommunityId);
    }

    public static List<long> UnrankedCounterparts(IReadOnlyList<RankingPlayer> players, RankingPlayer first, RankingPlayer? second)
    {
        var ranked = players.Select(player => player.CommunityId).ToHashSet();

        return
        [
            .. first.Relations.Keys
                .Concat(second?.Relations.Keys ?? Enumerable.Empty<long>())
                .Where(communityId => !ranked.Contains(communityId))
                .Distinct()
        ];
    }

    public static List<PlayerRelationRow> Relations(IReadOnlyList<RankingPlayer> players, RankingPlayer first, RankingPlayer? second, IReadOnlyDictionary<long, string> knownNames)
    {
        var firstRelations = first.Relations;
        var secondRelations = second?.Relations ?? [];
        var secondId = second?.CommunityId;
        var ranking = players.ToDictionary(player => player.CommunityId);

        var counterpartIds = firstRelations.Values
            .Concat(secondRelations.Values)
            .Select(relation => relation.CommunityId)
            .Where(communityId => communityId != first.CommunityId)
            .Distinct();

        var rows = counterpartIds.Select(communityId => new PlayerRelationRow(
            communityId,
            ranking.GetValueOrDefault(communityId),
            knownNames.GetValueOrDefault(communityId),
            firstRelations.GetValueOrDefault(communityId),
            secondRelations.GetValueOrDefault(communityId == secondId ? first.CommunityId : communityId)));

        return
        [
            .. rows
                .Where(row => row.TogetherGames > 0 || row.AgainstGames > 0)
                .OrderByDescending(row => row.CommunityId == secondId)
                .ThenByDescending(row => row.TogetherGames + row.AgainstGames)
                .ThenByDescending(row => row.TogetherWins + row.AgainstWins)
        ];
    }

    public static List<PlayerCampaignRow> Campaigns(RankingPlayer first, RankingPlayer? second)
    {
        var firstCampaigns = first.Campaigns;
        var secondCampaigns = second?.Campaigns ?? [];

        return
        [
            .. firstCampaigns.Keys
                .Union(secondCampaigns.Keys)
                .Where(name => !string.IsNullOrEmpty(name))
                .Select(name => new PlayerCampaignRow(name, firstCampaigns.GetValueOrDefault(name), secondCampaigns.GetValueOrDefault(name)))
                .Where(row => row.Games > 0)
                .OrderByDescending(row => row.Games)
                .ThenByDescending(row => row.First?.Games ?? 0)
                .ThenBy(row => row.Name)
        ];
    }
}
