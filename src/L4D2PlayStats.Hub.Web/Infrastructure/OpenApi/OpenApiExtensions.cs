using Microsoft.AspNetCore.OutputCaching;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public static class OpenApiExtensions
{
    public static IServiceCollection AddHubOpenApi(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(AppConsts.PublicApiDocumentName, OpenApiDocumentInfo.Create());
            options.DocInclusionPredicate((_, description) => OpenApiPublicPathsFilter.IsPublic(description.RelativePath));
            options.CustomSchemaIds(OpenApiSchemaIds.For);
            options.UseAllOfToExtendReferenceSchemas();
            options.SupportNonNullableReferenceTypes();
            options.TagActionsBy(OpenApiTags.For);
            options.OrderActionsBy(OpenApiTags.Order);

            foreach (var file in OpenApiXmlDocumentation.Files)
                options.IncludeXmlComments(file, true);

            options.OperationFilter<OpenApiConventionsFilter>();
            options.SchemaFilter<OpenApiEnumSchemaFilter>();
            options.SchemaFilter<OpenApiProblemSchemaFilter>();
            options.DocumentFilter<OpenApiTags>();
            options.DocumentFilter<OpenApiPublicPathsFilter>();
        });

        return services;
    }

    public static WebApplication MapHubOpenApi(this WebApplication app)
    {
        app.MapSwagger(AppConsts.PublicApiDocumentRoute, options => options.PreSerializeFilters.Add((document, request) => document.Servers = [new OpenApiServer { Url = $"{request.Scheme}://{request.Host}{request.PathBase}" }]))
            .RequireCors(AppConsts.PublicApiPolicy)
            .RequireRateLimiting(AppConsts.PublicApiPolicy)
            .CacheOutput(AppConsts.PublicApiPolicy);

        app.MapScalarApiReference(AppConsts.PublicApiDocsPath, options => options
            .WithTitle(AppConsts.PublicApiTitle)
            .WithOpenApiRoutePattern(AppConsts.PublicApiDocumentRoute)
            .AddDocument(AppConsts.PublicApiDocumentName)
            .DisableAgent());

        return app;
    }
}
