using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Skins.Enums;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Bans;

[TestClass]
public class BanScopesTests
{
    private const long Alice = 76561198000000001;
    private const long Bob = 76561198000000002;
    private const BanScopes Everything = BanScopes.Servers | BanScopes.SiteChat | BanScopes.CommunityVotes;
    private static readonly BanActor Administrator = new(HubWebFactory.Administrator, "Admin");

    [TestMethod]
    public async Task ABanBlocksOnlyWhatWasChosen()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat | BanScopes.SkinPurchases, "Spam"));

        Assert.IsTrue(await IsBannedAsync(hub, Alice, BanScopes.SiteChat));
        Assert.IsTrue(await IsBannedAsync(hub, Alice, BanScopes.SkinPurchases));
        Assert.IsFalse(await IsBannedAsync(hub, Alice, BanScopes.Servers));
        Assert.IsFalse(await IsBannedAsync(hub, Alice, BanScopes.CommunityVotes));
        Assert.IsNull(await hub.RunAsync(services => services.GetRequiredService<IBanService>().AttemptAsync(Alice)));
    }

    [TestMethod]
    public async Task APlayerHasOneActiveBanForEachThingThatIsBlocked()
    {
        using var hub = new TestHub();

        var chat = await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, "Spam", endsAt: hub.Clock.UtcNow.AddDays(7)));
        var overlap = await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat | BanScopes.Servers, "Cheating"));
        var servers = await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.Servers, "Cheating"));
        var nothing = await hub.RunAsync(services => services.BanAsync(Bob, BanScopes.None));
        var missing = await hub.RunAsync(services => services.GetRequiredService<IBanService>().AddAsync(new BanRequest(Alice, null, null, "More") { Scopes = Everything, OnlyMissingScopes = true }, Administrator));
        var active = await ActiveAsync(hub, Alice);

        Assert.AreEqual(BanSaveResult.Saved, chat);
        Assert.AreEqual(BanSaveResult.AlreadyBanned, overlap);
        Assert.AreEqual(BanSaveResult.Saved, servers);
        Assert.AreEqual(BanSaveResult.InvalidScopes, nothing);
        Assert.AreEqual(BanSaveResult.Saved, missing);
        Assert.HasCount(3, active);
        Assert.AreEqual(BanScopes.CommunityVotes, active.Single(ban => ban.Reason == "More").Scopes);

        hub.Clock.Advance(TimeSpan.FromDays(8));

        Assert.IsFalse(await IsBannedAsync(hub, Alice, BanScopes.SiteChat));
        Assert.IsTrue(await IsBannedAsync(hub, Alice, BanScopes.Servers));
    }

    [TestMethod]
    public async Task ABanFromTheGameChangesOnlyTheAccessToTheServers()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.BanAsync(Alice, Everything, "Toxic"));
        await BanTests.CaptureAsync(hub, new GameBanCommand { Player = Alice.ToString(), Minutes = 60, Reason = "Rage quit", Command = "sm_ban", AdminName = "Nick" });

        var active = await ActiveAsync(hub, Alice);
        var servers = active.Single(ban => ban.Scopes == BanScopes.Servers);
        var others = active.Single(ban => ban.Scopes != BanScopes.Servers);

        Assert.HasCount(2, active);
        Assert.AreEqual("Rage quit", servers.Reason);
        Assert.AreEqual(hub.Clock.UtcNow.AddMinutes(60), servers.EndsAtUtc);
        Assert.AreEqual(BanScopes.SiteChat | BanScopes.CommunityVotes, others.Scopes);
        Assert.AreEqual("Toxic", others.Reason);
        Assert.IsNull(others.EndsAtUtc);
    }

    [TestMethod]
    public async Task AnUnbanFromTheGameLiftsOnlyTheAccessToTheServers()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.BanAsync(Alice, Everything, "Toxic"));

        var lifted = await hub.RunAsync(services => services.GetRequiredService<IBanService>().CaptureLiftAsync(new GameUnbanCommand { Player = Alice.ToString() }));
        var again = await hub.RunAsync(services => services.GetRequiredService<IBanService>().CaptureLiftAsync(new GameUnbanCommand { Player = Alice.ToString() }));
        var active = await ActiveAsync(hub, Alice);
        var ended = await hub.RunAsync(services => services.GetRequiredService<IBanService>().PageAsync(new BanListQuery(PlayerSearch.Of(null), BanListFilter.Ended), 1, 20));

        Assert.IsTrue(lifted);
        Assert.IsFalse(again);
        Assert.AreEqual(BanScopes.SiteChat | BanScopes.CommunityVotes, active.Single().Scopes);
        Assert.AreEqual(BanScopes.Servers, ended.Items.Single().Scopes);
    }

    [TestMethod]
    public async Task EditingABanAddsAndRemovesWhatItBlocksAndTellsThePlayer()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, "Spam"));
        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.Servers, "Cheating"));

        var chat = (await ActiveAsync(hub, Alice)).Single(ban => ban.Scopes == BanScopes.SiteChat);
        var overlap = await EditAsync(hub, chat.Id, BanScopes.SiteChat | BanScopes.Servers);
        var nothing = await EditAsync(hub, chat.Id, BanScopes.None);
        var edited = await EditAsync(hub, chat.Id, BanScopes.CommunityVotes | BanScopes.NameRequests);
        var texts = await TextsAsync(hub, Alice);

        Assert.AreEqual(BanSaveResult.AlreadyBanned, overlap);
        Assert.AreEqual(BanSaveResult.InvalidScopes, nothing);
        Assert.AreEqual(BanSaveResult.Saved, edited);
        Assert.IsFalse(await IsBannedAsync(hub, Alice, BanScopes.SiteChat));
        Assert.IsTrue(await IsBannedAsync(hub, Alice, BanScopes.NameRequests));
        CollectionAssert.IsSubsetOf(new[] { "You can use the chat of the site again.", "You can no longer vote in the community ranking.", "You can no longer ask for a new name." }, texts);
    }

    [TestMethod]
    public async Task EveryScopeTellsThePlayerWhenItIsBlockedAndWhenItIsAllowedAgain()
    {
        using var hub = new TestHub();

        var scopes = Enum.GetValues<BanScopes>().Where(scope => scope != BanScopes.None).ToList();

        await hub.RunAsync(services => services.BanAsync(Alice, scopes.Join()));

        var banned = await TextsAsync(hub, Alice);

        foreach (var scope in scopes)
            await hub.RunAsync(services => services.UnbanAsync(Alice, scope));

        var all = await TextsAsync(hub, Alice);

        Assert.HasCount(scopes.Count, banned.Distinct());
        Assert.HasCount(scopes.Count * 2, all.Distinct());
        Assert.IsEmpty(await ActiveAsync(hub, Alice));
    }

    [TestMethod]
    public async Task OnlyTheBansFromTheServersRaiseAlertsAndAreCountedByTheServers()
    {
        using var hub = new TestHub();

        await BanTests.EnableAsync(hub);
        await ConnectAsync(hub, Alice, "10.0.0.1");
        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.SiteChat, "Spam"));

        hub.Clock.Advance(TimeSpan.FromMinutes(1));
        await ConnectAsync(hub, Bob, "10.0.0.1");

        var alerts = await hub.RunAsync(services => services.GetRequiredService<IBanAlertService>().DetectAsync(Bob));
        var servers = await hub.RunAsync(services => services.GetRequiredService<IBanService>().BannedAsync([Alice], BanScopes.Servers));

        Assert.AreEqual(0, alerts);
        Assert.IsEmpty(servers);
    }

    [TestMethod]
    public async Task ABannedPlayerCannotAskForANameBuySkinsOrAskToJoinAChampionship()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.BanAsync(Alice, BanScopes.NameRequests | BanScopes.SkinPurchases | BanScopes.Championships, "Abuse"));

        var name = await Assert.ThrowsExactlyAsync<NameRequestException>(() => hub.RunAsync(services => services.GetRequiredService<INameRequestService>().AskAsync(Alice, "The Boss")));
        var join = await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipJoinService>().AskAsync(1, Alice, null)));
        var purchase = await hub.RunAsync(services => services.GetRequiredService<ISkinShopService>().BuyAsync(Alice, "Alice", "any"));

        Assert.AreEqual("You cannot ask for a new name.", name.Message);
        Assert.AreEqual("You cannot ask to join the championships.", join.Message);
        Assert.AreEqual(SkinShopStatus.Banned, purchase.Status);
    }

    [TestMethod]
    public void OnlyWhatTheModulesOfferCanBeBlocked()
    {
        Assert.AreEqual(BanScopes.NameRequests, new ModuleSettings().AvailableBanScopes());
        Assert.AreEqual(BanScopes.NameRequests | BanScopes.Servers | BanScopes.BanRequests | BanScopes.BanVotes, new ModuleSettings { Bans = true, BanRequests = true }.AvailableBanScopes());
        Assert.AreEqual(BanScopes.NameRequests, new ModuleSettings { BanRequests = true }.AvailableBanScopes());
        Assert.AreEqual(BanScopes.NameRequests | BanScopes.SiteChat | BanScopes.CommunityVotes | BanScopes.SkinPurchases | BanScopes.Championships, new ModuleSettings { SiteChat = true, CommunityRanking = true, SkinShop = true, Championships = true }.AvailableBanScopes());
    }

    private static Task<bool> IsBannedAsync(TestHub hub, long communityId, BanScopes scope)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanService>().IsBannedAsync(communityId, scope));
    }

    private static Task<List<Ban>> ActiveAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanService>().ActiveListAsync(communityId));
    }

    private static Task<BanSaveResult> EditAsync(TestHub hub, int banId, BanScopes scopes)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanService>().EditAsync(banId, scopes, null, "Edited", Administrator));
    }

    private static Task ConnectAsync(TestHub hub, long communityId, string address)
    {
        return hub.RunAsync(services => services.GetRequiredService<IPlayerConnectionService>().RegisterAsync(new PlayerConnectionCommand { CommunityId = communityId.ToString(), IpAddress = address, Name = $"Player {communityId % 100}" }));
    }

    private static async Task<List<string>> TextsAsync(TestHub hub, long communityId)
    {
        var items = await hub.RunAsync(services => services.GetRequiredService<INotificationService>().LatestAsync(communityId, false, 50));

        return [.. items.Select(item => item.Text)];
    }
}
