using L4D2PlayStats.Hub.Core;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipTagNameTests
{
    private const long Leader = FirstPlayer;
    private const long Unforced = FirstPlayer + 1;
    private const long Rival = FirstPlayer + 100;
    private const long Outsider = 76561198199999999;

    [TestMethod]
    public void TheNameIsTheTagTheSeparatorAndTheForcedName()
    {
        Assert.AreEqual("ALP | Leader", ChampionshipTagNames.Compose("ALP", "Leader"));
        Assert.AreEqual("ALP | Leader", ChampionshipTagNames.Compose("ALP", "ALP | Leader"));
    }

    [TestMethod]
    public void ALongForcedNameIsClippedAndTheTagIsKept()
    {
        var name = ChampionshipTagNames.Compose("LONGTAG123", new string('x', AppConsts.ForcedNameMaxLength));

        Assert.AreEqual(AppConsts.ForcedNameMaxLength, name.Length);
        Assert.StartsWith("LONGTAG123 | xxx", name);
    }

    [TestMethod]
    public async Task BothTeamsGetTheTagOnlyAroundTheDateOfTheSeries()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await ScheduleAsync(hub, setup.SeriesId, hub.Clock.UtcNow.AddHours(1));

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));

        hub.Clock.Advance(TimeSpan.FromMinutes(30));

        var tagged = await NamesAsync(hub);

        Assert.AreEqual("ALP | Leader", tagged[Leader]);
        Assert.AreEqual("BRV | Rival", tagged[Rival]);
        Assert.AreEqual("Outsider", tagged[Outsider]);
        Assert.IsFalse(tagged.ContainsKey(Unforced));
        Assert.AreEqual(3, tagged.Count);

        hub.Clock.Advance(TimeSpan.FromMinutes(30 + 3 * 60));

        Assert.AreEqual("ALP | Leader", (await NamesAsync(hub))[Leader]);

        hub.Clock.Advance(TimeSpan.FromMinutes(1));

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));
    }

    [TestMethod]
    public async Task AGameInProgressKeepsTheTagUntilItEnds()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await ScheduleAsync(hub, setup.SeriesId, hub.Clock.UtcNow.AddHours(-10));

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));

        await GameStatusAsync(hub, setup.SeriesId, ChampionshipGameStatus.InProgress);

        Assert.AreEqual("BRV | Rival", (await NamesAsync(hub))[Rival]);

        await GameStatusAsync(hub, setup.SeriesId, ChampionshipGameStatus.Played);

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));
    }

    [TestMethod]
    public async Task NoTagWhenTheOptionIsOffOrTheChampionshipIsNotRunning()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub, enabled: false);

        await ScheduleAsync(hub, setup.SeriesId, hub.Clock.UtcNow);

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));

        await UpdateChampionshipAsync(hub, setup.ChampionshipId, true);

        Assert.AreEqual("ALP | Leader", (await NamesAsync(hub))[Leader]);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(setup.ChampionshipId, ChampionshipStatus.Finished, null, Admin));

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));
    }

    [TestMethod]
    public async Task NoTagWhenTheModuleIsOff()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await ScheduleAsync(hub, setup.SeriesId, hub.Clock.UtcNow);
        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Ranking = true }));

        CollectionAssert.AreEquivalent(Plain(), await NamesAsync(hub));
    }

    [TestMethod]
    public async Task OnlyTheApprovedTagIsUsed()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await ScheduleAsync(hub, setup.SeriesId, hub.Clock.UtcNow);
        await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipTeams
            .Where(team => team.Id == setup.TeamAId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(team => team.Tag, (string?)null).SetProperty(team => team.PendingTag, "NEW")));

        var names = await NamesAsync(hub);

        Assert.AreEqual("Leader", names[Leader]);
        Assert.AreEqual("BRV | Rival", names[Rival]);
    }

    [TestMethod]
    public async Task TheMinutesAndHoursOfTheTagAreKeptWithinTheLimits()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateServerAsync(setup.ChampionshipId, new ChampionshipServerForm { TeamTagNames = true, TeamTagMinutesBefore = 100000, TeamTagHoursAfter = -5 }, Admin));

        var championship = await LoadAsync(hub, setup.ChampionshipId);

        Assert.IsTrue(championship.TeamTagNames);
        Assert.AreEqual(AppConsts.ChampionshipMaxTeamTagMinutesBefore, championship.TeamTagMinutesBefore);
        Assert.AreEqual(0, championship.TeamTagHoursAfter);
    }

    [TestMethod]
    public async Task SavingTheSettingsKeepsTheTagOfTheTeamInTheNames()
    {
        using var hub = new TestHub();

        var setup = await SetupAsync(hub);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateAsync(setup.ChampionshipId, new ChampionshipSettingsForm { Name = "Renamed cup" }, Admin));

        var championship = await LoadAsync(hub, setup.ChampionshipId);

        Assert.AreEqual("Renamed cup", championship.Name);
        Assert.IsTrue(championship.TeamTagNames);
        Assert.AreEqual(30, championship.TeamTagMinutesBefore);
        Assert.AreEqual(3, championship.TeamTagHoursAfter);
    }

    private static async Task<(int ChampionshipId, int SeriesId, int TeamAId)> SetupAsync(TestHub hub, bool enabled = true)
    {
        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Ranking = true, Championships = true }));

        var championship = await CreateAsync(hub, "Cup", Knockout());
        var teams = await TeamsAsync(hub, championship.Id, 2);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().UpdateTeamAsync(teams[0], "Alpha", "ALP", 1, Admin));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().UpdateTeamAsync(teams[1], "Bravo", "BRV", 2, Admin));
        await UpdateChampionshipAsync(hub, championship.Id, enabled);
        await GenerateAsync(hub, (await LoadAsync(hub, championship.Id)).Stages.Single().Id);

        foreach (var (communityId, name) in Plain())
            await hub.RunAsync(services => services.GetRequiredService<IForcedNameService>().SaveAsync(communityId, name, Admin));

        var series = (await LoadAsync(hub, championship.Id)).Stages.Single().Series.Single(item => item.HasTeams);

        return (championship.Id, series.Id, teams[0]);
    }

    private static Dictionary<long, string> Plain()
    {
        return new Dictionary<long, string> { [Leader] = "Leader", [Rival] = "Rival", [Outsider] = "Outsider" };
    }

    private static Task UpdateChampionshipAsync(TestHub hub, int championshipId, bool enabled)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateServerAsync(championshipId, new ChampionshipServerForm { TeamTagNames = enabled, TeamTagMinutesBefore = 30, TeamTagHoursAfter = 3 }, Admin));
    }

    private static Task ScheduleAsync(TestHub hub, int seriesId, DateTime utc)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(series => series.Id == seriesId).ExecuteUpdateAsync(setters => setters.SetProperty(series => series.ScheduledAtUtc, utc)));
    }

    private static Task GameStatusAsync(TestHub hub, int seriesId, ChampionshipGameStatus status)
    {
        return hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipGames.Where(game => game.SeriesId == seriesId && game.Number == 1).ExecuteUpdateAsync(setters => setters.SetProperty(game => game.Status, status)));
    }

    private static Task<Dictionary<long, string>> NamesAsync(TestHub hub)
    {
        return hub.RunAsync(async services =>
        {
            var names = await services.GetRequiredService<IChampionshipTagNameService>().ApplyAsync(services.GetRequiredService<IForcedNameStore>().All);

            return names.ToDictionary();
        });
    }
}
