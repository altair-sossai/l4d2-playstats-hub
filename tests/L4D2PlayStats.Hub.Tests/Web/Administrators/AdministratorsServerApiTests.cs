using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;

namespace L4D2PlayStats.Hub.Tests.Web.Administrators;

[TestClass]
public class AdministratorsServerApiTests
{
    private const long Alice = 76561198000000001;
    private const long Bob = 76561198000000002;

    [TestMethod]
    public async Task TheServersGetOnlyTheAdministratorsOfTheGameServers()
    {
        using var factory = await CreateAsync(true);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await SaveAsync(administrator, Alice, "Alice", false, ["z"], 99);
        await SaveAsync(administrator, Bob, "Bob", true, null, 0);

        var first = await JsonAsync(await server.GetAsync("/api/server-administrators"));
        var again = await JsonAsync(await server.GetAsync("/api/server-administrators"));

        await SaveAsync(administrator, Alice, "Alice", false, ["c", "d"], 10);

        var changed = await JsonAsync(await server.GetAsync("/api/server-administrators"));
        var item = first.GetProperty("administrators").EnumerateArray().Single();

        Assert.AreEqual(Alice.ToString(), item.GetProperty("communityId").GetString());
        Assert.AreEqual("STEAM_1:1:19867136", item.GetProperty("steamId").GetString());
        Assert.AreEqual("Alice", item.GetProperty("name").GetString());
        Assert.AreEqual("z", item.GetProperty("flags").GetString());
        Assert.AreEqual(99, item.GetProperty("immunity").GetInt32());
        Assert.AreEqual(first.GetProperty("version").GetString(), again.GetProperty("version").GetString());
        Assert.AreNotEqual(first.GetProperty("version").GetString(), changed.GetProperty("version").GetString());
        Assert.AreEqual("cd", changed.GetProperty("administrators")[0].GetProperty("flags").GetString());
    }

    [TestMethod]
    public async Task AChangeOnTheSiteSendsTheSyncCommandToTheServers()
    {
        using var factory = await CreateAsync(true);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await SaveAsync(administrator, Alice, null, false, ["z"], 0);

        var command = await JsonAsync(await server.GetAsync("/api/game-info/server-command/dequeue"));

        Assert.AreEqual("sm_playstats_admins_sync", command.GetProperty("fullCommand").GetString());
    }

    [TestMethod]
    public async Task TheListNeedsTheModuleAndTheTokenOfAGameServer()
    {
        using var factory = await CreateAsync(false);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);
        using var anonymous = factory.Client();

        var disabled = await server.GetAsync("/api/server-administrators");

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, ServerAdministrators = true });

        var withoutToken = await anonymous.GetAsync("/api/server-administrators");
        var enabled = await server.GetAsync("/api/server-administrators");

        Assert.AreEqual(HttpStatusCode.NotFound, disabled.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutToken.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, enabled.StatusCode);
    }

    private static Task<HttpResponseMessage> SaveAsync(HttpClient client, long communityId, string? name, bool site, string[]? flags, int immunity)
    {
        var fields = new List<KeyValuePair<string, string>>
        {
            new("communityId", communityId.ToString()),
            new("name", name ?? string.Empty),
            new("siteAccess", site ? "true" : "false"),
            new("serverAccess", flags == null ? "false" : "true"),
            new("immunity", immunity.ToString())
        };

        fields.AddRange((flags ?? []).Select(flag => new KeyValuePair<string, string>("flags", flag)));

        return HubWebFactory.PostFormAsync(client, "/admin/administrators", "/admin/administrators", fields);
    }

    private static async Task<HubWebFactory> CreateAsync(bool enabled)
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, ServerAdministrators = enabled });

        return factory;
    }

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        Assert.IsTrue(response.IsSuccessStatusCode, $"{response.RequestMessage?.RequestUri} answered {response.StatusCode}");

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
    }
}
