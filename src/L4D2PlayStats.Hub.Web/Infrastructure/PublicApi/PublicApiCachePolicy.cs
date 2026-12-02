using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Web.Infrastructure.Caching;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public class PublicApiCachePolicy : IOutputCachePolicy
{
    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        var request = context.HttpContext.Request;
        var cacheable = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);

        context.EnableOutputCaching = true;
        context.AllowCacheLookup = cacheable;
        context.AllowCacheStorage = cacheable;
        context.AllowLocking = true;
        context.ResponseExpirationTimeSpan = TimeSpan.FromSeconds(AppConsts.PublicApiCacheInSeconds);
        context.Tags.Add(AppConsts.PageCacheTag);
        context.Tags.Add(AppConsts.CommunityCacheTag);
        context.CacheVaryByRules.QueryKeys = AppConsts.PageCacheAllQueryKeys;
        context.CacheVaryByRules.VaryByValues[AppConsts.PageCacheDataKey] = context.HttpContext.RequestServices.GetRequiredService<HubState>().DataVersion.ToString(CultureInfo.InvariantCulture);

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
