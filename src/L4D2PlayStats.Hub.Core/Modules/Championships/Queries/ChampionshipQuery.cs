using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Queries;

public class ChampionshipQuery(
    IChampionshipService championshipService,
    IChampionshipLoadService loadService,
    IChampionshipQueryService queryService,
    IDisplayNameStore displayNames) : IChampionshipQuery
{
    public async Task<ChampionshipListing<ChampionshipSummary>> ListAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        var current = await championshipService.ActiveAsync(cancellationToken);
        var history = await championshipService.HistoryAsync(page, size, cancellationToken);

        return new ChampionshipListing<ChampionshipSummary>(current, history);
    }

    public async Task<ChampionshipListing<ChampionshipSummaryResult>> ListResultsAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        var listing = await ListAsync(page, size, cancellationToken);

        return new ChampionshipListing<ChampionshipSummaryResult>([.. listing.Current.Select(ChampionshipResults.Summary)], ResultPages.Requested(listing.History, page, ChampionshipResults.Summary));
    }

    public async Task<Championship?> FindVisibleAsync(string slug, bool administrator, CancellationToken cancellationToken = default)
    {
        var championship = await loadService.LoadBySlugAsync(slug, cancellationToken);

        return championship != null && (championship.IsPublic || administrator) ? championship : null;
    }

    public Task<Dictionary<long, PlayerProfile>> ProfilesAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        return queryService.ProfilesAsync(championship, cancellationToken);
    }

    public Task<List<ChampionshipPlayerStatistics>> PlayerStatisticsAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        return queryService.StatisticsAsync(championship, cancellationToken);
    }

    public async Task<ChampionshipDetailsResult?> DetailsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Details();
    }

    public async Task<ChampionshipTeamsResult?> TeamsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Teams();
    }

    public async Task<IReadOnlyList<ChampionshipStandingsStageResult>?> StandingsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Standings();
    }

    public async Task<IReadOnlyList<ChampionshipBracketStageResult>?> BracketAsync(string slug, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Bracket();
    }

    public async Task<IReadOnlyList<ChampionshipSeriesResult>?> GamesAsync(string slug, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Games();
    }

    public async Task<ChampionshipSeriesResult?> SeriesAsync(string slug, int seriesId, CancellationToken cancellationToken = default)
    {
        return (await BuilderAsync(slug, cancellationToken))?.Series(seriesId);
    }

    public async Task<ChampionshipStatisticsResult?> StatisticsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var championship = await FindVisibleAsync(slug, false, cancellationToken);

        if (championship == null)
            return null;

        var builder = await BuilderAsync(championship, cancellationToken);

        return builder.Statistics(await queryService.StatisticsAsync(championship, cancellationToken));
    }

    private async Task<ChampionshipResultBuilder?> BuilderAsync(string slug, CancellationToken cancellationToken)
    {
        var championship = await FindVisibleAsync(slug, false, cancellationToken);

        return championship == null ? null : await BuilderAsync(championship, cancellationToken);
    }

    private async Task<ChampionshipResultBuilder> BuilderAsync(Championship championship, CancellationToken cancellationToken)
    {
        var profiles = await queryService.ProfilesAsync(championship, cancellationToken);
        var campaigns = await loadService.CampaignsAsync(cancellationToken);

        return new ChampionshipResultBuilder(championship, profiles, campaigns.ToDictionary(campaign => campaign.Id), displayNames);
    }

}
