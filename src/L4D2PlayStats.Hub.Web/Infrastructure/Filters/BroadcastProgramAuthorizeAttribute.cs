using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class BroadcastProgramAuthorizeAttribute : TypeFilterAttribute
{
    public BroadcastProgramAuthorizeAttribute() : base(typeof(GameServerAuthorizeFilter))
    {
        Arguments = [GameServerKey.Broadcast];
    }
}
