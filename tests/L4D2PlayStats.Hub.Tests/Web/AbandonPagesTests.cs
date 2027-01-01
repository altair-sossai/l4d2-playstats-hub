using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class AbandonPagesTests
{
    private const string Api = "/api/abandons";
    private const string SettingsApi = "/api/abandons/settings";
    private const string AdminPage = "/admin/abandons";
    private const string SettingsPage = "/admin/abandons?tab=settings";

    [TestMethod]
    public async Task TheGameServerReadsTheTimesAndSendsAnAbandonThatBansThePlayer()
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());

        var settings = await gameServer.GetFromJsonAsync<JsonElement>(SettingsApi);

        Assert.IsTrue(settings.GetProperty("applies").GetBoolean());
        Assert.AreEqual(5, settings.GetProperty("minutesToReturn").GetInt32());
        Assert.AreEqual(10, settings.GetProperty("minutesToReturnAfterConnectionLoss").GetInt32());
        Assert.AreEqual(60, settings.GetProperty("endMatchPercentage").GetInt32());

        var answer = await SendAsync(gameServer);

        Assert.AreEqual("Applied", answer.GetProperty("outcome").GetString());
        Assert.AreEqual(1, answer.GetProperty("step").GetInt32());
        Assert.AreEqual(150, answer.GetProperty("points").GetInt32());
        Assert.AreEqual(48, answer.GetProperty("banInHours").GetInt32());

        var ban = await gameServer.GetStringAsync($"/api/bans/{HubWebFactory.Player}");

        Assert.Contains("true", ban);
        Assert.AreEqual("Repeated", (await SendAsync(gameServer)).GetProperty("outcome").GetString());
        Assert.HasCount(1, await BansAsync(factory));
    }

    [TestMethod]
    public async Task TheAbandonsStartOnlyRecording()
    {
        using var factory = await FactoryAsync(null);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());

        var settings = await gameServer.GetFromJsonAsync<JsonElement>(SettingsApi);
        var answer = await SendAsync(gameServer);

        Assert.IsFalse(settings.GetProperty("applies").GetBoolean());
        Assert.AreEqual("Recorded", answer.GetProperty("outcome").GetString());
        Assert.IsEmpty(await BansAsync(factory));
    }

    [TestMethod]
    public async Task OnlyAGameServerWithTheModuleOnCanSendAnAbandon()
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());
        using var administrator = factory.Client(HubWebFactory.Administrator);

        Assert.AreEqual(HttpStatusCode.Unauthorized, (await administrator.PostAsJsonAsync(Api, Report())).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await gameServer.PostAsJsonAsync(Api, new { communityId = "BOT", kind = "Quit" })).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString() })).StatusCode);

        await factory.SaveAsync(new ModuleSettings { Abandons = false });

        Assert.AreEqual(HttpStatusCode.NotFound, (await gameServer.GetAsync(SettingsApi)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await gameServer.PostAsJsonAsync(Api, Report())).StatusCode);
        Assert.IsEmpty(await BansAsync(factory));
    }

    [TestMethod]
    [DataRow(false, true)]
    [DataRow(true, false)]
    public async Task TheAbandonsNeedTheBansAndTheRanking(bool bans, bool ranking)
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());

        await factory.SaveAsync(new ModuleSettings { Abandons = true, Bans = bans, Ranking = ranking });

        Assert.AreEqual(HttpStatusCode.NotFound, (await gameServer.GetAsync(SettingsApi)).StatusCode);
    }

    [TestMethod]
    public async Task AnAdministratorSeesAnAbandonAndUndoesIt()
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await SendAsync(gameServer);

        var abandon = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Abandon>().AsNoTracking().SingleAsync());
        var page = WebUtility.HtmlDecode(await administrator.GetStringAsync(AdminPage));

        Assert.Contains("Lost the connection", page);
        Assert.Contains("-150 XP · 2 days", page);
        Assert.DoesNotContain("only being recorded", page);
        Assert.Contains("Automatic rule", await administrator.GetStringAsync("/admin/bans"));

        var answer = await HubWebFactory.PostFormAsync(administrator, AdminPage, $"{AdminPage}/{abandon.Id}/undo", [new("reason", "Server problem"), new("returnUrl", AdminPage)]);

        Assert.AreEqual(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.IsNotNull((await BansAsync(factory)).Single().LiftedAtUtc);
        Assert.Contains("Server problem", await administrator.GetStringAsync(AdminPage));
    }

    [TestMethod]
    public async Task TheRuleIsConfiguredOnItsPage()
    {
        using var factory = await FactoryAsync(null);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        Assert.Contains("only being recorded", await administrator.GetStringAsync(AdminPage));

        await HubWebFactory.PostFormAsync(administrator, SettingsPage, $"{AdminPage}/settings",
        [
            new("Mode", "Apply"),
            new("MinutesToReturn", "7"),
            new("MinutesToReturnAfterConnectionLoss", "3"),
            new("FirstPoints", "100"),
            new("FirstBanInHours", "12"),
            new("DaysToForget", "45"),
            new("EndMatchPercentage", "75")
        ]);

        var saved = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<AbandonSettings>());

        Assert.AreEqual(PenaltyMode.Apply, saved.Mode);
        Assert.AreEqual(7, saved.MinutesToReturn);
        Assert.AreEqual(7, saved.MinutesToReturnAfterConnectionLoss);
        Assert.AreEqual(100, saved.FirstPoints);
        Assert.AreEqual(12, saved.FirstBanInHours);
        Assert.AreEqual(45, saved.DaysToForget);
        Assert.AreEqual(75, saved.EndMatchPercentage);
    }

    private static async Task<HubWebFactory> FactoryAsync(PenaltyMode? mode)
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Abandons = true, Bans = true });

        if (mode != null)
            await factory.SaveAsync(new AbandonSettings { Mode = mode.Value });

        return factory;
    }

    private static async Task<JsonElement> SendAsync(HttpClient gameServer)
    {
        var answer = await gameServer.PostAsJsonAsync(Api, Report());

        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);

        return await answer.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static object Report()
    {
        return new
        {
            communityId = HubWebFactory.Player.ToString(),
            name = "Player One",
            map = "c2m2_fairgrounds",
            kind = "ConnectionLost",
            secondsAgo = 600
        };
    }

    private static Task<List<Ban>> BansAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Ban>().AsNoTracking().ToListAsync());
    }
}
