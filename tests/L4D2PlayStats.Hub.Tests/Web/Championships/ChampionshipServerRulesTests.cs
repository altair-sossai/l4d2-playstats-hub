using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using L4D2PlayStats.Hub.Tests.Web.Live;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipServerRulesTests
{
    private const long Exempt = 76561198300000001;
    private const long Streamer = 76561198300000002;
    private const string AntiCheatApi = "/api/anti-cheat-access/server";
    private const string AccessApi = "/api/championship-access";

    [TestMethod]
    public async Task TheServerOfTheGameAsksEveryoneForTheAntiCheatExceptTheExemptPlayersAndEnforcesIt()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, AntiCheat = true, Championships = true });

        var (reserved, other) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(10));

        await ServerAsync(factory, setup.Championship, form => form.ServerId = reserved.Server.Id);
        await AntiCheatAsync(factory, setup.Championship, true);

        using var admin = factory.Client(HubWebFactory.Administrator);
        var url = $"/admin/championships/{setup.Championship}";

        var added = await HubWebFactory.PostFormAsync(admin, $"{url}?tab=anti-cheat", $"{url}/anti-cheat", new Dictionary<string, string> { ["player"] = Exempt.ToString() });

        Assert.AreEqual(HttpStatusCode.Redirect, added.StatusCode);
        Assert.EndsWith("tab=anti-cheat", added.Headers.Location!.ToString());
        Assert.Contains(Exempt.ToString(), await admin.GetStringAsync($"{url}?tab=anti-cheat"));

        using var reservedServer = factory.ServerClient(reserved);
        using var otherServer = factory.ServerClient(other);

        var snapshot = await JsonAsync(reservedServer, AntiCheatApi);

        Assert.AreEqual("everyone", snapshot.GetProperty("mode").GetString());
        Assert.IsTrue(snapshot.GetProperty("enforce").GetBoolean());
        Assert.AreEqual(Exempt.ToString(), snapshot.GetProperty("whitelist")[0].GetProperty("communityId").GetString());
        Assert.AreEqual("""{"mode":null,"whitelist":[],"required":[]}""", await otherServer.GetStringAsync(AntiCheatApi));

        var exemption = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipAntiCheatExemptions.SingleAsync());

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=anti-cheat", $"{url}/anti-cheat/{exemption.Id}/delete", []);

        snapshot = await JsonAsync(reservedServer, AntiCheatApi);

        Assert.AreEqual(0, snapshot.GetProperty("whitelist").GetArrayLength());
        Assert.IsTrue(snapshot.GetProperty("enforce").GetBoolean());

        await ScheduleAsync(factory, setup.Series, DateTime.UtcNow.AddHours(2));

        Assert.AreEqual("""{"mode":null,"whitelist":[],"required":[]}""", await reservedServer.GetStringAsync(AntiCheatApi));

        await ScheduleAsync(factory, setup.Series, DateTime.UtcNow);
        await AntiCheatAsync(factory, setup.Championship, false);

        Assert.AreEqual("""{"mode":null,"whitelist":[],"required":[]}""", await reservedServer.GetStringAsync(AntiCheatApi));

        var history = await HistoryAsync(factory, setup.Championship);

        Assert.Contains("Exempted {0} from the Anti-Cheat", history);
        Assert.Contains("{0} must use the Anti-Cheat again", history);
    }

    [TestMethod]
    public async Task OnlyThePlayersOfBothTeamsAndTheStaffMayJoinTheServerOfTheGame()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (reserved, other) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(-20));

        await ServerAsync(factory, setup.Championship, form => form.ServerId = reserved.Server.Id);

        using var reservedServer = factory.ServerClient(reserved);
        using var otherServer = factory.ServerClient(other);

        Assert.AreEqual("""{"active":false,"championship":null,"players":[]}""", await reservedServer.GetStringAsync(AccessApi));

        await ServerAsync(factory, setup.Championship, form =>
        {
            form.ServerId = reserved.Server.Id;
            form.RestrictAccess = true;
        });

        using var admin = factory.Client(HubWebFactory.Administrator);
        var url = $"/admin/championships/{setup.Championship}";

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/staff", new Dictionary<string, string> { ["player"] = Streamer.ToString(), ["role"] = nameof(ChampionshipStaffRole.Broadcast) });

        var access = await JsonAsync(reservedServer, AccessApi);
        var players = access.GetProperty("players").EnumerateArray().Select(item => long.Parse(item.GetString()!)).ToList();

        Assert.IsTrue(access.GetProperty("active").GetBoolean());
        Assert.AreEqual("Copa do Servidor", access.GetProperty("championship").GetString());
        CollectionAssert.AreEquivalent(setup.Players.Append(Streamer).ToList(), players);
        Assert.AreEqual("""{"active":false,"championship":null,"players":[]}""", await otherServer.GetStringAsync(AccessApi));

        var member = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipStaff.SingleAsync());

        Assert.AreEqual(ChampionshipStaffRole.Broadcast, member.Role);

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/staff/{member.Id}", new Dictionary<string, string> { ["role"] = nameof(ChampionshipStaffRole.Referee) });

        Assert.AreEqual(ChampionshipStaffRole.Referee, (await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipStaff.AsNoTracking().SingleAsync())).Role);
        Assert.Contains(Streamer.ToString(), await admin.GetStringAsync($"{url}?tab=server"));

        var duplicate = await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/staff", new Dictionary<string, string> { ["player"] = Streamer.ToString(), ["role"] = nameof(ChampionshipStaffRole.Other) });

        Assert.AreEqual(HttpStatusCode.Redirect, duplicate.StatusCode);
        Assert.Contains("The player is already in the staff of the championship.", await admin.GetStringAsync(duplicate.Headers.Location!.ToString()));

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/staff/{member.Id}/delete", []);

        players = (await JsonAsync(reservedServer, AccessApi)).GetProperty("players").EnumerateArray().Select(item => long.Parse(item.GetString()!)).ToList();

        CollectionAssert.DoesNotContain(players, Streamer);

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(setup.Championship, ChampionshipStatus.Finished, null, HubWebFactory.Administrator));

        Assert.AreEqual("""{"active":false,"championship":null,"players":[]}""", await reservedServer.GetStringAsync(AccessApi));

        var history = await HistoryAsync(factory, setup.Championship);

        Assert.Contains("Added {0} to the staff", history);
        Assert.Contains("Changed the role of {0} in the staff", history);
        Assert.Contains("Removed {0} from the staff", history);
    }

    [TestMethod]
    public async Task TheBroadcastAccountOfTheServerMayJoinTheServerOfTheGame()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (reserved, _) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(-20));

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastAccountAsync(reserved.Server.Id, Streamer));

        await ServerAsync(factory, setup.Championship, form =>
        {
            form.ServerId = reserved.Server.Id;
            form.RestrictAccess = true;
        });

        using var reservedServer = factory.ServerClient(reserved);

        var access = await JsonAsync(reservedServer, AccessApi);
        var players = access.GetProperty("players").EnumerateArray().Select(item => long.Parse(item.GetString()!)).ToList();

        CollectionAssert.AreEquivalent(setup.Players.Append(Streamer).ToList(), players);
    }

    [TestMethod]
    public async Task TheReservedServerLearnsTheFirstMapOfTheFirstGameUntilTheSeriesStarts()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (reserved, other) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(10));

        await ServerAsync(factory, setup.Championship, form =>
        {
            form.ServerId = reserved.Server.Id;
            form.RestrictAccess = true;
        });

        using var reservedServer = factory.ServerClient(reserved);
        using var otherServer = factory.ServerClient(other);

        var access = await JsonAsync(reservedServer, AccessApi);

        Assert.AreEqual(setup.Series, access.GetProperty("series").GetInt32());
        Assert.AreEqual("c1m1_hotel", access.GetProperty("firstMap").GetString());
        Assert.IsFalse((await JsonAsync(otherServer, AccessApi)).TryGetProperty("firstMap", out _));

        await CampaignAsync(factory, setup.Game, null);

        access = await JsonAsync(reservedServer, AccessApi);

        Assert.IsTrue(access.GetProperty("active").GetBoolean());
        Assert.IsFalse(access.TryGetProperty("firstMap", out _));

        await CampaignAsync(factory, setup.Game, "Dark Carnival");

        Assert.AreEqual("c2m1_highway", (await JsonAsync(reservedServer, AccessApi)).GetProperty("firstMap").GetString());

        foreach (var status in new[] { ChampionshipGameStatus.InProgress, ChampionshipGameStatus.Played })
        {
            await StatusAsync(factory, setup.Game, status);

            access = await JsonAsync(reservedServer, AccessApi);

            Assert.IsTrue(access.GetProperty("active").GetBoolean());
            Assert.IsFalse(access.TryGetProperty("firstMap", out _));
        }
    }

    [TestMethod]
    public async Task AServerOpenToEveryoneIsNotToldToChangeTheMap()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (reserved, _) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(10));

        await ServerAsync(factory, setup.Championship, form => form.ServerId = reserved.Server.Id);

        using var server = factory.ServerClient(reserved);

        Assert.AreEqual("""{"active":false,"championship":null,"players":[]}""", await server.GetStringAsync(AccessApi));
    }

    [TestMethod]
    public async Task TheChampionshipAccessNeedsTheTokenOfAServer()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var client = factory.Client();

        Assert.AreEqual(HttpStatusCode.Unauthorized, (await client.GetAsync(AccessApi)).StatusCode);
    }

    [TestMethod]
    public async Task TheSiteChatIsClosedOnTheServerOfTheGameButNotForTheAdministrators()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, SiteChat = true, Championships = true });

        var (reserved, other) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow);

        await ServerAsync(factory, setup.Championship, form => form.ServerId = reserved.Server.Id);

        Assert.AreEqual(SiteChatError.ChampionshipGame, (await SendAsync(factory, reserved.Server, HubWebFactory.Player)).Error);
        Assert.IsTrue((await SendAsync(factory, reserved.Server, HubWebFactory.Administrator)).Success);
        Assert.IsTrue((await SendAsync(factory, other.Server, HubWebFactory.Player)).Success);

        using var player = factory.Client(HubWebFactory.Player);
        using var admin = factory.Client(HubWebFactory.Administrator);

        Assert.Contains("Championship game in progress: the site chat is closed on this server.", await player.GetStringAsync("/servers/servidor-1"));
        Assert.DoesNotContain("Championship game in progress", await admin.GetStringAsync("/servers/servidor-1"));
        Assert.DoesNotContain("Championship game in progress", await player.GetStringAsync("/servers/servidor-2"));

        var page = await player.GetStringAsync("/servers/servidor-1");
        var response = await player.PostAsync("/servers/servidor-1/chat", new FormUrlEncodedContent(new Dictionary<string, string> { ["message"] = "hello", [HubWebFactory.TokenField] = HubWebFactory.Token(page) }));
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.IsFalse(body.GetProperty("success").GetBoolean());
        Assert.AreEqual("Championship game in progress: the site chat is closed on this server.", body.GetProperty("errorMessage").GetString());

        await ServerAsync(factory, setup.Championship, form =>
        {
            form.ServerId = reserved.Server.Id;
            form.CloseSiteChat = false;
        });

        Assert.AreNotEqual(SiteChatError.ChampionshipGame, (await SendAsync(factory, reserved.Server, HubWebFactory.Player + 1)).Error);
        Assert.DoesNotContain("Championship game in progress", await player.GetStringAsync("/servers/servidor-1"));
    }

    [TestMethod]
    public async Task WithoutAServerTheSiteFindsTheServerWhereBothTeamsArePlayingAndKeepsIt()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (first, second) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddMinutes(5));

        await ServerAsync(factory, setup.Championship, form => form.RestrictAccess = true);

        using var firstServer = factory.ServerClient(first);
        using var secondServer = factory.ServerClient(second);

        await PlayersAsync(secondServer, setup.TeamA.Take(1).Concat(setup.TeamB.Take(1)));

        Assert.IsFalse((await JsonAsync(secondServer, AccessApi)).GetProperty("active").GetBoolean());

        await PlayersAsync(firstServer, setup.TeamA.Take(2).Concat(setup.TeamB.Take(2)));

        Assert.IsTrue((await JsonAsync(firstServer, AccessApi)).GetProperty("active").GetBoolean());

        var series = await SeriesAsync(factory, setup.Series);

        Assert.AreEqual(first.Server.Id, series.ServerId);
        Assert.IsTrue(series.ServerDetected);

        await PlayersAsync(secondServer, setup.TeamA.Concat(setup.TeamB));

        Assert.IsFalse((await JsonAsync(secondServer, AccessApi)).GetProperty("active").GetBoolean());

        using var admin = factory.Client(HubWebFactory.Administrator);
        var url = $"/admin/championships/{setup.Championship}";
        var games = await admin.GetStringAsync($"{url}?tab=games");

        Assert.Contains("Servidor 1", games);

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=games", $"{url}/series/{setup.Series}", new Dictionary<string, string> { ["scheduledAt"] = Local(series.ScheduledAtUtc!.Value), ["serverId"] = "", ["finale"] = nameof(ChampionshipFinale.Championship) });

        Assert.AreEqual(first.Server.Id, (await SeriesAsync(factory, setup.Series)).ServerId);

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=games", $"{url}/series/{setup.Series}", new Dictionary<string, string> { ["scheduledAt"] = Local(series.ScheduledAtUtc.Value), ["serverId"] = second.Server.Id.ToString(), ["finale"] = nameof(ChampionshipFinale.Championship) });

        series = await SeriesAsync(factory, setup.Series);

        Assert.AreEqual(second.Server.Id, series.ServerId);
        Assert.IsFalse(series.ServerDetected);
        Assert.IsTrue((await JsonAsync(secondServer, AccessApi)).GetProperty("active").GetBoolean());
        Assert.IsFalse((await JsonAsync(firstServer, AccessApi)).GetProperty("active").GetBoolean());

        var history = await HistoryAsync(factory, setup.Championship);

        Assert.Contains("Detected that {0} is played on the server {1}", history);
        Assert.Contains("Set the server of {0} to {1}", history);
    }

    [TestMethod]
    public async Task WithoutTheFinaleACampaignOfFiveMapsEndsOnTheFourthMap()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var night = DateTime.UtcNow.AddHours(-3);
        var setup = await SetupAsync(factory, night.AddMinutes(30), "Dark Carnival");

        await SettingsAsync(factory, setup.Championship, form => form.PlayFinale = false);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(20), 2, 600, 450));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m3_coaster", night.AddMinutes(40), 3, 900, 700));

        Assert.AreEqual(ChampionshipGameStatus.InProgress, (await GameAsync(factory, setup.Game)).Status);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m4_barns", night.AddMinutes(60), 4, 1200, 1000));

        Assert.AreEqual(ChampionshipGameStatus.Played, (await GameAsync(factory, setup.Game)).Status);
        Assert.IsTrue((await SeriesAsync(factory, setup.Series)).Finished);

        using var visitor = factory.Client();
        var slug = (await ChampionshipWeb.LoadAsync(factory, setup.Championship)).Slug;

        Assert.Contains("Without the finale", await visitor.GetStringAsync($"/championships/{slug}/series/{setup.Series}"));
        Assert.Contains("The games are played without the finale: a campaign of five maps or more ends on the map before the finale, such as the fourth map of Dark Carnival, and a campaign of four maps or fewer, such as Dead Center, is played whole.", await visitor.GetStringAsync($"/championships/{slug}/rules"));
    }

    [TestMethod]
    public async Task WithoutTheFinaleACampaignOfFourMapsIsPlayedWhole()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var night = DateTime.UtcNow.AddHours(-3);
        var setup = await SetupAsync(factory, night.AddMinutes(30));

        await SettingsAsync(factory, setup.Championship, form => form.PlayFinale = false);

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c1m1_hotel", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c1m2_streets", night.AddMinutes(20), 2, 600, 450));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c1m3_mall", night.AddMinutes(40), 3, 900, 700));

        Assert.AreEqual(ChampionshipGameStatus.InProgress, (await GameAsync(factory, setup.Game)).Status);
        Assert.IsFalse((await SeriesAsync(factory, setup.Series)).Finished);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c1m4_atrium", night.AddMinutes(60), 4, 1200, 1000));

        Assert.AreEqual(ChampionshipGameStatus.Played, (await GameAsync(factory, setup.Game)).Status);
        Assert.IsTrue((await SeriesAsync(factory, setup.Series)).Finished);
    }

    [TestMethod]
    public async Task ASeriesWithoutTheFinaleEndsTheGameAlreadyOnTheMapBeforeIt()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var night = DateTime.UtcNow.AddHours(-3);
        var setup = await SetupAsync(factory, night.AddMinutes(30), "Dark Carnival");
        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(20), 2, 600, 450));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m3_coaster", night.AddMinutes(40), 3, 900, 700));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m4_barns", night.AddMinutes(60), 4, 1200, 1000));

        Assert.AreEqual(ChampionshipGameStatus.InProgress, (await GameAsync(factory, setup.Game)).Status);

        using var admin = factory.Client(HubWebFactory.Administrator);
        var url = $"/admin/championships/{setup.Championship}";
        var series = await SeriesAsync(factory, setup.Series);

        Assert.Contains("name=\"finale\"", await admin.GetStringAsync($"{url}?tab=games"));

        await HubWebFactory.PostFormAsync(admin, $"{url}?tab=games", $"{url}/series/{setup.Series}", new Dictionary<string, string> { ["scheduledAt"] = Local(series.ScheduledAtUtc!.Value), ["finale"] = nameof(ChampionshipFinale.Without) });

        Assert.IsFalse((await SeriesAsync(factory, setup.Series)).PlayFinale);
        Assert.AreEqual(ChampionshipGameStatus.Played, (await GameAsync(factory, setup.Game)).Status);
        Assert.Contains("{0} is played without the finale", await HistoryAsync(factory, setup.Championship));
    }

    [TestMethod]
    public async Task TheFinaleOfTheSeriesWinsOverTheChampionship()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var night = DateTime.UtcNow.AddHours(-3);
        var setup = await SetupAsync(factory, night.AddMinutes(30), "Dark Carnival");

        await SettingsAsync(factory, setup.Championship, form => form.PlayFinale = false);
        await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetServerAsync(setup.Series, null, ChampionshipFinale.With, HubWebFactory.Administrator));

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(20), 2, 600, 450));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m3_coaster", night.AddMinutes(40), 3, 900, 700));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m4_barns", night.AddMinutes(60), 4, 1200, 1000));

        Assert.AreEqual(ChampionshipGameStatus.InProgress, (await GameAsync(factory, setup.Game)).Status);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m5_concert", night.AddMinutes(80), 5, 1500, 1300));

        Assert.AreEqual(ChampionshipGameStatus.Played, (await GameAsync(factory, setup.Game)).Status);
    }

    [TestMethod]
    public async Task TheSettingsOfTheServerAreSavedFromTheAdministration()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        var (reserved, _) = await ServersAsync(factory);
        var setup = await SetupAsync(factory, DateTime.UtcNow.AddDays(1));

        using var admin = factory.Client(HubWebFactory.Administrator);
        var url = $"/admin/championships/{setup.Championship}";
        var settings = await admin.GetStringAsync($"{url}?tab=settings");
        var server = await admin.GetStringAsync($"{url}?tab=server");

        Assert.Contains("name=\"PlayFinale\" value=\"true\" checked=\"checked\"", settings);
        Assert.Contains($"action=\"{url}/server\"", server);
        Assert.Contains("name=\"CloseSiteChat\" value=\"true\" checked=\"checked\"", server);
        Assert.Contains("Servidor 1", server);
        Assert.Contains("No one in the staff yet.", server);
        Assert.Contains("No player is exempt: everyone must use the Anti-Cheat.", server);

        var response = await HubWebFactory.PostMultipartAsync(admin, $"{url}?tab=settings", url,
        [
            ("Name", "Copa do Servidor"), ("PlayersPerGame", "4"), ("RosterSize", "4"), ("status", nameof(ChampionshipStatus.Running)), ("PlayFinale", "false")
        ]);

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);

        response = await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/server", new Dictionary<string, string>
        {
            ["ServerId"] = reserved.Server.Id.ToString(), ["MinutesBefore"] = "45", ["HoursAfter"] = "99", ["CloseSiteChat"] = "false", ["RestrictAccess"] = "true", ["TeamTagNames"] = "true", ["TeamTagMinutesBefore"] = "20"
        });

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.EndsWith("tab=server", response.Headers.Location!.ToString());

        response = await HubWebFactory.PostFormAsync(admin, $"{url}?tab=anti-cheat", $"{url}/anti-cheat/required", new Dictionary<string, string> { ["required"] = "true" });

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.EndsWith("tab=anti-cheat", response.Headers.Location!.ToString());

        var championship = await ChampionshipWeb.LoadAsync(factory, setup.Championship);

        Assert.IsFalse(championship.PlayFinale);
        Assert.AreEqual(reserved.Server.Id, championship.ServerId);
        Assert.AreEqual(45, championship.ServerMinutesBefore);
        Assert.AreEqual(Hub.Core.AppConsts.ChampionshipMaxServerHoursAfter, championship.ServerHoursAfter);
        Assert.IsTrue(championship.AntiCheatRequired);
        Assert.IsFalse(championship.CloseSiteChat);
        Assert.IsTrue(championship.RestrictServerAccess);
        Assert.IsTrue(championship.TeamTagNames);
        Assert.AreEqual(20, championship.TeamTagMinutesBefore);
        Assert.AreEqual(ChampionshipStatus.Running, championship.Status);

        await HubWebFactory.PostMultipartAsync(admin, $"{url}?tab=settings", url, [("Name", "Copa do Servidor"), ("PlayersPerGame", "4"), ("RosterSize", "4"), ("status", nameof(ChampionshipStatus.Running))]);

        championship = await ChampionshipWeb.LoadAsync(factory, setup.Championship);

        Assert.AreEqual(reserved.Server.Id, championship.ServerId);
        Assert.IsTrue(championship.AntiCheatRequired);
        Assert.IsTrue(championship.RestrictServerAccess);
        Assert.IsTrue(championship.TeamTagNames);

        var missing = await HubWebFactory.PostFormAsync(admin, $"{url}?tab=server", $"{url}/server", new Dictionary<string, string> { ["ServerId"] = "999" });

        Assert.Contains("The game server was not found.", await admin.GetStringAsync(missing.Headers.Location!.ToString()));
        var history = await HistoryAsync(factory, setup.Championship);

        Assert.Contains("Saved the settings of the server", history);
        Assert.Contains("Made the Anti-Cheat mandatory", history);
    }

    private static async Task<(GameServerCredentials, GameServerCredentials)> ServersAsync(HubWebFactory factory)
    {
        return (await factory.CreateServerAsync("Servidor 1"), await factory.CreateServerAsync("Servidor 2"));
    }

    private static Task<Setup> SetupAsync(HubWebFactory factory, DateTime scheduled, string campaign = "Dead Center")
    {
        var sample = StatisticsBuilder.Map("c1m1_hotel", scheduled, 1, 300, 200);

        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var seriesService = services.GetRequiredService<IChampionshipSeriesService>();
            var championship = await championships.CreateAsync("Copa do Servidor", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa do Servidor", PlayersPerGame = 4, RosterSize = 4 }, null);

            var blue = await teamService.CreateTeamAsync(championship.Id, "Blue", null, null);
            var red = await teamService.CreateTeamAsync(championship.Id, "Red", null, null);
            var teamA = sample.Survivors('A');
            var teamB = sample.Survivors('B');

            foreach (var player in teamA)
                await teamService.AddMemberAsync(blue.Id, player, null);

            foreach (var player in teamB)
                await teamService.AddMemberAsync(red.Id, player, null);

            var stageId = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Id;

            await services.GetRequiredService<IChampionshipStageService>().GenerateAsync(stageId, null);
            await championships.SetStatusAsync(championship.Id, ChampionshipStatus.Running, null, null);

            var series = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.Single();
            var game = series.Games.Single(item => item.Number == 1);
            var campaigns = await loader.CampaignsAsync();

            await seriesService.SetScheduleAsync(series.Id, scheduled, null, null, null);
            await seriesService.SetCampaignAsync(game.Id, campaigns.Single(item => item.Name == campaign).Id, null);

            return new Setup(championship.Id, series.Id, game.Id, teamA, teamB);
        });
    }

    private static Task SettingsAsync(HubWebFactory factory, int championshipId, Action<ChampionshipSettingsForm> change)
    {
        return factory.RunAsync(async services =>
        {
            var championship = (await services.GetRequiredService<IChampionshipLoadService>().LoadAsync(championshipId, false))!;
            var form = new ChampionshipSettingsForm { Name = championship.Name, PlayersPerGame = 4, RosterSize = 4 };

            change(form);
            await services.GetRequiredService<IChampionshipService>().UpdateAsync(championshipId, form, HubWebFactory.Administrator);
            await services.GetRequiredService<IChampionshipMatchService>().RecheckAsync(championshipId);
        });
    }

    private static Task AntiCheatAsync(HubWebFactory factory, int championshipId, bool required)
    {
        return factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateAntiCheatAsync(championshipId, required, HubWebFactory.Administrator));
    }

    private static Task ServerAsync(HubWebFactory factory, int championshipId, Action<ChampionshipServerForm> change)
    {
        var form = new ChampionshipServerForm();

        change(form);

        return factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateServerAsync(championshipId, form, HubWebFactory.Administrator));
    }

    private static Task CampaignAsync(HubWebFactory factory, int gameId, string? name)
    {
        return factory.RunAsync(async services =>
        {
            var campaigns = await services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync();

            await services.GetRequiredService<IChampionshipSeriesService>().SetCampaignAsync(gameId, campaigns.SingleOrDefault(campaign => campaign.Name == name)?.Id, null);
        });
    }

    private static Task StatusAsync(HubWebFactory factory, int gameId, ChampionshipGameStatus status)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGames.Where(game => game.Id == gameId).ExecuteUpdateAsync(setters => setters.SetProperty(game => game.Status, status)));
    }

    private static Task ScheduleAsync(HubWebFactory factory, int seriesId, DateTime utc)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(series => series.Id == seriesId).ExecuteUpdateAsync(setters => setters.SetProperty(series => series.ScheduledAtUtc, utc)));
    }

    private static Task<SiteChatResult> SendAsync(HubWebFactory factory, GameServer server, long communityId)
    {
        return factory.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(server, new SiteChatUser(communityId, "Visitor"), "hello"));
    }

    private static Task PlayersAsync(HttpClient server, IEnumerable<long> players)
    {
        var survivors = string.Join(",", players.Select(player => $$"""{"communityId":"{{player}}","name":"P{{player % 1000}}","isPlayerAlive":true}"""));

        return server.PutAsync("/api/game-info/players", LiveWebFactory.Json($$"""{"survivors":[{{survivors}}]}"""));
    }

    private static async Task<JsonElement> JsonAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static Task<List<string>> HistoryAsync(HubWebFactory factory, int championshipId)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.Where(log => log.ChampionshipId == championshipId).Select(log => log.Text).ToListAsync());
    }

    private static Task<ChampionshipGame> GameAsync(HubWebFactory factory, int gameId)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGames.AsNoTracking().SingleAsync(game => game.Id == gameId));
    }

    private static Task<ChampionshipSeries> SeriesAsync(HubWebFactory factory, int seriesId)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.AsNoTracking().SingleAsync(series => series.Id == seriesId));
    }

    private static string Local(DateTime utc)
    {
        return utc.ToString("yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
    }

    private sealed record Setup(int Championship, int Series, int Game, List<long> TeamA, List<long> TeamB)
    {
        public IEnumerable<long> Players => TeamA.Concat(TeamB);
    }
}
