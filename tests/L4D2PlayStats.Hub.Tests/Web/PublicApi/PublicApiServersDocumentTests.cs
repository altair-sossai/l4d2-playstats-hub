using System.Text.Json;
using L4D2PlayStats.Hub.Tests.Support;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiServersDocumentTests
{
    private static readonly string[] Paths =
    [
        "/api/v1/servers", "/api/v1/servers/{publicId}", "/api/v1/servers/{publicId}/feed", "/api/v1/bans",
        "/api/v1/ban-requests/{id}", "/api/v1/skins", "/api/v1/campaigns", "/api/v1/commands"
    ];

    private static readonly string[] Tags = ["Ban requests", "Bans", "Campaigns", "Commands", "Servers", "Skins"];

    [TestMethod]
    public async Task TheServersBansSkinsCampaignsAndCommandsAreDocumented()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var document = await JsonAsync(client, "/api/v1/openapi.json");
        var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();
        var tags = document.GetProperty("tags").EnumerateArray().Select(tag => tag.GetProperty("name").GetString()).ToList();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        foreach (var path in Paths)
            CollectionAssert.Contains(paths, path);

        CollectionAssert.IsSubsetOf(Tags, tags);
        CollectionAssert.AreEqual(tags.Order(StringComparer.Ordinal).ToList(), tags);
        Assert.Contains("- `Skeet`: A survivor killed a pouncing hunter", Description(schemas, "GameEventType"));
        Assert.Contains("- `Administrator`: Added by an administrator", Description(schemas, "BanOrigin"));
        Assert.Contains("- `Online`: The game server is sending its data to the site.", Description(schemas, "GameServerConnectionState"));
        Assert.Contains("- `RifleAk47`: AK-47.", Description(schemas, "Weapon"));
        Assert.IsFalse(schemas.TryGetProperty("GameServer", out _));
        Assert.IsFalse(schemas.TryGetProperty("Ban", out _));
        Assert.IsFalse(schemas.TryGetProperty("BanReport", out _));
    }

    private static string Description(JsonElement schemas, string name)
    {
        return schemas.GetProperty(name).GetProperty("description").GetString()!;
    }
}
