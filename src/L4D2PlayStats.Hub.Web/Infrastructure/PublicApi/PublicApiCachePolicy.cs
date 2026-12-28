using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Web.Infrastructure.Caching;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Primitives;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public class PublicApiCachePolicy : IOutputCachePolicy
{
    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        var request = context.HttpContext.Request;
        var cacheable = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);
        var hubState = context.HttpContext.RequestServices.GetRequiredService<HubState>();

        context.EnableOutputCaching = true;
        context.AllowCacheLookup = cacheable;
        context.AllowCacheStorage = cacheable;
        context.AllowLocking = false;
        context.ResponseExpirationTimeSpan = TimeSpan.FromSeconds(AppConsts.PublicApiCacheInSeconds);
        context.Tags.Add(AppConsts.PageCacheTag);
        context.Tags.Add(AppConsts.CommunityCacheTag);
        context.Tags.Add(AppConsts.ContentCacheTag);
        context.CacheVaryByRules.QueryKeys = new StringValues(AppConsts.PublicApiQueryKeys);
        context.CacheVaryByRules.VaryByValues[AppConsts.PageCacheDataKey] = hubState.DataVersion.ToString(CultureInfo.InvariantCulture);
        context.CacheVaryByRules.VaryByValues[AppConsts.ContentCacheKey] = hubState.ContentVersion.ToString(CultureInfo.InvariantCulture);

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
