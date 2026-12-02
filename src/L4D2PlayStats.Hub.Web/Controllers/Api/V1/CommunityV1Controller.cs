using L4D2PlayStats.Hub.Core.Modules.Community.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The community ranking: players vote on pairs of other players, saying which one plays better or that both are at the same level, and every player gets a rating from those comparisons. Unlike the competitive ranking it does not reset with the season.
/// </summary>
[Tags(AppConsts.PublicApiCommunityTag)]
[RequireModule(HubModule.CommunityRanking)]
public class CommunityV1Controller(ICommunityQuery communityQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets a page of the community ranking.
    /// </summary>
    /// <remarks>
    /// Players come in ranking order: position 1 first, as on the community ranking page of the site. Each player has the rating with its margin of uncertainty, the number of comparisons with the wins, draws and losses and, when the competitive ranking is turned on, the patent of the current season.
    /// </remarks>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of the community ranking.</response>
    /// <response code="400">A parameter is invalid, such as a page size above 100.</response>
    /// <response code="404">The community ranking is turned off on this site.</response>
    [HttpGet("community/ranking")]
    [ProducesResponseType<PageResult<CommunityRankingEntryResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<CommunityRankingEntryResult>>> Ranking([FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        return Ok(Paged(await communityQuery.RankingAsync(paging.Page, paging.PageSize, cancellationToken)));
    }

    /// <summary>
    /// Gets a page of the latest votes of the community ranking.
    /// </summary>
    /// <remarks>
    /// The newest vote comes first, as on the latest votes page of the site. Only the votes that count as comparisons are listed (a side or the same level). The voter of each vote, and the <c>voter</c> filter, are available only when the site shows who voted for whom; otherwise <c>voter</c> is left out of every vote and the filter is ignored.
    /// </remarks>
    /// <param name="filters">Who voted and who was compared.</param>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of votes.</response>
    /// <response code="400">A parameter is invalid, such as a SteamID64 that is not a number.</response>
    /// <response code="404">The community ranking is turned off on this site.</response>
    [HttpGet("community/votes")]
    [ProducesResponseType<PageResult<CommunityVoteEntryResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<CommunityVoteEntryResult>>> Votes([FromQuery(Name = AppConsts.PublicApiRootPrefix)] CommunityVoteParameters filters, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        var validVoter = TryOptionalCommunityId(filters.Voter, AppConsts.PublicApiVoterParameter, out var voter);
        var validPlayer = TryOptionalCommunityId(filters.Player, AppConsts.PublicApiPlayerParameter, out var player);

        if (!validVoter || !validPlayer)
            return InvalidProblem();

        return Ok(Paged(await communityQuery.VotesAsync(voter, player, paging.Page, paging.PageSize, cancellationToken)));
    }
}
