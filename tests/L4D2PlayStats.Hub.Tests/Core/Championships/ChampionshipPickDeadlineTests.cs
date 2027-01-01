using L4D2PlayStats.Hub.Core;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Championships;

[TestClass]
public class ChampionshipPickDeadlineTests
{
    private const long CaptainA = FirstPlayer;
    private const long CaptainB = FirstPlayer + 100;

    [TestMethod]
    public async Task ANewChampionshipDrawsTheMissingChoicesSeventyTwoAndTwentyFourHoursBefore()
    {
        using var hub = new TestHub();

        var championship = await LoadAsync(hub, (await CreateAsync(hub, "Cup", Knockout())).Id);

        Assert.IsTrue(championship.PickDeadlines);
        Assert.AreEqual(72, championship.VetoHoursBefore);
        Assert.AreEqual(24, championship.PickHoursBefore);
    }

    [TestMethod]
    public async Task TheVetoesNeverCloseAfterTheCampaignsAndTheHoursHaveALimit()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Cup", Knockout());

        await SettingsAsync(hub, championship.Id, true, 10, 48);

        var saved = await LoadAsync(hub, championship.Id);

        Assert.AreEqual(48, saved.PickHoursBefore);
        Assert.AreEqual(48, saved.VetoHoursBefore);

        await SettingsAsync(hub, championship.Id, false, 100000, -3);

        saved = await LoadAsync(hub, championship.Id);

