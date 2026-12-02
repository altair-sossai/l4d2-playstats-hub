using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class GameServerDescriptionPageTests
{
    private const string Description = "For those who play seriously.";

    [TestMethod]
    public async Task TheAdministratorSavesTrimsAndClearsTheDescriptionOnTheServerPage()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form("  " + Description + "  "));
        var afterSave = await Find(factory, credentials.Server.Id);
        var page = await administrator.GetStringAsync(serverPage);

        await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form("   "));

        var afterClear = await Find(factory, credentials.Server.Id);

        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.AreEqual(Description, afterSave);
        Assert.Contains($">{Description}</textarea>", page);
        Assert.Contains($"maxlength=\"{CoreConsts.GameServerDescriptionMaxLength}\"", page);
        Assert.IsNull(afterClear);
    }

    [TestMethod]
    public async Task TheAdministratorGivesTheDescriptionWhenAddingAServer()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/admin/servers", "/admin/servers", new Dictionary<string, string> { ["Name"] = "My Server", ["Description"] = " Casual, relaxed " });

        var servers = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().ListAsync());

        Assert.AreEqual("Casual, relaxed", servers[0].Description);
    }

    [TestMethod]
    public async Task ADescriptionLongerThanTheLimitIsRefused()
    {
        using var factory = new LiveWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, Description));

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var refused = await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form(new string('a', CoreConsts.GameServerDescriptionMaxLength + 1)));
        var page = await administrator.GetStringAsync(refused.Headers.Location!.OriginalString);
        var kept = await Find(factory, credentials.Server.Id);

        await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form(new string('a', CoreConsts.GameServerDescriptionMaxLength)));

        var longest = await Find(factory, credentials.Server.Id);

        Assert.Contains(WebConsts.ServerDescriptionTooLongMessage, page);
        Assert.AreEqual(Description, kept);
        Assert.AreEqual(CoreConsts.GameServerDescriptionMaxLength, longest!.Length);
    }

    [TestMethod]
    public async Task TheServersPageAndTheLiveHeaderShowTheDescriptionAsPlainText()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.CreateServerAsync("Second");
        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, "<b>Casual</b> & relaxed"));

        var cards = await client.GetStringAsync("/servers?cards=true");
        var page = await client.GetStringAsync("/servers");
        var header = await client.GetStringAsync("/servers/test-server/header");
        var other = await client.GetStringAsync("/servers/second/header");

        foreach (var html in new[] { cards, page, header })
        {
            Assert.Contains("<div class=\"server-description\">&lt;b&gt;Casual&lt;/b&gt; &amp; relaxed</div>", html);
            Assert.DoesNotContain("<b>Casual</b>", html);
        }

        Assert.AreEqual(1, cards.Split("class=\"server-description\"").Length - 1);
        Assert.DoesNotContain("server-description", other);
    }

    [TestMethod]
    public async Task ThePublicServerListHasTheDescription()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.CreateServerAsync("Second");
        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetDescriptionAsync(credentials.Server.Id, Description));

        var servers = await client.GetFromJsonAsync<JsonElement>("/api/servers");
        var gameInfo = await client.GetFromJsonAsync<JsonElement>("/api/servers/test-server/game-info");
        var described = servers.EnumerateArray().Single(server => server.GetProperty("publicId").GetString() == "test-server");
        var plain = servers.EnumerateArray().Single(server => server.GetProperty("publicId").GetString() == "second");

        Assert.AreEqual(Description, described.GetProperty("description").GetString());
        Assert.AreEqual("Test Server", described.GetProperty("name").GetString());
        Assert.AreEqual(Description, gameInfo.GetProperty("server").GetProperty("description").GetString());
        Assert.IsFalse(plain.TryGetProperty("description", out _));
    }

    private static Dictionary<string, string> Form(string description)
    {
        return new Dictionary<string, string>
        {
            ["Name"] = "Test Server",
            ["Address"] = "",
            ["AlternativeAddress"] = "",
            ["Description"] = description,
            ["Enabled"] = "true"
        };
    }

    private static Task<string?> Find(HubWebFactory factory, int id)
    {
        return factory.RunAsync(async services => (await services.GetRequiredService<IGameServerService>().FindAsync(id))?.Description);
    }
}
