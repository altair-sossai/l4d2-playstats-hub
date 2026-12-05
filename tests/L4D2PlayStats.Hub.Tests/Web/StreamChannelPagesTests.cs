using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Web.Live;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class StreamChannelPagesTests
{
    private const string Page = "/channels";
    private const string AdminPage = "/admin/channels";
    private const long Streamer = 76561198000000001;

    [TestMethod]
    public async Task APlayerSendsAChannelThatShowsOnTheirPageAfterTheAdministrationApprovesIt()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var empty = await player.GetStringAsync(Page);

        Assert.Contains("data-target=\"#stream-ask-twitch\"", empty);
        Assert.Contains($"action=\"{Page}/Twitch\" data-confirm=\"", empty);

        var asked = await HubWebFactory.PostFormAsync(player, Page, $"{Page}/Twitch", new Dictionary<string, string> { ["link"] = "https://www.twitch.tv/PlayerOne" });
        var waiting = await player.GetStringAsync(Page);
        var channel = await SingleAsync(factory);
        var requests = await administrator.GetStringAsync(AdminPage);
        var before = await visitor.GetStringAsync($"/player/{HubWebFactory.Player}");

        Assert.AreEqual(Page, asked.Headers.Location!.OriginalString);
        Assert.Contains("Waiting for the administration", waiting);
        Assert.DoesNotContain("data-target=\"#stream-ask-twitch\"", waiting);
        Assert.Contains($"action=\"{Page}/Twitch/remove\"", waiting);
        Assert.DoesNotContain($"action=\"{Page}/Twitch/hide\"", waiting);
        Assert.Contains($"action=\"{AdminPage}/{channel.Id}/approve\" data-confirm=\"", requests);
        Assert.Contains($"action=\"{AdminPage}/{channel.Id}/refuse\" data-confirm=\"", requests);
        Assert.Contains("https://www.twitch.tv/playerone", requests);
        Assert.DoesNotContain("class=\"stream-chip\"", before);

        var approved = await HubWebFactory.PostFormAsync(administrator, AdminPage, $"{AdminPage}/{channel.Id}/approve", new Dictionary<string, string> { ["returnUrl"] = AdminPage });
        var after = await visitor.GetStringAsync($"/player/{HubWebFactory.Player}");
        var mine = await player.GetStringAsync($"/player/{HubWebFactory.Player}");
        var page = await player.GetStringAsync(Page);

        Assert.AreEqual(AdminPage, approved.Headers.Location!.OriginalString);
        Assert.Contains("class=\"stream-chip\" href=\"https://www.twitch.tv/playerone\"", after);
        Assert.DoesNotContain("Manage channels", after);
        Assert.Contains($"href=\"{Page}\">Manage channels</a>", mine);
        Assert.Contains($"action=\"{Page}/Twitch/hide\"", page);
        Assert.Contains($"action=\"{Page}/Twitch/remove\"", page);

        await HubWebFactory.PostFormAsync(player, Page, $"{Page}/Twitch/hide", new Dictionary<string, string>());
        var hidden = await visitor.GetStringAsync($"/player/{HubWebFactory.Player}");

        Assert.DoesNotContain("class=\"stream-chip\"", hidden);
        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().StreamChannels.CountAsync(item => item.Request != null)));
        Assert.Contains($"action=\"{Page}/Twitch/show\"", await player.GetStringAsync(Page));
    }

    [TestMethod]
    public async Task AWrongLinkIsRefusedWithAMessage()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);

        await HubWebFactory.PostFormAsync(player, Page, $"{Page}/Kick", new Dictionary<string, string> { ["link"] = "https://www.twitch.tv/someone" });
        var page = await player.GetStringAsync(Page);

        Assert.Contains("This is not a link to a channel of the chosen platform.", page);
        Assert.IsFalse(await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().StreamChannels.AnyAsync()));
    }

    [TestMethod]
    public async Task ABannedPlayerCannotAskAndSeesWhy()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);

        await factory.RunAsync(services => services.BanAsync(HubWebFactory.Player, BanScopes.StreamChannels, "Spam"));

        var page = await player.GetStringAsync(Page);

        Assert.Contains("data-banned-from=\"StreamChannels\"", page);
        Assert.DoesNotContain("data-target=\"#stream-ask-twitch\"", page);
    }

    [TestMethod]
    public async Task ThePagesAreGoneWhenTheModuleIsOff()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var mine = await player.GetAsync(Page);
        var admin = await administrator.GetAsync(AdminPage);
        var overview = await administrator.GetStringAsync("/admin");

        Assert.AreEqual(HttpStatusCode.NotFound, mine.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, admin.StatusCode);
        Assert.DoesNotContain($"href=\"{AdminPage}\"", overview);
    }

    [TestMethod]
    public async Task TheServerPageInvitesToFollowThePlayersWhoStream()
    {
        using var factory = new LiveWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, StreamChannels = true });
        await factory.CreateServerAsync("First");
        await ApproveAsync(factory, Streamer, StreamPlatform.YouTube, "youtube.com/@alicelive");
        await factory.RunAsync(services =>
        {
            var server = services.GetRequiredService<HubDbContext>().GameServers.Single();

            services.GetRequiredService<ILiveDataService>().UpdatePlayers(server, new PlayersCommand
            {
                Survivors = [new LiveSurvivor { CommunityId = Streamer.ToString(), Name = "AliceTheSurvivor", IsPlayerAlive = true, PermanentHealth = 80 }],
                Infecteds = [new LiveInfected { CommunityId = "76561198000000002", Name = "BobTheHunter", IsPlayerAlive = true, Health = 250, MaxHealth = 250 }]
            });

            return Task.CompletedTask;
        });

        factory.PassTheDelay();

        var players = await client.GetStringAsync("/servers/first/players");
        var live = await client.GetStringAsync("/servers/first");

        Assert.Contains("Follow live", players);
        Assert.Contains("Follow AliceTheSurvivor", players);
        Assert.Contains("class=\"stream-live-icon\" href=\"https://www.youtube.com/@alicelive/live\"", players);
        Assert.Contains("<span>@alicelive</span>", players);
        Assert.DoesNotContain("Follow BobTheHunter", players);
        Assert.Contains("Follow AliceTheSurvivor", live);

        await factory.RunAsync(services => services.BanAsync(Streamer, BanScopes.StreamChannels, "Spam"));

        var banned = await client.GetStringAsync("/servers/first/players");

        Assert.DoesNotContain("Follow live", banned);
        Assert.DoesNotContain("stream-live-icon", banned);
    }

    private static async Task<HubWebFactory> FactoryAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, StreamChannels = true });

        return factory;
    }

    private static Task<StreamChannel> SingleAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().StreamChannels.AsNoTracking().SingleAsync());
    }

    private static async Task ApproveAsync(HubWebFactory factory, long communityId, StreamPlatform platform, string link)
    {
        await factory.RunAsync(services => services.GetRequiredService<IStreamChannelService>().AskAsync(communityId, platform, link));

        var channel = await SingleAsync(factory);

        await factory.RunAsync(services => services.GetRequiredService<IStreamChannelService>().ApproveAsync(channel.Id, HubWebFactory.Administrator));
    }
}
