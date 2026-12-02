using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using L4D2PlayStats.Hub.Web.Models.Api.V1.Bans;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The players banned from the game servers: who, why, since when and until when.
/// </summary>
[Tags(AppConsts.PublicApiBansTag)]
[RequireModule(HubModule.Bans)]
public class BansV1Controller(IBanQuery banQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets a page of the active bans.
    /// </summary>
    /// <remarks>
    /// The same list as the bans page of the site: every active ban that keeps a player out of the game servers, the newest first. Bans that only block other things, such as the chat of the site, are not listed.
    /// </remarks>
    /// <param name="search">The search.</param>
    /// <param name="paging">The page to return.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The page of bans.</response>
    /// <response code="400">A parameter is invalid.</response>
    /// <response code="404">The bans are turned off on this site.</response>
    [HttpGet("bans")]
    [ProducesResponseType<PageResult<BanResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PageResult<BanResult>>> List([FromQuery(Name = AppConsts.PublicApiRootPrefix)] BanSearchParameters search, [FromQuery(Name = AppConsts.PublicApiRootPrefix)] PageParameters paging, CancellationToken cancellationToken)
    {
        return Ok(Paged(await banQuery.ActiveAsync(search.Q, paging.Page, paging.PageSize, cancellationToken)));
    }
}
