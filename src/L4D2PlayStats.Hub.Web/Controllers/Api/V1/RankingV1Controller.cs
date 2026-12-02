using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The competitive ranking: players are ranked by experience (XP) earned in the matches of a season, which starts again from zero when the season ends. Rankings of a whole year or of all time are also available.
/// </summary>
[Tags(AppConsts.PublicApiRankingTag)]
[RequireModule(HubModule.Ranking)]
public class RankingV1Controller(IRankingQuery rankingQuery) : V1ControllerBase
{
    /// <summary>
    /// Lists the periods the ranking can be browsed by.
    /// </summary>
    /// <remarks>
    /// Returns the season in progress, the periods offered by the period selector of the site (the seasons of the current year, each year with seasons and all time) and every season that has started. Use <c>seasonId</c>, <c>year</c> or <c>all-time</c> as the <c>season</c>, <c>year</c> or <c>period</c> parameter of the other endpoints.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The periods.</response>
    /// <response code="404">The ranking is turned off on this site.</response>
    [HttpGet("periods")]
    [ProducesResponseType<RankingPeriodsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<RankingPeriodsResult>> Periods(CancellationToken cancellationToken)
    {
        return Ok(await rankingQuery.PeriodsAsync(cancellationToken));
    }

    /// <summary>
    /// Gets a page of the ranking of a period.
    /// </summary>
    /// <remarks>
    /// Players come in ranking order: position 1 first. Without a period the current season is used, as on the home page of the site. Each player has the position, the experience, the patent with the progress to the next one and the totals of the period.
    /// </remarks>
    /// <param name="period">The period: <c>season</c>, <c>year</c> or <c>period=all-time</c>, at most one of them.</param>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of the ranking.</response>
    /// <response code="400">A parameter is invalid, such as two periods at once or a page size above 100.</response>
    /// <response code="404">The ranking is turned off on this site, or the season or the year does not exist.</response>
    [HttpGet("ranking")]
    [ProducesResponseType<PageResult<RankingEntryResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<RankingEntryResult>>> Ranking([FromQuery(Name = AppConsts.PublicApiRootPrefix)] PeriodParameters period, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        var selected = await rankingQuery.PeriodAsync(period.Season, period.Year, period.IsAllTime(), cancellationToken);
        if (selected == null)
            return NotFoundProblem(AppConsts.PublicApiPeriodNotFoundMessage);

        return Ok(Paged(await rankingQuery.RankingAsync(selected, paging.Page, paging.PageSize, cancellationToken)));
    }
}
