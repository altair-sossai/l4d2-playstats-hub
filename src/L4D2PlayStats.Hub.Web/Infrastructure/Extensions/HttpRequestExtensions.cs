using L4D2PlayStats.Hub.Core.Modules.Settings.Models;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Extensions;

public static class HttpRequestExtensions
{
    public static string SiteUrl(this HttpRequest request, SiteSettings site)
    {
        return string.IsNullOrWhiteSpace(site.PublicUrl) ? $"{request.Scheme}://{request.Host}" : site.PublicUrl.TrimEnd('/');
    }
}
