using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipLiveDraftTests
{
    private const int Teams = 6;
    private const int Roster = 4;

    [TestMethod]
    [DataRow(ChampionshipDraftMethod.Snake)]
    [DataRow(ChampionshipDraftMethod.Linear)]
    public async Task TheQueueForeseesEveryPickOfAFullDraft(ChampionshipDraftMethod method)
    {
        using var hub = new TestHub();

        var championshipId = await SetupAsync(hub, method);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().DrawOrderAsync(championshipId, Admin));

        var start = await LoadAsync(hub, championshipId);
        var foreseen = ChampionshipDraftService.Queue(start, 100).Select(team => team.Id).ToList();
        var order = start.Teams.OrderBy(team => team.DraftPosition).Select(team => team.Id).ToList();
        var picked = new List<int>();

        Assert.HasCount(Teams * (Roster - 1), foreseen);
        Assert.AreEqual(Teams * (Roster - 1), ChampionshipDraftService.TotalPicks(start));

        if (method == ChampionshipDraftMethod.Snake)
            CollectionAssert.AreEqual(order.Concat(Enumerable.Reverse(order)).Concat(order).ToList(), foreseen);
        else
            CollectionAssert.AreEqual(order.Concat(order).Concat(order).ToList(), foreseen);

        while (true)
        {
            var championship = await LoadAsync(hub, championshipId);
            var queue = ChampionshipDraftService.Queue(championship, 2);
            var onTheClock = ChampionshipDraftService.OnTheClock(championship);

            Assert.AreEqual(Teams * (Roster - 1), ChampionshipDraftService.TotalPicks(championship));

            if (onTheClock == null)
            {
                Assert.IsEmpty(queue);
                break;
            }

            Assert.AreEqual(onTheClock.Id, queue[0].Id);

            var player = ChampionshipDraftService.Free(championship)[0];
            var pick = await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().PickAsync(championshipId, player, Admin));

            picked.Add(pick.TeamId);

            if (queue.Count > 1)
                Assert.AreEqual(queue[1].Id, ChampionshipDraftService.OnTheClock(await LoadAsync(hub, championshipId))?.Id);
        }

        CollectionAssert.AreEqual(foreseen, picked);
    }

    [TestMethod]
    public async Task ADraftIsLiveFromTheDrawOfTheOrderUntilTheLastPlace()
    {
        using var hub = new TestHub();

        var championshipId = await SetupAsync(hub, ChampionshipDraftMethod.Snake);

        Assert.IsEmpty(await LiveAsync(hub));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().DrawOrderAsync(championshipId, Admin));

        var live = await LiveAsync(hub);

        Assert.HasCount(1, live);
        Assert.AreEqual(championshipId, live[0].Id);
        Assert.AreEqual("live-draft-cup", live[0].Slug);

        for (var index = 0; index < Teams * (Roster - 1); index++)
        {
            var championship = await LoadAsync(hub, championshipId);
            var player = ChampionshipDraftService.Free(championship)[0];

            await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().PickAsync(championshipId, player, Admin));
        }

        Assert.IsEmpty(await LiveAsync(hub));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().UndoAsync(championshipId, Admin));

        Assert.HasCount(1, await LiveAsync(hub));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(championshipId, ChampionshipStatus.Cancelled, "Rain", Admin));

        Assert.IsEmpty(await LiveAsync(hub));
    }

    [TestMethod]
    public async Task EveryPickChangesTheLatestEntryOfTheHistory()
    {
        using var hub = new TestHub();

        var championshipId = await SetupAsync(hub, ChampionshipDraftMethod.Snake);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().DrawOrderAsync(championshipId, Admin));

        var before = await LatestAsync(hub, championshipId);
        var player = ChampionshipDraftService.Free(await LoadAsync(hub, championshipId))[0];

        Assert.AreEqual(before, await LatestAsync(hub, championshipId));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().PickAsync(championshipId, player, Admin));

        var after = await LatestAsync(hub, championshipId);

        Assert.IsGreaterThan(before, after);
        Assert.AreEqual(0, await LatestAsync(hub, championshipId + 1000));
    }

    [TestMethod]
    public async Task TwoPicksAtTheSameTimeMakeOnlyOnePickAndTheOtherIsRefused()
    {
        using var hub = new TestHub();

        var championshipId = await SetupAsync(hub, ChampionshipDraftMethod.Snake);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().DrawOrderAsync(championshipId, Admin));

        var championship = await LoadAsync(hub, championshipId);
        var captain = ChampionshipDraftService.OnTheClock(championship)!.CaptainCommunityId!.Value;
        var free = ChampionshipDraftService.Free(championship);
        var attempts = Enumerable.Range(0, 4).Select(index => Task.Run(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().CaptainPickAsync(championshipId, free[index % 2], captain)))).ToList();
        var outcomes = new List<Exception?>();

        foreach (var attempt in attempts)
            try
            {
                await attempt;
                outcomes.Add(null);
            }
            catch (Exception exception)
            {
                outcomes.Add(exception);
            }

        Assert.AreEqual(1, outcomes.Count(outcome => outcome == null));
        Assert.IsTrue(outcomes.Where(outcome => outcome != null).All(outcome => outcome is L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions.ChampionshipException), string.Join("\n", outcomes.Where(outcome => outcome != null).Select(outcome => outcome!.GetType().Name + ": " + outcome.Message)));
        Assert.HasCount(1, (await LoadAsync(hub, championshipId)).DraftPicks);
    }

    private static async Task<int> SetupAsync(TestHub hub, ChampionshipDraftMethod method)
    {
        var championship = await CreateAsync(hub, "Live draft cup", Knockout());

        await hub.RunAsync(async services =>
        {
            var settings = services.GetRequiredService<IChampionshipService>();
            var teams = services.GetRequiredService<IChampionshipTeamService>();

            await settings.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Live draft cup", Slug = "live-draft-cup", PlayersPerGame = Roster, RosterSize = Roster, DraftMethod = method }, Admin);
            await settings.SetStatusAsync(championship.Id, ChampionshipStatus.TeamFormation, null, Admin);
            await teams.AddParticipantsAsync(championship.Id, Enumerable.Range(0, Teams * Roster).Select(index => FirstPlayer + index).ToList(), Admin);
            await teams.CreateTeamsAsync(championship.Id, Teams, "Team", Admin);
        });

        var created = (await LoadAsync(hub, championship.Id)).Teams.OrderBy(team => team.Seed).ToList();

        for (var index = 0; index < created.Count; index++)
        {
            var teamId = created[index].Id;
            var captain = FirstPlayer + index * Roster;

            await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().SetLeadersAsync(teamId, captain, null, Admin));
        }

        return championship.Id;
    }

    private static Task<List<ChampionshipLiveDraft>> LiveAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipDraftService>().LiveAsync());
    }

    private static Task<int> LatestAsync(TestHub hub, int championshipId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipLogService>().LatestAsync(championshipId));
    }
}
