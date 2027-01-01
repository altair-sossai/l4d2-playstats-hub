using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Web.Live;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class ClipPagesTests
{
    private const string Api = "/api/clips";
    private const string OnAirApi = "/api/broadcast/on-air";
    private const string Page = "/clips";
    private const string MinePage = "/clips/mine";
    private const string AdminPage = "/admin/clips";
    private const string PlayerPage = "/player/76561198000000200";
    private const string OtherPlayer = "76561198000000201";

    [TestMethod]
    public async Task AMomentOfTheGameBecomesAClipThatOnlyItsAuthorSeesUntilTheyShowItToEveryone()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);

        using var gameServer = factory.ServerClient(credentials);
        using var player = factory.Client(HubWebFactory.Player);
        using var another = factory.Client(long.Parse(OtherPlayer));
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        await SayAsync(factory, credentials, "look at this");

        var answer = await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "Player One", team = 2, description = "double boom" });
        var created = await answer.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();
        var clipPage = $"{Page}/{id}";
        var waiting = await player.GetStringAsync(clipPage);

        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
        Assert.AreEqual("Created", created.GetProperty("status").GetString());
        Assert.AreEqual(45, created.GetProperty("secondsBefore").GetInt32());
        Assert.AreEqual(120, created.GetProperty("cameraBefore").GetInt32());
        Assert.Contains("class=\"clip-message\" id=\"clip-waiting\"", waiting);
        Assert.Contains("\"videoId\": \"dQw4w9WgXcQ\", \"moment\": 300", waiting);
        Assert.DoesNotContain("look at this", waiting);
        Assert.Contains(clipPage, await player.GetStringAsync(PlayerPage));

        await ReadyAsync(factory);

        var ready = await player.GetStringAsync(clipPage);

        Assert.Contains("class=\"clip-message hidden\" id=\"clip-waiting\"", ready);
        Assert.Contains("\"readyInSeconds\": 0", ready);
        Assert.Contains("look at this", ready);
        Assert.Contains("spawned as the tank", ready);
        Assert.Contains("youtube.com/watch?v=dQw4w9WgXcQ&amp;t=255s", ready);
        Assert.Contains(clipPage, await player.GetStringAsync(MinePage));
        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync(clipPage)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await another.GetAsync(clipPage)).StatusCode);
        Assert.DoesNotContain(clipPage, await visitor.GetStringAsync(Page));
        Assert.DoesNotContain(clipPage, await visitor.GetStringAsync(PlayerPage));
        Assert.DoesNotContain($"id=\"{WebConsts.ClipsTabAnchor}\"", await visitor.GetStringAsync(PlayerPage));

        var forAdministrator = await administrator.GetStringAsync(clipPage);

        Assert.Contains("look at this", forAdministrator);
        Assert.DoesNotContain($"action=\"{clipPage}\"", forAdministrator);

        var saved = await HubWebFactory.PostFormAsync(player, clipPage, clipPage, Edit("the best tank", 20, 10, true));
        var shown = await visitor.GetStringAsync(clipPage);

        Assert.AreEqual(clipPage, saved.Headers.Location!.OriginalString);
        Assert.Contains("<h3 class=\"clip-title\">the best tank</h3>", shown);
        Assert.Contains("t=280s", shown);
        Assert.DoesNotContain($"action=\"{clipPage}", shown);
        Assert.Contains(clipPage, await visitor.GetStringAsync(Page));
        Assert.Contains(clipPage, await visitor.GetStringAsync(PlayerPage));
        Assert.Contains($"id=\"{WebConsts.ClipsTabAnchor}\"", await visitor.GetStringAsync(PlayerPage));

        await HubWebFactory.PostFormAsync(player, clipPage, $"{clipPage}/delete", []);

        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync(clipPage)).StatusCode);
        Assert.DoesNotContain(clipPage, await visitor.GetStringAsync(PlayerPage));
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task AClipShownToEveryoneBeforeItIsReadyWaitsForTheBroadcast(bool publishedAtOnce)
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);

        using var gameServer = factory.ServerClient(credentials);
        using var player = factory.Client(HubWebFactory.Player);
        using var another = factory.Client(long.Parse(OtherPlayer));
        using var visitor = factory.Client();

        await factory.SaveAsync(new ClipSettings
        {
            PublishedAtOnce = publishedAtOnce
        });

        var answer = await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "Player One", team = 2, description = "double boom" });
        var created = await answer.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();
        var clipPage = $"{Page}/{id}";

        if (!publishedAtOnce)
            await HubWebFactory.PostFormAsync(player, clipPage, clipPage, Edit("the best tank", 20, 10, true));

        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync(clipPage)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await another.GetAsync(clipPage)).StatusCode);
        Assert.DoesNotContain(clipPage, await visitor.GetStringAsync(Page));
        Assert.DoesNotContain(clipPage, await visitor.GetStringAsync(PlayerPage));

        await ReadyAsync(factory);

        Assert.AreEqual(HttpStatusCode.OK, (await visitor.GetAsync(clipPage)).StatusCode);
        Assert.Contains(clipPage, await visitor.GetStringAsync(Page));
        Assert.Contains(clipPage, await visitor.GetStringAsync(PlayerPage));
    }

    [TestMethod]
    public async Task NobodyChangesOrDeletesTheClipOfAnotherPlayer()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);
        var id = await CreateAsync(factory, credentials);

        using var another = factory.Client(long.Parse(OtherPlayer));
        using var visitor = factory.Client();

        await HubWebFactory.PostFormAsync(another, MinePage, $"{Page}/{id}", Edit("not mine", 10, 10, true));
        await HubWebFactory.PostFormAsync(another, MinePage, $"{Page}/{id}/delete", []);

        var withoutToken = await another.PostAsync($"{Page}/{id}/delete", new FormUrlEncodedContent([]));
        var clip = await SingleAsync(factory);

        Assert.AreEqual(HttpStatusCode.BadRequest, withoutToken.StatusCode);
        Assert.IsNull(clip.Description);
        Assert.IsNull(clip.PublishedAtUtc);
        Assert.AreEqual(HttpStatusCode.Unauthorized, (await visitor.GetAsync(MinePage)).StatusCode);
    }

    [TestMethod]
    public async Task ADescriptionIsShownAsTextAndNeverAsCode()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);

        using var gameServer = factory.ServerClient(credentials);
        using var player = factory.Client(HubWebFactory.Player);

        await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "<b>Name</b>", team = 2, description = "<script>alert(1)</script>" });

        var clip = await SingleAsync(factory);

        foreach (var page in new[] { $"{Page}/{clip.Id}", MinePage, PlayerPage })
        {
            var html = await player.GetStringAsync(page);

            Assert.DoesNotContain("<script>alert(1)", html);
            Assert.DoesNotContain("<b>Name</b>", html);
        }
    }

    [TestMethod]
    public async Task OnlyAGameServerMakesClipsAndTheRequestIsChecked()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);

        using var gameServer = factory.ServerClient(credentials);
        using var visitor = factory.Client();

        var valid = new { communityId = HubWebFactory.Player.ToString(), name = "Player", team = 2 };
        var refused = await visitor.PostAsJsonAsync(Api, valid);
        var cameraRefused = await visitor.PutAsJsonAsync($"{Api}/1/camera", new { stretches = Array.Empty<object>() });
        var wrongPlayer = await gameServer.PostAsJsonAsync(Api, new { communityId = "BOT", name = "Player", team = 2 });
        var wrongTeam = await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "Player", team = 0 });

        Assert.AreEqual(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, cameraRefused.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, wrongPlayer.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, wrongTeam.StatusCode);
        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Clips.CountAsync()));
    }

    [TestMethod]
    public async Task ThePlayerIsToldWhyTheClipWasNotMade()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);
        var silent = await factory.CreateServerAsync("Silent");

        await CreateAsync(factory, credentials);

        using var gameServer = factory.ServerClient(credentials);
        using var silentServer = factory.ServerClient(silent);

        var command = new { communityId = HubWebFactory.Player.ToString(), name = "Player", team = 2 };
        var early = await AnswerAsync(await gameServer.PostAsJsonAsync(Api, command));
        var noBroadcast = await AnswerAsync(await silentServer.PostAsJsonAsync(Api, command));

        await factory.SaveAsync(new ClipSettings
        {
            CooldownInSeconds = 0,
            MaximumPerMatch = 1,
            SpectatorsAllowed = false
        });

        var limit = await AnswerAsync(await gameServer.PostAsJsonAsync(Api, command));
        var spectator = await AnswerAsync(await gameServer.PostAsJsonAsync(Api, new { communityId = OtherPlayer, name = "Other", team = 1 }));

        Assert.AreEqual("Cooldown", early.GetProperty("status").GetString());
        Assert.AreEqual(60, early.GetProperty("waitInSeconds").GetInt32());
        Assert.AreEqual("NoBroadcast", noBroadcast.GetProperty("status").GetString());
        Assert.AreEqual("LimitReached", limit.GetProperty("status").GetString());
        Assert.AreEqual(1, limit.GetProperty("maximum").GetInt32());
        Assert.AreEqual("SpectatorsNotAllowed", spectator.GetProperty("status").GetString());
    }

    [TestMethod]
    public async Task TheClipShowsWhoTheBroadcastWasWatching()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);
        var another = await factory.CreateServerAsync("Another");
        var id = await CreateAsync(factory, credentials);

        using var gameServer = factory.ServerClient(credentials);
        using var anotherServer = factory.ServerClient(another);
        using var player = factory.Client(HubWebFactory.Player);

        var camera = new { stretches = new object[] { new { communityId = OtherPlayer, from = -45.0, to = -5.0 }, new { communityId = "BOT", from = -5.0, to = 0.0 }, new { communityId = HubWebFactory.Player.ToString(), from = -5.0, to = 15.0 } } };
        var refused = await anotherServer.PutAsJsonAsync($"{Api}/{id}/camera", camera);
        var before = await player.GetStringAsync($"{Page}/{id}");
        var accepted = await gameServer.PutAsJsonAsync($"{Api}/{id}/camera", camera);
        var after = await player.GetStringAsync($"{Page}/{id}");

        Assert.AreEqual(HttpStatusCode.NotFound, refused.StatusCode);
        Assert.DoesNotContain("On camera", before);
        Assert.AreEqual(HttpStatusCode.NoContent, accepted.StatusCode);
        Assert.Contains("On camera", after);
        Assert.Contains("40 s", after);
        Assert.Contains("20 s", after);
    }

    [TestMethod]
    public async Task TheProgramThatBroadcastsSaysWhereTheVideoIsAndAnOlderOneStillWorks()
    {
        using var factory = await FactoryAsync();
        var credentials = await factory.CreateServerAsync();
        var key = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(credentials.Server.Id, GameServerKey.Broadcast));

        using var program = factory.ServerClient(key!);

        var older = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video });
        var ofTheOlder = await BroadcastsAsync(factory);
        var invalid = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = factory.Clock.UtcNow, positionInSeconds = -99999999.0 });
        var newer = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = "2026-11-15T09:00:00-03:00", positionInSeconds = -52.4 });

        await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = "2026-11-15T09:00:00-03:00", positionInSeconds = -52.4 });

        var broadcast = (await BroadcastsAsync(factory)).Single();

        Assert.AreEqual(HttpStatusCode.NoContent, older.StatusCode);
        Assert.IsEmpty(ofTheOlder);
        Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.AreEqual(HttpStatusCode.NoContent, newer.StatusCode);
        Assert.AreEqual(BroadcastSamples.Video, broadcast.VideoId);
        Assert.AreEqual(new DateTime(2026, 11, 15, 12, 0, 0), broadcast.Marks.Single().CapturedAtUtc);
        Assert.AreEqual(-52.4, broadcast.Marks.Single().PositionInSeconds);
    }

    [TestMethod]
    public async Task TheProgramThatBroadcastsIsRefusedAMomentFarFromNow()
    {
        using var factory = await FactoryAsync();
        var credentials = await factory.CreateServerAsync();
        var key = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(credentials.Server.Id, GameServerKey.Broadcast));
        var tooOld = factory.Clock.UtcNow.AddHours(-WebConsts.BroadcastOldestCaptureInHours).AddMinutes(-1);
        var tooFarAhead = factory.Clock.UtcNow.AddMinutes(WebConsts.BroadcastCaptureAheadInMinutes + 1);

        using var program = factory.ServerClient(key!);

        var old = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = tooOld, positionInSeconds = 10.0 });
        var ahead = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = tooFarAhead, positionInSeconds = 10.0 });

        Assert.AreEqual(HttpStatusCode.BadRequest, old.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, ahead.StatusCode);
        Assert.IsEmpty(await BroadcastsAsync(factory));
    }

    [TestMethod]
    public async Task APrivateBroadcastIsNotKept()
    {
        using var factory = await FactoryAsync();
        var credentials = await factory.CreateServerAsync();
        var key = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(credentials.Server.Id, GameServerKey.Broadcast));

        await factory.RunAsync(services => services.SetBroadcastAsync(credentials.Server.Id, enabled: true, privacy: BroadcastPrivacy.Private));

        using var program = factory.ServerClient(key!);

        await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = factory.Clock.UtcNow, positionInSeconds = 10.0 });

        Assert.IsEmpty(await BroadcastsAsync(factory));
    }

    [TestMethod]
    public async Task TheAdministrationFindsRemovesAndSetsUpTheClips()
    {
        using var factory = await FactoryAsync();
        var credentials = await OnAirAsync(factory);
        var id = await CreateAsync(factory, credentials);

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var player = factory.Client(HubWebFactory.Player);

        var list = await administrator.GetStringAsync(AdminPage);
        var nothing = await administrator.GetStringAsync($"{AdminPage}?q=nothing");
        var ofAPlayer = await player.GetAsync(AdminPage);

        Assert.Contains($"data-clip-id=\"{id}\"", list);
        Assert.Contains($"action=\"{AdminPage}/{id}/remove\" data-confirm=\"", list);
        Assert.Contains("No clip matches the search.", nothing);
        Assert.AreNotEqual(HttpStatusCode.OK, ofAPlayer.StatusCode);

        var saved = await HubWebFactory.PostFormAsync(administrator, AdminPage, $"{AdminPage}/settings", new Dictionary<string, string>
        {
            ["SecondsBefore"] = "30",
            ["SecondsAfter"] = "10",
            ["MaximumSecondsBefore"] = "90",
            ["MaximumSecondsAfter"] = "40",
            ["CooldownInSeconds"] = "5",
            ["MaximumPerMatch"] = "3",
            ["SpectatorsAllowed"] = "false",
            ["PublishedAtOnce"] = "true",
            ["AvailabilityMarginInSeconds"] = "12"
        });
        var settings = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<ClipSettings>());
        var page = await administrator.GetStringAsync(saved.Headers.Location!.OriginalString);

        Assert.AreEqual(30, settings.SecondsBefore);
        Assert.AreEqual(10, settings.SecondsAfter);
        Assert.AreEqual(90, settings.MaximumSecondsBefore);
        Assert.AreEqual(40, settings.MaximumSecondsAfter);
        Assert.AreEqual(5, settings.CooldownInSeconds);
        Assert.AreEqual(3, settings.MaximumPerMatch);
        Assert.IsFalse(settings.SpectatorsAllowed);
        Assert.IsTrue(settings.PublishedAtOnce);
        Assert.AreEqual(12, settings.AvailabilityMarginInSeconds);
        Assert.Contains("name=\"AvailabilityMarginInSeconds\" type=\"number\" min=\"0\" max=\"600\" value=\"12\"", page);

        await HubWebFactory.PostFormAsync(administrator, AdminPage, $"{AdminPage}/{id}/remove", new Dictionary<string, string> { ["reason"] = "offensive" });

        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Clips.CountAsync()));
        Assert.Contains("offensive", await player.GetStringAsync("/notifications"));
    }

    [TestMethod]
    public async Task WithTheModuleOffNothingOfTheClipsIsOnTheSite()
    {
        using var factory = await FactoryAsync(false);
        var credentials = await factory.CreateServerAsync();
        var key = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(credentials.Server.Id, GameServerKey.Broadcast));

        using var gameServer = factory.ServerClient(credentials);
        using var program = factory.ServerClient(key!);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var onAir = await program.PutAsJsonAsync(OnAirApi, new { videoId = BroadcastSamples.Video, capturedAt = factory.Clock.UtcNow, positionInSeconds = 10.0 });
        var command = await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "Player", team = 2 });
        var home = await administrator.GetStringAsync("/commands");

        Assert.AreEqual(HttpStatusCode.NoContent, onAir.StatusCode);
        Assert.HasCount(1, await BroadcastsAsync(factory));
        Assert.AreEqual(HttpStatusCode.NotFound, command.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync(Page)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync(MinePage)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync(AdminPage)).StatusCode);
        Assert.DoesNotContain($"href=\"{Page}\"", home);
        Assert.DoesNotContain($"href=\"{MinePage}\"", home);
        Assert.DoesNotContain("!clip", home);
    }

    [TestMethod]
    public async Task TheMenusLeadToTheClips()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        Assert.Contains($"href=\"{Page}\"", await visitor.GetStringAsync(Page));
        Assert.Contains("No clip yet.", await visitor.GetStringAsync(Page));
        Assert.DoesNotContain($"href=\"{MinePage}\"", await visitor.GetStringAsync(Page));
        Assert.Contains($"href=\"{MinePage}\"", await player.GetStringAsync(Page));
        Assert.Contains("Write !clip in the chat of the game", await player.GetStringAsync(MinePage));
        Assert.Contains($"href=\"{AdminPage}\"", await administrator.GetStringAsync(AdminPage));
        Assert.Contains("!clip", await visitor.GetStringAsync("/commands"));
    }

    [TestMethod]
    [DataRow("pt-BR", "Clipe de Player", "O momento")]
    [DataRow("es-ES", "Clip de Player", "El momento")]
    public async Task ThePageOfAClipIsInTheLanguageOfTheVisitor(string culture, string title, string moment)
    {
        using var factory = await FactoryAsync();
        var id = await CreateAsync(factory, await OnAirAsync(factory));

        using var player = factory.Client(HubWebFactory.Player);

        player.DefaultRequestHeaders.AcceptLanguage.ParseAdd(culture);

        var page = WebUtility.HtmlDecode(await player.GetStringAsync($"{Page}/{id}"));

        Assert.Contains(title, page);
        Assert.Contains(moment, page);
    }

    private static async Task<BroadcastWebFactory> FactoryAsync(bool enabled = true)
    {
        var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings
        {
            LiveServer = true,
            Clips = enabled
        });

        return factory;
    }

    private static async Task<GameServerCredentials> OnAirAsync(BroadcastWebFactory factory)
    {
        var credentials = await factory.CreateServerAsync();

        await factory.RunAsync(async services =>
        {
            await services.OnAirAsync(credentials.Server, factory.Clock.UtcNow.AddSeconds(-300), 0);
            services.Play(credentials.Server, (HubWebFactory.Player, "Player", LiveTeam.Survivor), (long.Parse(OtherPlayer), "Other", LiveTeam.Infected));
        });

        return credentials;
    }

    private static async Task<int> CreateAsync(BroadcastWebFactory factory, GameServerCredentials credentials)
    {
        using var gameServer = factory.ServerClient(credentials);

        var answer = await AnswerAsync(await gameServer.PostAsJsonAsync(Api, new { communityId = HubWebFactory.Player.ToString(), name = "Player", team = 2 }));

        return answer.GetProperty("id").GetInt32();
    }

    private static Task<JsonElement> AnswerAsync(HttpResponseMessage response)
    {
        return response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static Task SayAsync(BroadcastWebFactory factory, GameServerCredentials credentials, string text)
    {
        return factory.RunAsync(services =>
        {
            var state = services.GetRequiredService<ILiveServerStore>().For(credentials.Server.Id);

            state.AddMessage(new ChatMessageCommand
            {
                CommunityId = OtherPlayer,
                Name = "Other",
                Team = LiveTeam.Infected,
                Public = true,
                Message = text
            });
            state.AddEvent(new TankSpawnedEvent
            {
                Actor = new LivePlayer
                {
                    CommunityId = OtherPlayer,
                    Name = "Other"
                }
            });

            return Task.CompletedTask;
        });
    }

    private static async Task ReadyAsync(BroadcastWebFactory factory)
    {
        factory.Clock.Advance(TimeSpan.FromMinutes(5));

        await factory.RunAsync(services => services.GetRequiredService<IClipService>().PrepareAsync());
    }

    private static Dictionary<string, string> Edit(string description, int before, int after, bool published)
    {
        return new Dictionary<string, string>
        {
            ["Description"] = description,
            ["SecondsBefore"] = before.ToString(),
            ["SecondsAfter"] = after.ToString(),
            ["Published"] = published ? "true" : "false"
        };
    }

    private static Task<Clip> SingleAsync(BroadcastWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Clips.AsNoTracking().SingleAsync());
    }

    private static Task<List<Broadcast>> BroadcastsAsync(BroadcastWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Broadcasts.Include(broadcast => broadcast.Marks).AsNoTracking().ToListAsync());
    }
}
