using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The ranked players of a period: lists sorted by any statistic, the details of a player and the comparison of two players.
/// </summary>
[Tags(AppConsts.PublicApiPlayersTag)]
[RequireModule(HubModule.Ranking)]
public class PlayersV1Controller(IRankingQuery rankingQuery, IPlayerQuery playerQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets a page of the ranked players of a period, sorted by a statistic.
    /// </summary>
    /// <remarks>
    /// The same list as the players page of the site: every ranked player of the period, sorted by <c>orderBy</c> (descending by default) or, without it, in ranking order. Without a period the current season is used.
    /// </remarks>
    /// <param name="period">The period: <c>season</c>, <c>year</c> or <c>period=all-time</c>, at most one of them.</param>
    /// <param name="sort">The order of the list.</param>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of players.</response>
    /// <response code="400">A parameter is invalid, such as an unknown statistic in <c>orderBy</c>.</response>
    /// <response code="404">The ranking is turned off on this site, or the season or the year does not exist.</response>
    [HttpGet("players")]
    [ProducesResponseType<PageResult<RankingEntryResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<RankingEntryResult>>> List([FromQuery(Name = AppConsts.PublicApiRootPrefix)] PeriodParameters period, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PlayerSortParameters sort, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        var selected = await rankingQuery.PeriodAsync(period.Season, period.Year, period.IsAllTime(), cancellationToken);
        if (selected == null)
            return NotFoundProblem(AppConsts.PublicApiPeriodNotFoundMessage);

        return Ok(Paged(await rankingQuery.PlayersAsync(selected, sort.OrderBy, sort.Asc, paging.Page, paging.PageSize, cancellationToken)));
    }

    /// <summary>
    /// Gets the details of a ranked player in a period.
    /// </summary>
    /// <remarks>
    /// The same information as the player page of the site: position, experience, patent and statistics, previous names, the result of each match, results by campaign, the players met with the record together and against, the recent matches and, when the site makes them public, the related accounts. Without a period the current season is used.
    /// </remarks>
    /// <param name="communityId">SteamID64 of the player.</param>
    /// <param name="period">The period: <c>season</c>, <c>year</c> or <c>period=all-time</c>, at most one of them.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The details of the player.</response>
    /// <response code="400">The SteamID64 or another parameter is invalid.</response>
    /// <response code="404">The ranking is turned off on this site, the period does not exist or the player is not ranked in it.</response>
    [HttpGet("players/{communityId}")]
    [ProducesResponseType<PlayerDetailsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PlayerDetailsResult>> Details(string communityId, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PeriodParameters period, CancellationToken cancellationToken)
    {
        if (!TryCommunityId(communityId, out var id))
            return InvalidProblem(AppConsts.PublicApiCommunityIdParameter, InvalidCommunityId(AppConsts.PublicApiCommunityIdParameter));

        var selected = await rankingQuery.PeriodAsync(period.Season, period.Year, period.IsAllTime(), cancellationToken);
        if (selected == null)
            return NotFoundProblem(AppConsts.PublicApiPeriodNotFoundMessage);

        var details = await playerQuery.DetailsAsync(selected, id, cancellationToken);

        return details == null ? NotFoundProblem(AppConsts.PublicApiPlayerNotFoundMessage) : Ok(details);
    }

    /// <summary>
    /// Compares two ranked players in a period.
    /// </summary>
    /// <remarks>
    /// The same comparison as the player page of the site: both players side by side, the matches they played together and against each other, their results by campaign and their recent matches. Without a period the current season is used.
    /// </remarks>
    /// <param name="communityId">SteamID64 of the first player.</param>
    /// <param name="otherCommunityId">SteamID64 of the second player.</param>
    /// <param name="period">The period: <c>season</c>, <c>year</c> or <c>period=all-time</c>, at most one of them.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The comparison.</response>
    /// <response code="400">A SteamID64 or another parameter is invalid, or both are the same player.</response>
    /// <response code="404">The ranking is turned off on this site, the period does not exist or a player is not ranked in it.</response>
    [HttpGet("players/{communityId}/compare/{otherCommunityId}")]
    [ProducesResponseType<PlayerComparisonResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PlayerComparisonResult>> Compare(string communityId, string otherCommunityId, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PeriodParameters period, CancellationToken cancellationToken)
    {
        if (!TryCommunityId(communityId, out var id))
            return InvalidProblem(AppConsts.PublicApiCommunityIdParameter, InvalidCommunityId(AppConsts.PublicApiCommunityIdParameter));

        if (!TryCommunityId(otherCommunityId, out var otherId))
            return InvalidProblem(AppConsts.PublicApiOtherCommunityIdParameter, InvalidCommunityId(AppConsts.PublicApiOtherCommunityIdParameter));

        if (id == otherId)
            return InvalidProblem(AppConsts.PublicApiOtherCommunityIdParameter, AppConsts.PublicApiSamePlayerMessage);

        var selected = await rankingQuery.PeriodAsync(period.Season, period.Year, period.IsAllTime(), cancellationToken);
        if (selected == null)
            return NotFoundProblem(AppConsts.PublicApiPeriodNotFoundMessage);

        var comparison = await playerQuery.CompareAsync(selected, id, otherId, cancellationToken);

        return comparison == null ? NotFoundProblem(AppConsts.PublicApiPlayersNotFoundMessage) : Ok(comparison);
    }
}
