using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Servers;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.BroadcastAccountsApiRoute)]
[GameServerAuthorize]
public class BroadcastAccountsServerApiController : ApiControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new BroadcastAccountsResult(HttpContext.GameServer()));
    }
}
