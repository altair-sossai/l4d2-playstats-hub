using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Queries;

public class PlayerQuery(
    IRankingQuery rankingQuery,
    ISettingsService settingsService,
    IPlayerMatchService playerMatchService,
    IPlayerConnectionService playerConnectionService,
    IPlayerNameService playerNameService,
    IMatchQueryService matchQueryService) : IPlayerQuery
{
    public async Task<PlayerDetails?> FindAsync(RankingPeriodSelection period, long communityId, long? compareWith, bool administrator, CancellationToken cancellationToken = default)
    {
        var players = await rankingQuery.PlayersAsync(period, cancellationToken);
        var player = players.FirstOrDefault(ranked => ranked.CommunityId == communityId);
        var other = compareWith == null ? null : players.FirstOrDefault(ranked => ranked.CommunityId == compareWith);

        if (player == null)
            return null;

        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        long[] communityIds = other == null ? [player.CommunityId] : [player.CommunityId, other.CommunityId];
        var unranked = PlayerComparisons.UnrankedCounterparts(players, player, other);
        var knownNames = unranked.Count == 0 ? [] : await playerNameService.NamesAsync(unranked, cancellationToken);

        var relatedPlayers = modules.IsEnabled(HubModule.LiveServer) && await RelatedAccountsVisibleAsync(administrator, cancellationToken)
            ? await playerConnectionService.RelatedAsync(communityId, cancellationToken)
            : null;

        return new PlayerDetails
        {
            Period = period,
            Player = player,
            Other = other,
            Ranking = players,
            Relations = PlayerComparisons.Relations(players, player, other, knownNames),
            Campaigns = PlayerComparisons.Campaigns(player, other),
            HeadToHead = PlayerComparisons.HeadToHead(player, other),
            RecentMatchIds = await RecentMatchIdsAsync(period, communityIds, cancellationToken),
            RelatedPlayers = relatedPlayers
        };
    }

    public async Task<bool> RelatedAccountsVisibleAsync(bool administrator, CancellationToken cancellationToken = default)
    {
        var privacy = await settingsService.GetAsync<PrivacySettings>(cancellationToken);

        return privacy.RelatedAccounts == RelatedAccountsVisibility.Everyone || administrator;
    }

    public async Task<PlayerDetailsResult?> DetailsAsync(RankingPeriodSelection period, long communityId, CancellationToken cancellationToken = default)
    {
        var details = await FindAsync(period, communityId, null, false, cancellationToken);
        if (details == null)
            return null;

        return new PlayerDetailsResult
        {
            Period = await rankingQuery.PeriodResultAsync(period, cancellationToken),
            Ranking = RankingResults.Entry(details.Player),
            PreviousNames = [.. details.Player.PreviousNames.Select(PlayerResults.PreviousName)],
            MatchHistory = [.. details.Player.Results],
            Campaigns = [.. details.Campaigns.Where(row => row.First != null).Select(row => PlayerResults.Campaign(row.Name, row.First!))],
            Relations = [.. details.Relations.Select(PlayerResults.Relation)],
            RecentMatches = await RecentMatchesAsync(details.RecentMatchIds, cancellationToken),
            RelatedAccounts = details.RelatedPlayers == null ? null : [.. details.RelatedPlayers.Select(PlayerResults.RelatedAccount)]
        };
    }

    public async Task<PlayerComparisonResult?> CompareAsync(RankingPeriodSelection period, long communityId, long otherCommunityId, CancellationToken cancellationToken = default)
    {
        var details = await FindAsync(period, communityId, otherCommunityId, false, cancellationToken);
        if (details?.Other == null)
            return null;

        return new PlayerComparisonResult
        {
            Period = await rankingQuery.PeriodResultAsync(period, cancellationToken),
            First = RankingResults.Entry(details.Player),
            Second = RankingResults.Entry(details.Other),
            HeadToHead = details.HeadToHead == null ? null : PlayerResults.HeadToHead(details.HeadToHead),
            Campaigns = [.. details.Campaigns.Select(PlayerResults.CampaignComparison)],
            RecentMatches = await RecentMatchesAsync(details.RecentMatchIds, cancellationToken)
        };
    }

    private async Task<IReadOnlyList<int>> RecentMatchIdsAsync(RankingPeriodSelection period, IReadOnlyCollection<long> communityIds, CancellationToken cancellationToken)
    {
        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);

        return await playerMatchService.RecentMatchIdsAsync(period.Season?.Id, period.Year, communityIds, ranking.PlayerRecentMatches, cancellationToken);
    }

    private async Task<IReadOnlyList<PlayerRecentMatchResult>> RecentMatchesAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
            return [];

        var page = await matchQueryService.ListAsync(new MatchFilter { Ids = ids, PageSize = ids.Count }, cancellationToken);

        return [.. page.Items.Select(PlayerResults.RecentMatch)];
    }
}
