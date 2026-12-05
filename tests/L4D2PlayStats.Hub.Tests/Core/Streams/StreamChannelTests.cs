using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.Streams;

[TestClass]
public class StreamChannelTests
{
    private const long Player = 76561198100000700;
    private const long Other = 76561198100000701;
    private const long Admin = HubWebFactory.Administrator;

    [TestMethod]
    public async Task AChannelShowsOnlyAfterTheAdministrationApprovesIt()
    {
        using var hub = new TestHub();

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Twitch, "https://twitch.tv/PlayerOne"));

        var waiting = await MineAsync(hub, Player);

        Assert.AreEqual(StreamChannelStatus.Waiting, waiting.Single().Status());
        Assert.AreEqual(StreamChannelRequest.Add, waiting.Single().Request);
        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.AreEqual(1, await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().WaitingAsync()));
        Assert.IsTrue(await NotifiedAsync(hub, null, "{0} asked to show the {1} channel {2}."));

        await Service(hub, service => service.ApproveAsync(waiting.Single().Id, Admin));

        var visible = await VisibleAsync(hub, Player);

        Assert.AreEqual("https://www.twitch.tv/playerone", visible.Single().Url);
        Assert.AreEqual(StreamChannelStatus.Approved, (await MineAsync(hub, Player)).Single().Status());
        Assert.IsTrue(await NotifiedAsync(hub, Player, "Your {0} channel {1} was approved: it is shown on your page and on the server page while you play."));
    }

    [TestMethod]
    public async Task OneRequestAtATimeForEachChannelButTheOtherPlatformsAreFree()
    {
        using var hub = new TestHub();

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Twitch, "twitch.tv/first"));

        var again = await ErrorAsync(hub, service => service.AskAsync(Player, StreamPlatform.Twitch, "twitch.tv/second"));

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/first"));

        Assert.AreEqual(CoreConsts.StreamChannelWaitingMessage, again);
        Assert.HasCount(2, await MineAsync(hub, Player));
        Assert.AreEqual("first", (await MineAsync(hub, Player)).Single(channel => channel.Platform == StreamPlatform.Twitch).RequestedChannel);
    }

    [TestMethod]
    public async Task ChangingWaitsForTheAdministrationButHidingShowingAndRemovingHappenAtOnce()
    {
        using var hub = new TestHub();
        var id = await ApprovedAsync(hub, Player, StreamPlatform.YouTube, "youtube.com/@first");

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.YouTube, "youtube.com/@second"));
        Assert.AreEqual("@first", (await VisibleAsync(hub, Player)).Single().Channel);

        await Service(hub, service => service.HideAsync(Player, StreamPlatform.YouTube));
        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.AreEqual(StreamChannelRequest.Replace, (await MineAsync(hub, Player)).Single().Request);
        Assert.AreEqual(CoreConsts.StreamChannelAlreadyHiddenMessage, await ErrorAsync(hub, service => service.HideAsync(Player, StreamPlatform.YouTube)));

        await Service(hub, service => service.ApproveAsync(id, Admin));
        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.AreEqual(StreamChannelStatus.Hidden, (await MineAsync(hub, Player)).Single().Status());
        Assert.AreEqual("@second", (await MineAsync(hub, Player)).Single().Channel);

        await Service(hub, service => service.ShowAsync(Player, StreamPlatform.YouTube));
        Assert.AreEqual("@second", (await VisibleAsync(hub, Player)).Single().Channel);
        Assert.AreEqual(CoreConsts.StreamChannelNotHiddenMessage, await ErrorAsync(hub, service => service.ShowAsync(Player, StreamPlatform.YouTube)));

        await Service(hub, service => service.RemoveAsync(Player, StreamPlatform.YouTube));
        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.IsEmpty(await MineAsync(hub, Player));
        Assert.AreEqual(0, await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().WaitingAsync()));
    }

    [TestMethod]
    public async Task RemovingAChannelThatWaitsCancelsTheRequest()
    {
        using var hub = new TestHub();

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/waiting"));
        Assert.AreEqual(CoreConsts.StreamChannelNothingApprovedMessage, await ErrorAsync(hub, service => service.HideAsync(Player, StreamPlatform.Kick)));

        await Service(hub, service => service.RemoveAsync(Player, StreamPlatform.Kick));

        Assert.IsEmpty(await MineAsync(hub, Player));
        Assert.AreEqual(0, await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().WaitingAsync()));
        Assert.AreEqual(CoreConsts.StreamChannelNotFoundMessage, await ErrorAsync(hub, service => service.RemoveAsync(Player, StreamPlatform.Kick)));
    }

    [TestMethod]
    public async Task ARefusalKeepsTheApprovedChannelAndTellsThePlayerWhy()
    {
        using var hub = new TestHub();
        var id = await ApprovedAsync(hub, Player, StreamPlatform.Kick, "kick.com/mine");

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/someone-else"));
        await Service(hub, service => service.RefuseAsync(id, "  Not your channel  ", Admin));

        var channel = (await MineAsync(hub, Player)).Single();

        Assert.AreEqual(StreamChannelStatus.Approved, channel.Status());
        Assert.AreEqual("mine", channel.Channel);
        Assert.AreEqual(StreamChannelRequest.Replace, channel.RefusedRequest);
        Assert.AreEqual("someone-else", channel.RefusedChannel);
        Assert.AreEqual("Not your channel", channel.RefusalReason);
        Assert.IsTrue(await NotifiedAsync(hub, Player, "The administration refused your request about the {0} channel {1}: {2}"));

        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/other"));
        Assert.IsNull((await MineAsync(hub, Player)).Single().RefusalReason);
    }

    [TestMethod]
    public async Task AChannelBelongsToOnePlayer()
    {
        using var hub = new TestHub();

        await ApprovedAsync(hub, Player, StreamPlatform.Twitch, "twitch.tv/taken");
        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/pending"));

        Assert.AreEqual(CoreConsts.StreamChannelTakenMessage, await ErrorAsync(hub, service => service.AskAsync(Other, StreamPlatform.Twitch, "https://www.twitch.tv/TAKEN")));
        Assert.AreEqual(CoreConsts.StreamChannelTakenMessage, await ErrorAsync(hub, service => service.AskAsync(Other, StreamPlatform.Kick, "kick.com/pending")));
        Assert.AreEqual(CoreConsts.StreamChannelSameMessage, await ErrorAsync(hub, service => service.AskAsync(Player, StreamPlatform.Twitch, "twitch.tv/taken")));
        Assert.AreEqual(CoreConsts.StreamChannelInvalidMessage, await ErrorAsync(hub, service => service.AskAsync(Other, StreamPlatform.Twitch, "https://kick.com/taken")));
        await Service(hub, service => service.AskAsync(Other, StreamPlatform.Kick, "kick.com/taken"));
    }

    [TestMethod]
    public async Task ABanHidesTheChannelsAndStopsTheRequestsButTheyCanStillBeHidden()
    {
        using var hub = new TestHub();

        await ApprovedAsync(hub, Player, StreamPlatform.Twitch, "twitch.tv/banned");
        await hub.RunAsync(services => services.BanAsync(Player, BanScopes.StreamChannels, "Spam"));

        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.AreEqual(CoreConsts.StreamChannelsBannedMessage, await ErrorAsync(hub, service => service.AskAsync(Player, StreamPlatform.Kick, "kick.com/banned")));
        Assert.IsTrue(await NotifiedAsync(hub, Player, CoreConsts.StreamChannelsBannedMessage));

        await Service(hub, service => service.HideAsync(Player, StreamPlatform.Twitch));
        Assert.AreEqual(CoreConsts.StreamChannelsBannedMessage, await ErrorAsync(hub, service => service.ShowAsync(Player, StreamPlatform.Twitch)));

        await hub.RunAsync(services => services.UnbanAsync(Player, BanScopes.StreamChannels));
        Assert.IsEmpty(await VisibleAsync(hub, Player));

        await Service(hub, service => service.ShowAsync(Player, StreamPlatform.Twitch));
        Assert.HasCount(1, await VisibleAsync(hub, Player));
    }

    [TestMethod]
    public async Task TheAdministrationCanRemoveAnApprovedChannelAtOnce()
    {
        using var hub = new TestHub();
        var id = await ApprovedAsync(hub, Player, StreamPlatform.TikTok, "@dancer");

        await Service(hub, service => service.RevokeAsync(id, "Improper content"));

        Assert.IsEmpty(await VisibleAsync(hub, Player));
        Assert.IsEmpty(await MineAsync(hub, Player));
        Assert.IsTrue(await NotifiedAsync(hub, Player, "The administration removed your {0} channel {1}: {2}"));
    }

    [TestMethod]
    public async Task TheAdministrationListShowsTheWaitingRequestsFirstAndSearchesTheChannels()
    {
        using var hub = new TestHub();

        await ApprovedAsync(hub, Other, StreamPlatform.Twitch, "twitch.tv/approved");
        await Service(hub, service => service.AskAsync(Player, StreamPlatform.Twitch, "twitch.tv/waiting"));

        var all = await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().PageAsync(new StreamChannelsQuery(PlayerSearch.Of(null), false), 1, 10));
        var waiting = await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().PageAsync(new StreamChannelsQuery(PlayerSearch.Of(null), true), 1, 10));
        var found = await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().PageAsync(new StreamChannelsQuery(PlayerSearch.Of("approv"), false), 1, 10));

        CollectionAssert.AreEqual(new[] { Player, Other }, all.Items.Select(row => row.Channel.CommunityId).ToArray());
        Assert.AreEqual(Player, waiting.Items.Single().Channel.CommunityId);
        Assert.AreEqual(Other, found.Items.Single().Channel.CommunityId);
    }

    private static async Task<int> ApprovedAsync(TestHub hub, long communityId, StreamPlatform platform, string link)
    {
        await Service(hub, service => service.AskAsync(communityId, platform, link));

        var id = (await MineAsync(hub, communityId)).Single(channel => channel.Platform == platform).Id;

        await Service(hub, service => service.ApproveAsync(id, Admin));

        return id;
    }

    private static Task Service(TestHub hub, Func<IStreamChannelService, Task> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IStreamChannelService>()));
    }

    private static async Task<string?> ErrorAsync(TestHub hub, Func<IStreamChannelService, Task> action)
    {
        try
        {
            await Service(hub, action);

            return null;
        }
        catch (StreamChannelException exception)
        {
            return exception.Message;
        }
    }

    private static Task<List<StreamChannel>> MineAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().MineAsync(communityId));
    }

    private static async Task<List<StreamChannelLink>> VisibleAsync(TestHub hub, long communityId)
    {
        var visible = await hub.RunAsync(services => services.GetRequiredService<IStreamChannelService>().VisibleAsync([communityId]));

        return visible.GetValueOrDefault(communityId) ?? [];
    }

    private static Task<bool> NotifiedAsync(TestHub hub, long? communityId, string text)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Notifications.AnyAsync(notification => notification.Topic == NotificationTopic.StreamChannels && notification.CommunityId == communityId && notification.Text == text));
    }
}
