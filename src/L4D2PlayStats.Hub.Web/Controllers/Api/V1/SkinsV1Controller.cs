using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Skins.Models;
using L4D2PlayStats.Hub.Core.Modules.Skins.Queries.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The weapon skin shop: skins bought with the MVP stars earned in the matches and used in the game servers until the end of the season.
/// </summary>
[Tags(AppConsts.PublicApiSkinsTag)]
[RequireModule(HubModule.SkinShop)]
public class SkinsV1Controller(ISkinQuery skinQuery) : V1ControllerBase
{
    /// <summary>
    /// Gets the skins on sale and the season.
    /// </summary>
    /// <remarks>
    /// The same catalog as the skins page of the site shows to a visitor: every skin on sale with its weapon, rarity, price in stars, pictures and author, and the current season, at whose end the skins bought may be refunded. Nothing about the stars or the skins of a player is included.
    /// </remarks>
    /// <param name="culture">The language of the names and descriptions of the skins.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The catalog.</response>
    /// <response code="400"><c>culture</c> is invalid.</response>
    /// <response code="404">The skin shop is turned off on this site.</response>
    [HttpGet("skins")]
    [ProducesResponseType<SkinCatalogResult>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<SkinCatalogResult>> Catalog([FromQuery(Name = AppConsts.PublicApiRootPrefix)] CultureParameters culture, CancellationToken cancellationToken)
    {
        return Ok(await skinQuery.CatalogAsync(culture.ToCulture(), cancellationToken));
    }
}
