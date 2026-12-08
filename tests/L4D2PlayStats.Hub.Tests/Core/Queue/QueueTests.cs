using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;
using L4D2PlayStats.Hub.Core.Modules.Queue.Models;
using L4D2PlayStats.Hub.Core.Modules.Queue.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.Queue;

[TestClass]
public class QueueTests
{
    private const int Timeout = 300;
    private const long P1 = 76561198100001001;
    private const long P2 = 76561198100001002;
    private const long P3 = 76561198100001003;
    private const long P4 = 76561198100001004;
    private const long P5 = 76561198100001005;
    private const long P6 = 76561198100001006;
    private const long P7 = 76561198100001007;
    private const long P8 = 76561198100001008;
    private const long P9 = 76561198100001009;
    private const long P10 = 76561198100001010;

    [TestMethod]
    public async Task PlayersJoinTheEndOfTheQueueInTheOrderTheyArrive()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1);
        await ConnectAsync(hub, server, P2);
        var state = await ConnectAsync(hub, server, P3);

        CollectionAssert.AreEqual(new[] { P1, P2, P3 }, Ids(state));
        Assert.IsTrue(state.Players.All(p => p.ExpiresIn == 0));
        Assert.IsNull(state.WinningTeam);
    }

    [TestMethod]
    public async Task APlayerWhoComesBackBeforeTheTimeoutKeepsThePlace()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1);
        await ConnectAsync(hub, server, P2);

        var away = await DisconnectAsync(hub, server, P1);

        hub.Clock.Advance(TimeSpan.FromSeconds(Timeout - 1));

        var back = await ConnectAsync(hub, server, P1);

        CollectionAssert.AreEqual(new[] { P1, P2 }, Ids(away));
        Assert.AreEqual(Timeout, away.Players[0].ExpiresIn);
        CollectionAssert.AreEqual(new[] { P1, P2 }, Ids(back));
        Assert.AreEqual(0, back.Players[0].ExpiresIn);
    }

    [TestMethod]
    public async Task APlayerWhoDoesNotComeBackLeavesTheQueueWhenTheTimeoutEnds()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1);
        await ConnectAsync(hub, server, P2);
        await DisconnectAsync(hub, server, P1);

        hub.Clock.Advance(TimeSpan.FromSeconds(Timeout));

        var after = await StateAsync(hub, server);
        var back = await ConnectAsync(hub, server, P1);

        CollectionAssert.AreEqual(new[] { P2 }, Ids(after));
        CollectionAssert.AreEqual(new[] { P2, P1 }, Ids(back));
    }

    [TestMethod]
    public async Task EachServerSeesOnlyItsPlayersInTheOrderOfTheSharedQueue()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        await ConnectAsync(hub, a, P1);
        await ConnectAsync(hub, b, P2);
        await ConnectAsync(hub, a, P3);
        await ConnectAsync(hub, b, P4);

        CollectionAssert.AreEqual(new[] { P1, P3 }, Ids(await StateAsync(hub, a)));
        CollectionAssert.AreEqual(new[] { P2, P4 }, Ids(await StateAsync(hub, b)));
    }

    [TestMethod]
    public async Task APlayerWhoMovesToAnotherServerKeepsThePlaceAndTheLateDisconnectionDoesNotExpireIt()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        await ConnectAsync(hub, a, P1);
        await ConnectAsync(hub, b, P2);
        await ConnectAsync(hub, b, P3);

        await ConnectAsync(hub, b, P1);
        await DisconnectAsync(hub, a, P1);

        hub.Clock.Advance(TimeSpan.FromSeconds(Timeout + 1));

        var onB = await ConnectAsync(hub, b, P2, P3, P1);

        CollectionAssert.AreEqual(new[] { P1, P2, P3 }, Ids(onB));
        Assert.IsTrue(onB.Players.All(p => p.ExpiresIn == 0));
        Assert.IsEmpty((await StateAsync(hub, a)).Players);
    }

    [TestMethod]
    public async Task AtTheStartOfANewGameTheWinnersGoToTheFrontAndTheLosersToTheEnd()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10);
        await StartGameAsync(hub, server, [P1, P2, P3, P4], [P5, P6, P7, P8]);
        await WinnerAsync(hub, server, QueueTeam.B);

        var state = await ReorganizeAsync(hub, server, [P8, P7, P6, P5], [P3, P1, P4, P2]);

        CollectionAssert.AreEqual(new[] { P8, P7, P6, P5, P9, P10, P3, P1, P4, P2 }, Ids(state));
        Assert.IsEmpty(state.TeamA);
        Assert.IsEmpty(state.TeamB);
        Assert.IsNull(state.WinningTeam);
    }

    [TestMethod]
    public async Task AReorganizeSentAgainLeavesTheQueueAsItWas()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1, P2, P3, P4, P5);
        await StartGameAsync(hub, server, [P1, P2], [P3, P4]);

        var first = await ReorganizeAsync(hub, server, [P2, P1], [P4, P3]);
        var again = await ReorganizeAsync(hub, server, [P2, P1], [P4, P3]);

        CollectionAssert.AreEqual(new[] { P2, P1, P5, P4, P3 }, Ids(first));
        CollectionAssert.AreEqual(Ids(first), Ids(again));
    }

    [TestMethod]
    public async Task APlayerInBothListsIsAWinnerAndAnUnknownOneJoinsWithTheTimeout()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1, P2);

        var state = await ReorganizeAsync(hub, server, [P3, P1], [P1, P2]);

        CollectionAssert.AreEqual(new[] { P3, P1, P2 }, Ids(state));
        Assert.AreEqual(Timeout, state.Players[0].ExpiresIn);
        Assert.AreEqual(0, state.Players[1].ExpiresIn);
    }

    [TestMethod]
    public async Task TheTeamsAndTheWinnerOfAnOldGameAreForgotten()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1, P2);
        await StartGameAsync(hub, server, [P1], [P2]);
        await WinnerAsync(hub, server, QueueTeam.B);

        var recent = await StateAsync(hub, server);

        hub.Clock.Advance(CoreConsts.QueueGameMaxAge + TimeSpan.FromMinutes(1));

        var old = await ConnectAsync(hub, server, P1, P2);

        CollectionAssert.AreEqual(new[] { P1 }, recent.TeamA.ToArray());
        Assert.AreEqual(QueueTeam.B, recent.WinningTeam);
        Assert.IsEmpty(old.TeamA);
        Assert.IsEmpty(old.TeamB);
        Assert.IsNull(old.WinningTeam);
        CollectionAssert.AreEqual(new[] { P1, P2 }, Ids(old));
    }

    [TestMethod]
    public async Task ANewGameClearsTheWinnerAndReplacesTheTeams()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await StartGameAsync(hub, server, [P1, P2], [P3, P4]);
        await WinnerAsync(hub, server, QueueTeam.A);

        var state = await StartGameAsync(hub, server, [P5, P6], [P7, P5]);

        CollectionAssert.AreEqual(new[] { P5, P6 }, state.TeamA.ToArray());
        CollectionAssert.AreEqual(new[] { P7 }, state.TeamB.ToArray());
        Assert.IsNull(state.WinningTeam);
    }

    [TestMethod]
    public async Task AStarterWhoLeftGetsTheTimeoutButOneConnectedToAnotherServerDoesNot()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        await ConnectAsync(hub, a, P1, P2, P3, P4);
        await StartGameAsync(hub, a, [P1, P2], [P3, P4]);
        await DisconnectAsync(hub, a, P2);
        await ConnectAsync(hub, b, P3);

        hub.Clock.Advance(TimeSpan.FromSeconds(Timeout + 1));

        await ConnectAsync(hub, a, P1, P4);
        await ConnectAsync(hub, b, P3);

        var onA = await ReorganizeAsync(hub, a, [P2, P1], [P4, P3]);
        var onB = await StateAsync(hub, b);

        CollectionAssert.AreEqual(new[] { P2, P1 }, Ids(onA).Take(2).ToArray());
        Assert.AreEqual(Timeout, onA.Players[0].ExpiresIn);
        Assert.AreEqual(0, onA.Players[1].ExpiresIn);
        CollectionAssert.AreEqual(new[] { P3 }, Ids(onB));
        Assert.AreEqual(0, onB.Players[0].ExpiresIn);
    }

    [TestMethod]
    public async Task TheLosersOfOneServerWhoMoveToTheOtherStayBehindThePlayersWaitingThere()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        await ConnectAsync(hub, a, P1, P2, P3, P4);
        await StartGameAsync(hub, a, [P1, P2], [P3, P4]);
        await ConnectAsync(hub, b, P5, P6);

        await ReorganizeAsync(hub, a, [P2, P1], [P4, P3]);

        await DisconnectAsync(hub, a, P3);
        await DisconnectAsync(hub, a, P4);
        await DisconnectAsync(hub, a, P1);

        await ConnectAsync(hub, b, P3);
        await ConnectAsync(hub, b, P4);
        var onB = await ConnectAsync(hub, b, P1);

        CollectionAssert.AreEqual(new[] { P1, P5, P6 }, Ids(onB).Take(3).ToArray());
        CollectionAssert.AreEquivalent(new[] { P3, P4 }, Ids(onB).Skip(3).ToArray());
    }

    [TestMethod]
    public async Task ThePlayersOfAServerThatStopsTalkingLeaveAfterTheTimeout()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        await ConnectAsync(hub, a, P1);
        await ConnectAsync(hub, b, P2);

        hub.Clock.Advance(TimeSpan.FromMinutes(1));

        await ConnectAsync(hub, b, P2);

        hub.Clock.Advance(TimeSpan.FromMinutes(1.5));

        var stale = await StateAsync(hub, a);

        hub.Clock.Advance(TimeSpan.FromSeconds(Timeout));

        var gone = await StateAsync(hub, a);
        var still = await ConnectAsync(hub, b, P2);

        Assert.AreEqual(Timeout - 30, stale.Players.Single().ExpiresIn);
        Assert.IsEmpty(gone.Players);
        CollectionAssert.AreEqual(new[] { P2 }, Ids(still));
    }

    [TestMethod]
    public async Task ATimeoutIsKeptWithinItsLimits()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1, P2);

        var away = await RunAsync(hub, service => service.DisconnectAsync(server, P1, 999999));
        var gone = await RunAsync(hub, service => service.DisconnectAsync(server, P2, -5));

        Assert.AreEqual(CoreConsts.QueueMaxTimeoutSeconds, away.Players[0].ExpiresIn);
        CollectionAssert.AreEqual(new[] { P1 }, Ids(gone));
        CollectionAssert.AreEqual(new[] { P1 }, Ids(await StateAsync(hub, server)));
    }

    [TestMethod]
    public async Task TwoServersSendingAtTheSameTimeKeepOneQueue()
    {
        using var hub = new TestHub();
        var a = await ServerAsync(hub, "A");
        var b = await ServerAsync(hub, "B");

        var players = Enumerable.Range(1, 30).Select(i => 76561198100003000L + i).ToList();

        await Task.WhenAll(players.Select((player, index) => Task.Run(() => ConnectAsync(hub, index % 2 == 0 ? a : b, player))));

        var onA = await StateAsync(hub, a);
        var onB = await StateAsync(hub, b);
        var positions = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().QueueEntries.Select(e => e.Position).Distinct().CountAsync());

        Assert.AreEqual(players.Count, positions);
        Assert.HasCount(15, onA.Players);
        Assert.HasCount(15, onB.Players);
        CollectionAssert.AreEquivalent(players, Ids(onA).Concat(Ids(onB)).ToList());
    }

    [TestMethod]
    public async Task DeletingAServerDeletesItsQueue()
    {
        using var hub = new TestHub();
        var server = await ServerAsync(hub, "A");

        await ConnectAsync(hub, server, P1);
        await StartGameAsync(hub, server, [P1], []);
        await WinnerAsync(hub, server, QueueTeam.A);

        var deleted = await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().DeleteAsync(server.Id));
        var left = await hub.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();

            return await dbContext.QueueEntries.CountAsync() + await dbContext.QueueStarters.CountAsync() + await dbContext.QueueGames.CountAsync();
        });

        Assert.IsTrue(deleted);
        Assert.AreEqual(0, left);
    }

    private static long[] Ids(QueueState state)
    {
        return state.Players.Select(p => p.CommunityId).ToArray();
    }

    private static async Task<GameServer> ServerAsync(TestHub hub, string name)
    {
        var credentials = await hub.CreateServerAsync(name);

        return credentials.Server;
    }

    private static Task<QueueState> StateAsync(TestHub hub, GameServer server)
    {
        return RunAsync(hub, service => service.StateAsync(server));
    }

    private static Task<QueueState> ConnectAsync(TestHub hub, GameServer server, params long[] players)
    {
        return RunAsync(hub, service => service.ConnectAsync(server, players, Timeout));
    }

    private static Task<QueueState> DisconnectAsync(TestHub hub, GameServer server, long player)
    {
        return RunAsync(hub, service => service.DisconnectAsync(server, player, Timeout));
    }

    private static Task<QueueState> StartGameAsync(TestHub hub, GameServer server, long[] teamA, long[] teamB)
    {
        return RunAsync(hub, service => service.StartGameAsync(server, teamA, teamB));
    }

    private static Task<QueueState> WinnerAsync(TestHub hub, GameServer server, QueueTeam? team)
    {
        return RunAsync(hub, service => service.WinnerAsync(server, team));
    }

    private static Task<QueueState> ReorganizeAsync(TestHub hub, GameServer server, long[] winners, long[] losers)
    {
        return RunAsync(hub, service => service.ReorganizeAsync(server, winners, losers, Timeout));
    }

    private static Task<QueueState> RunAsync(TestHub hub, Func<IQueueService, Task<QueueState>> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IQueueService>()));
    }
}
