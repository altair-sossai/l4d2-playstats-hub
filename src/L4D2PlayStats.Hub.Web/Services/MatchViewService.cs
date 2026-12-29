using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Matches;
using L4D2PlayStats.Hub.Web.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services;

public class MatchViewService(
    IMatchQuery matchQuery,
    IMatchVideoQuery matchVideoQuery,
    IMatchRecordingLinkQuery recordingLinkQuery,
    IRankingQuery rankingQuery,
    ISeasonService seasonService,
    IGameServerService gameServerService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    ICampaignImageService campaignImageService,
    ICurrentUser currentUser) : IMatchViewService
{
    public async Task<LastMatchesModel> ListAsync(int? seasonId, int? year, int? serverId, int page, CancellationToken cancellationToken = default)
    {
        if (seasonId != null)
            year = null;

        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);
        var filter = new MatchFilter { SeasonId = seasonId, Year = year, GameServerId = serverId, Page = page, PageSize = ranking.MatchesPerPage };
        var periods = await rankingQuery.MatchPeriodsAsync(seasonId, cancellationToken);
        var servers = await gameServerService.ListAsync(cancellationToken);
        var result = await matchQuery.ListAsync(filter, cancellationToken);

        return new LastMatchesModel
        {
            Matches = await CardsAsync(result.Items, servers, true, null, cancellationToken),
            Seasons = periods.Seasons,
            Years = periods.Years,
            HasPeriodChoices = periods.HasChoices,
            Year = year,
            Url = (season, selectedYear, server) => PageUrl(null, season, selectedYear, server),
            Servers = servers,
            SeasonId = seasonId,
            ServerId = serverId,
            Pagination = PaginationModel.Of(result, number => PageUrl(number, seasonId, year, serverId))
        };
    }

    public async Task<IReadOnlyList<MatchCardModel>> CardsAsync(MatchFilter filter, string? playerPeriod = null, CancellationToken cancellationToken = default)
    {
        var servers = await gameServerService.ListAsync(cancellationToken);
        var result = await matchQuery.ListAsync(filter, cancellationToken);

        return await CardsAsync(result.Items, servers, true, playerPeriod, cancellationToken);
    }

    public async Task<MatchDetailsModel?> DetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await matchQuery.FindWithStatisticsAsync(id, cancellationToken);
        if (found == null)
            return null;

        return new MatchDetailsModel
        {
            Card = await DetailsCardAsync(found.Match, cancellationToken),
            Statistics = found.Statistics,
            Administrator = await currentUser.IsAdministratorAsync()
        };
    }

    public async Task<StatisticsDetailsModel?> StatisticsAsync(int id, int fileId, CancellationToken cancellationToken = default)
    {
        var found = await matchQuery.FindWithStatisticsAsync(id, cancellationToken);
        if (found == null)
            return null;

        var statistic = found.Statistics.FirstOrDefault(result => result.FileId == fileId);
        if (statistic == null)
            return null;

        return new StatisticsDetailsModel
        {
            Card = await DetailsCardAsync(found.Match, cancellationToken),
            Statistics = found.Statistics,
            Statistic = statistic,
            Administrator = await currentUser.IsAdministratorAsync()
        };
    }

    private async Task<MatchCardModel> DetailsCardAsync(MatchResult match, CancellationToken cancellationToken)
    {
        var servers = await gameServerService.ListAsync(cancellationToken);
        var cards = await CardsAsync([match], servers, false, null, cancellationToken);

        return cards[0];
    }

    private async Task<IReadOnlyList<MatchCardModel>> CardsAsync(IReadOnlyList<MatchResult> matches, List<GameServer> servers, bool showDetailsButton, string? playerPeriod, CancellationToken cancellationToken)
    {
        var now = await seasonService.SiteNowAsync(cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var videos = await matchVideoQuery.FindAsync(matches, cancellationToken);
        var links = await recordingLinkQuery.FindAsync([.. matches.Select(match => match.Id)], cancellationToken);

        return
        [
            .. matches.Select(match => new MatchCardModel
            {
                Match = match,
                TimeZone = timeZone,
                Today = now.Date,
                CampaignImage = campaignImageService.Url(match.Campaign),
                ShowDetailsButton = showDetailsButton,
                ShowServer = servers.Count > 1,
                PlayerPeriod = playerPeriod,
                Video = videos.GetValueOrDefault(match.Id),
                Links = links.GetValueOrDefault(match.Id) ?? []
            })
        ];
    }

    private static string PageUrl(int? page, int? seasonId, int? year, int? serverId)
    {
        return QueryUrl.Build(AppConsts.MatchesUrl, (AppConsts.AdminPageQuery, page), (AppConsts.MatchSeasonQuery, seasonId), (AppConsts.MatchYearQuery, year), (AppConsts.MatchServerQuery, serverId));
    }
}
