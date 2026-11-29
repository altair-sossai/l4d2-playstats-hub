using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support;

public static class BanSamples
{
    public static Task<BanSaveResult> BanAsync(this IServiceProvider services, long communityId, BanScopes scopes, string? reason = null, string? name = null, long administrator = HubWebFactory.Administrator, string administratorName = "Admin", DateTime? endsAt = null)
    {
        return services.GetRequiredService<IBanService>().AddAsync(new BanRequest(communityId, name, endsAt, reason) { Scopes = scopes }, new BanActor(administrator, administratorName));
    }

    public static Task<bool> UnbanAsync(this IServiceProvider services, long communityId, BanScopes scope)
    {
        return services.GetRequiredService<IBanService>().LiftScopeAsync(communityId, scope, null, new BanActor(HubWebFactory.Administrator, "Admin"));
    }

    public static Task<Ban?> BanOfAsync(this IServiceProvider services, long communityId, BanScopes scopes)
    {
        return services.GetRequiredService<IBanService>().ActiveAsync(communityId, scopes);
    }
}
