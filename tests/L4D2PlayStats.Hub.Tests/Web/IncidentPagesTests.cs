using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class IncidentPagesTests
{
    private const string Api = "/api/incidents";
    private const string SettingsApi = "/api/incidents/settings";
    private const string AdminPage = "/admin/incidents";

    // As the plugin writes it
    private const string Details = """
        {
            "secondsOfRound": 125, "secondHalf": true, "progress": 62, "x": 10, "y": -20, "z": 30, "health": 88, "temporaryHealth": 3, "down": false,
            "cause": "Fall", "source": "trigger_hurt", "damage": 32, "blockedHits": 4, "jumped": true, "secondsInTheAir": 1.4, "fallHeight": 900,
            "hits": [{ "seconds": -12.5, "communityId": "76561198000000888", "name": "Teammate", "weapon": "smg_silenced", "damage": 32, "health": 250, "down": true, "distance": 140 }],
            "contacts": [{ "seconds": -3.2, "action": "Grab", "what": "Jockey", "name": "Infected Player", "damage": 0, "teammate": false }],
            "path": [{ "seconds": -0.5, "x": 10, "y": -20, "z": 130, "health": 91, "onGround": false }],
            "players": [{ "communityId": "76561198000000888", "name": "Teammate", "team": 2, "state": "Down", "health": 250, "distance": 140 }, { "name": "Infected Player", "team": 3, "infected": "Jockey", "state": "Standing", "health": 325, "distance": 90 }],
            "chat": [{ "seconds": 6.1, "name": "Teammate", "teamOnly": true, "text": "why <b>that</b>?" }]
        }
        """;

    [TestMethod]
    public async Task TheGameServerReadsTheLimitsAndSendsAnIncident()
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());

        var settings = await gameServer.GetFromJsonAsync<JsonElement>(SettingsApi);

        Assert.AreEqual(20, settings.GetProperty("damageToWarn").GetInt32());
        Assert.AreEqual(30, settings.GetProperty("damageToStop").GetInt32());
        Assert.IsTrue(settings.GetProperty("deaths").GetBoolean());

        var answer = await SendAsync(gameServer, "TeamDamage");

        Assert.AreEqual("Applied", answer.GetProperty("outcome").GetString());
        Assert.HasCount(1, await BansAsync(factory));
        Assert.AreEqual("Repeated", (await SendAsync(gameServer, "TeamDamage")).GetProperty("outcome").GetString());
        Assert.AreEqual("Recorded", (await SendAsync(gameServer, "Death")).GetProperty("outcome").GetString());
        Assert.HasCount(1, await BansAsync(factory));
    }

    [TestMethod]
    public async Task OnlyAGameServerWithTheModuleOnCanSendAnIncident()
    {
        using var factory = await FactoryAsync(PenaltyMode.Apply);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());
        using var administrator = factory.Client(HubWebFactory.Administrator);

        Assert.AreEqual(HttpStatusCode.Unauthorized, (await administrator.PostAsJsonAsync(Api, Report("Death"))).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await gameServer.PostAsJsonAsync(Api, new { communityId = "BOT", kind = "Death", details = new { } })).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), details = new { } })).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), kind = "Death" })).StatusCode);

        await factory.SaveAsync(new ModuleSettings { Incidents = true, Bans = false });

        Assert.AreEqual(HttpStatusCode.NotFound, (await gameServer.GetAsync(SettingsApi)).StatusCode);

        await factory.SaveAsync(new ModuleSettings { Incidents = false });

        Assert.AreEqual(HttpStatusCode.NotFound, (await gameServer.PostAsJsonAsync(Api, Report("Death"))).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync(AdminPage)).StatusCode);
    }

    [TestMethod]
    public async Task AnAdministratorSeesEverythingAboutADeathAndPunishesIt()
    {
        using var factory = await FactoryAsync(PenaltyMode.RecordOnly);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var answer = await SendAsync(gameServer, "Death");
        var url = $"{AdminPage}/{answer.GetProperty("id").GetInt32()}";

        Assert.Contains(url, await administrator.GetStringAsync($"{AdminPage}?tab=deaths"));

        var page = WebUtility.HtmlDecode(await administrator.GetStringAsync(url));

        Assert.Contains("Died alone", page);
        Assert.Contains("Jumped to the fall", page);
        Assert.Contains("Grabbed by Infected Player (Jockey)", page);
        Assert.Contains("Fell 900 units in 1.4 s", page);
        Assert.Contains("setpos 10 -20 30", page);
        Assert.Contains("62% of the map", page);
        Assert.Contains("2:05 after it started", page);
        Assert.Contains("why &lt;b&gt;that", await administrator.GetStringAsync(url));

        var punished = await HubWebFactory.PostFormAsync(administrator, url, $"{url}/punish", []);

        Assert.AreEqual(HttpStatusCode.Redirect, punished.StatusCode);
        Assert.HasCount(1, await BansAsync(factory));
        Assert.Contains("-150 XP · 2 days", WebUtility.HtmlDecode(await administrator.GetStringAsync(url)));

        await HubWebFactory.PostFormAsync(administrator, url, $"{url}/undo", [new("reason", "Saw the clip")]);

        var bans = await BansAsync(factory);

        Assert.IsNotNull(bans.Single().LiftedAtUtc);
        Assert.Contains("Saw the clip", await administrator.GetStringAsync(url));
    }

    [TestMethod]
    public async Task ThePageOfAFriendlyFireShowsWhoWasHit()
    {
        using var factory = await FactoryAsync(PenaltyMode.RecordOnly);
        using var gameServer = factory.ServerClient(await factory.CreateServerAsync());
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var answer = await SendAsync(gameServer, "TeamDamage");
        var list = WebUtility.HtmlDecode(await administrator.GetStringAsync(AdminPage));
        var page = WebUtility.HtmlDecode(await administrator.GetStringAsync($"{AdminPage}/{answer.GetProperty("id").GetInt32()}"));

        Assert.Contains("only being recorded", list);
        Assert.Contains("Teammate 32", list);
        Assert.Contains("32 of damage on Teammate, who had 250 of health, with smg_silenced, from 140 units (already down)", page);
        Assert.Contains("the player hit the team 4 more times", page);
    }

    [TestMethod]
    public async Task OnlyTheAdministrationSeesTheClipOfAnIncident()
    {
        using var factory = await FactoryAsync(PenaltyMode.RecordOnly);
        var credentials = await factory.CreateServerAsync();
        using var gameServer = factory.ServerClient(credentials);
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var player = factory.Client(HubWebFactory.Player);

        await factory.RunAsync(async services =>
        {
            await services.OnAirAsync(credentials.Server, DateTime.UtcNow, 300);

            return true;
        });

        var answer = await SendAsync(gameServer, "Death");
        var clip = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Clip>().AsNoTracking().SingleAsync());

        Assert.AreEqual(clip.Id, answer.GetProperty("clipId").GetInt32());
        Assert.AreEqual(HttpStatusCode.OK, (await administrator.GetAsync($"/clips/{clip.Id}")).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await player.GetAsync($"/clips/{clip.Id}")).StatusCode);
        Assert.DoesNotContain($"/clips/{clip.Id}", await player.GetStringAsync("/clips"));
        Assert.Contains("Only the administration", await administrator.GetStringAsync("/admin/clips"));
        Assert.Contains($"/clips/{clip.Id}", await administrator.GetStringAsync($"{AdminPage}/{answer.GetProperty("id").GetInt32()}"));
    }

    [TestMethod]
    public async Task TheRuleIsConfiguredOnItsPage()
    {
        using var factory = await FactoryAsync(PenaltyMode.RecordOnly);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, $"{AdminPage}?tab=settings", $"{AdminPage}/settings",
        [
            new("TeamDamageMode", "Apply"),
            new("DamageToWarn", "15"),
            new("DamageToStop", "25"),
            new("Deaths", "false"),
            new("Clips", "false"),
            new("FirstBanInHours", "12")
        ]);

        var saved = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<IncidentSettings>());

        Assert.AreEqual(PenaltyMode.Apply, saved.TeamDamageMode);
        Assert.AreEqual(15, saved.DamageToWarn);
        Assert.AreEqual(25, saved.DamageToStop);
        Assert.IsFalse(saved.Deaths);
        Assert.IsFalse(saved.Clips);
        Assert.AreEqual(12, saved.FirstBanInHours);
    }

    private static async Task<HubWebFactory> FactoryAsync(PenaltyMode mode)
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Incidents = true, Bans = true, Clips = true });
        await factory.SaveAsync(new IncidentSettings { TeamDamageMode = mode });

        return factory;
    }

    private static async Task<JsonElement> SendAsync(HttpClient gameServer, string kind)
    {
        var answer = await gameServer.PostAsJsonAsync(Api, Report(kind));

        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);

        return await answer.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static object Report(string kind)
    {
        return new
        {
            communityId = HubWebFactory.Player.ToString(),
            name = "Player One",
            map = "c2m2_fairgrounds",
            kind,
            secondsAgo = 15,
            happenedAt = 1798800000,
            details = JsonSerializer.Deserialize<JsonElement>(Details)
        };
    }

    private static Task<List<Ban>> BansAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Set<Ban>().AsNoTracking().ToListAsync());
    }
}
