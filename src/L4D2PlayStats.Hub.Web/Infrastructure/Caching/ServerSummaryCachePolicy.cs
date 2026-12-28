using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Caching;

public class ServerSummaryCachePolicy : IOutputCachePolicy
{
    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        var request = context.HttpContext.Request;
        var cacheable = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);

        context.EnableOutputCaching = true;
        context.AllowCacheLookup = cacheable;
        context.AllowCacheStorage = cacheable;
        context.AllowLocking = false;
        context.ResponseExpirationTimeSpan = TimeSpan.FromSeconds(AppConsts.ServerSummaryCacheInSeconds);
        context.Tags.Add(AppConsts.PageCacheTag);

        return ValueTask.CompletedTask;
    }

    public ValueTask ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        return ValueTask.CompletedTask;
    }

    public ValueTask ServeResponseAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        if (!PageCachePolicy.IsStorable(context.HttpContext.Response))
            context.AllowCacheStorage = false;

        return ValueTask.CompletedTask;
    }
}
