using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public class OpenApiConventionsFilter : IOperationFilter
{
    private const string TooManyRequests = "Too many requests from this address. Wait for the number of seconds in the `Retry-After` header.";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses == null)
            return;

        foreach (var response in operation.Responses.Values)
            RemoveRedundantContent(response.Content);

        if (operation.Responses.TryGetValue(StatusCodes.Status429TooManyRequests.ToString(), out var tooMany) && tooMany is OpenApiResponse tooManyResponse)
            tooManyResponse.Description = TooManyRequests;

        var sorted = new OpenApiResponses();

        foreach (var (code, response) in operation.Responses.OrderBy(response => response.Key, StringComparer.Ordinal))
            sorted.Add(code, response);

        operation.Responses = sorted;
    }

    private static void RemoveRedundantContent(IDictionary<string, IOpenApiMediaType>? content)
    {
        if (content == null)
            return;

        foreach (var type in AppConsts.PublicApiRedundantContentTypes)
            content.Remove(type);
    }
}
