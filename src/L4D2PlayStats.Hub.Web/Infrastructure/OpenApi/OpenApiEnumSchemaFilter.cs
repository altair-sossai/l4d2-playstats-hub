using System.Text;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public class OpenApiEnumSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var type = Nullable.GetUnderlyingType(context.Type) ?? context.Type;
        if (!type.IsEnum || schema is not OpenApiSchema openApiSchema)
            return;

        var description = new StringBuilder();
        var summary = openApiSchema.Description ?? OpenApiXmlDocumentation.TypeSummary(type);

        if (!string.IsNullOrWhiteSpace(summary))
        {
            description.Append(summary).Append(AppConsts.PublicApiLineBreak);
            description.Append(AppConsts.PublicApiLineBreak);
        }

        foreach (var name in Enum.GetNames(type))
        {
            description.Append($"- `{name}`");

            var meaning = OpenApiXmlDocumentation.FieldSummary(type, name);
            if (!string.IsNullOrWhiteSpace(meaning))
                description.Append($": {meaning}");

            description.Append(AppConsts.PublicApiLineBreak);
        }

        openApiSchema.Description = description.ToString().TrimEnd();
    }
}
