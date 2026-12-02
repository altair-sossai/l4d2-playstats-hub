using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class ChampionshipQueryTests
{
    [TestMethod]
    public async Task ADraftIsNeverReturned()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Secret Cup", Knockout());
        await TeamsAsync(hub, championship.Id, 4);

        var listing = await QueryAsync(hub, query => query.ListResultsAsync(1, 25));

        Assert.IsEmpty(listing.Current);
        Assert.AreEqual(0, listing.History.Total);
        Assert.IsNull(await QueryAsync(hub, query => query.DetailsAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.TeamsAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.StandingsAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.BracketAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.GamesAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.StatisticsAsync("secret-cup")));
        Assert.IsNull(await QueryAsync(hub, query => query.DetailsAsync("no-such-cup")));
    }

    [TestMethod]
    public async Task ALeagueHasTheStandingsGamesAndStatisticsOfItsPages()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Winter League", RoundRobin());
        var teams = await TeamsAsync(hub, championship.Id, 4);
        var stageId = (await LoadAsync(hub, championship.Id)).Stages.Single().Id;

        await GenerateAsync(hub, stageId);

        var loaded = await LoadAsync(hub, championship.Id);
        var first = loaded.Stages.Single().Series.OrderBy(series => series.Round).ThenBy(series => series.Position).First();

        await PlaySeriesAsync(hub, championship.Id, first.Id, true);

        loaded = await LoadAsync(hub, championship.Id);

        var details = (await QueryAsync(hub, query => query.DetailsAsync("winter-league")))!;
        var standings = (await QueryAsync(hub, query => query.StandingsAsync("winter-league")))!;
        var games = (await QueryAsync(hub, query => query.GamesAsync("winter-league")))!;
        var bracket = (await QueryAsync(hub, query => query.BracketAsync("winter-league")))!;
        var statistics = (await QueryAsync(hub, query => query.StatisticsAsync("winter-league")))!;
        var series = (await QueryAsync(hub, query => query.SeriesAsync("winter-league", first.Id)))!;
        var stage = loaded.Stages.Single();
        var group = stage.Groups.Single();
        var expected = ChampionshipStages.Standings(stage, group);
        var records = ChampionshipTeamRecords.Of(loaded);

        Assert.AreEqual(ChampionshipStatus.Running, details.Status);
        Assert.AreEqual("/championships/winter-league", details.Url);
        Assert.AreEqual(4, details.TeamCount);
        Assert.IsNull(details.Champion);
        Assert.IsNull(details.Podium);
        Assert.HasCount(1, details.Stages);
        Assert.IsTrue(details.Stages[0].Generated);
        Assert.IsFalse(details.Stages[0].Finished);
        Assert.AreEqual(ChampionshipStageType.RoundRobin, details.Stages[0].Type);
        Assert.HasCount(loaded.Participants.Count, details.Participants);
        Assert.IsEmpty(bracket);
        Assert.HasCount(1, standings);
        Assert.AreEqual(stageId, standings[0].StageId);
        CollectionAssert.AreEqual(expected.Select(row => row.TeamId).ToList(), standings[0].Groups.Single().Standings.Select(row => row.Team.Id).ToList());
        CollectionAssert.AreEqual(expected.Select(row => row.Points).ToList(), standings[0].Groups.Single().Standings.Select(row => row.Points).ToList());
        Assert.IsTrue(standings[0].Groups.Single().Standings.All(row => !row.Qualified));
        Assert.HasCount(stage.Series.Count(item => !item.Bye), games);
        CollectionAssert.AreEqual(ChampionshipStages.Schedule(stage).Select(item => item.Id).ToList(), games.Select(item => item.Id).ToList());
        Assert.AreEqual(ChampionshipSeriesStatus.Finished, series.Status);
        Assert.AreEqual(first.TeamAId, series.WinnerTeamId);
        Assert.AreEqual(first.TeamAId, series.TeamA!.Id);
        Assert.AreEqual($"/championships/winter-league/series/{first.Id}", series.Url);
        Assert.AreEqual(ChampionshipGameStatus.Played, series.Games[0].Status);
        Assert.AreEqual(600, series.Games[0].TeamATotal);
        Assert.AreEqual(ChampionshipResultSource.Manual, series.Games[0].ResultSource);
        Assert.IsNull(series.Games[0].MatchUrl);
        CollectionAssert.AreEqual(records.Select(record => record.Team.Id).ToList(), statistics.Teams.Select(row => row.Team.Id).ToList());
        Assert.AreEqual(1, statistics.Teams[0].SeriesWins);
        Assert.AreEqual(600, statistics.Teams[0].Scored);
        Assert.IsEmpty(statistics.Players);
        Assert.IsNull(await QueryAsync(hub, query => query.SeriesAsync("winter-league", int.MaxValue)));
        CollectionAssert.Contains(teams, standings[0].Groups.Single().Standings[0].Team.Id);
    }

    [TestMethod]
    public async Task ABracketGoesFromTheFirstRoundToTheFinalAndAFinishedOneHasAChampion()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Spring Cup", Knockout(bestOf: 1, rule: ChampionshipCampaignRule.RoundDraw));
        await TeamsAsync(hub, championship.Id, 4);

        var stageId = (await LoadAsync(hub, championship.Id)).Stages.Single().Id;

        await GenerateAsync(hub, stageId);

        for (var round = 1; round <= 2; round++)
        {
            var loaded = await LoadAsync(hub, championship.Id);

            foreach (var series in loaded.Stages.Single().Series.Where(item => item.Round == round && item is { HasTeams: true, Finished: false }))
                await PlaySeriesAsync(hub, championship.Id, series.Id, true);
        }

        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(championship.Id, ChampionshipStatus.Finished, null, Admin));

        var finished = await LoadAsync(hub, championship.Id);
        var podium = ChampionshipPodiums.Of(finished);
        var bracket = (await QueryAsync(hub, query => query.BracketAsync("spring-cup")))!;
        var details = (await QueryAsync(hub, query => query.DetailsAsync("spring-cup")))!;
        var listing = await QueryAsync(hub, query => query.ListResultsAsync(1, 25));

        Assert.HasCount(1, bracket);
        Assert.HasCount(2, bracket[0].Rounds);
        Assert.HasCount(2, bracket[0].Rounds[0].Series);
        Assert.HasCount(1, bracket[0].Rounds[1].Series);
        Assert.AreEqual(2, bracket[0].Rounds[1].Series[0].RoundCount);
        Assert.AreEqual(podium.Champion, bracket[0].Rounds[1].Series[0].WinnerTeamId);
        Assert.AreEqual(podium.Champion, details.Champion!.Id);
        Assert.AreEqual(podium.Champion, details.Podium!.Champion.Id);
        Assert.AreEqual(podium.RunnerUp, details.Podium.RunnerUp!.Id);
        Assert.IsTrue(details.Stages[0].Finished);
        Assert.IsEmpty(listing.Current);
        Assert.AreEqual(1, listing.History.Total);
        Assert.AreEqual(podium.Champion, listing.History.Items[0].Champion!.Id);
        Assert.AreEqual(ChampionshipStatus.Finished, listing.History.Items[0].Status);
        Assert.IsEmpty((await QueryAsync(hub, query => query.ListResultsAsync(3, 25))).History.Items);
    }

    [TestMethod]
    public async Task TheTeamsListTheCaptainFirstAndTheParticipantsWithoutATeam()
    {
        using var hub = new TestHub();

        var championship = await CreateAsync(hub, "Autumn Cup", Knockout());
        await TeamsAsync(hub, championship.Id, 2);
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().AddParticipantsAsync(championship.Id, [FirstPlayer + 900], Admin));
        await hub.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(championship.Id, ChampionshipStatus.TeamFormation, null, Admin));

        var teams = (await QueryAsync(hub, query => query.TeamsAsync("autumn-cup")))!;
        var first = teams.Teams[0];

        Assert.HasCount(2, teams.Teams);
        Assert.AreEqual(1, first.Seed);
        Assert.HasCount(4, first.Players);
        Assert.AreEqual(ChampionshipTeamRole.Captain, first.Players[0].Role);
        Assert.AreEqual(FirstPlayer.ToString(), first.Players[0].Player.CommunityId);
        Assert.AreEqual(ChampionshipTeamRole.ViceCaptain, first.Players[1].Role);
        Assert.AreEqual(ChampionshipTeamRole.Player, first.Players[2].Role);
        Assert.HasCount(1, teams.PlayersWithoutTeam);
        Assert.AreEqual((FirstPlayer + 900).ToString(), teams.PlayersWithoutTeam[0].Player.CommunityId);
        Assert.IsNull(teams.PlayersWithoutTeam[0].Role);
    }

    private static Task<T> QueryAsync<T>(TestHub hub, Func<IChampionshipQuery, Task<T>> action)
    {
        return hub.RunAsync(services => action(services.GetRequiredService<IChampionshipQuery>()));
    }
}
