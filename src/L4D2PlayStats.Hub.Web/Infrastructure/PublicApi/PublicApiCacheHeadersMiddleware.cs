using System.Globalization;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public class PublicApiCacheHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            Apply(context);

            return Task.CompletedTask;
        });

        return next(context);
    }

    private static void Apply(HttpContext context)
    {
        var response = context.Response;

        if (response.StatusCode != StatusCodes.Status200OK)
        {
            response.Headers.CacheControl = AppConsts.PublicApiNoStoreCacheControl;

            return;
        }

        var cache = context.GetEndpoint()?.Metadata.GetMetadata<OutputCacheAttribute>();
        if (cache == null)
            return;

        var seconds = cache.Duration > 0 ? cache.Duration : AppConsts.PublicApiCacheInSeconds;

        response.Headers.CacheControl = string.Format(CultureInfo.InvariantCulture, AppConsts.PublicApiCacheControlFormat, seconds);
    }
}