        Assert.IsFalse(saved.PickDeadlines);
        Assert.AreEqual(0, saved.PickHoursBefore);
        Assert.AreEqual(AppConsts.ChampionshipMaxPickHoursBefore, saved.VetoHoursBefore);
    }

    [TestMethod]
    public async Task TheMissingVetoesAreDrawnAtTheirDeadlineAndTheMissingCampaignsAtTheirs()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());
        var date = hub.Clock.UtcNow.AddDays(5);

        await ScheduleAsync(hub, seriesId, date);
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[0].Id, CaptainA));

        Assert.AreEqual(0, await DrawAsync(hub));

        hub.Clock.UtcNow = date.AddHours(-72).AddMinutes(-1);

        Assert.AreEqual(0, await DrawAsync(hub));

        hub.Clock.UtcNow = date.AddHours(-72);

        Assert.AreEqual(1, await DrawAsync(hub));

        var series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.AreEqual(campaigns[0].Id, series.TeamAVetoCampaignId);
        Assert.IsFalse(series.TeamAVetoDrawn);
        Assert.IsNotNull(series.TeamBVetoCampaignId);
        Assert.AreNotEqual(campaigns[0].Id, series.TeamBVetoCampaignId);
        Assert.IsTrue(series.TeamBVetoDrawn);
        Assert.IsTrue(series.Games.All(game => game.CampaignId == null));
        Assert.AreEqual(0, await DrawAsync(hub));

        var games = series.Games.OrderBy(game => game.Number).ToList();
        var vetoes = new[] { series.TeamAVetoCampaignId!.Value, series.TeamBVetoCampaignId!.Value };
        var pickA = campaigns.First(campaign => !vetoes.Contains(campaign.Id)).Id;

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().PickAsync(games[0].Id, pickA, CaptainA));

        hub.Clock.UtcNow = date.AddHours(-24);

        Assert.AreEqual(1, await DrawAsync(hub));

        series = Series(await LoadAsync(hub, championship.Id), seriesId);
        games = series.Games.OrderBy(game => game.Number).ToList();

        Assert.AreEqual(pickA, games[0].CampaignId);
        Assert.AreEqual(ChampionshipCampaignSource.Pick, games[0].CampaignSource);
        Assert.AreEqual(ChampionshipCampaignSource.Draw, games[1].CampaignSource);
        Assert.AreEqual(series.TeamBId, games[1].PickedByTeamId);
        CollectionAssert.DoesNotContain(vetoes.Append(pickA).ToArray(), games[1].CampaignId!.Value);
        Assert.AreEqual(ChampionshipCampaignSource.Draw, games[2].CampaignSource);
        Assert.IsNull(games[2].PickedByTeamId);
        CollectionAssert.DoesNotContain(vetoes.Append(pickA).Append(games[1].CampaignId!.Value).ToArray(), games[2].CampaignId!.Value);
        Assert.AreEqual(0, await DrawAsync(hub));

        var logs = await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.AsNoTracking().Where(log => log.ChampionshipId == championship.Id && log.CommunityId == null).Select(log => log.Text).ToListAsync());

        CollectionAssert.Contains(logs, "The time to veto ran out and the site drew the veto of {0} in {1}");
        CollectionAssert.Contains(logs, "The time to choose ran out and the site drew the campaign of game {0} for {1} in {2}");
    }

    [TestMethod]
    public async Task TheCaptainsCannotVetoNorChangeTheirCampaignsAfterTheDeadline()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());
        var date = hub.Clock.UtcNow.AddDays(5);

        await ScheduleAsync(hub, seriesId, date);
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[0].Id, CaptainA));

        hub.Clock.UtcNow = date.AddHours(-72);

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[1].Id, CaptainB)));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, false, null, campaigns[1].Id, Admin));

        var games = Series(await LoadAsync(hub, championship.Id), seriesId).Games.OrderBy(game => game.Number).ToList();

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().PickAsync(games[0].Id, campaigns[2].Id, CaptainA));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().PickAsync(games[1].Id, campaigns[3].Id, CaptainB));

        hub.Clock.UtcNow = date.AddHours(-24);

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().PickAsync(games[0].Id, campaigns[4].Id, CaptainA)));

        var series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.IsFalse(series.TeamBVetoDrawn);
        Assert.AreEqual(campaigns[2].Id, series.Games.Single(game => game.Number == 1).CampaignId);
        Assert.AreEqual(0, await DrawAsync(hub));
    }

    [TestMethod]
    public async Task AVetoTheAdministrationSavesAsItWasKeepsItsDrawnMarkAndLeavesNoHistory()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());
        var date = hub.Clock.UtcNow.AddDays(5);

        await ScheduleAsync(hub, seriesId, date);

        hub.Clock.UtcNow = date.AddHours(-72);

        Assert.AreEqual(1, await DrawAsync(hub));

        var drawn = Series(await LoadAsync(hub, championship.Id), seriesId);

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, drawn.TeamAVetoCampaignId, drawn.TeamAVetoCampaignId, Admin));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, false, drawn.TeamBVetoCampaignId, drawn.TeamBVetoCampaignId, Admin));

        var series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.AreEqual(drawn.TeamAVetoCampaignId, series.TeamAVetoCampaignId);
        Assert.AreEqual(drawn.TeamBVetoCampaignId, series.TeamBVetoCampaignId);
        Assert.IsTrue(series.TeamAVetoDrawn);
        Assert.IsTrue(series.TeamBVetoDrawn);
        Assert.AreEqual(0, await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.CountAsync(log => log.ChampionshipId == championship.Id && log.Text == "Set a veto in {0}")));

        var other = campaigns.First(campaign => campaign.Id != drawn.TeamAVetoCampaignId && campaign.Id != drawn.TeamBVetoCampaignId).Id;

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, drawn.TeamAVetoCampaignId, other, Admin));

        series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.AreEqual(other, series.TeamAVetoCampaignId);
        Assert.IsFalse(series.TeamAVetoDrawn);
        Assert.IsTrue(series.TeamBVetoDrawn);
        Assert.AreEqual(1, await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.CountAsync(log => log.ChampionshipId == championship.Id && log.Text == "Set a veto in {0}")));
    }

    [TestMethod]
    public async Task AVetoMadeWhileTheWindowOfTheSeriesWasOpenSurvivesItsSave()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());

        await ScheduleAsync(hub, seriesId, hub.Clock.UtcNow.AddDays(5));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[0].Id, CaptainA));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, null, null, Admin));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, null, campaigns[0].Id, Admin));

        var kept = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.AreEqual(campaigns[0].Id, kept.TeamAVetoCampaignId);
        Assert.AreEqual(0, await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.CountAsync(log => log.ChampionshipId == championship.Id && log.Text == "Set a veto in {0}")));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, null, campaigns[1].Id, Admin));

        var changed = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.AreEqual(campaigns[1].Id, changed.TeamAVetoCampaignId);
        Assert.AreEqual(1, await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipLogs.CountAsync(log => log.ChampionshipId == championship.Id && log.Text == "Set a veto in {0}")));
    }

    [TestMethod]
    public async Task APausedChampionshipRefusesTheSeriesActionsOfTheCaptainsAndNotOfTheAdministration()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());
        var date = hub.Clock.UtcNow.AddDays(5);
        var games = Series(await LoadAsync(hub, championship.Id), seriesId).Games.OrderBy(game => game.Number).ToList();

        await ScheduleAsync(hub, seriesId, date);
        await SettingsAsync(hub, championship.Id, true, 72, 24, true);

        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[0].Id, CaptainA)));
        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().PickAsync(games[0].Id, campaigns[1].Id, CaptainA)));
        await Assert.ThrowsExactlyAsync<ChampionshipException>(() => hub.RunAsync(services => services.GetRequiredService<IChampionshipScheduleService>().ProposeAsync(seriesId, date.AddDays(1), CaptainA)));

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetVetoAsync(seriesId, true, null, campaigns[0].Id, Admin));

        Assert.AreEqual(campaigns[0].Id, Series(await LoadAsync(hub, championship.Id), seriesId).TeamAVetoCampaignId);
    }

    [TestMethod]
    public async Task NothingIsDrawnWithoutADateWhenTurnedOffOrWhileTheCaptainsArePaused()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);

        hub.Clock.Advance(TimeSpan.FromDays(30));

        Assert.AreEqual(0, await DrawAsync(hub));

        var date = hub.Clock.UtcNow.AddHours(1);

        await ScheduleAsync(hub, seriesId, date);
        await SettingsAsync(hub, championship.Id, false, 72, 24);

        Assert.AreEqual(0, await DrawAsync(hub));

        await SettingsAsync(hub, championship.Id, true, 72, 24, paused: true);

        Assert.AreEqual(0, await DrawAsync(hub));

        await SettingsAsync(hub, championship.Id, true, 72, 24);

        Assert.AreEqual(1, await DrawAsync(hub));

        var series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.IsTrue(series.TeamAVetoDrawn);
        Assert.IsTrue(series.TeamBVetoDrawn);
        Assert.IsTrue(series.Games.All(game => game.CampaignId != null));
    }

    [TestMethod]
    public async Task NothingIsDrawnWhileTheSiteIsInReadOnlyMode()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);

        await ScheduleAsync(hub, seriesId, hub.Clock.UtcNow.AddHours(1));
        await PauseTests.PauseAsync(hub, SiteAction.Everything);

        Assert.AreEqual(0, await DrawAsync(hub));

        var series = Series(await LoadAsync(hub, championship.Id), seriesId);

        Assert.IsNull(series.TeamAVetoCampaignId);
        Assert.IsNull(series.TeamBVetoCampaignId);
        Assert.IsTrue(series.Games.All(game => game.CampaignId == null));

        await PauseTests.ResumeAsync(hub, SiteAction.Everything);

        Assert.AreEqual(1, await DrawAsync(hub));
        Assert.IsTrue(Series(await LoadAsync(hub, championship.Id), seriesId).Games.All(game => game.CampaignId != null));
    }

    [TestMethod]
    public async Task TheDrawSavesNothingWhenThereIsNothingItCanDraw()
    {
        using var hub = new TestHub();

        var (championship, seriesId) = await SeriesAsync(hub);
        var campaigns = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync());
        var date = hub.Clock.UtcNow.AddDays(5);
        var games = Series(await LoadAsync(hub, championship.Id), seriesId).Games.OrderBy(game => game.Number).ToList();

        await ScheduleAsync(hub, seriesId, date);
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().VetoAsync(seriesId, campaigns[0].Id, CaptainA));
        await ResultAsync(hub, games[0].Id, 600, 400);

        hub.Clock.UtcNow = date.AddHours(-24);

        var saved = (await LoadAsync(hub, championship.Id)).UpdatedAtUtc;

        Assert.AreEqual(0, await DrawAsync(hub));

        var after = await LoadAsync(hub, championship.Id);
        var series = Series(after, seriesId);

        Assert.AreEqual(saved, after.UpdatedAtUtc);
        Assert.IsNull(series.TeamBVetoCampaignId);
        Assert.IsTrue(series.Games.Where(game => game.Number > 1).All(game => game.CampaignId == null));
    }

    [TestMethod]
    public async Task ADateCloserThanALimitIsKnownToBeDrawnAtOnceBeforeItIsSet()
    {
        using var hub = new TestHub();

        var (_, seriesId) = await SeriesAsync(hub);
        var now = hub.Clock.UtcNow;
        var (loaded, stage, series) = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().SeriesAsync(seriesId));

        Assert.IsFalse(ChampionshipPickDeadlines.VetoesDrawnAtOnce(loaded, stage, series, now.AddHours(72).AddMinutes(1), now));
        Assert.IsTrue(ChampionshipPickDeadlines.VetoesDrawnAtOnce(loaded, stage, series, now.AddHours(72), now));
        Assert.IsFalse(ChampionshipPickDeadlines.PicksDrawnAtOnce(loaded, stage, series, now.AddHours(24).AddMinutes(1), now));
        Assert.IsTrue(ChampionshipPickDeadlines.PicksDrawnAtOnce(loaded, stage, series, now.AddHours(24), now));

        await ScheduleAsync(hub, seriesId, now.AddHours(20));

        Assert.AreEqual(1, await DrawAsync(hub));

        (loaded, stage, series) = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().SeriesAsync(seriesId));

        Assert.IsTrue(series.TeamAVetoDrawn && series.TeamBVetoDrawn);
        Assert.IsTrue(series.Games.All(game => game.CampaignId != null));
        Assert.IsFalse(ChampionshipPickDeadlines.VetoesDrawnAtOnce(loaded, stage, series, now.AddHours(20), now));
        Assert.IsFalse(ChampionshipPickDeadlines.PicksDrawnAtOnce(loaded, stage, series, now.AddHours(20), now));

        var (withoutLimits, otherSeriesId) = await SeriesAsync(hub);

        await SettingsAsync(hub, withoutLimits.Id, false, 72, 24);

        (loaded, stage, series) = await hub.RunAsync(services => services.GetRequiredService<IChampionshipLoadService>().SeriesAsync(otherSeriesId));

        Assert.IsFalse(ChampionshipPickDeadlines.VetoesDrawnAtOnce(loaded, stage, series, now.AddHours(20), now));
        Assert.IsFalse(ChampionshipPickDeadlines.PicksDrawnAtOnce(loaded, stage, series, now.AddHours(20), now));
    }

    private static async Task<(Championship Championship, int SeriesId)> SeriesAsync(TestHub hub)
    {
        var championship = await CreateAsync(hub, "Cup", Knockout());
        var stageId = (await LoadAsync(hub, championship.Id)).Stages.Single().Id;

        await TeamsAsync(hub, championship.Id, 2);
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipStageService>().UpdateAsync(stageId, new ChampionshipStageForm { Name = "Final", Type = ChampionshipStageType.Knockout, BestOf = 3, FinalBestOf = 3, CampaignRule = ChampionshipCampaignRule.Picks, Veto = true, OncePerTeam = true, Tiebreakers = [] }, Admin));
        await GenerateAsync(hub, stageId);

        return (championship, (await LoadAsync(hub, championship.Id)).Stages.Single().Series.Single().Id);
    }

    private static Task ScheduleAsync(TestHub hub, int seriesId, DateTime date)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetScheduleAsync(seriesId, date, null, null, Admin));
    }

    private static Task<int> DrawAsync(TestHub hub)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().DrawLateChoicesAsync());
    }

    private static Task SettingsAsync(TestHub hub, int championshipId, bool enabled, int vetoHours, int pickHours, bool paused = false)
    {
        return hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().UpdateAsync(championshipId, new ChampionshipSettingsForm { Name = "Cup", PickDeadlines = enabled, VetoHoursBefore = vetoHours, PickHoursBefore = pickHours, CaptainsPaused = paused }, Admin));
    }
}
