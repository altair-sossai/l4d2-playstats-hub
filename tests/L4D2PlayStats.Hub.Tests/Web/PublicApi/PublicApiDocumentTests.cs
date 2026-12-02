using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Tests.Support;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiDocumentTests
{
    private static readonly string[] Paths =
    [
        "/api/v1/patents", "/api/v1/periods", "/api/v1/players", "/api/v1/players/{communityId}",
        "/api/v1/players/{communityId}/compare/{otherCommunityId}", "/api/v1/ranking",
        "/api/v1/matches", "/api/v1/matches/{id}", "/api/v1/matches/{id}/maps/{fileId}",
        "/api/v1/community/ranking", "/api/v1/community/votes", "/api/v1/championships", "/api/v1/championships/{slug}",
        "/api/v1/championships/{slug}/teams", "/api/v1/championships/{slug}/standings", "/api/v1/championships/{slug}/bracket",
        "/api/v1/championships/{slug}/games", "/api/v1/championships/{slug}/series/{seriesId}", "/api/v1/championships/{slug}/statistics",
        "/api/v1/servers", "/api/v1/servers/{publicId}", "/api/v1/servers/{publicId}/feed",
        "/api/v1/bans", "/api/v1/ban-requests/{id}", "/api/v1/skins", "/api/v1/campaigns", "/api/v1/commands"
    ];

    private static readonly string[] Tags =
    [
        "Ban requests", "Bans", "Campaigns", "Championships", "Commands", "Community", "Matches", "Patents", "Players", "Ranking", "Servers", "Skins"
    ];

    [TestMethod]
    public async Task TheDocumentHasOnlyThePublicApi()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();

        Assert.IsTrue(paths.All(path => path.StartsWith("/api/v1/", StringComparison.Ordinal)), string.Join(", ", paths));

        foreach (var path in Paths)
            CollectionAssert.Contains(paths, path);

        Assert.AreEqual("L4D2 PlayStats Hub API", document.GetProperty("info").GetProperty("title").GetString());
        Assert.Contains("## Conventions", document.GetProperty("info").GetProperty("description").GetString()!);
        Assert.AreEqual("http://localhost", document.GetProperty("servers")[0].GetProperty("url").GetString());
        CollectionAssert.AreEqual(Tags, document.GetProperty("tags").EnumerateArray().Select(tag => tag.GetProperty("name").GetString()).ToList());
        Assert.IsTrue(document.GetProperty("tags").EnumerateArray().All(tag => !string.IsNullOrWhiteSpace(tag.GetProperty("description").GetString())));
    }

    [TestMethod]
    public async Task EveryOperationParameterSchemaAndPropertyIsDescribed()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var problems = new List<string>();

        foreach (var path in document.GetProperty("paths").EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                if (!Described(operation.Value, "summary"))
                    problems.Add($"{operation.Name} {path.Name} has no summary");

                foreach (var parameter in operation.Value.TryGetProperty("parameters", out var parameters) ? parameters.EnumerateArray() : Enumerable.Empty<JsonElement>())
                    if (!Described(parameter, "description"))
                        problems.Add($"{operation.Name} {path.Name} parameter {parameter.GetProperty("name").GetString()} has no description");

                foreach (var response in operation.Value.GetProperty("responses").EnumerateObject())
                    if (!Described(response.Value, "description"))
                        problems.Add($"{operation.Name} {path.Name} response {response.Name} has no description");
            }
        }

        foreach (var schema in document.GetProperty("components").GetProperty("schemas").EnumerateObject())
        {
            if (!Described(schema.Value, "description"))
                problems.Add($"schema {schema.Name} has no description");

            foreach (var property in schema.Value.TryGetProperty("properties", out var properties) ? properties.EnumerateObject() : Enumerable.Empty<JsonProperty>())
                if (!Described(property.Value, "description"))
                    problems.Add($"property {schema.Name}.{property.Name} has no description");
        }

        Assert.IsEmpty(problems, string.Join("\n", problems));
    }

    [TestMethod]
    public async Task EnumsTravelAsNamesAndExplainEachValue()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var schemas = document.GetProperty("components").GetProperty("schemas");
        var property = schemas.GetProperty("PlayerResultProperty");
        var kind = schemas.GetProperty("RankingPeriodKind");

        Assert.AreEqual("string", property.GetProperty("type").GetString());
        CollectionAssert.Contains(property.GetProperty("enum").EnumerateArray().Select(value => value.GetString()).ToList(), "MvpSiDamage");
        Assert.Contains("- `MvpSiDamage`: MVP awards", property.GetProperty("description").GetString()!);
        Assert.Contains("- `AllTime`: Every match ever played on the site.", kind.GetProperty("description").GetString()!);
        Assert.IsTrue(schemas.TryGetProperty("PageResultRankingEntryResult", out _));
    }

    [TestMethod]
    public async Task SchemaIdsAreUniqueAndEveryReferenceResolves()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var ids = document.GetProperty("components").GetProperty("schemas").EnumerateObject().Select(schema => schema.Name).ToList();
        var references = new List<string>();

        CollectReferences(document, references);

        Assert.HasCount(ids.Count, ids.Distinct(StringComparer.OrdinalIgnoreCase).ToList());
        Assert.IsTrue(ids.All(id => id.All(char.IsLetterOrDigit)), string.Join(", ", ids.Where(id => !id.All(char.IsLetterOrDigit))));
        Assert.IsNotEmpty(references);

        foreach (var reference in references.Distinct())
            CollectionAssert.Contains(ids, reference[(reference.LastIndexOf('/') + 1)..], reference);
    }

    [TestMethod]
    public async Task TheReferencePageLoadsTheDocument()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var redirect = await client.GetAsync("/api/docs");
        var page = await client.GetAsync("/api/docs/");
        var html = await page.Content.ReadAsStringAsync();
        var script = await client.GetAsync("/api/docs/scalar.js");

        Assert.AreEqual(HttpStatusCode.Redirect, redirect.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, page.StatusCode);
        Assert.AreEqual("text/html", page.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<title>L4D2 PlayStats Hub API</title>", html);
        Assert.Contains("api/v1/openapi.json", html);
        Assert.DoesNotContain("fonts.scalar.com", html);
        Assert.DoesNotContain("fonts.googleapis.com", html);
        Assert.AreEqual(HttpStatusCode.OK, script.StatusCode);
    }

    private static void CollectReferences(JsonElement element, List<string> references)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CollectReferences(item, references);

            return;
        }

        if (element.ValueKind != JsonValueKind.Object)
            return;

        foreach (var property in element.EnumerateObject())
        {
            if (property.Name == "$ref" && property.Value.ValueKind == JsonValueKind.String)
                references.Add(property.Value.GetString()!);
            else
                CollectReferences(property.Value, references);
        }
    }

    private static bool Described(JsonElement element, string property)
    {
        return element.TryGetProperty(property, out var value) && !string.IsNullOrWhiteSpace(value.GetString());
    }
}
