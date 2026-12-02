using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The campaigns the site knows, with their maps in order: the official ones and the custom ones added by the administration.
/// </summary>
[Tags(AppConsts.PublicApiCampaignsTag)]
public class CampaignsV1Controller(ICampaignQuery campaignQuery) : V1ControllerBase
{
    /// <summary>
    /// Lists the campaigns.
    /// </summary>
    /// <remarks>
    /// Every campaign with the names of its maps, from the first to the last, and its picture. Use it to show the campaign of a map, such as <c>map</c> in <c>GET /api/v1/servers</c>.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The campaigns.</response>
    [HttpGet("campaigns")]
    [ProducesResponseType<IReadOnlyList<CampaignResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    public async Task<ActionResult<IReadOnlyList<CampaignResult>>> List(CancellationToken cancellationToken)
    {
        return Ok(await campaignQuery.ListAsync(cancellationToken));
    }
}
