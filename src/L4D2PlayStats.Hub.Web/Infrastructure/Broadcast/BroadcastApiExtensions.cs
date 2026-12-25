using System.Threading.RateLimiting;
using L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Broadcast;

public static class BroadcastApiExtensions
{
    public static IServiceCollection AddHubBroadcastApi(this IServiceCollection services)
    {
        // The limit is counted before the key is checked, so it is counted by who asks, not by the server asked about: an id made up in each request would never be limited.
        services.AddRateLimiter(options => options.AddPolicy(AppConsts.BroadcastApiPolicy, context => RateLimitPartition.GetFixedWindowLimiter(PublicApiClients.Partition(context.Connection.RemoteIpAddress), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = AppConsts.BroadcastApiRequestsPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        })));

        return services;
    }
}
