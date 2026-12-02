using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The matches played on the game servers of the site: a match is a campaign played map after map by two teams, A and B, that take turns as survivors and infected in each map. Each map is a statistics file sent by the server with the numbers of every player in both round halves.
/// </summary>
[Tags(AppConsts.PublicApiMatchesTag)]
[RequireModule(HubModule.Ranking)]
public class MatchesV1Controller(IMatchQuery matchQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets a page of the matches, the newest first.
    /// </summary>
    /// <remarks>
    /// The same list as the matches page of the site: competitive and casual matches, sorted by the time of their last map, the newest first. Each match has its server, campaign, score and the players of each team. Filter by season or year, by server and by player.
    /// </remarks>
    /// <param name="filter">The filters of the list.</param>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of matches.</response>
    /// <response code="400">A parameter is invalid, such as a season and a year at once or a player that is not a SteamID64.</response>
    /// <response code="404">The ranking, and with it the matches, is turned off on this site.</response>
    [HttpGet("matches")]
    [ProducesResponseType<PageResult<MatchSummaryResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<MatchSummaryResult>>> List([FromQuery(Name = AppConsts.PublicApiRootPrefix)] MatchListParameters filter, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        if (!TryOptionalCommunityId(filter.Player, AppConsts.PublicApiPlayerParameter, out var player))
            return InvalidProblem();

        var matches = new MatchFilter
        {
            SeasonId = filter.Season,
            Year = filter.Year,
            GameServerPublicId = filter.Server,
            CommunityId = player,
            Page = paging.Page,
            PageSize = paging.PageSize
        };

        return Ok(Paged(await matchQuery.SummariesAsync(matches, cancellationToken)));
    }

    /// <summary>
    /// Gets the details of a match.
    /// </summary>
    /// <remarks>
    /// The same information as the match page of the site: the server, the campaign and the score, both teams with the statistics of each player added up over the match (MVP awards, kills, damage, skeets, tank wipes and more) and the totals of the team, and every map with its score and times. Use the <c>fileId</c> of a map in <c>GET /api/v1/matches/{id}/maps/{fileId}</c> for its full statistics.
    /// </remarks>
    /// <param name="id">Identifier of the match.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The details of the match.</response>
    /// <response code="400">The identifier is not a number.</response>
    /// <response code="404">The ranking, and with it the matches, is turned off on this site, or the match does not exist.</response>
    [HttpGet("matches/{id}")]
    [ProducesResponseType<MatchDetailsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<MatchDetailsResult>> Details(int id, CancellationToken cancellationToken)
    {
        var details = await matchQuery.DetailsAsync(id, cancellationToken);

        return OkOrNotFound(details, AppConsts.PublicApiMatchNotFoundMessage);
    }

    /// <summary>
    /// Gets the statistics of one map of a match.
    /// </summary>
    /// <remarks>
    /// The same information as the map page of the site: the score at the end of the map, and for each round half the team that played as survivors, the numbers of the round (kills, items used, times of the round, of the pause and of the Tank), the SI and CI MVPs, the LVP and the tank wipe, the statistics of every survivor (shots and hits by weapon, kills, skeets, levels, crowns, friendly fire and more) and of every infected player (damage, pounces, spawns and more), and the players connected to the server.
    /// </remarks>
    /// <param name="id">Identifier of the match.</param>
    /// <param name="fileId">Identifier of the statistics file of the map (<c>fileId</c> in the <c>maps</c> of the match).</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The statistics of the map.</response>
    /// <response code="400">An identifier is not a number.</response>
    /// <response code="404">The ranking, and with it the matches, is turned off on this site, the match does not exist or the file is not one of its maps.</response>
    [HttpGet("matches/{id}/maps/{fileId}")]
    [ProducesResponseType<MatchMapDetailsResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<MatchMapDetailsResult>> Map(int id, int fileId, CancellationToken cancellationToken)
    {
        var map = await matchQuery.MapAsync(id, fileId, cancellationToken);

        return OkOrNotFound(map, AppConsts.PublicApiMatchMapNotFoundMessage);
    }
}
