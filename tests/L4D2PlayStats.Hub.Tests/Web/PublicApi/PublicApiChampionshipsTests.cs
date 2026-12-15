using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Core.Championships.ChampionshipFixture;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiChampionshipsTests
{
    [TestMethod]
    public async Task TheListHasTheChampionshipsInProgressAndAPageOfTheHistory()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var client = factory.Client();

        await LeagueAsync(factory, "Running League");
        await CreateWebAsync(factory, "Hidden Draft", Knockout());

        for (var index = 1; index <= 3; index++)
        {
            var finished = await CreateWebAsync(factory, $"Old Cup {index}", Knockout());

            await factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().SetStatusAsync(finished.Id, ChampionshipStatus.Cancelled, "Rain", Admin));
        }

        var list = await JsonAsync(client, "/api/v1/championships?pageSize=2");
        var past = await JsonAsync(client, "/api/v1/championships?pageSize=2&page=9");
        var current = list.GetProperty("current");
        var history = list.GetProperty("history");
        var card = current[0];

        CollectionAssert.AreEqual(Sorted("current", "history"), Keys(list));
        Assert.AreEqual(1, current.GetArrayLength());
        CollectionAssert.AreEqual(Sorted("id", "slug", "name", "status", "startsOn", "teamCount", "participantCount", "url"), Keys(card));
        Assert.AreEqual("running-league", card.GetProperty("slug").GetString());
        Assert.AreEqual("2026-12-01", card.GetProperty("startsOn").GetString());
        Assert.AreEqual("Running", card.GetProperty("status").GetString());
        Assert.AreEqual("/championships/running-league", card.GetProperty("url").GetString());
        Assert.AreEqual(4, card.GetProperty("teamCount").GetInt32());
        Assert.AreEqual(3, history.GetProperty("total").GetInt32());
        Assert.AreEqual(2, history.GetProperty("items").GetArrayLength());
        Assert.AreEqual(2, history.GetProperty("totalPages").GetInt32());
        Assert.AreEqual("Cancelled", history.GetProperty("items")[0].GetProperty("status").GetString());
        Assert.AreEqual(0, past.GetProperty("history").GetProperty("items").GetArrayLength());
        Assert.AreEqual(9, past.GetProperty("history").GetProperty("page").GetInt32());
        Assert.DoesNotContain("hidden-draft", list.ToString());
    }

    [TestMethod]
    public async Task EveryPartOfAChampionshipHasItsEndpoint()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var client = factory.Client();

        var (championship, seriesId) = await LeagueAsync(factory, "Winter League");
        var url = "/api/v1/championships/winter-league";

        var details = await JsonAsync(client, url);
        var teams = await JsonAsync(client, $"{url}/teams");
        var standings = await JsonAsync(client, $"{url}/standings");
        var bracket = await JsonAsync(client, $"{url}/bracket");
        var games = await JsonAsync(client, $"{url}/games");
        var series = await JsonAsync(client, $"{url}/series/{seriesId}");
        var statistics = await JsonAsync(client, $"{url}/statistics");
        var team = teams.GetProperty("teams")[0];
        var row = standings[0].GetProperty("groups")[0].GetProperty("standings")[0];
        var game = series.GetProperty("games")[0];

        CollectionAssert.AreEqual(Sorted("id", "slug", "name", "status", "startsOn", "teamCount", "participantCount", "url", "playersPerGame", "rosterSize", "substitutes", "joinRequests", "antiCheatRequired", "draftMethod", "broadcasts", "galleryUrls", "stages", "campaigns", "participants"), Keys(details));
        Assert.AreEqual(0, details.GetProperty("broadcasts").GetArrayLength());
        Assert.AreEqual(championship.Id, details.GetProperty("id").GetInt32());
        Assert.AreEqual("RoundRobin", details.GetProperty("stages")[0].GetProperty("type").GetString());
        Assert.IsTrue(details.GetProperty("stages")[0].GetProperty("generated").GetBoolean());
        Assert.AreEqual(16, details.GetProperty("participants").GetArrayLength());
        CollectionAssert.AreEqual(Sorted("teams", "playersWithoutTeam"), Keys(teams));
        CollectionAssert.AreEqual(Sorted("id", "name", "seed", "players"), Keys(team));
        Assert.AreEqual("Captain", team.GetProperty("players")[0].GetProperty("role").GetString());
        Assert.AreEqual(championship.Teams.OrderBy(item => item.Seed).First().CaptainCommunityId.ToString(), team.GetProperty("players")[0].GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual(JsonValueKind.Array, standings.ValueKind);
        CollectionAssert.AreEqual(Sorted("stageId", "name", "qualifiers", "pointsForWin", "pointsForDraw", "pointsForLoss", "tiebreakers", "groups"), Keys(standings[0]));
        CollectionAssert.AreEqual(Sorted("position", "team", "points", "penaltyPoints", "played", "wins", "draws", "losses", "scoreFor", "scoreAgainst", "penalties", "difference", "qualified"), Keys(row));
        Assert.AreEqual(3, row.GetProperty("points").GetInt32());
        Assert.AreEqual(0, bracket.GetArrayLength());
        Assert.AreEqual(6, games.GetArrayLength());
        Assert.AreEqual(seriesId, series.GetProperty("id").GetInt32());
        Assert.AreEqual("Finished", series.GetProperty("status").GetString());
        Assert.AreEqual($"/championships/winter-league/series/{seriesId}", series.GetProperty("url").GetString());
        Assert.AreEqual(series.GetProperty("teamA").GetProperty("id").GetInt32(), series.GetProperty("winnerTeamId").GetInt32());
        CollectionAssert.AreEqual(Sorted("number", "status", "campaign", "campaignSource", "teamAScore", "teamBScore", "teamAPenalty", "teamBPenalty", "teamATotal", "teamBTotal", "replay", "playedAt", "resultSource", "links"), Keys(game));
        Assert.AreEqual("Played", game.GetProperty("status").GetString());
        Assert.EndsWith("Z", game.GetProperty("playedAt").GetString()!);
        CollectionAssert.AreEqual(Sorted("teams", "players"), Keys(statistics));
        CollectionAssert.AreEqual(Sorted("team", "seriesWins", "seriesDraws", "seriesLosses", "gameWins", "gameLosses", "scored", "conceded"), Keys(statistics.GetProperty("teams")[0]));
        Assert.AreEqual(1, statistics.GetProperty("teams")[0].GetProperty("seriesWins").GetInt32());
    }

    [TestMethod]
    public async Task ADraftOrAMissingChampionshipIsNotFound()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var client = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await CreateWebAsync(factory, "Hidden Draft", Knockout());

        var (_, seriesId) = await LeagueAsync(factory, "Open League");

        foreach (var path in new[] { "", "/teams", "/standings", "/bracket", "/games", "/statistics", "/series/1" })
        {
            await ProblemAsync(client, $"/api/v1/championships/hidden-draft{path}", HttpStatusCode.NotFound);
            await ProblemAsync(administrator, $"/api/v1/championships/hidden-draft{path}?admin", HttpStatusCode.NotFound);
            await ProblemAsync(client, $"/api/v1/championships/no-such-championship{path}", HttpStatusCode.NotFound);
        }

        await ProblemAsync(client, $"/api/v1/championships/open-league/series/{seriesId + 1000}", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/championships?pageSize=0", HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task WithTheChampionshipsOffEveryEndpointIsNotFound()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var client = factory.Client();

        await LeagueAsync(factory, "Closed League");
        await factory.SaveAsync(new ModuleSettings { Ranking = true, Championships = false });

        foreach (var url in new[] { "/api/v1/championships", "/api/v1/championships/closed-league", "/api/v1/championships/closed-league/games" })
            await ProblemAsync(client, url, HttpStatusCode.NotFound);
    }

    private static async Task<(Championship Championship, int SeriesId)> LeagueAsync(HubWebFactory factory, string name)
    {
        var championship = await CreateWebAsync(factory, name, RoundRobin());
        var offset = (await factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().PageAsync(1, 100))).Total * 1000;

        await factory.RunAsync(async services =>
        {
            var loaded = (await services.GetRequiredService<IChampionshipLoadService>().LoadAsync(championship.Id, false))!;

            await services.GetRequiredService<IChampionshipService>().UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = loaded.Name, PlayersPerGame = 4, RosterSize = 4, DraftMethod = loaded.DraftMethod, StartsOn = new DateTime(2026, 12, 1) }, Admin);
        });

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().CreateTeamsAsync(championship.Id, 4, "Team", Admin));

        var teams = (await ChampionshipWeb.LoadAsync(factory, championship.Id)).Teams.OrderBy(team => team.Seed).ToList();

        for (var index = 0; index < teams.Count; index++)
        {
            var teamId = teams[index].Id;
            var captain = FirstPlayer + offset + index * 100;

            for (var player = 0; player < 4; player++)
            {
                var communityId = captain + player;

                await factory.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().AddMemberAsync(teamId, communityId, Admin));
            }

            await factory.RunAsync(services => services.GetRequiredService<IChampionshipTeamService>().SetLeadersAsync(teamId, captain, captain + 1, Admin));
        }

        var stageId = (await ChampionshipWeb.LoadAsync(factory, championship.Id)).Stages.Single().Id;

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipStageService>().GenerateAsync(stageId, Admin));

        var first = (await ChampionshipWeb.LoadAsync(factory, championship.Id)).Stages.Single().Series.OrderBy(series => series.Round).ThenBy(series => series.Position).First();

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().SetManualResultAsync(first.Games[0].Id, 600, 300, null, Admin));

        return (await ChampionshipWeb.LoadAsync(factory, championship.Id), first.Id);
    }

    private static Task<Championship> CreateWebAsync(HubWebFactory factory, string name, params ChampionshipStageTemplate[] stages)
    {
        return factory.RunAsync(services => services.GetRequiredService<IChampionshipService>().CreateAsync(name, stages, Admin));
    }
}
