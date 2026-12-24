using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1.Servers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The game servers of the site and what is happening in them now: map, scores, players and the feed of chat messages and plays, a few seconds late like the live page.
/// </summary>
[Tags(AppConsts.PublicApiServersTag)]
[RequireModule(HubModule.LiveServer)]
[OutputCache(PolicyName = AppConsts.PublicApiPolicy, Duration = AppConsts.PublicApiLiveCacheInSeconds)]
public class ServersV1Controller(IServerQuery serverQuery) : V1ControllerBase
{
    /// <summary>
    /// Lists the game servers.
    /// </summary>
    /// <remarks>
    /// Every game server turned on by the administration, by name, with its address, its connection state and what it is playing now, as the servers page of the site shows them. Cached for about 5 seconds.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The servers. Empty when the site has none.</response>
    /// <response code="404">The live servers are turned off on this site.</response>
    [HttpGet("servers")]
    [ProducesResponseType<IReadOnlyList<ServerResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<ServerResult>>> List(CancellationToken cancellationToken)
    {
        return Ok(await serverQuery.ListAsync(cancellationToken));
    }

    /// <summary>
    /// Gets what is happening now in a game server.
    /// </summary>
    /// <remarks>
    /// The same information as the live page of the server: the round, the scoreboard and the survivors, infected and spectators with their health, items and latency. The site shows the game a few seconds late, the delay chosen by the administration, and a server that stops answering shows no players. When the administration set a delay for the broadcast of the matches of the server, <c>broadcast</c> has it, for the program that broadcasts them. Cached for about 5 seconds.
    /// </remarks>
    /// <param name="publicId">Identifier of the server (<c>publicId</c> in <c>GET /api/v1/servers</c>).</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">What is happening in the server.</response>
    /// <response code="404">The live servers are turned off on this site, or the server does not exist or is turned off.</response>
    [HttpGet("servers/{publicId}")]
    [ProducesResponseType<ServerLiveResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<ServerLiveResult>> Live(string publicId, CancellationToken cancellationToken)
    {
        var live = await serverQuery.LiveAsync(publicId, cancellationToken);

        return OkOrNotFound(live, AppConsts.PublicApiServerNotFoundMessage);
    }

    /// <summary>
    /// Gets the feed of a game server: chat messages and plays.
    /// </summary>
    /// <remarks>
    /// The chat messages of the server and of its live page and the plays of the match (skeets, crowns, deaths, tanks and more), oldest first, as the feed of the live page shows them, with the same delay. The site keeps only the recent items. Ask again with <c>after</c> set to the highest <c>sequence</c> received to get only the new ones. Cached for about 5 seconds.
    /// </remarks>
    /// <param name="publicId">Identifier of the server (<c>publicId</c> in <c>GET /api/v1/servers</c>).</param>
    /// <param name="feed">Where to start reading.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The items after <c>after</c>. Empty when there is nothing new.</response>
    /// <response code="400"><c>after</c> is invalid.</response>
    /// <response code="404">The live servers are turned off on this site, or the server does not exist or is turned off.</response>
    [HttpGet("servers/{publicId}/feed")]
    [ProducesResponseType<IReadOnlyList<LiveFeedItemResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<LiveFeedItemResult>>> Feed(string publicId, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] FeedParameters feed, CancellationToken cancellationToken)
    {
        var items = await serverQuery.FeedAsync(publicId, feed.After, cancellationToken);

        return OkOrNotFound(items, AppConsts.PublicApiServerNotFoundMessage);
    }
}
