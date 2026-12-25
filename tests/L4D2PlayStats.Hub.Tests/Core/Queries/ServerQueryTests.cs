using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class ServerQueryTests
{
    private const string Alice = "76561198000000001";

    [TestMethod]
    public async Task TheListHasOnlyTheServersTurnedOnWithWhatTheyArePlaying()
    {
        using var hub = new TestHub();

        var first = (await hub.CreateServerAsync("First")).Server;
        var second = (await hub.CreateServerAsync("Second")).Server;
        var off = (await hub.CreateServerAsync("Off")).Server;

        await hub.RunAsync(async services =>
        {
            var servers = services.GetRequiredService<IGameServerService>();

            await servers.UpdateAsync(first.Id, "First", "203.0.113.10:27015", true);
            await servers.UpdateAsync(off.Id, "Off", null, false);
            await servers.SignalAsync((await servers.FindAsync(first.Id))!, new GameServerSignal { Hostname = "Competitive #1", Map = "c2m1_highway", MaxPlayers = 12 });
        });

        Feed(hub, first, live =>
        {
            live.UpdateConfiguration(first, new LiveConfiguration { Name = "ZoneMod", TeamSize = 4 });
            live.UpdateScoreboard(first, new LiveScoreboard { SurvivorScore = 812, InfectedScore = 640 });
            live.UpdatePlayers(first, new PlayersCommand { Survivors = [new LiveSurvivor { CommunityId = Alice, Name = "Alice", IsPlayerAlive = true }] });
        });

        var list = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().ListAsync());
        var playing = list.Single(server => server.PublicId == first.PublicId);
        var waiting = list.Single(server => server.PublicId == second.PublicId);

        CollectionAssert.AreEqual(new[] { "first", "second" }, list.Select(server => server.PublicId).ToList());
        Assert.AreEqual("Competitive #1", playing.Name);
        Assert.AreEqual("203.0.113.10:27015", playing.Address);
        Assert.AreEqual("steam://connect/203.0.113.10:27015", playing.ConnectUrl);
        Assert.AreEqual(GameServerConnectionState.Online, playing.State);
        Assert.AreEqual("c2m1_highway", playing.Map);
        Assert.AreEqual("Dark Carnival", playing.Campaign);
        Assert.AreEqual("ZoneMod", playing.Configuration);
        Assert.AreEqual(4, playing.TeamSize);
        Assert.AreEqual(12, playing.MaxPlayers);
        Assert.AreEqual(812, playing.SurvivorScore);
        Assert.AreEqual(640, playing.InfectedScore);
        Assert.AreEqual(1, playing.Players);
        Assert.AreEqual("Second", waiting.Name);
        Assert.AreEqual(GameServerConnectionState.Waiting, waiting.State);
        Assert.AreEqual(CoreConsts.DefaultTeamSize * 2, waiting.MaxPlayers);
        Assert.IsNull(waiting.ConnectUrl);
        Assert.IsNull(waiting.Campaign);
        Assert.AreEqual(0, waiting.Players);
    }

    [TestMethod]
    public async Task TheMatchModeComesFromWhatTheServerTellsWhileTheGameHasNotSentIt()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        var withoutAnything = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SignalAsync(server, new GameServerSignal { Configuration = "" }));

        var withThePlainGame = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().SignalAsync(server, new GameServerSignal { Configuration = "ZoneMod" }));

        var toldByTheServer = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));

        Feed(hub, server, live => live.UpdateConfiguration(server, new LiveConfiguration { Name = "EQ", TeamSize = 4 }));

        var sentByTheGame = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));

        Assert.IsNull(withoutAnything!.Server.Configuration);
        Assert.IsNull(withThePlainGame!.Server.Configuration);
        Assert.AreEqual("ZoneMod", toldByTheServer!.Server.Configuration);
        Assert.AreEqual("EQ", sentByTheGame!.Server.Configuration);
    }

    [TestMethod]
    public async Task TheLiveSnapshotShowsTheGameOnlyAfterTheDelay()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;
        using var scope = hub.Scope();
        var live = scope.ServiceProvider.GetRequiredService<ILiveDataService>();

        live.UpdateRound(server, new LiveRound { IsInReady = true, InSecondHalfOfRound = true, TankPercent = 0.62m, AntiCheatStatus = AntiCheatStatus.Enabled });
        live.UpdatePlayers(server, new PlayersCommand
        {
            Survivors = [new LiveSurvivor { CommunityId = Alice, Name = "Alice", IsPlayerAlive = true, PermanentHealth = 30, TemporaryHealth = 10, Character = SurvivorCharacter.Ellis, PrimaryWeapon = Weapon.RifleAk47, SecondaryWeapon = Weapon.Melee, MeleeWeapon = MeleeWeapon.Katana, SlotNumber3 = Weapon.Molotov, SlotNumber5 = Weapon.PainPills, Latency = 0.05m, Progress = 0.42m }],
            Infecteds = [new LiveInfected { Name = "Hunter Bot", IsBot = true, Type = InfectedType.Hunter, IsPlayerAlive = true, Health = 250, MaxHealth = 250, Damage = 37 }],
            Spectators = [new LivePlayer { CommunityId = "76561198000000003", Name = "Carol" }]
        });

        var early = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));

        hub.Clock.Advance(TimeSpan.FromSeconds(CoreConsts.LiveDelayInSeconds));

        var snapshot = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId));
        var survivor = snapshot!.Survivors.Single();
        var infected = snapshot.Infected.Single();

        Assert.IsNotNull(early);
        Assert.IsEmpty(early.Survivors);
        Assert.IsNull(early.Round);
        Assert.AreEqual(server.PublicId, snapshot.Server.PublicId);
        Assert.IsTrue(snapshot.Round!.IsInReady);
        Assert.IsTrue(snapshot.Round.InSecondHalf);
        Assert.AreEqual(0.62m, snapshot.Round.TankPercent);
        Assert.AreEqual(AntiCheatStatus.Enabled, snapshot.Round.AntiCheat);
        Assert.IsNull(snapshot.Scoreboard);
        Assert.AreEqual(Alice, survivor.CommunityId);
        Assert.AreEqual("STEAM_1:1:19867136", survivor.SteamId);
        Assert.AreEqual($"/avatar/{Alice}", survivor.AvatarUrl);
        Assert.AreEqual(SurvivorCharacter.Ellis, survivor.Character);
        Assert.AreEqual(40, survivor.Health);
        Assert.AreEqual(100, survivor.MaxHealth);
        Assert.AreEqual(HealthColor.Orange, survivor.HealthColor);
        Assert.AreEqual(Weapon.RifleAk47, survivor.PrimaryWeapon);
        Assert.AreEqual(MeleeWeapon.Katana, survivor.MeleeWeapon);
        Assert.AreEqual(Weapon.Molotov, survivor.Throwable);
        Assert.IsNull(survivor.HealthItem);
        Assert.AreEqual(Weapon.PainPills, survivor.TemporaryHealthItem);
        Assert.AreEqual(LatencyType.Low, survivor.LatencyType);
        Assert.AreEqual(0.42m, survivor.Progress);
        Assert.IsNull(infected.CommunityId);
        Assert.IsNull(infected.AvatarUrl);
        Assert.IsTrue(infected.IsBot);
        Assert.AreEqual(InfectedType.Hunter, infected.Type);
        Assert.AreEqual(37, infected.Damage);
        Assert.AreEqual("Carol", snapshot.Spectators.Single().Name);
    }

    [TestMethod]
    public async Task AnUnknownOrDisabledServerHasNoSnapshotNorFeed()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        await hub.RunAsync(services => services.GetRequiredService<IGameServerService>().UpdateAsync(server.Id, server.Name, null, false));

        Assert.IsNull(await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync(server.PublicId)));
        Assert.IsNull(await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().FeedAsync(server.PublicId, 0)));
        Assert.IsNull(await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().LiveAsync("nothing")));
        Assert.IsEmpty(await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().ListAsync()));
    }

    [TestMethod]
    public async Task TheFeedBringsMessagesAndPlaysAfterASequence()
    {
        using var hub = new TestHub();

        var server = (await hub.CreateServerAsync()).Server;

        Feed(hub, server, live =>
        {
            live.AddEvent(server, new SkeetEvent { Actor = new LivePlayer { CommunityId = Alice, Name = "Alice" }, Hunter = new LivePlayer { Name = "Bob" }, SkeetType = SkeetType.Melee });
            live.AddMessage(server, new ChatMessageCommand { CommunityId = Alice, Name = "Alice", Team = LiveTeam.Survivor, Public = true, Message = "nice" });
            live.AddEvent(server, new RoundEndedEvent { SurvivorScore = 500, InfectedScore = 420 });
        });

        var all = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().FeedAsync(server.PublicId, 0));
        var after = await hub.RunAsync(services => services.GetRequiredService<IServerQuery>().FeedAsync(server.PublicId, all![0].Sequence));
        var skeet = all![0].Event!;
        var message = all[1].Message!;
        var round = all[2].Event!;

        Assert.HasCount(3, all);
        CollectionAssert.AreEqual(new[] { LiveFeedItemKind.Event, LiveFeedItemKind.Message, LiveFeedItemKind.Event }, all.Select(item => item.Kind).ToList());
        Assert.HasCount(2, after!);
        Assert.AreEqual(GameEventType.Skeet, skeet.Type);
        Assert.AreEqual(2, skeet.Stars);
        Assert.AreEqual("Alice", skeet.Actor!.Name);
        Assert.AreEqual("Bob", skeet.Hunter!.Name);
        Assert.AreEqual(SkeetType.Melee, skeet.SkeetType);
        Assert.IsFalse(skeet.IsTeamSkeet);
        Assert.IsNull(skeet.Damage);
        Assert.IsNull(all[0].Message);
        Assert.AreEqual(LiveTeam.Survivor, message.Team);
        Assert.IsTrue(message.IsPublic);
        Assert.AreEqual("nice", message.Text);
        Assert.AreEqual(Alice, message.Player.CommunityId);
        Assert.AreEqual(GameEventType.RoundEnded, round.Type);
        Assert.AreEqual(500, round.SurvivorScore);
        Assert.AreEqual(420, round.InfectedScore);
        Assert.AreEqual(hub.Clock.UtcNow.AddSeconds(-CoreConsts.LiveDelayInSeconds), all[0].At);
    }

    private static void Feed(TestHub hub, GameServer server, Action<ILiveDataService> feed)
    {
        using var scope = hub.Scope();

        feed(scope.ServiceProvider.GetRequiredService<ILiveDataService>());
        hub.Clock.Advance(TimeSpan.FromSeconds(CoreConsts.LiveDelayInSeconds));
    }
}
