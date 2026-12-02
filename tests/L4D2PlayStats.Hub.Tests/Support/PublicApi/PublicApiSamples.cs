using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public static class PublicApiSamples
{
    public const string ProblemContentType = "application/problem+json";

    public static async Task StartAsync(HubWebFactory factory)
    {
        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await UploadMatchAsync(server, RecentNight());
    }

    public static async Task UploadMatchAsync(HttpClient server, DateTime when)
    {
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", when, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", when.AddMinutes(15), 2, 600, 500));
    }

    public static DateTime RecentNight()
    {
        var now = DateTime.UtcNow;

        return new DateTime(now.Year, now.Month, Math.Min(now.Day, 20), 12, 0, 0);
    }

    public static async Task<JsonElement> JsonAsync(HttpClient client, string url, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(expected, response.StatusCode, $"{url}: {body}");

        return JsonDocument.Parse(body).RootElement.Clone();
    }

    public static async Task<JsonElement> FreshJsonAsync(HubWebFactory factory, HttpClient client, string url)
    {
        await factory.RunAsync(services =>
        {
            services.GetRequiredService<HubState>().DataChanged();

            return Task.CompletedTask;
        });

        using var response = await client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"{url}: {body}");
        Assert.IsNull(response.Headers.Age, url);

        return JsonDocument.Parse(body).RootElement.Clone();
    }

    public static async Task<JsonElement> ProblemAsync(HttpClient client, string url, HttpStatusCode expected)
    {
        using var response = await client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(expected, response.StatusCode, $"{url}: {body}");
        Assert.AreEqual(ProblemContentType, response.Content.Headers.ContentType?.MediaType, url);

        var problem = JsonDocument.Parse(body).RootElement.Clone();

        Assert.AreEqual((int)expected, problem.GetProperty("status").GetInt32(), url);
        Assert.IsTrue(problem.TryGetProperty("title", out _), url);
        Assert.IsTrue(problem.TryGetProperty("traceId", out _), url);

        return problem;
    }

    public static List<string> Keys(JsonElement element)
    {
        return [.. element.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal)];
    }

    public static List<string> Sorted(params string[] keys)
    {
        return [.. keys.Order(StringComparer.Ordinal)];
    }
}
