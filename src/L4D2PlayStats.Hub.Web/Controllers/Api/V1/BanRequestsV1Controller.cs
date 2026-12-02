using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The requests for the ban of a player written by other players, with the vote of the community when the administration opens one.
/// </summary>
[Tags(AppConsts.PublicApiBanRequestsTag)]
[RequireModule(HubModule.BanRequests)]
public class BanRequestsV1Controller(IBanReportQuery banReportQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets a ban request.
    /// </summary>
    /// <remarks>
    /// The same information as the page of the request: the player, the reason, who asked, how often the two played, the proposed ban, the vote and the answer of the administration. A request is public once the administration opens a vote or closes it; before that only its author and the administrators see it, and the API answers 404. The voters are listed only when the site shows their names. The names of the administrators are never included.
    /// </remarks>
    /// <param name="id">Identifier of the request (<c>banRequestId</c> in <c>GET /api/v1/bans</c>).</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The request.</response>
    /// <response code="404">The ban requests are turned off on this site, or the request does not exist or is not public.</response>
    [HttpGet("ban-requests/{id:int}")]
    [ProducesResponseType<BanRequestResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<BanRequestResult>> Details(int id, CancellationToken cancellationToken)
    {
        var request = await banReportQuery.PublicAsync(id, cancellationToken);

        return OkOrNotFound(request, AppConsts.PublicApiBanRequestNotFoundMessage);
    }
}
