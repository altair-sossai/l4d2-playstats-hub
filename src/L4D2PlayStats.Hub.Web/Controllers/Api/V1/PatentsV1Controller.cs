using L4D2PlayStats.Hub.Core.Modules.Patents.Models;
using L4D2PlayStats.Hub.Core.Modules.Patents.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The patents: 15 rank insignias, from Bronze #1 to Global, reached with the experience (XP) earned in a season, and how that experience is earned.
/// </summary>
[Tags(AppConsts.PublicApiPatentsTag)]
[RequireModule(HubModule.Ranking)]
public class PatentsV1Controller(IPatentQuery patentQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets the patents and the experience rules.
    /// </summary>
    /// <remarks>
    /// Returns every patent with the experience it needs, the points each event of a match adds or removes and the length of a season, as the patents page of the site explains.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The patents and the rules.</response>
    /// <response code="404">The ranking is turned off on this site.</response>
    [HttpGet("patents")]
    [ProducesResponseType<PatentScaleResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<PatentScaleResult>> Patents(CancellationToken cancellationToken)
    {
        return Ok(await patentQuery.ScaleAsync(cancellationToken));
    }
}
