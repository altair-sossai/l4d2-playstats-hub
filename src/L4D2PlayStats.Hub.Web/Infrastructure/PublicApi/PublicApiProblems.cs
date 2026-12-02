using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public static class PublicApiProblems
{
    public static bool IsPublicApi(HttpContext context)
    {
        return context.Request.Path.StartsWithSegments(AppConsts.PublicApiPath, StringComparison.OrdinalIgnoreCase);
    }

    public static Task WriteAsync(HttpContext context, string? detail = null)
    {
        var response = context.Response;
        var mapping = context.RequestServices.GetRequiredService<IOptions<ApiBehaviorOptions>>().Value.ClientErrorMapping;
        var serializer = context.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;

        var problem = new ProblemDetails
        {
            Status = response.StatusCode,
            Title = mapping.TryGetValue(response.StatusCode, out var error) ? error.Title : ReasonPhrases.GetReasonPhrase(response.StatusCode),
            Type = error?.Link,
            Detail = detail
        };

        problem.Extensions[AppConsts.PublicApiTraceIdExtension] = Activity.Current?.Id ?? context.TraceIdentifier;
        response.ContentType = AppConsts.PublicApiProblemContentType;

        return JsonSerializer.SerializeAsync(response.Body, problem, serializer, context.RequestAborted);
    }

    public static string RetryAfter(TimeSpan wait)
    {
        return Math.Max(1, (int)Math.Ceiling(wait.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
    }
}
