using System.Threading.Channels;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using L4D2PlayStats.Hub.Web.Infrastructure.Live;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipLiveDraftTests
{
    private const long FirstPlayer = 76561198310000000;
    private const string Slug = "copa-ao-vivo";
    private const string Banner = "The teams of Copa Ao Vivo are being formed right now";

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    [TestMethod]
    public async Task EveryVisitorSeesTheBannerAndTheLiveBoardWhileTheCaptainsPick()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var championshipId = await SetupAsync(factory, ChampionshipStatus.TeamFormation);

        using var visitor = factory.Client();

        Assert.DoesNotContain(Banner, await visitor.GetStringAsync("/championships"));
        Assert.DoesNotContain(Banner, await visitor.GetStringAsync("/"));

        await DrawAsync(factory, championshipId);
        factory.Services.GetRequiredService<IMemoryCache>().Remove(WebConsts.DraftBannerCacheKey);

        var loaded = await ChampionshipWeb.LoadAsync(factory, championshipId);
        var first = ChampionshipDraftService.OnTheClock(loaded)!;
        var second = loaded.Teams.Single(team => team.Id != first.Id);

        using var firstCaptain = factory.Client(first.CaptainCommunityId);
        using var secondCaptain = factory.Client(second.CaptainCommunityId);
        using var player = factory.Client(FirstPlayer + 1);

        var home = await visitor.GetStringAsync("/");
        var draft = await visitor.GetStringAsync($"/championships/{Slug}/draft");
        var board = await visitor.GetStringAsync($"/championships/{Slug}/draft/board");

        Assert.Contains(Banner, home);
        Assert.Contains($"href=\"/championships/{Slug}/draft\"", home);
        Assert.Contains(Banner, await firstCaptain.GetStringAsync("/championships"));
        Assert.DoesNotContain(Banner, draft);
        Assert.DoesNotContain(Banner, await firstCaptain.GetStringAsync($"/championships/{Slug}/captain?tab=draft"));
        Assert.Contains("Happening live", draft);
        Assert.Contains("id=\"championship-draft-config\"", draft);
        Assert.Contains("Choosing now", board);
        Assert.Contains("Next to choose", board);
        Assert.Contains("Pick 1 of 6", board);
        Assert.Contains("data-draft-mine=\"false\"", board);
        Assert.DoesNotContain("<html", board);
        Assert.DoesNotContain("/draft/pick", board);

        var mine = await firstCaptain.GetStringAsync($"/championships/{Slug}/captain/draft/board");
        var waiting = await secondCaptain.GetStringAsync($"/championships/{Slug}/captain/draft/board");

        Assert.Contains("data-draft-mine=\"true\"", mine);
        Assert.Contains($"action=\"/championships/{Slug}/captain/draft/pick\"", mine);
        Assert.Contains("data-draft-mine=\"false\"", waiting);
        Assert.DoesNotContain("/draft/pick", waiting);
        Assert.Contains($"Now it is the turn of {first.Name}.", waiting);
        Assert.AreEqual(System.Net.HttpStatusCode.NotFound, (await player.GetAsync($"/championships/{Slug}/captain/draft/board")).StatusCode);

        await PickAllAsync(factory, championshipId);
        factory.Services.GetRequiredService<IMemoryCache>().Remove(WebConsts.DraftBannerCacheKey);

        Assert.DoesNotContain(Banner, await visitor.GetStringAsync("/championships"));
        Assert.DoesNotContain(Banner, await visitor.GetStringAsync("/"));

        var done = await visitor.GetStringAsync($"/championships/{Slug}/draft/board");

        Assert.Contains("The draft is complete.", done);
        Assert.DoesNotContain("Happening live", done);
        Assert.Contains("Every player is in a team.", done);
    }

    [TestMethod]
    public async Task ADraftNotYetPublishedHasNoBannerAndNoLivePage()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var championshipId = await SetupAsync(factory, ChampionshipStatus.TeamFormation);

        await DrawAsync(factory, championshipId);
        await factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(championshipId, ChampionshipStatus.Draft, null, null));
        factory.Services.GetRequiredService<IMemoryCache>().Remove(WebConsts.DraftBannerCacheKey);

        using var visitor = factory.Client();

        Assert.DoesNotContain(Banner, await visitor.GetStringAsync("/championships"));
        Assert.AreEqual(System.Net.HttpStatusCode.NotFound, (await visitor.GetAsync($"/championships/{Slug}/draft/board")).StatusCode);
    }

    [TestMethod]
    public async Task AnOpenDraftPageIsToldOfEveryPick()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var championshipId = await SetupAsync(factory, ChampionshipStatus.TeamFormation);

        await DrawAsync(factory, championshipId);

        using var client = factory.Client();
        await using var connection = await ConnectAsync(factory);
        var changes = Listen(connection);
        var watchers = factory.Services.GetRequiredService<DraftWatchers>();
        var notifier = factory.Services.GetRequiredService<DraftNotifier>();

        Assert.IsFalse(await connection.InvokeAsync<bool>(nameof(LiveHub.WatchDraft), "nothing-here"));
        Assert.IsFalse(await connection.InvokeAsync<bool>(nameof(LiveHub.WatchDraft), ""));
        Assert.AreEqual(0, watchers.Count);
        Assert.IsTrue(await connection.InvokeAsync<bool>(nameof(LiveHub.WatchDraft), Slug));
        Assert.AreEqual(1, watchers.Count);

        await notifier.NotifyAsync();

        Assert.IsFalse(changes.TryRead(out _));

        var loaded = await ChampionshipWeb.LoadAsync(factory, championshipId);

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().CaptainPickAsync(championshipId, ChampionshipDraftService.Free(loaded)[0], ChampionshipDraftService.OnTheClock(loaded)!.CaptainCommunityId!.Value));
        await notifier.NotifyAsync();

        using var cancellation = new CancellationTokenSource(Wait);

        Assert.IsGreaterThan(0, await changes.ReadAsync(cancellation.Token));

        await notifier.NotifyAsync();

        Assert.IsFalse(changes.TryRead(out _));
        Assert.IsFalse(await connection.InvokeAsync<bool>(nameof(LiveHub.Watch), "nothing-here"));
        Assert.AreEqual(1, watchers.Count);
    }

    private static async Task<int> SetupAsync(HubWebFactory factory, ChampionshipStatus status)
    {
        var championship = await factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var created = await championships.CreateAsync("Copa Ao Vivo", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(created.Id, new ChampionshipSettingsForm { Name = "Copa Ao Vivo", Slug = Slug, PlayersPerGame = 4, RosterSize = 4, DraftMethod = ChampionshipDraftMethod.Snake }, null);
            await championships.SetStatusAsync(created.Id, status, null, null);
            await teamService.AddParticipantsAsync(created.Id, Enumerable.Range(0, 8).Select(index => FirstPlayer + index).ToList(), null);

            var teamA = await teamService.CreateTeamAsync(created.Id, "Team A", null, null);
            var teamB = await teamService.CreateTeamAsync(created.Id, "Team B", null, null);

            await teamService.SetLeadersAsync(teamA.Id, FirstPlayer, null, null);
            await teamService.SetLeadersAsync(teamB.Id, FirstPlayer + 4, null, null);

            return created;
        });

        return championship.Id;
    }

    private static Task DrawAsync(HubWebFactory factory, int championshipId)
    {
        return factory.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().DrawOrderAsync(championshipId, HubWebFactory.Administrator));
    }

    private static async Task PickAllAsync(HubWebFactory factory, int championshipId)
    {
        while (true)
        {
            var championship = await ChampionshipWeb.LoadAsync(factory, championshipId);
            var team = ChampionshipDraftService.OnTheClock(championship);

            if (team == null)
                return;

            await factory.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().CaptainPickAsync(championshipId, ChampionshipDraftService.Free(championship)[0], team.CaptainCommunityId!.Value));
        }
    }

    private static async Task<HubConnection> ConnectAsync(HubWebFactory factory)
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, WebConsts.LiveHubUrl), options =>
            {
                options.Transports = HttpTransportType.LongPolling;
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
            })
            .Build();

        await connection.StartAsync();

        return connection;
    }

    private static ChannelReader<int> Listen(HubConnection connection)
    {
        var channel = Channel.CreateUnbounded<int>();

        connection.On<int>(WebConsts.DraftHubChangedMethod, stamp => channel.Writer.TryWrite(stamp));

        return channel.Reader;
    }
}
