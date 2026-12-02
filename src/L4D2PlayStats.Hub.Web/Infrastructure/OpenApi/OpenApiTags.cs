using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public class OpenApiTags : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var tags = context.ApiDescriptions
            .Select(description => new { Name = For(description)[0], Controller = (description.ActionDescriptor as ControllerActionDescriptor)?.ControllerTypeInfo.AsType() })
            .GroupBy(tag => tag.Name)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new OpenApiTag
            {
                Name = group.Key,
                Description = group
                    .Select(tag => tag.Controller == null ? null : OpenApiXmlDocumentation.TypeSummary(tag.Controller))
                    .FirstOrDefault(summary => summary != null)
            });

        swaggerDoc.Tags = new HashSet<OpenApiTag>(tags);
    }

    public static IList<string> For(ApiDescription description)
    {
        var tags = description.ActionDescriptor.EndpointMetadata.OfType<ITagsMetadata>().FirstOrDefault();
        if (tags != null)
            return [.. tags.Tags];

        var controller = description.ActionDescriptor as ControllerActionDescriptor;

        return [controller?.ControllerName ?? string.Empty];
    }

    public static string Order(ApiDescription description)
    {
        return $"{For(description)[0]}_{description.RelativePath}_{description.HttpMethod}";
    }
}
