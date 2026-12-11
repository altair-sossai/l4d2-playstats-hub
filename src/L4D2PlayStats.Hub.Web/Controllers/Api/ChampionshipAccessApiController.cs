using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Championships;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[ApiController]
[Route(AppConsts.ChampionshipAccessApiRoute)]
[GameServerAuthorize]
public class ChampionshipAccessApiController(IChampionshipServerService championshipServers) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(new ChampionshipAccessResult(await championshipServers.ActiveAsync(HttpContext.GameServer().Id, cancellationToken)));
    }
}
