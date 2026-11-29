using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Extensions;

public static class CurrentUserExtensions
{
    public static BanActor BanActor(this ICurrentUser currentUser)
    {
        return new BanActor(currentUser.CommunityId, currentUser.Name);
    }
}
