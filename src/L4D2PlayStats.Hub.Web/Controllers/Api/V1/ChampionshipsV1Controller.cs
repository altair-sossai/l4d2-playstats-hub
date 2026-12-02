using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The championships of the community: teams of players compete in stages, either leagues (round robin, with standings) or brackets (knockout), made of series of one or more games played on the game servers. Championships still being prepared are never shown.
/// </summary>
[Tags(AppConsts.PublicApiChampionshipsTag)]
[RequireModule(HubModule.Championships)]
public class ChampionshipsV1Controller(IChampionshipQuery championshipQuery) : V1ControllerBase
{
    /// <summary>
    /// Lists the championships.
    /// </summary>
    /// <remarks>
    /// The same lists as the championships page of the site: every championship in progress, and a page of the history of finished and cancelled championships. Use the <c>slug</c> of a championship with the other endpoints.
    /// </remarks>
    /// <param name="paging">The page of the history to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The championships.</response>
    /// <response code="400">A parameter is invalid, such as a page size above 100.</response>
    /// <response code="404">The championships are turned off on this site.</response>
    [HttpGet("championships")]
    [ProducesResponseType<ChampionshipListResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ChampionshipListResult>> List([FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        var listing = await championshipQuery.ListResultsAsync(paging.Page, paging.PageSize, cancellationToken);

        return Ok(new ChampionshipListResult { Current = listing.Current, History = Paged(listing.History) });
    }

    /// <summary>
    /// Gets a championship.
    /// </summary>
    /// <remarks>
    /// The summary of the championship with its settings, rules in each language, podium when it is finished, stages, playable campaigns and participants, as on the overview and rules pages of the site.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The championship.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}")]
    [ProducesResponseType<ChampionshipDetailsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ChampionshipDetailsResult>> Details(string slug, CancellationToken cancellationToken)
    {
        var details = await championshipQuery.DetailsAsync(slug, cancellationToken);

        return OkOrNotFound(details, AppConsts.PublicApiChampionshipNotFoundMessage);
    }

    /// <summary>
    /// Gets the teams of a championship.
    /// </summary>
    /// <remarks>
    /// The teams with their players, captain and vice-captain first, as on the teams page of the site, and the participants who are not in a team.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The teams.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}/teams")]
    [ProducesResponseType<ChampionshipTeamsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ChampionshipTeamsResult>> Teams(string slug, CancellationToken cancellationToken)
    {
        var teams = await championshipQuery.TeamsAsync(slug, cancellationToken);

        return OkOrNotFound(teams, AppConsts.PublicApiChampionshipNotFoundMessage);
    }

    /// <summary>
    /// Gets the standings of a championship.
    /// </summary>
    /// <remarks>
    /// One entry for each league (round robin) stage whose series were generated, with a standings table for each group, as on the standings page of the site. Empty when there is none.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The standings.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}/standings")]
    [ProducesResponseType<IReadOnlyList<ChampionshipStandingsStageResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<ChampionshipStandingsStageResult>>> Standings(string slug, CancellationToken cancellationToken)
    {
        var standings = await championshipQuery.StandingsAsync(slug, cancellationToken);

        return OkOrNotFound(standings, AppConsts.PublicApiChampionshipNotFoundMessage);
    }

    /// <summary>
    /// Gets the brackets of a championship.
    /// </summary>
    /// <remarks>
    /// One entry for each knockout stage whose series were generated, with its rounds from the first to the final and the series for the third place, as on the bracket page of the site. Empty when there is none.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The brackets.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}/bracket")]
    [ProducesResponseType<IReadOnlyList<ChampionshipBracketStageResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<ChampionshipBracketStageResult>>> Bracket(string slug, CancellationToken cancellationToken)
    {
        var bracket = await championshipQuery.BracketAsync(slug, cancellationToken);

        return OkOrNotFound(bracket, AppConsts.PublicApiChampionshipNotFoundMessage);
    }

    /// <summary>
    /// Gets the games and the schedule of a championship.
    /// </summary>
    /// <remarks>
    /// Every series of the stages whose series were generated, byes left out, with its date, deadline, result and games, in the order of the games page of the site: by stage, round and group. Empty when no stage was generated.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The series.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}/games")]
    [ProducesResponseType<IReadOnlyList<ChampionshipSeriesResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<ChampionshipSeriesResult>>> Games(string slug, CancellationToken cancellationToken)
    {
        var games = await championshipQuery.GamesAsync(slug, cancellationToken);

        return OkOrNotFound(games, AppConsts.PublicApiChampionshipNotFoundMessage);
    }

    /// <summary>
    /// Gets a series of a championship.
    /// </summary>
    /// <remarks>
    /// The series with its teams, result, date, vetoes and every game, as on the series page of the site.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="seriesId">Identifier of the series (<c>id</c> of a series).</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The series.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist, is not published or has no such series.</response>
    [HttpGet("championships/{slug}/series/{seriesId:int}")]
    [ProducesResponseType<ChampionshipSeriesResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ChampionshipSeriesResult>> Series(string slug, int seriesId, CancellationToken cancellationToken)
    {
        var series = await championshipQuery.SeriesAsync(slug, seriesId, cancellationToken);

        return OkOrNotFound(series, AppConsts.PublicApiSeriesNotFoundMessage);
    }

    /// <summary>
    /// Gets the statistics of a championship.
    /// </summary>
    /// <remarks>
    /// The series and games won and lost by each team, and the totals of each player in the games linked to matches of the game server, as on the statistics page of the site.
    /// </remarks>
    /// <param name="slug">The <c>slug</c> of the championship.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The statistics.</response>
    /// <response code="404">The championships are turned off on this site, or the championship does not exist or is not published.</response>
    [HttpGet("championships/{slug}/statistics")]
    [ProducesResponseType<ChampionshipStatisticsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ChampionshipStatisticsResult>> Statistics(string slug, CancellationToken cancellationToken)
    {
        var statistics = await championshipQuery.StatisticsAsync(slug, cancellationToken);

        return OkOrNotFound(statistics, AppConsts.PublicApiChampionshipNotFoundMessage);
    }
}
