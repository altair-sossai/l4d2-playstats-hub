using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.AntiCheat;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.AntiCheatServersRoute)]
[RequireModule(HubModule.AntiCheat)]
[AntiCheatServiceAuthorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AntiCheatServersApiController(IGameServerService gameServerService, ILiveViewService liveViewService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var list = await liveViewService.ListAsync(cancellationToken);

        return Ok(list.Servers.Select(card => new AntiCheatLiveServerResult(card)));
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateAsync([FromBody] AntiCheatServerTokenCommand? command, CancellationToken cancellationToken)
    {
        var authentication = await gameServerService.ValidateAsync(command?.Token, GameServerKey.Server, cancellationToken);
        if (!authentication.Succeeded)
            return NotFound();

        return Ok(new AntiCheatServerResult(authentication.Server!));
    }
}
