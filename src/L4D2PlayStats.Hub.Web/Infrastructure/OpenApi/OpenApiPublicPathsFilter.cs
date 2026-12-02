using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public class OpenApiPublicPathsFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var path in swaggerDoc.Paths.Keys.Where(path => !IsPublic(path)).ToList())
            swaggerDoc.Paths.Remove(path);
    }

    public static bool IsPublic(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        var normalized = path.StartsWith('/') ? path : $"/{path}";

        return normalized.StartsWith($"{AppConsts.PublicApiPath}/", StringComparison.OrdinalIgnoreCase);
    }
}
