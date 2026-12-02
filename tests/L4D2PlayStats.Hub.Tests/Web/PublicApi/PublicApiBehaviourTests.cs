using System.Net;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.PublicApi;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiBehaviourTests
{
    private const string Origin = "https://stats.example.com";

    [TestMethod]
    public async Task AClientPastTheLimitWaitsWithTooManyRequests()
    {
        using var factory = new PublicApiWebFactory(3);
        using var client = factory.Client();

        for (var request = 0; request < 3; request++)
            Assert.AreEqual(HttpStatusCode.OK, (await client.GetAsync("/api/v1/patents")).StatusCode);

        using var limited = await client.GetAsync("/api/v1/periods");
        using var document = await client.GetAsync("/api/v1/openapi.json");
        using var page = await client.GetAsync("/patents");
        using var pluginApi = await client.GetAsync("/api/ranking");

        Assert.AreEqual(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.IsNotNull(limited.Headers.RetryAfter);
        Assert.AreEqual(ProblemContentType, limited.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"status\":429", await limited.Content.ReadAsStringAsync());
        Assert.AreEqual(HttpStatusCode.TooManyRequests, document.StatusCode);
        Assert.AreNotEqual(HttpStatusCode.TooManyRequests, page.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, pluginApi.StatusCode);
    }

    [TestMethod]
    public async Task AnyOriginCanReadThePublicApiButNotTheRestOfTheSite()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);

        using var api = await SendAsync(client, "/api/v1/ranking");
        using var document = await SendAsync(client, "/api/v1/openapi.json");
        using var pluginApi = await SendAsync(client, "/api/ranking");
        using var page = await SendAsync(client, "/players");

        Assert.AreEqual("*", api.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.AreEqual("*", document.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.IsFalse(pluginApi.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.IsFalse(page.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [TestMethod]
    public async Task AnswersAreCachedUntilNewStatisticsArrive()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var signedIn = factory.Client(HubWebFactory.Administrator);

        await StartAsync(factory);

        using var first = await SendAsync(client, "/api/v1/ranking");
        using var second = await SendAsync(client, "/api/v1/ranking");
        using var cors = await SendAsync(client, "/api/v1/ranking");
        using var other = await SendAsync(client, "/api/v1/ranking?pageSize=2");
        using var user = await SendAsync(signedIn, "/api/v1/ranking");

        var credentials = await factory.CreateServerAsync("Second Server");
        using var server = factory.ServerClient(credentials);

        await UploadMatchAsync(server, RecentNight().AddHours(2));

        using var afterUpload = await SendAsync(client, "/api/v1/ranking");
        var before = await first.Content.ReadAsStringAsync();

        Assert.IsNull(first.Headers.Age);
        Assert.IsNotNull(second.Headers.Age);
        Assert.AreEqual("public, max-age=60", first.Headers.CacheControl?.ToString());
        Assert.AreEqual(before, await second.Content.ReadAsStringAsync());
        Assert.AreEqual("*", cors.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.IsNull(other.Headers.Age);
        Assert.IsNotNull(user.Headers.Age);
        Assert.IsNull(afterUpload.Headers.Age);
        Assert.AreNotEqual(before, await afterUpload.Content.ReadAsStringAsync());
    }

    [TestMethod]
    public async Task AnUnknownAddressOfThePublicApiIsAProblemAndNotAPage()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        client.DefaultRequestHeaders.Add("Accept", "text/html");

        var problem = await ProblemAsync(client, "/api/v1/nothing-here", HttpStatusCode.NotFound);
        using var page = await client.GetAsync("/nothing-here");

        Assert.AreEqual("Not Found", problem.GetProperty("title").GetString());
        Assert.AreEqual("text/html", page.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    public async Task ThePublicApiAnswersBeforeTheSetupIsDone()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        Assert.AreEqual(HttpStatusCode.OK, (await client.GetAsync("/api/v1/patents")).StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, (await client.GetAsync("/api/v1/openapi.json")).StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, (await client.GetAsync("/api/docs/")).StatusCode);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Add("Origin", Origin);

        return client.SendAsync(request);
    }
}
