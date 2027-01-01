using System.Net;
using System.Net.Http.Json;
using System.Text.Encodings.Web;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Web.Infrastructure.YouTube;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class BroadcastProgramTests
{
    private const string SettingsApi = "/api/broadcast/settings";
    private const string TokenApi = "/api/broadcast/youtube-token";
    private const string OnAirApi = "/api/broadcast/on-air";
    private const string ServerPage = "/servers/test-server";
    private const string Video = "dQw4w9WgXcQ";
    private const string VideoOnThePage = "id=\"live-broadcast-video-id\" value=\"dQw4w9WgXcQ\"";
    private const string NoVideoOnThePage = "id=\"live-broadcast-video-id\"/>";
    private const string ClientId = "client-id-of-the-test";
    private const string ClientSecret = "client-secret-of-the-test";
    private const string RefreshToken = "refresh-token-of-the-test";
    private const string ChannelUrl = "https://www.youtube.com/@channel-of-the-test";

    [TestMethod]
    public async Task TheAdministratorGeneratesTheBroadcastKeyAndSeesItOnlyOnce()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var keyTab = $"{serverPage}?tab={WebConsts.ServerBroadcastKeyTab}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var before = await administrator.GetStringAsync(keyTab);
        var generated = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast-key", []);
        var shown = await administrator.GetAsync(generated.Headers.Location!.OriginalString);
        var page = await shown.Content.ReadAsStringAsync();
        var token = Token(page);
        var key = token["test-server:".Length..];
        var again = await administrator.GetStringAsync(keyTab);

        using var program = factory.ServerClient(new GameServerCredentials(credentials.Server, key));

        var settings = await program.GetAsync(SettingsApi);

        Assert.AreEqual(keyTab, generated.Headers.Location!.OriginalString);
        Assert.DoesNotContain("id=\"BroadcastToken\"", before);
        Assert.StartsWith("test-server:", token);
        Assert.IsTrue(shown.Headers.CacheControl!.NoStore);
        Assert.DoesNotContain(token, again);
        Assert.AreEqual(HttpStatusCode.OK, settings.StatusCode);
    }

    [TestMethod]
    public async Task TheAdministratorRemovesTheBroadcastKeyAndTheProgramIsRefused()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var keyTab = $"{serverPage}?tab={WebConsts.ServerBroadcastKeyTab}";
        var removeForm = $"action=\"{serverPage}/broadcast-key/delete\"";

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var gameServer = factory.ServerClient(credentials);

        var withoutKey = await administrator.GetStringAsync(keyTab);
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);

        var withKey = await administrator.GetStringAsync(keyTab);
        var before = await program.GetAsync(SettingsApi);
        var removed = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast-key/delete", []);
        var afterRemoving = await administrator.GetStringAsync(removed.Headers.Location!.OriginalString);
        var after = await program.GetAsync(SettingsApi);
        var ofTheGameServer = await gameServer.GetAsync("/api/broadcast-accounts");
        var server = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.DoesNotContain(removeForm, withoutKey);
        Assert.Contains(removeForm, withKey);
        Assert.AreEqual(HttpStatusCode.OK, before.StatusCode);
        Assert.AreEqual(keyTab, removed.Headers.Location!.OriginalString);
        Assert.DoesNotContain(removeForm, afterRemoving);
        Assert.AreEqual(HttpStatusCode.Unauthorized, after.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, ofTheGameServer.StatusCode);
        Assert.IsNull(server!.BroadcastKeyHash);
    }

    [TestMethod]
    public async Task TheProgramReadsTheDefaultsOfAServerThatSetNothing()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);

        var settings = await program.GetStringAsync(SettingsApi);

        Assert.AreEqual("""{"server":"test-server","enabled":false,"title":"{campaign} {score} | {server}","privacy":"Public","minimumPlayers":4,"startAfterSeconds":30,"stopAfterSeconds":300,"maximumPerMatch":3,"delayInSeconds":60,"videoWidth":1920,"videoHeight":1080,"framesPerSecond":60,"videoBitrateInKbps":12000}""", settings);
    }

    [TestMethod]
    public async Task TheProgramReadsWhatTheAdministratorSavedOnTheBroadcastTab()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var broadcastTab = $"{serverPage}?tab={WebConsts.ServerBroadcastTab}";

        var form = new Dictionary<string, string>
        {
            ["enabled"] = "true",
            ["account"] = "",
            ["title"] = " {server} - {campaign} ",
            ["privacy"] = "Unlisted",
            ["minimumPlayers"] = "8",
            ["startAfterSeconds"] = "0",
            ["stopAfterSeconds"] = "3600",
            ["maximumPerMatch"] = "5",
            ["delayInSeconds"] = "120",
            ["videoQuality"] = "Hd720",
            ["framesPerSecond"] = "Fps30",
            ["videoBitrateInKbps"] = "5000"
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var program = factory.ServerClient(broadcast);

        var saved = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", form);
        var page = await administrator.GetStringAsync(broadcastTab);
        var settings = await program.GetStringAsync(SettingsApi);

        Assert.AreEqual(broadcastTab, saved.Headers.Location!.OriginalString);
        Assert.Contains("id=\"BroadcastEnabled\" name=\"enabled\" value=\"true\" checked=\"checked\"", page);
        Assert.Contains("name=\"title\" value=\"{server} - {campaign}\"", page);
        Assert.Contains("<option value=\"Unlisted\" selected=\"selected\">", page);
        Assert.Contains("name=\"minimumPlayers\" type=\"number\" min=\"1\" max=\"30\" value=\"8\"", page);
        Assert.Contains("name=\"startAfterSeconds\" type=\"number\" min=\"0\" max=\"600\" value=\"0\"", page);
        Assert.Contains("name=\"stopAfterSeconds\" type=\"number\" min=\"30\" max=\"3600\" value=\"3600\"", page);
        Assert.Contains("name=\"maximumPerMatch\" type=\"number\" min=\"1\" max=\"10\" value=\"5\"", page);
        Assert.Contains("<option value=\"Hd720\" selected=\"selected\">720p (1280x720)</option>", page);
        Assert.Contains("<option value=\"Fps30\" selected=\"selected\">30</option>", page);
        Assert.Contains("name=\"videoBitrateInKbps\" type=\"number\" min=\"2000\" max=\"20000\" value=\"5000\"", page);
        Assert.AreEqual("""{"server":"test-server","enabled":true,"title":"{server} - {campaign}","privacy":"Unlisted","minimumPlayers":8,"startAfterSeconds":0,"stopAfterSeconds":3600,"maximumPerMatch":5,"delayInSeconds":120,"videoWidth":1280,"videoHeight":720,"framesPerSecond":30,"videoBitrateInKbps":5000}""", settings);
    }

    [TestMethod]
    [DataRow("Hd720", "Fps30", 1280, 720, 30, 4000)]
    [DataRow("Hd720", "Fps60", 1280, 720, 60, 6000)]
    [DataRow("FullHd1080", "Fps30", 1920, 1080, 30, 8000)]
    [DataRow("FullHd1080", "Fps60", 1920, 1080, 60, 12000)]
    [DataRow("Hd720", "", 1280, 720, 60, 6000)]
    [DataRow("", "Fps30", 1920, 1080, 30, 8000)]
    public async Task WithoutAVideoBitrateTheProgramReadsTheOneOfTheQualityAndTheFramesPerSecond(string videoQuality, string framesPerSecond, int width, int height, int rate, int bitrate)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        var form = new Dictionary<string, string>
        {
            ["enabled"] = "false",
            ["videoQuality"] = videoQuality,
            ["framesPerSecond"] = framesPerSecond,
            ["videoBitrateInKbps"] = ""
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var program = factory.ServerClient(broadcast);

        await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", form);

        var settings = await program.GetStringAsync(SettingsApi);

        Assert.EndsWith($"\"videoWidth\":{width},\"videoHeight\":{height},\"framesPerSecond\":{rate},\"videoBitrateInKbps\":{bitrate}}}", settings);
    }

    [TestMethod]
    public async Task TheDefaultVideoOfTheBroadcastIsChosenAgainOnItsTab()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";
        var broadcastTab = $"{serverPage}?tab={WebConsts.ServerBroadcastTab}";

        await factory.RunAsync(services => services.SetBroadcastAsync(credentials.Server.Id, videoQuality: BroadcastVideoQuality.Hd720, framesPerSecond: BroadcastFramesPerSecond.Fps30, videoBitrateInKbps: 5000));

        var form = new Dictionary<string, string>
        {
            ["enabled"] = "false",
            ["videoQuality"] = "",
            ["framesPerSecond"] = "",
            ["videoBitrateInKbps"] = ""
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", form);

        var page = await administrator.GetStringAsync(broadcastTab);
        var server = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.IsNull(server!.BroadcastVideoQuality);
        Assert.IsNull(server.BroadcastFramesPerSecond);
        Assert.IsNull(server.BroadcastVideoBitrateInKbps);
        Assert.Contains("<option value=\"\" selected=\"selected\">Default (1080p)</option>", page);
        Assert.Contains("<option value=\"\" selected=\"selected\">Default (60)</option>", page);
        Assert.Contains("name=\"videoBitrateInKbps\" type=\"number\" min=\"2000\" max=\"20000\">", page);
    }

    [TestMethod]
    [DataRow("minimumPlayers", "0", WebConsts.ServerBroadcastPlayersInvalidMessage)]
    [DataRow("minimumPlayers", "31", WebConsts.ServerBroadcastPlayersInvalidMessage)]
    [DataRow("startAfterSeconds", "601", WebConsts.ServerBroadcastStartAfterInvalidMessage)]
    [DataRow("stopAfterSeconds", "29", WebConsts.ServerBroadcastStopAfterInvalidMessage)]
    [DataRow("stopAfterSeconds", "five minutes", WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow("maximumPerMatch", "0", WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage)]
    [DataRow("maximumPerMatch", "11", WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage)]
    [DataRow("maximumPerMatch", "a few", WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow("privacy", "Friends", WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow("videoQuality", "4k", WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow("framesPerSecond", "120", WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow("videoBitrateInKbps", "100", WebConsts.ServerBroadcastVideoBitrateInvalidMessage)]
    [DataRow("videoBitrateInKbps", "20001", WebConsts.ServerBroadcastVideoBitrateInvalidMessage)]
    [DataRow("videoBitrateInKbps", "the best", WebConsts.ServerBroadcastValueInvalidMessage)]
    public async Task AValueOfTheBroadcastOutsideItsLimitsIsRefusedAndNothingIsSaved(string field, string value, string message)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        await factory.RunAsync(services => services.SetBroadcastAsync(credentials.Server.Id, enabled: true, title: "{campaign}", privacy: BroadcastPrivacy.Private, minimumPlayers: 4, startAfterSeconds: 10, stopAfterSeconds: 60, maximumPerMatch: 2, delayInSeconds: 90, videoQuality: BroadcastVideoQuality.Hd720, framesPerSecond: BroadcastFramesPerSecond.Fps30, videoBitrateInKbps: 5000));

        var form = new Dictionary<string, string>
        {
            ["enabled"] = "false",
            [field] = value
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var refused = await HubWebFactory.PostFormAsync(administrator, serverPage, $"{serverPage}/broadcast", form);
        var page = await administrator.GetStringAsync(refused.Headers.Location!.OriginalString);
        var server = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.Contains(message, page);
        Assert.IsTrue(server!.BroadcastEnabled);
        Assert.AreEqual("{campaign}", server.BroadcastTitle);
        Assert.AreEqual(BroadcastPrivacy.Private, server.BroadcastPrivacy);
        Assert.AreEqual(4, server.BroadcastMinimumPlayers);
        Assert.AreEqual(10, server.BroadcastStartAfterSeconds);
        Assert.AreEqual(60, server.BroadcastStopAfterSeconds);
        Assert.AreEqual(2, server.BroadcastMaximumPerMatch);
        Assert.AreEqual(90, server.BroadcastDelayInSeconds);
        Assert.AreEqual(BroadcastVideoQuality.Hd720, server.BroadcastVideoQuality);
        Assert.AreEqual(BroadcastFramesPerSecond.Fps30, server.BroadcastFramesPerSecond);
        Assert.AreEqual(5000, server.BroadcastVideoBitrateInKbps);
    }

    [TestMethod]
    public async Task OnlyTheBroadcastKeyOfAnEnabledServerReadsItsSettings()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var first = await factory.CreateServerAsync();
        var second = await factory.CreateServerAsync("Second");
        var firstBroadcast = await BroadcastKeyAsync(factory, first.Server.Id);
        var secondBroadcast = await BroadcastKeyAsync(factory, second.Server.Id);

        using var anonymous = factory.Client();
        using var gameServer = factory.ServerClient(first);
        using var wrongKey = factory.ServerClient(new GameServerCredentials(first.Server, "not-the-key"));
        using var program = factory.ServerClient(firstBroadcast);
        using var otherProgram = factory.ServerClient(secondBroadcast);

        var withoutKey = await anonymous.GetAsync(SettingsApi);
        var withTheKeyOfTheGameServer = await gameServer.GetAsync(SettingsApi);
        var withAWrongKey = await wrongKey.GetAsync(SettingsApi);
        var ofTheOther = await otherProgram.GetStringAsync(SettingsApi);
        var onTheApiOfTheGameServer = await program.GetAsync("/api/broadcast-accounts");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(first.Server.Id, "Test Server", null, false));

        var disabled = await program.GetAsync(SettingsApi);

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(first.Server.Id, "Test Server", null, true));
        await BroadcastKeyAsync(factory, first.Server.Id);

        var afterANewKey = await program.GetAsync(SettingsApi);

        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutKey.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, withTheKeyOfTheGameServer.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, withAWrongKey.StatusCode);
        Assert.Contains("\"server\":\"second\"", ofTheOther);
        Assert.AreEqual(HttpStatusCode.Unauthorized, onTheApiOfTheGameServer.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, disabled.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, afterANewKey.StatusCode);
    }

    [TestMethod]
    public async Task TheBroadcastKeyDoesNotChangeTheStatusOfTheServer()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);
        using var wrongKey = factory.ServerClient(new GameServerCredentials(credentials.Server, "not-the-key"));

        var read = await program.GetAsync(SettingsApi);
        var refused = await wrongKey.GetAsync(SettingsApi);

        var presence = factory.Services.GetRequiredService<IGameServerPresence>();
        var status = presence.GetStatus(credentials.Server);

        Assert.AreEqual(HttpStatusCode.OK, read.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.AreEqual(GameServerConnectionState.Waiting, status.State);
    }

    [TestMethod]
    public async Task EveryRefusalOfTheProgramHasTheSameAnswerAndTheGameServerStillGetsTheReason()
    {
        const string refusal = """{"error":"Unauthorized"}""";

        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var first = await factory.CreateServerAsync();
        var second = await factory.CreateServerAsync("Second");
        var secondBroadcast = await BroadcastKeyAsync(factory, second.Server.Id);

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(second.Server.Id, "Second", null, false));

        using var anonymous = factory.Client();
        using var wrongKey = factory.ServerClient(new GameServerCredentials(first.Server, "not-the-key"));
        using var unknown = factory.Client();
        using var disabled = factory.ServerClient(secondBroadcast);

        unknown.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "no-such-server:not-the-key");

        var withoutKey = await anonymous.GetAsync(SettingsApi);
        var withAWrongKey = await wrongKey.GetAsync(SettingsApi);
        var ofAnUnknownServer = await unknown.GetAsync(SettingsApi);
        var ofADisabledServer = await disabled.GetAsync(SettingsApi);
        var onTheApiOfTheGameServer = await wrongKey.GetAsync("/api/broadcast-accounts");

        Assert.AreEqual(refusal, await withoutKey.Content.ReadAsStringAsync());
        Assert.AreEqual(refusal, await withAWrongKey.Content.ReadAsStringAsync());
        Assert.AreEqual(refusal, await ofAnUnknownServer.Content.ReadAsStringAsync());
        Assert.AreEqual(refusal, await ofADisabledServer.Content.ReadAsStringAsync());
        Assert.AreEqual(HttpStatusCode.Unauthorized, ofADisabledServer.StatusCode);
        Assert.AreEqual("""{"error":"InvalidKey"}""", await onTheApiOfTheGameServer.Content.ReadAsStringAsync());
    }

    [TestMethod]
    public async Task TheBroadcastKeyTabShowsTheLastRequestOfTheProgram()
    {
        const string lastRequest = "Last request of the program that broadcasts, since the site started: 2026-11-15 12:00:00Z";

        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);
        var keyTab = $"/admin/servers/{credentials.Server.Id}?tab={WebConsts.ServerBroadcastKeyTab}";

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var wrongKey = factory.ServerClient(new GameServerCredentials(credentials.Server, "not-the-key"));
        using var program = factory.ServerClient(broadcast);

        await wrongKey.GetAsync(SettingsApi);

        var before = await administrator.GetStringAsync(keyTab);

        await program.GetAsync(SettingsApi);

        var after = await administrator.GetStringAsync(keyTab);

        Assert.DoesNotContain("Last request of the program", before);
        Assert.Contains(lastRequest, after);
    }

    [TestMethod]
    public async Task AServerWithNoBroadcastKeyRefusesEveryKey()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        using var program = factory.ServerClient(new GameServerCredentials(credentials.Server, ""));
        using var guess = factory.ServerClient(new GameServerCredentials(credentials.Server, "0000"));

        var empty = await program.GetAsync(SettingsApi);
        var guessed = await guess.GetAsync(SettingsApi);

        Assert.IsNull(credentials.Server.BroadcastKeyHash);
        Assert.AreEqual(HttpStatusCode.Unauthorized, empty.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, guessed.StatusCode);
    }

    [TestMethod]
    public async Task TheSiteAsksGoogleForTheAccessWithTheSavedKeysAndGivesTheProgramOnlyTheAccess()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"access_token":"access-of-one-hour","expires_in":3599,"scope":"https://www.googleapis.com/auth/youtube","token_type":"Bearer"}""") };

        using var program = factory.ServerClient(broadcast);
        using var anonymous = factory.Client();

        var answer = await program.PostAsync(TokenApi, null);
        var body = await answer.Content.ReadAsStringAsync();
        var withoutKey = await anonymous.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
        Assert.AreEqual("""{"accessToken":"access-of-one-hour","expiresInSeconds":3599}""", body);
        Assert.IsTrue(answer.Headers.CacheControl!.NoStore);
        Assert.AreEqual($"POST https://oauth2.googleapis.com/token client_id={ClientId}&client_secret={ClientSecret}&refresh_token={RefreshToken}&grant_type=refresh_token", factory.Google.Bodies.Single());
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutKey.StatusCode);
    }

    [TestMethod]
    public async Task TheSiteKeepsTheAccessAndAsksGoogleAgainOnlyWhenItIsAboutToExpire()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = GoogleAccess;

        using var program = factory.ServerClient(broadcast);

        var first = await program.PostAsync(TokenApi, null);

        factory.Clock.Advance(TimeSpan.FromMinutes(10));

        var kept = await program.PostAsync(TokenApi, null);
        var keptBody = await kept.Content.ReadAsStringAsync();
        var askedWhileKept = factory.Google.Bodies.Count;

        factory.Clock.Advance(TimeSpan.FromSeconds(3599 - 600 - WebConsts.YouTubeTokenRenewInMinutes * 60));

        var renewed = await program.PostAsync(TokenApi, null);
        var renewedBody = await renewed.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, first.StatusCode);
        Assert.AreEqual("""{"accessToken":"access-of-one-hour","expiresInSeconds":2999}""", keptBody);
        Assert.AreEqual(1, askedWhileKept);
        Assert.AreEqual("""{"accessToken":"access-of-one-hour","expiresInSeconds":3599}""", renewedBody);
        Assert.HasCount(2, factory.Google.Bodies);
    }

    [TestMethod]
    public async Task AfterTheKeysChangeTheKeptAccessIsNotGivenAndGoogleIsAskedAgain()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = GoogleAccess;

        using var program = factory.ServerClient(broadcast);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await program.PostAsync(TokenApi, null);
        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub" });

        var withTheSameKeys = await program.PostAsync(TokenApi, null);
        var askedWithTheSameKeys = factory.Google.Bodies.Count;

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeRefreshToken"] = "another-refresh-token" });

        var answer = await program.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.OK, withTheSameKeys.StatusCode);
        Assert.AreEqual(1, askedWithTheSameKeys);
        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
        Assert.HasCount(2, factory.Google.Bodies);
        Assert.Contains("refresh_token=another-refresh-token", factory.Google.Bodies[1]);
    }

    [TestMethod]
    [DataRow("another-client-id", ClientSecret, RefreshToken)]
    [DataRow(ClientId, "another-client-secret", RefreshToken)]
    [DataRow(ClientId, ClientSecret, "another-refresh-token")]
    public async Task AnAccessKeptByARequestThatStartedWithTheOldKeysIsNotGivenWithTheNewKeys(string oldClientId, string oldClientSecret, string oldRefreshToken)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);
        var cache = factory.Services.GetRequiredService<YouTubeTokenCache>();

        var oldKeys = new BroadcastSettings
        {
            YouTubeClientId = oldClientId,
            YouTubeClientSecret = oldClientSecret,
            YouTubeRefreshToken = oldRefreshToken
        };

        factory.Google.Answer = GoogleAccess;

        using var program = factory.ServerClient(broadcast);

        cache.Keep(new YouTubeTokenAnswer(YouTubeTokenStatus.Success, "access-of-the-old-keys", 3599), oldKeys);

        var answer = await program.PostAsync(TokenApi, null);
        var body = await answer.Content.ReadAsStringAsync();

        Assert.AreEqual("""{"accessToken":"access-of-one-hour","expiresInSeconds":3599}""", body);
        Assert.AreEqual($"POST https://oauth2.googleapis.com/token client_id={ClientId}&client_secret={ClientSecret}&refresh_token={RefreshToken}&grant_type=refresh_token", factory.Google.Bodies.Single());
    }

    [TestMethod]
    public async Task ARefusalOfGoogleIsNotKept()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = () => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent("""{"error":"invalid_grant"}""") };

        using var program = factory.ServerClient(broadcast);

        var refused = await program.PostAsync(TokenApi, null);

        factory.Google.Answer = GoogleAccess;

        var answer = await program.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.BadGateway, refused.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
        Assert.HasCount(2, factory.Google.Bodies);
    }

    [TestMethod]
    public async Task EachAccessGivenIsLoggedWithTheServerAndWithoutTheAccess()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = GoogleAccess;

        using var program = factory.ServerClient(broadcast);

        await program.PostAsync(TokenApi, null);
        await program.PostAsync(TokenApi, null);

        var given = factory.Logs.Entries.Where(entry => entry.Message.StartsWith("Access to the YouTube channel given", StringComparison.Ordinal)).ToList();
        var withTheAccess = factory.Logs.Entries.Where(entry => entry.Message.Contains("access-of-one-hour") || entry.Message.Contains(broadcast.Key)).ToList();

        Assert.HasCount(2, given);
        Assert.AreEqual(LogLevel.Information, given[0].Level);
        Assert.Contains("test-server", given[0].Message);
        Assert.IsEmpty(withTheAccess);
    }

    [TestMethod]
    public async Task AProgramPastTheLimitOfRequestsWaitsWithTooManyRequests()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var first = await factory.CreateServerAsync();
        var second = await factory.CreateServerAsync("Second");
        var firstBroadcast = await BroadcastKeyAsync(factory, first.Server.Id);
        var secondBroadcast = await BroadcastKeyAsync(factory, second.Server.Id);

        using var program = factory.ServerClient(firstBroadcast);
        using var otherProgram = factory.ServerClient(secondBroadcast);
        using var gameServer = factory.ServerClient(first);

        for (var request = 0; request < WebConsts.BroadcastApiRequestsPerMinute; request++)
            Assert.AreEqual(HttpStatusCode.OK, (await program.GetAsync(SettingsApi)).StatusCode);

        using var limited = await program.GetAsync(SettingsApi);
        using var limitedToken = await program.PostAsync(TokenApi, null);
        using var ofAnotherServer = await otherProgram.GetAsync(SettingsApi);
        using var pluginApi = await gameServer.GetAsync("/api/broadcast-accounts");

        var fromAnotherAddress = await factory.Server.SendAsync(context =>
        {
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = SettingsApi;
            context.Request.Headers.Authorization = firstBroadcast.Token;
            context.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.7");
        });

        Assert.AreEqual(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.IsNotNull(limited.Headers.RetryAfter);
        Assert.AreEqual(HttpStatusCode.TooManyRequests, limitedToken.StatusCode);
        Assert.AreEqual(HttpStatusCode.TooManyRequests, ofAnotherServer.StatusCode);
        Assert.AreEqual(StatusCodes.Status200OK, fromAnotherAddress.Response.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, pluginApi.StatusCode);
    }

    [TestMethod]
    public async Task AClientThatChangesTheServerAtEachRequestIsLimitedToo()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        using var client = factory.Client();

        for (var request = 0; request < WebConsts.BroadcastApiRequestsPerMinute; request++)
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, SettingsApi);

            message.Headers.TryAddWithoutValidation("Authorization", $"made-up-server-{request}:not-the-key");

            using var refused = await client.SendAsync(message);

            Assert.AreEqual(HttpStatusCode.Unauthorized, refused.StatusCode);
        }

        using var oneMore = new HttpRequestMessage(HttpMethod.Get, SettingsApi);

        oneMore.Headers.TryAddWithoutValidation("Authorization", "one-more-made-up-server:not-the-key");

        using var limited = await client.SendAsync(oneMore);

        Assert.AreEqual(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.IsNotNull(limited.Headers.RetryAfter);
    }

    [TestMethod]
    public async Task WithoutTheKeysOfYouTubeTheSiteDoesNotAskGoogle()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new BroadcastSettings { YouTubeClientId = ClientId, YouTubeClientSecret = ClientSecret });

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);

        var answer = await program.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.Conflict, answer.StatusCode);
        Assert.AreEqual("""{"error":"NotConfigured"}""", await answer.Content.ReadAsStringAsync());
        Assert.IsEmpty(factory.Google.Bodies);
    }

    [TestMethod]
    [DataRow(HttpStatusCode.BadRequest, """{"error":"invalid_grant","error_description":"Token has been expired or revoked."}""")]
    [DataRow(HttpStatusCode.OK, """{"token_type":"Bearer"}""")]
    [DataRow(HttpStatusCode.BadGateway, "<html>bad gateway</html>")]
    public async Task WhenGoogleRefusesTheKeysTheProgramGetsNoAccess(HttpStatusCode status, string content)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        factory.Google.Answer = () => new HttpResponseMessage(status) { Content = new StringContent(content) };

        using var program = factory.ServerClient(broadcast);

        var answer = await program.PostAsync(TokenApi, null);
        var body = await answer.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.BadGateway, answer.StatusCode);
        Assert.AreEqual("""{"error":"Refused"}""", body);
    }

    [TestMethod]
    public async Task WhenGoogleCannotBeReachedTheProgramGetsNoAccess()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);

        var answer = await program.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.BadGateway, answer.StatusCode);
    }

    [TestMethod]
    public async Task TheAdministratorSavesTheKeysOfYouTubeAndTheyAreKeptEncryptedAndNeverWrittenBack()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var form = new Dictionary<string, string>
        {
            ["Site.Name"] = "Hub",
            ["tab"] = WebConsts.SettingsBroadcastsTab,
            ["Broadcast.YouTubeClientId"] = $" {ClientId} ",
            ["Broadcast.YouTubeClientSecret"] = ClientSecret,
            ["Broadcast.YouTubeRefreshToken"] = RefreshToken,
            ["Broadcast.MatchVideosShown"] = "false",
            ["Broadcast.MatchVideoLeadInSeconds"] = "15",
            ["Broadcast.PositionAdjustmentInSeconds"] = "-7"
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", form);
        var page = await administrator.GetStringAsync(saved.Headers.Location!.OriginalString);
        var settings = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());
        var stored = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Settings.AsNoTracking().Where(setting => setting.Key == nameof(BroadcastSettings)).Select(setting => setting.Value).SingleAsync());

        Assert.AreEqual($"/admin/settings?tab={WebConsts.SettingsBroadcastsTab}", saved.Headers.Location!.OriginalString);
        Assert.AreEqual(ClientId, settings.YouTubeClientId);
        Assert.AreEqual(ClientSecret, settings.YouTubeClientSecret);
        Assert.AreEqual(RefreshToken, settings.YouTubeRefreshToken);
        Assert.IsFalse(settings.MatchVideosShown);
        Assert.AreEqual(15, settings.MatchVideoLeadInSeconds);
        Assert.AreEqual(-7, settings.PositionAdjustmentInSeconds);
        Assert.DoesNotContain(ClientSecret, stored);
        Assert.DoesNotContain(RefreshToken, stored);
        Assert.Contains($"name=\"Broadcast.YouTubeClientId\" value=\"{ClientId}\"", page);
        Assert.DoesNotContain(ClientSecret, page);
        Assert.DoesNotContain(RefreshToken, page);
        Assert.Contains("name=\"RemoveYouTubeKeys\"", page);
    }

    [TestMethod]
    public async Task EmptyKeysOfYouTubeKeepTheSavedOnesAndRemoveClearsThem()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeClientId"] = "", ["Broadcast.YouTubeClientSecret"] = "", ["Broadcast.YouTubeRefreshToken"] = "" });

        var kept = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["RemoveYouTubeKeys"] = "true", ["Broadcast.PositionAdjustmentInSeconds"] = "4" });

        var removed = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());
        var page = await administrator.GetStringAsync($"/admin/settings?tab={WebConsts.SettingsBroadcastsTab}");

        Assert.AreEqual(ClientId, kept.YouTubeClientId);
        Assert.AreEqual(ClientSecret, kept.YouTubeClientSecret);
        Assert.AreEqual(RefreshToken, kept.YouTubeRefreshToken);
        Assert.IsNull(removed.YouTubeClientId);
        Assert.IsNull(removed.YouTubeClientSecret);
        Assert.IsNull(removed.YouTubeRefreshToken);
        Assert.IsTrue(removed.MatchVideosShown);
        Assert.AreEqual(4, removed.PositionAdjustmentInSeconds);
        Assert.DoesNotContain("name=\"RemoveYouTubeKeys\"", page);
    }

    [TestMethod]
    public async Task AnAddressOfTheChannelWithAnAccentReachesTheVisitorEncoded()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = "https://www.youtube.com/@canal-do-jo\u00e3o" });

        var answer = await visitor.GetAsync(WebConsts.YouTubeShortUrl);

        Assert.AreEqual(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.AreEqual("https://www.youtube.com/@canal-do-jo%C3%A3o", answer.Headers.Location!.OriginalString);
    }

    [TestMethod]
    public async Task TheAddressOfTheChannelTakesTheVisitorToYouTube()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var withoutAnAddress = await visitor.GetAsync(WebConsts.YouTubeUrl);

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = $" {ChannelUrl} " });

        var byTheName = await visitor.GetAsync(WebConsts.YouTubeUrl);
        var byTheShortName = await visitor.GetAsync(WebConsts.YouTubeShortUrl);
        var page = await administrator.GetStringAsync($"/admin/settings?tab={WebConsts.SettingsBroadcastsTab}");

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = "" });

        var afterItWasEmptied = await visitor.GetAsync(WebConsts.YouTubeShortUrl);

        Assert.AreEqual(HttpStatusCode.NotFound, withoutAnAddress.StatusCode);
        Assert.AreEqual(HttpStatusCode.Redirect, byTheName.StatusCode);
        Assert.AreEqual(ChannelUrl, byTheName.Headers.Location!.OriginalString);
        Assert.AreEqual(HttpStatusCode.Redirect, byTheShortName.StatusCode);
        Assert.AreEqual(ChannelUrl, byTheShortName.Headers.Location!.OriginalString);
        Assert.Contains($"name=\"Broadcast.YouTubeChannelUrl\" value=\"{ChannelUrl}\"", page);
        Assert.AreEqual(HttpStatusCode.NotFound, afterItWasEmptied.StatusCode);
    }

    [TestMethod]
    [DataRow("http://www.youtube.com/@channel")]
    [DataRow("javascript:alert(1)")]
    [DataRow("//example.com")]
    [DataRow("/players")]
    [DataRow("youtube.com/@channel")]
    public async Task AnAddressOfTheChannelThatIsNotHttpsKeepsTheSavedOne(string address)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = ChannelUrl });

        var saved = await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = address });
        var page = await administrator.GetStringAsync(saved.Headers.Location!.OriginalString);
        var settings = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());

        Assert.AreEqual(ChannelUrl, settings.YouTubeChannelUrl);
        Assert.Contains(HtmlEncoder.Default.Encode(WebConsts.YouTubeChannelUrlInvalidMessage), page);
    }

    [TestMethod]
    public async Task RemovingTheKeysOfYouTubeKeepsTheAddressOfTheChannel()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(Keys());

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = ChannelUrl, ["RemoveYouTubeKeys"] = "true" });

        var settings = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());

        Assert.AreEqual(ChannelUrl, settings.YouTubeChannelUrl);
        Assert.IsNull(settings.YouTubeClientId);
        Assert.IsNull(settings.YouTubeClientSecret);
        Assert.IsNull(settings.YouTubeRefreshToken);
    }

    [TestMethod]
    public async Task TheVideoOnTheAirIsOnThePageOfTheServerUntilTheProgramSaysItEnded()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);
        using var visitor = factory.Client();

        var before = await visitor.GetStringAsync(ServerPage);
        var told = await program.PutAsJsonAsync(OnAirApi, new { videoId = Video });
        var onAir = await visitor.GetStringAsync(ServerPage);
        var header = await visitor.GetStringAsync($"{ServerPage}/header");
        var ended = await program.DeleteAsync(OnAirApi);
        var after = await visitor.GetStringAsync($"{ServerPage}/header");

        Assert.Contains(NoVideoOnThePage, before);
        Assert.AreEqual(HttpStatusCode.NoContent, told.StatusCode);
        Assert.Contains(VideoOnThePage, onAir);
        Assert.Contains(VideoOnThePage, header);
        Assert.AreEqual(HttpStatusCode.NoContent, ended.StatusCode);
        Assert.Contains(NoVideoOnThePage, after);
    }

    [TestMethod]
    public async Task AVideoTheProgramStoppedTellingAboutLeavesThePageOfTheServer()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);
        using var visitor = factory.Client();

        await program.PutAsJsonAsync(OnAirApi, new { videoId = Video });

        factory.Clock.Advance(TimeSpan.FromSeconds(CoreConsts.GameServerBroadcastOnAirWindowInSeconds));

        var withinTheWindow = await visitor.GetStringAsync($"{ServerPage}/header");

        await program.PutAsJsonAsync(OnAirApi, new { videoId = Video });

        factory.Clock.Advance(TimeSpan.FromSeconds(CoreConsts.GameServerBroadcastOnAirWindowInSeconds));

        var toldAgain = await visitor.GetStringAsync($"{ServerPage}/header");

        factory.Clock.Advance(TimeSpan.FromSeconds(1));

        var forgotten = await visitor.GetStringAsync($"{ServerPage}/header");

        Assert.Contains(VideoOnThePage, withinTheWindow);
        Assert.Contains(VideoOnThePage, toldAgain);
        Assert.Contains(NoVideoOnThePage, forgotten);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("abc")]
    [DataRow("dQw4w9WgXcQ\"><script>")]
    [DataRow("https://www.youtube.com/watch?v=dQw4w9WgXcQ")]
    public async Task AVideoThatIsNotAnIdentifierOfYouTubeIsRefused(string video)
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var program = factory.ServerClient(broadcast);
        using var visitor = factory.Client();

        var told = await program.PutAsJsonAsync(OnAirApi, new { videoId = video });
        var withoutAVideo = await program.PutAsJsonAsync(OnAirApi, new { });
        var header = await visitor.GetStringAsync($"{ServerPage}/header");

        var reason = await withoutAVideo.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.BadRequest, told.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, withoutAVideo.StatusCode);
        Assert.Contains(WebConsts.BroadcastVideoIdInvalidMessage, reason);
        Assert.Contains(NoVideoOnThePage, header);
    }

    [TestMethod]
    public async Task TheVideoOfAPrivateBroadcastIsNotShownOnThePageOfTheServer()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var broadcast = await BroadcastKeyAsync(factory, credentials.Server.Id);

        await factory.RunAsync(services => services.SetBroadcastAsync(credentials.Server.Id, enabled: true, privacy: BroadcastPrivacy.Private));

        using var program = factory.ServerClient(broadcast);
        using var visitor = factory.Client();

        var told = await program.PutAsJsonAsync(OnAirApi, new { videoId = Video });
        var page = await visitor.GetStringAsync(ServerPage);

        Assert.AreEqual(HttpStatusCode.NoContent, told.StatusCode);
        Assert.Contains(NoVideoOnThePage, page);
    }

    [TestMethod]
    public async Task OnlyTheProgramThatBroadcastsSaysWhatIsOnTheAir()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        await BroadcastKeyAsync(factory, credentials.Server.Id);

        using var gameServer = factory.ServerClient(credentials);
        using var visitor = factory.Client();

        var ofTheGameServer = await gameServer.PutAsJsonAsync(OnAirApi, new { videoId = Video });
        var ofAVisitor = await visitor.PutAsJsonAsync(OnAirApi, new { videoId = Video });
        var ended = await visitor.DeleteAsync(OnAirApi);
        var header = await visitor.GetStringAsync($"{ServerPage}/header");

        Assert.AreEqual(HttpStatusCode.Unauthorized, ofTheGameServer.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, ofAVisitor.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, ended.StatusCode);
        Assert.Contains(NoVideoOnThePage, header);
    }

    [TestMethod]
    public async Task ThePageOfTheServerAsksToSubscribeOnlyWhenTheSiteKnowsItsChannel()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.CreateServerAsync();

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var withoutAChannel = await visitor.GetStringAsync(ServerPage);

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["Broadcast.YouTubeChannelUrl"] = ChannelUrl });

        var withAChannel = await visitor.GetStringAsync(ServerPage);

        Assert.Contains("id=\"live-broadcast\"", withoutAChannel);
        Assert.DoesNotContain("sub_confirmation", withoutAChannel);
        Assert.Contains($"href=\"{ChannelUrl}?sub_confirmation=1\"", withAChannel);
    }

    private static BroadcastSettings Keys()
    {
        return new BroadcastSettings
        {
            YouTubeClientId = ClientId,
            YouTubeClientSecret = ClientSecret,
            YouTubeRefreshToken = RefreshToken
        };
    }

    private static HttpResponseMessage GoogleAccess()
    {
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"access_token":"access-of-one-hour","expires_in":3599,"token_type":"Bearer"}""") };
    }

    private static async Task<GameServerCredentials> BroadcastKeyAsync(HubWebFactory factory, int id)
    {
        var credentials = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(id, GameServerKey.Broadcast));

        return credentials!;
    }

    private static string Token(string page)
    {
        var start = page.IndexOf("id=\"BroadcastToken\">", StringComparison.Ordinal) + "id=\"BroadcastToken\">".Length;
        var end = page.IndexOf("</pre>", start, StringComparison.Ordinal);

        return page[start..end];
    }
}
