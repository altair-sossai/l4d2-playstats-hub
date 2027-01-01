using System.Net;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Web.Infrastructure.Caching;
using L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class PageCacheCancellationTests
{
    private const string Path = "/slow";

    [TestMethod]
    public async Task AVisitorWhoLeavesDoesNotBreakTheSamePageForTheNextOne()
    {
        var firstArrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddOutputCache();

        await using var app = builder.Build();

        app.UseOutputCache();
        app.MapGet(Path, async (HttpContext context) =>
        {
            if (Interlocked.Increment(ref calls) > 1)
                return "page";

            firstArrived.SetResult();
            await Task.Delay(Timeout.Infinite, context.RequestAborted);

            return "never";
        }).CacheOutput(policy => policy.AddPolicy<ServerSummaryCachePolicy>(), true);

        await app.StartAsync();

        using var client = app.GetTestClient();
        using var leaving = new CancellationTokenSource();

        var first = client.GetAsync(Path, leaving.Token);
        await firstArrived.Task;

        var second = client.GetAsync(Path);
        await Task.Delay(TimeSpan.FromMilliseconds(300));
        await leaving.CancelAsync();

        using var response = await second.WaitAsync(TimeSpan.FromSeconds(10));
        var html = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("page", html);
        await Assert.ThrowsAsync<OperationCanceledException>(() => first);
    }

    [TestMethod]
    public async Task NoPolicyMakesAVisitorWaitBehindAnother()
    {
        using var factory = new HubWebFactory();

        IOutputCachePolicy[] policies = [new PageCachePolicy(), new ServerSummaryCachePolicy(), new PublicApiCachePolicy()];

        await factory.RunAsync(async services =>
        {
            foreach (var policy in policies)
            {
                var httpContext = new DefaultHttpContext
                {
                    RequestServices = services
                };

                httpContext.Request.Method = HttpMethods.Get;

                var context = new OutputCacheContext
                {
                    HttpContext = httpContext
                };

                await policy.CacheRequestAsync(context, CancellationToken.None);

                Assert.IsFalse(context.AllowLocking, policy.GetType().Name);
            }
        });
    }
}
