using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public class OpenApiProblemSchemaFilter : ISchemaFilter
{
    private static readonly Dictionary<string, string> Properties = new()
    {
        ["type"] = "URI that identifies the kind of error.",
        ["title"] = "Short summary of the kind of error, such as `Not Found`.",
        ["status"] = "HTTP status code of the response.",
        ["detail"] = "Explanation of this occurrence of the error, when there is one.",
        ["instance"] = "URI of this occurrence of the error, when there is one.",
        ["errors"] = "Validation errors, by parameter name: each parameter has the list of messages that explain what is wrong with its value."
    };

    private static readonly Dictionary<Type, string> Descriptions = new()
    {
        [typeof(ProblemDetails)] = "Error in the RFC 9457 (Problem Details) format, sent with the `application/problem+json` content type. It also has a `traceId` property that identifies the request in the logs of the site.",
        [typeof(ValidationProblemDetails)] = "Validation error in the RFC 9457 (Problem Details) format, sent with status 400 and the `application/problem+json` content type. `errors` says what is wrong with each parameter. It also has a `traceId` property that identifies the request in the logs of the site.",
        [typeof(HttpValidationProblemDetails)] = "Validation error in the RFC 9457 (Problem Details) format, sent with status 400 and the `application/problem+json` content type. `errors` says what is wrong with each parameter."
    };

    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema openApiSchema || !Descriptions.TryGetValue(context.Type, out var description))
            return;

        openApiSchema.Description = description;

        if (openApiSchema.Properties == null)
            return;

        foreach (var (name, property) in openApiSchema.Properties)
            if (property is OpenApiSchema propertySchema && Properties.TryGetValue(name, out var text))
                propertySchema.Description = text;
    }
}
