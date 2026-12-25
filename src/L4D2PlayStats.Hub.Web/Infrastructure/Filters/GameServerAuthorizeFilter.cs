using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Filters;

public class GameServerAuthorizeFilter(IGameServerService gameServerService, IGameServerPresence presence, GameServerKey key) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var token = context.HttpContext.Request.Headers[AppConsts.AuthorizationHeader].ToString();
        var aborted = context.HttpContext.RequestAborted;

        // Only the key of the game server counts as a contact of the server: the program that broadcasts must not make it look online.
        var authentication = key == GameServerKey.Server
            ? await gameServerService.AuthenticateAsync(token, aborted)
            : await gameServerService.ValidateAsync(token, key, aborted);

        if (!authentication.Succeeded)
        {
            // The plugins of the game server read the reason and show it to the administrator; the program that broadcasts gets one answer, which does not say whether the server exists or is disabled.
            var error = key == GameServerKey.Server ? authentication.Status.ToString() : AppConsts.BroadcastUnauthorizedError;

            context.Result = new ObjectResult(new { error }) { StatusCode = StatusCodes.Status401Unauthorized };
            return;
        }

        if (key == GameServerKey.Broadcast)
            presence.BroadcastProgramSeen(authentication.Server!.Id);

        context.HttpContext.Items[AppConsts.GameServerItem] = authentication.Server;
    }
}
