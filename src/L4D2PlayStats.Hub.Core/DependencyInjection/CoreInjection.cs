using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Queue.Services;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Core.DependencyInjection;

public static class CoreInjection
{
    public static IServiceCollection AddHubCore(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddHttpClient();

        services.AddSingleton<HubState>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IGameServerPresence, GameServerPresence>();
        services.AddSingleton<ILiveSettings, LiveSettings>();
        services.AddSingleton<ILiveServerStore, LiveServerStore>();
        services.AddSingleton<ISecretProtector, SecretProtector>();
        services.AddSingleton<IForcedNameStore, ForcedNameStore>();
        services.AddSingleton<IDisplayNameStore, DisplayNameStore>();
        services.AddSingleton<QueueLock>();
        services.AddScoped<ISiteClock, SiteClock>();

        services.Scan(scan => scan
            .FromAssemblyOf<HubState>()
            .AddClasses(classes => classes.Where(IsRegistered))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }

    private static bool IsRegistered(Type type)
    {
        if (type.Name.EndsWith(AppConsts.ServiceClassSuffix, StringComparison.Ordinal))
            return true;

        return type.Name.EndsWith(AppConsts.QueryClassSuffix, StringComparison.Ordinal) && type.Namespace?.EndsWith(AppConsts.QueriesNamespaceSuffix, StringComparison.Ordinal) == true;
    }
}
