using System.Threading.RateLimiting;
using L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Broadcast;

public static class BroadcastApiExtensions
{
    public static IServiceCollection AddHubBroadcastApi(this IServiceCollection services)
    {
        services.AddRateLimiter(options => options.AddPolicy(AppConsts.BroadcastApiPolicy, context => RateLimitPartition.GetFixedWindowLimiter(Client(context), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = AppConsts.BroadcastApiRequestsPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        })));

        return services;
    }

    // The limit is counted before the key is checked, so the address is part of who is counted: someone who only knows the id of a server must not use up the requests of its program.
    private static string Client(HttpContext context)
    {
        var token = context.Request.Headers[AppConsts.AuthorizationHeader].ToString();
        var address = PublicApiClients.Partition(context.Connection.RemoteIpAddress);
        var separator = token.IndexOf(CoreConsts.GameServerTokenSeparator);

        if (separator <= 0 || separator > CoreConsts.GameServerPublicIdColumnMaxLength)
            return address;

        var publicId = token[..separator];

        return $"{publicId.ToLowerInvariant()}{AppConsts.BroadcastApiPartitionSeparator}{address}";
    }
}
