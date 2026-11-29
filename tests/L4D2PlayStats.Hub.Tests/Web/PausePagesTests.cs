using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class PausePagesTests
{
    private const string Save = "/admin/pauses";

    [TestMethod]
    [DataRow("/admin/community?tab=pause", SiteAction.CommunityVotes)]
    [DataRow("/admin/skins/settings?tab=pause", SiteAction.SkinPurchases)]
    [DataRow("/admin/skins/settings?tab=pause", SiteAction.SkinEquipment)]
    [DataRow("/admin/forced-names?tab=pause", SiteAction.NameRequests)]
    [DataRow("/admin/bans/requests?tab=pause", SiteAction.BanRequests)]
    [DataRow("/admin/bans/requests?tab=pause", SiteAction.BanVotes)]
    [DataRow("/admin/site-chat?tab=pause", SiteAction.SiteChat)]
    [DataRow("/admin/remote-commands?tab=pause", SiteAction.RemoteCommands)]
    [DataRow("/admin/modules?tab=pause", SiteAction.Everything)]
    public async Task EachPauseIsOnThePageOfItsModule(string page, SiteAction action)
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var open = await administrator.GetStringAsync(page);
        var pane = open[open.IndexOf("id=\"pause-form\"", StringComparison.Ordinal)..];
        var form = pane[..pane.IndexOf("</form>", StringComparison.Ordinal)];

        Assert.Contains($"id=\"pause-{action}-allowed\"", form);
        Assert.AreEqual(1, form.Split("type=\"submit\"").Length - 1);
        Assert.AreEqual(1, open.Split("id=\"pause-form\"").Length - 1);

        var response = await PostAsync(administrator, page, action, false, "Back soon", "2099-01-02T03:04");
        var paused = await administrator.GetStringAsync(page);
        var pause = await factory.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(action));

        Assert.AreEqual(page, response.Headers.Location!.OriginalString);
        Assert.AreEqual("Back soon", pause!.Message);
        Assert.AreEqual(new DateTime(2099, 1, 2, 3, 4, 0, DateTimeKind.Utc), pause.ReopensAtUtc);
        Assert.Contains("value=\"2099-01-02T03:04\"", paused);

        await PostAsync(administrator, page, action, true, "Back soon", "2099-01-02T03:04");

        Assert.IsNull(await factory.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(action)));
    }

    [TestMethod]
    [DataRow("/community", SiteAction.CommunityVotes, "The voting is paused right now.")]
    [DataRow("/community/vote", SiteAction.CommunityVotes, "The voting is paused right now.")]
    [DataRow("/skins", SiteAction.SkinPurchases, "The purchases are paused right now.")]
    [DataRow("/skins", SiteAction.SkinEquipment, "Changing skins is paused right now.")]
    [DataRow("/name-requests", SiteAction.NameRequests, "The name requests are paused right now.")]
    [DataRow("/bans/requests", SiteAction.BanRequests, "The requests for a ban are paused right now.")]
    [DataRow("/bans/requests", SiteAction.BanVotes, "The votes on bans are paused right now.")]
    [DataRow("/commands", SiteAction.Everything, "The site is read only right now.")]
    public async Task ThePlayersReadThePauseAndItsMessage(string page, SiteAction action, string text)
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var player = factory.Client(HubWebFactory.Player);

        Assert.DoesNotContain("data-paused", await player.GetStringAsync(page));

        await PostAsync(administrator, "/admin/modules", action, false, "Back after the cup", null);

        var html = await player.GetStringAsync(page);

        Assert.Contains($"data-paused=\"{action}\"", html);
        Assert.Contains(text, html);
        Assert.Contains("Back after the cup", html);
    }

    [TestMethod]
    public async Task ThePauseReachesTheCachedPagesOfTheVisitorsAtOnce()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        Assert.Contains("Vote now", await visitor.GetStringAsync("/community"));

        await PostAsync(administrator, "/admin/community", SiteAction.CommunityVotes, false, null, null);

        var paused = await visitor.GetStringAsync("/community");

        Assert.DoesNotContain("Vote now", paused);
        Assert.DoesNotContain("Vote now", await visitor.GetStringAsync("/community/votes"));
        Assert.Contains("data-paused=\"CommunityVotes\"", paused);

        await PostAsync(administrator, "/admin/community", SiteAction.CommunityVotes, true, null, null);

        Assert.Contains("Vote now", await visitor.GetStringAsync("/community"));
    }

    [TestMethod]
    public async Task ADateInThePastAndAnUnknownActionAreRefused()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await PostAsync(administrator, "/admin/community", SiteAction.CommunityVotes, false, null, "2001-01-01T00:00");
        Assert.Contains("Choose a date in the future for the reopening, or leave it empty.", await administrator.GetStringAsync("/admin/community"));
        Assert.IsNull(await factory.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(SiteAction.CommunityVotes)));

        await PostAsync(administrator, "/admin/community", (SiteAction)99, false, null, null);
        Assert.Contains("alert-danger", await administrator.GetStringAsync("/admin/community"));
    }

    [TestMethod]
    public async Task OneFormSavesAllThePausesOfThePageOrNone()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        Dictionary<string, string> Fields(string reopensAt)
        {
            return new Dictionary<string, string>
            {
                ["Pauses[0].Action"] = nameof(SiteAction.BanRequests), ["Pauses[0].Allowed"] = "false", ["Pauses[0].Message"] = "Too many requests",
                ["Pauses[1].Action"] = nameof(SiteAction.BanVotes), ["Pauses[1].Allowed"] = "false", ["Pauses[1].ReopensAt"] = reopensAt,
                ["returnUrl"] = "/admin/bans/requests?tab=pause"
            };
        }

        await HubWebFactory.PostFormAsync(administrator, "/admin/bans", Save, Fields("2001-01-01T00:00"));

        Assert.IsNull(await OwnAsync(factory, SiteAction.BanRequests));
        Assert.IsNull(await OwnAsync(factory, SiteAction.BanVotes));

        await HubWebFactory.PostFormAsync(administrator, "/admin/bans", Save, Fields("2099-01-01T00:00"));

        Assert.AreEqual("Too many requests", (await OwnAsync(factory, SiteAction.BanRequests))!.Message);
        Assert.IsNotNull(await OwnAsync(factory, SiteAction.BanVotes));
        Assert.IsNull(await OwnAsync(factory, SiteAction.CommunityVotes));
    }

    [TestMethod]
    public async Task OnlyAnAdministratorPauses()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);

        var response = await player.PostAsync(Save, new FormUrlEncodedContent(new Dictionary<string, string> { ["Pauses[0].Action"] = nameof(SiteAction.Everything), ["Pauses[0].Allowed"] = "false" }));

        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.IsNull(await factory.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(SiteAction.Everything)));
    }

    [TestMethod]
    public async Task ThePausedRemoteCommandsAreNotQueued()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var credentials = await factory.CreateServerAsync();

        await PostAsync(administrator, "/admin/remote-commands", SiteAction.RemoteCommands, false, null, null);
        await HubWebFactory.PostFormAsync(administrator, "/admin/remote-commands", "/admin/remote-commands", new Dictionary<string, string> { ["serverId"] = credentials.Server.Id.ToString(), ["command"] = "!forcestart" });

        var page = await administrator.GetStringAsync("/admin/remote-commands");

        Assert.Contains("Sending commands is paused right now.", page);
        Assert.Contains("No command was sent yet.", page);
    }

    [TestMethod]
    [DataRow("/name-requests", BanScopes.NameRequests, "You cannot ask for a new name.")]
    [DataRow("/skins", BanScopes.SkinPurchases, "You can no longer buy skins.")]
    public async Task ABannedPlayerReadsWhyOnThePage(string page, BanScopes scope, string text)
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);

        await factory.RunAsync(services => services.BanAsync(HubWebFactory.Player, scope, "Abuse of it"));

        var html = await player.GetStringAsync(page);

        Assert.Contains($"data-banned-from=\"{scope}\"", html);
        Assert.Contains(text, html);
        Assert.Contains("Abuse of it", html);
        Assert.Contains("You have active bans", await player.GetStringAsync("/bans"));
    }

    private static Task<ActionPause?> OwnAsync(HubWebFactory factory, SiteAction action)
    {
        return factory.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(action));
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string page, SiteAction action, bool allowed, string? message, string? reopensAt)
    {
        return HubWebFactory.PostFormAsync(client, page, Save, new Dictionary<string, string> { ["Pauses[0].Action"] = action.ToString(), ["Pauses[0].Allowed"] = allowed ? "true" : "false", ["Pauses[0].Message"] = message ?? string.Empty, ["Pauses[0].ReopensAt"] = reopensAt ?? string.Empty, ["returnUrl"] = page });
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, SiteChat = true, RemoteCommands = true, SkinShop = true, CommunityRanking = true, Championships = true, Bans = true, BanRequests = true });

        return factory;
    }
}
