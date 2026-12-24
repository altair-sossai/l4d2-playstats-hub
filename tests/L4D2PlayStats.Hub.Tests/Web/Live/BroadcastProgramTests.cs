using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Live;

[TestClass]
public class BroadcastProgramTests
{
    private const string SettingsApi = "/api/broadcast/settings";
    private const string TokenApi = "/api/broadcast/youtube-token";
    private const string ClientId = "client-id-of-the-test";
    private const string ClientSecret = "client-secret-of-the-test";
    private const string RefreshToken = "refresh-token-of-the-test";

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
        var again = await administrator.GetStringAsync(keyTab);

        using var program = factory.ProgramClient(token);

        var settings = await program.GetAsync(SettingsApi);

        Assert.AreEqual(keyTab, generated.Headers.Location!.OriginalString);
        Assert.DoesNotContain("id=\"BroadcastToken\"", before);
        Assert.StartsWith("test-server:", token);
        Assert.IsTrue(shown.Headers.CacheControl!.NoStore);
        Assert.DoesNotContain(token, again);
        Assert.AreEqual(HttpStatusCode.OK, settings.StatusCode);
    }

    [TestMethod]
    public async Task TheProgramReadsTheDefaultsOfAServerThatSetNothing()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        using var program = factory.ProgramClient(token);

        var settings = await program.GetStringAsync(SettingsApi);

        Assert.AreEqual("""{"server":"test-server","enabled":false,"title":"{campaign} {score} | {server}","privacy":"Public","minimumPlayers":4,"startAfterSeconds":30,"stopAfterSeconds":300,"delayInSeconds":60,"videoWidth":1920,"videoHeight":1080,"framesPerSecond":60,"videoBitrateInKbps":12000}""", settings);
    }

    [TestMethod]
    public async Task TheProgramReadsWhatTheAdministratorSavedOnTheBroadcastTab()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);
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
            ["delayInSeconds"] = "120",
            ["videoQuality"] = "Hd720",
            ["framesPerSecond"] = "Fps30",
            ["videoBitrateInKbps"] = "5000"
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var program = factory.ProgramClient(token);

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
        Assert.Contains("<option value=\"Hd720\" selected=\"selected\">720p (1280x720)</option>", page);
        Assert.Contains("<option value=\"Fps30\" selected=\"selected\">30</option>", page);
        Assert.Contains("name=\"videoBitrateInKbps\" type=\"number\" min=\"2000\" max=\"20000\" value=\"5000\"", page);
        Assert.AreEqual("""{"server":"test-server","enabled":true,"title":"{server} - {campaign}","privacy":"Unlisted","minimumPlayers":8,"startAfterSeconds":0,"stopAfterSeconds":3600,"delayInSeconds":120,"videoWidth":1280,"videoHeight":720,"framesPerSecond":30,"videoBitrateInKbps":5000}""", settings);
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
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        var form = new Dictionary<string, string>
        {
            ["enabled"] = "false",
            ["videoQuality"] = videoQuality,
            ["framesPerSecond"] = framesPerSecond,
            ["videoBitrateInKbps"] = ""
        };

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var program = factory.ProgramClient(token);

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

        var options = new ServerBroadcastOptions
        {
            Enabled = false,
            Title = null,
            Privacy = BroadcastPrivacy.Public,
            MinimumPlayers = null,
            StartAfterSeconds = null,
            StopAfterSeconds = null,
            DelayInSeconds = null,
            VideoQuality = BroadcastVideoQuality.Hd720,
            FramesPerSecond = BroadcastFramesPerSecond.Fps30,
            VideoBitrateInKbps = 5000
        };

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastOptionsAsync(credentials.Server.Id, options));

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

        var options = new ServerBroadcastOptions
        {
            Enabled = true,
            Title = "{campaign}",
            Privacy = BroadcastPrivacy.Private,
            MinimumPlayers = 4,
            StartAfterSeconds = 10,
            StopAfterSeconds = 60,
            DelayInSeconds = 90,
            VideoQuality = BroadcastVideoQuality.Hd720,
            FramesPerSecond = BroadcastFramesPerSecond.Fps30,
            VideoBitrateInKbps = 5000
        };

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().SetBroadcastOptionsAsync(credentials.Server.Id, options));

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
        var firstToken = await BroadcastTokenAsync(factory, first.Server.Id);
        var secondToken = await BroadcastTokenAsync(factory, second.Server.Id);

        using var anonymous = factory.Client();
        using var gameServer = factory.ServerClient(first);
        using var wrongKey = factory.ProgramClient("test-server:not-the-key");
        using var program = factory.ProgramClient(firstToken);
        using var otherProgram = factory.ProgramClient(secondToken);

        var withoutKey = await anonymous.GetAsync(SettingsApi);
        var withTheKeyOfTheGameServer = await gameServer.GetAsync(SettingsApi);
        var withAWrongKey = await wrongKey.GetAsync(SettingsApi);
        var ofTheOther = await otherProgram.GetStringAsync(SettingsApi);
        var onTheApiOfTheGameServer = await program.GetAsync("/api/broadcast-accounts");

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(first.Server.Id, "Test Server", null, false));

        var disabled = await program.GetAsync(SettingsApi);

        await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(first.Server.Id, "Test Server", null, true));
        await BroadcastTokenAsync(factory, first.Server.Id);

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
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        using var program = factory.ProgramClient(token);
        using var wrongKey = factory.ProgramClient("test-server:not-the-key");

        var read = await program.GetAsync(SettingsApi);
        var refused = await wrongKey.GetAsync(SettingsApi);

        var presence = factory.Services.GetRequiredService<IGameServerPresence>();
        var status = presence.GetStatus(credentials.Server);

        Assert.AreEqual(HttpStatusCode.OK, read.StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.AreEqual(GameServerConnectionState.Waiting, status.State);
    }

    [TestMethod]
    public async Task AServerWithNoBroadcastKeyRefusesEveryKey()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();

        using var program = factory.ProgramClient("test-server:");
        using var guess = factory.ProgramClient("test-server:0000");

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
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        factory.Google.Answer = () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"access_token":"access-of-one-hour","expires_in":3599,"scope":"https://www.googleapis.com/auth/youtube","token_type":"Bearer"}""") };

        using var program = factory.ProgramClient(token);
        using var anonymous = factory.Client();

        var answer = await program.PostAsync(TokenApi, null);
        var body = await answer.Content.ReadAsStringAsync();
        var withoutKey = await anonymous.PostAsync(TokenApi, null);

        Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
        Assert.AreEqual("""{"accessToken":"access-of-one-hour","expiresInSeconds":3599}""", body);
        Assert.AreEqual($"POST https://oauth2.googleapis.com/token client_id={ClientId}&client_secret={ClientSecret}&refresh_token={RefreshToken}&grant_type=refresh_token", factory.Google.Bodies.Single());
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutKey.StatusCode);
    }

    [TestMethod]
    public async Task WithoutTheKeysOfYouTubeTheSiteDoesNotAskGoogle()
    {
        using var factory = new BroadcastWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new BroadcastSettings { YouTubeClientId = ClientId, YouTubeClientSecret = ClientSecret });

        var credentials = await factory.CreateServerAsync();
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        using var program = factory.ProgramClient(token);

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
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        factory.Google.Answer = () => new HttpResponseMessage(status) { Content = new StringContent(content) };

        using var program = factory.ProgramClient(token);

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
        var token = await BroadcastTokenAsync(factory, credentials.Server.Id);

        using var program = factory.ProgramClient(token);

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
            ["Broadcast.YouTubeRefreshToken"] = RefreshToken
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

        await HubWebFactory.PostFormAsync(administrator, "/admin/settings", "/admin/settings", new Dictionary<string, string> { ["Site.Name"] = "Hub", ["RemoveYouTubeKeys"] = "true" });

        var removed = await factory.RunAsync(services => services.GetRequiredService<ISettingsService>().GetAsync<BroadcastSettings>());
        var page = await administrator.GetStringAsync($"/admin/settings?tab={WebConsts.SettingsBroadcastsTab}");

        Assert.AreEqual(ClientId, kept.YouTubeClientId);
        Assert.AreEqual(ClientSecret, kept.YouTubeClientSecret);
        Assert.AreEqual(RefreshToken, kept.YouTubeRefreshToken);
        Assert.IsNull(removed.YouTubeClientId);
        Assert.IsNull(removed.YouTubeClientSecret);
        Assert.IsNull(removed.YouTubeRefreshToken);
        Assert.DoesNotContain("name=\"RemoveYouTubeKeys\"", page);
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

    private static async Task<string> BroadcastTokenAsync(HubWebFactory factory, int id)
    {
        var credentials = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().RegenerateKeyAsync(id, GameServerKey.Broadcast));

        return credentials!.Token;
    }

    private static string Token(string page)
    {
        var start = page.IndexOf("id=\"BroadcastToken\">", StringComparison.Ordinal) + "id=\"BroadcastToken\">".Length;
        var end = page.IndexOf("</pre>", start, StringComparison.Ordinal);

        return page[start..end];
    }
}
