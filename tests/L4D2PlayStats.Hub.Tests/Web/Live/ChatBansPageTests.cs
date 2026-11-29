using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class ChatBansPageTests
{
    private const long Alice = 76561198000000001;
    private const string Page = "/admin/site-chat";
    private const string Api = "/api/chat-bans";

    [TestMethod]
    public async Task AnAdministratorSetsTheLimitsOfTheSiteMessages()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var response = await HubWebFactory.PostFormAsync(client, Page, "/admin/site-chat/limits", new Dictionary<string, string>
        {
            ["GlobalCooldownInSeconds"] = "5",
            ["UserCooldownInSeconds"] = "-3",
            ["MaxMessageLength"] = "999"
        });

        var page = await client.GetStringAsync(Page);
        var limits = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<SiteChatSettings>());

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.AreEqual(5, limits.GlobalCooldownInSeconds);
        Assert.AreEqual(0, limits.UserCooldownInSeconds);
        Assert.AreEqual(200, limits.MaxMessageLength);
        Assert.Contains("name=\"GlobalCooldownInSeconds\" type=\"number\" min=\"0\" max=\"3600\" value=\"5\"", page);
    }

    [TestMethod]
    public async Task OnlyAnAdministratorSetsTheLimitsOfTheSiteMessages()
    {
        using var factory = new LiveWebFactory();
        using var player = factory.Client(HubWebFactory.Player);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var response = await player.PostAsync("/admin/site-chat/limits", new FormUrlEncodedContent(new Dictionary<string, string> { ["GlobalCooldownInSeconds"] = "0" }));
        var limits = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<SiteChatSettings>());

        Assert.AreNotEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual(15, limits.GlobalCooldownInSeconds);
    }

    [TestMethod]
    public async Task ThePageListsWhoWroteRecentlyAndLeadsToTheBans()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice, "AliceTheChatter"), "buy my skins"));
        factory.Clock.Advance(TimeSpan.FromMinutes(1));
        await factory.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice + 1, "BobTheChatter"), "hello"));
        await factory.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, "Flooding the chat", "AliceTheChatter"));

        var page = System.Net.WebUtility.HtmlDecode(await client.GetStringAsync(Page));

        Assert.Contains("buy my skins", page);
        Assert.Contains("BobTheChatter", page);
        Assert.Contains($"/admin/bans?add={Alice + 1}&blocks=SiteChat", page);
        Assert.DoesNotContain($"/admin/bans?add={Alice}&blocks=SiteChat", page);
        Assert.Contains("players banned from the chat", page);
        Assert.Contains("id=\"pause-SiteChat\"", page);
    }

    [TestMethod]
    public async Task TheOldAddressesLeadToTheBansOfTheChat()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        foreach (var old in new[] { "/admin/chat-bans", "/chat-bans" })
        {
            var response = await client.GetAsync(old);

            Assert.AreEqual(HttpStatusCode.MovedPermanently, response.StatusCode);
            Assert.AreEqual("/admin/bans?blocks=SiteChat", response.Headers.Location?.OriginalString);
        }
    }

    [TestMethod]
    public async Task TheBansOfTheChatAreOnTheBansPageEvenWithTheBansModuleOff()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();
        await factory.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, "Flooding the chat", "AliceTheSpammer"));

        var page = await client.GetStringAsync("/admin/bans?blocks=SiteChat");

        Assert.Contains("AliceTheSpammer", page);
        Assert.Contains("Flooding the chat", page);
        Assert.Contains("id=\"ban-add-SiteChat\"", page);
        Assert.DoesNotContain("id=\"ban-add-Servers\"", page);
        Assert.DoesNotContain("ban-import-modal", page);
    }

    [TestMethod]
    public async Task ABanAcceptsAnyWayOfWritingTheSteamId()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var byUrl = await LiveWebFactory.SendJsonAsync(client, Page, HttpMethod.Post, Api, """{"communityId":"https://steamcommunity.com/profiles/76561198000000001/","name":"Alice","reason":"Spam"}""");
        var bySteamId = await LiveWebFactory.SendJsonAsync(client, Page, HttpMethod.Post, Api, """{"communityId":"STEAM_1:0:19867137","name":"Bob"}""");
        var update = await LiveWebFactory.SendJsonAsync(client, Page, HttpMethod.Post, Api, """{"communityId":"[U:1:39734273]","reason":"Insults"}""");
        var invalid = await LiveWebFactory.SendJsonAsync(client, Page, HttpMethod.Post, Api, """{"communityId":"alice"}""");
        var empty = await LiveWebFactory.SendJsonAsync(client, Page, HttpMethod.Post, Api, """{"communityId":" "}""");

        var created = await byUrl.Content.ReadFromJsonAsync<JsonElement>();
        var error = await invalid.Content.ReadFromJsonAsync<JsonElement>();
        var list = await client.GetFromJsonAsync<JsonElement>(Api);
        var alice = await factory.RunAsync(services => services.BanOfAsync(Alice, BanScopes.SiteChat));

        Assert.AreEqual(HttpStatusCode.OK, byUrl.StatusCode);
        Assert.AreEqual("76561198000000001", created.GetProperty("communityId").GetString());
        Assert.AreEqual("/avatar/76561198000000001", created.GetProperty("avatarUrl").GetString());
        Assert.AreEqual(HttpStatusCode.OK, bySteamId.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, update.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.AreEqual("The Steam ID is invalid.", error.GetProperty("errorMessage").GetString());
        Assert.AreEqual(HttpStatusCode.BadRequest, empty.StatusCode);
        Assert.AreEqual(2, list.GetArrayLength());
        Assert.AreEqual("Alice", alice!.Name);
        Assert.AreEqual("Insults", alice.Reason);
        Assert.IsNotNull(alice.UpdatedAtUtc);
    }

    [TestMethod]
    public async Task TheRecentSendersSayWhoIsAlreadyBanned()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice, "AliceTheChatter"), "buy my skins"));
        factory.Clock.Advance(TimeSpan.FromMinutes(1));
        await factory.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice + 1, "BobTheChatter"), "hello"));
        await factory.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, null, "AliceTheChatter", HubWebFactory.Administrator, "TheAdmin"));

        var senders = await client.GetFromJsonAsync<JsonElement>($"{Api}/recent-senders");

        Assert.AreEqual(2, senders.GetArrayLength());
        Assert.AreEqual("BobTheChatter", senders[0].GetProperty("name").GetString());
        Assert.IsFalse(senders[0].GetProperty("alreadyBanned").GetBoolean());
        Assert.AreEqual("AliceTheChatter", senders[1].GetProperty("name").GetString());
        Assert.AreEqual("buy my skins", senders[1].GetProperty("message").GetString());
        Assert.AreEqual("76561198000000001", senders[1].GetProperty("communityId").GetString());
        Assert.AreEqual("/avatar/76561198000000001", senders[1].GetProperty("avatarUrl").GetString());
        Assert.IsTrue(senders[1].GetProperty("alreadyBanned").GetBoolean());
    }

    [TestMethod]
    public async Task OnlyAnAdministratorWithTheTokenOfThePageChangesTheBans()
    {
        using var factory = new LiveWebFactory();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.EnableAsync();

        var command = """{"communityId":"76561198000000001","name":"Alice"}""";

        var withoutToken = await administrator.PostAsync(Api, LiveWebFactory.Json(command));
        var asPlayer = await player.PostAsync(Api, LiveWebFactory.Json(command));
        var listAsPlayer = await player.GetAsync(Api);
        var pageAsPlayer = await player.GetAsync(Page);
        var asVisitor = await visitor.GetAsync($"{Api}/recent-senders");
        var bans = await factory.RunAsync(services => services.BanOfAsync(Alice, BanScopes.SiteChat));

        await factory.EnableAsync(true, false);

        var moduleOff = await administrator.GetAsync(Api);

        Assert.AreEqual(HttpStatusCode.BadRequest, withoutToken.StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, asPlayer.StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, listAsPlayer.StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, pageAsPlayer.StatusCode);
        Assert.IsFalse(asVisitor.IsSuccessStatusCode);
        Assert.IsNull(bans);
        Assert.AreEqual(HttpStatusCode.NotFound, moduleOff.StatusCode);
    }
}
