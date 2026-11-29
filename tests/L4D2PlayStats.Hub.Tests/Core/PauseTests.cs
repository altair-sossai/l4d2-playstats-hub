using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Enums;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Enums;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class PauseTests
{
    private const long Alice = 76561198000000001;

    [TestMethod]
    public async Task NothingIsPausedUntilTheAdministrationPausesIt()
    {
        using var hub = new TestHub();

        foreach (var action in Enum.GetValues<SiteAction>())
            Assert.IsFalse(await PausedAsync(hub, action), action.ToString());
    }

    [TestMethod]
    public async Task APauseReachesOnlyItsActionAndReopensByItselfOnTheDate()
    {
        using var hub = new TestHub();

        await PauseAsync(hub, SiteAction.SkinPurchases, "Back after the cup", hub.Clock.UtcNow.AddHours(2));

        var pause = await hub.RunAsync(services => services.GetRequiredService<IActionPauseService>().ActiveAsync(SiteAction.SkinPurchases));

        Assert.AreEqual("Back after the cup", pause!.Message);
        Assert.IsTrue(await PausedAsync(hub, SiteAction.SkinPurchases));
        Assert.IsFalse(await PausedAsync(hub, SiteAction.CommunityVotes));

        hub.Clock.Advance(TimeSpan.FromHours(3));

        Assert.IsFalse(await PausedAsync(hub, SiteAction.SkinPurchases));
    }

    [TestMethod]
    public async Task TheReadOnlyModePausesEveryActionOfThePlayersButNotTheCommandsOfTheAdministration()
    {
        using var hub = new TestHub();

        await PauseAsync(hub, SiteAction.Everything);

        foreach (var action in Enum.GetValues<SiteAction>().Where(action => action != SiteAction.RemoteCommands))
            Assert.IsTrue(await PausedAsync(hub, action), action.ToString());

        Assert.IsFalse(await PausedAsync(hub, SiteAction.RemoteCommands));

        await ResumeAsync(hub, SiteAction.Everything);

        Assert.IsFalse(await PausedAsync(hub, SiteAction.CommunityVotes));
    }

    [TestMethod]
    public async Task ThePausedActionsAreRefusedByTheServices()
    {
        using var hub = new TestHub();

        await PauseAsync(hub, SiteAction.Everything);

        var name = await Assert.ThrowsExactlyAsync<NameRequestException>(() => hub.RunAsync(services => services.GetRequiredService<INameRequestService>().AskAsync(Alice, "The Boss")));
        var join = await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipJoinService>().AskAsync(1, Alice, null)));
        var purchase = await hub.RunAsync(services => services.GetRequiredService<ISkinShopService>().BuyAsync(Alice, "Alice", "any"));
        var equip = await hub.RunAsync(services => services.GetRequiredService<ISkinShopService>().EquipAsync(Alice, "any", CoreConsts.SkinSourceGame));
        var unequip = await hub.RunAsync(services => services.GetRequiredService<ISkinShopService>().UnequipAsync(Alice, "any"));
        var vote = await hub.RunAsync(services => services.GetRequiredService<ICommunityVoteService>().VoteAsync(Alice, Alice + 1, Alice + 2, CommunityVoteOutcome.Left));
        var ballot = await hub.RunAsync(services => services.GetRequiredService<ICommunityVoteService>().BallotAsync(Alice));

        Assert.AreEqual(CoreConsts.NameRequestsPausedMessage, name.Message);
        Assert.AreEqual(CoreConsts.ChampionshipRequestsPausedMessage, join.Message);
        Assert.AreEqual(SkinShopStatus.Paused, purchase.Status);
        Assert.AreEqual(SkinShopStatus.Paused, equip.Status);
        Assert.AreEqual(SkinShopStatus.Paused, unequip.Status);
        Assert.AreEqual(CommunityVoteResult.Paused, vote);
        Assert.AreEqual(CommunityBallotStatus.Paused, ballot.Status);
        Assert.IsFalse(await hub.RunAsync(services => services.GetRequiredService<ICommunityVoteService>().CanVoteAsync(Alice)));
    }

    [TestMethod]
    public async Task WithTheChatPausedOnlyTheAdministratorsWrite()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { LiveServer = true, SiteChat = true, RemoteCommands = true }));

        var credentials = await hub.CreateServerAsync();

        await PauseAsync(hub, SiteAction.SiteChat);

        var player = await hub.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice, "Alice"), "hello"));

        await ResumeAsync(hub, SiteAction.SiteChat);

        var again = await hub.RunAsync(services => services.GetRequiredService<ISiteChatService>().SendAsync(credentials.Server, new SiteChatUser(Alice, "Alice"), "hello"));

        Assert.AreEqual(SiteChatError.Paused, player.Error);
        Assert.IsTrue(again.Success);
    }

    [TestMethod]
    public async Task ALongMessageIsCut()
    {
        using var hub = new TestHub();

        await PauseAsync(hub, SiteAction.CommunityVotes, new string('a', 500));

        var pause = await hub.RunAsync(services => services.GetRequiredService<IActionPauseService>().OwnAsync(SiteAction.CommunityVotes));

        Assert.AreEqual(CoreConsts.PauseMessageMaxLength, pause!.Message!.Length);
    }

    internal static Task PauseAsync(TestHub hub, SiteAction action, string? message = null, DateTime? reopensAt = null)
    {
        return hub.RunAsync(services => services.GetRequiredService<IActionPauseService>().SaveAsync(new Dictionary<SiteAction, ActionPause> { [action] = new() { Paused = true, Message = message, ReopensAtUtc = reopensAt } }));
    }

    internal static Task ResumeAsync(TestHub hub, SiteAction action)
    {
        return hub.RunAsync(services => services.GetRequiredService<IActionPauseService>().SaveAsync(new Dictionary<SiteAction, ActionPause> { [action] = new() }));
    }

    private static Task<bool> PausedAsync(TestHub hub, SiteAction action)
    {
        return hub.RunAsync(services => services.GetRequiredService<IActionPauseService>().IsPausedAsync(action));
    }
}
