using System.Threading.RateLimiting;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Net.Http.Headers;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public static class PublicApiExtensions
{
    public static IServiceCollection AddHubPublicApi(this IServiceCollection services, IConfiguration configuration)
    {
        var requestsPerMinute = Math.Max(1, configuration.GetValue(AppConsts.PublicApiRequestsPerMinuteSetting, AppConsts.PublicApiRequestsPerMinute));

        services.Configure<OutputCacheOptions>(options => options.AddPolicy(AppConsts.PublicApiPolicy, new PublicApiCachePolicy()));
        services.AddCors(options => options.AddPolicy(AppConsts.PublicApiPolicy, policy => policy.AllowAnyOrigin().WithMethods(HttpMethods.Get, HttpMethods.Head).AllowAnyHeader()));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = RejectAsync;
            options.AddPolicy(AppConsts.PublicApiPolicy, context => RateLimitPartition.GetFixedWindowLimiter(Client(context), _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = requestsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
        });

        return services;
    }

    public static WebApplication UseHubPublicApiProblems(this WebApplication app)
    {
        app.UseWhen(PublicApiProblems.IsPublicApi, branch =>
        {
            branch.UseMiddleware<PublicApiCacheHeadersMiddleware>();
            branch.UseStatusCodePages(context => PublicApiProblems.WriteAsync(context.HttpContext));
            branch.UseMiddleware<PublicApiExceptionMiddleware>();
        });

        return app;
    }

    private static string Client(HttpContext context)
    {
        return PublicApiClients.Partition(context.Connection.RemoteIpAddress);
    }

    private static async ValueTask RejectAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var response = context.HttpContext.Response;

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            response.Headers[HeaderNames.RetryAfter] = PublicApiProblems.RetryAfter(retryAfter);

        response.StatusCode = StatusCodes.Status429TooManyRequests;

        await PublicApiProblems.WriteAsync(context.HttpContext, AppConsts.PublicApiRateLimitMessage);
    }
}
