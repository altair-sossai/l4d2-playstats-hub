using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipTagNamesTests
{
    private const long FirstPlayer = 76561198500000000;
    private const long Leader = FirstPlayer;
    private const long Unforced = FirstPlayer + 1;
    private const long Rival = FirstPlayer + 10;
    private const long Outsider = 76561198599999999;

    [TestMethod]
    public async Task TheGameServerReadsTheForcedNamesWithTheTagOfTheTeamAroundTheDateOfTheSeries()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);

        var credentials = await factory.CreateServerAsync();
        var (championship, series) = await SetupAsync(factory);
        var address = $"/admin/championships/{championship}";

        await HubWebFactory.PostFormAsync(admin, address, address, new Dictionary<string, string>
        {
            ["Name"] = "Cup",
            ["Slug"] = "cup",
            ["PlayersPerGame"] = "2",
            ["RosterSize"] = "2",
            ["DraftMethod"] = "Manual",
            ["status"] = "Running",
            ["TeamTagNames"] = "true",
            ["TeamTagMinutesBefore"] = "45",
            ["TeamTagHoursAfter"] = "2"
        });

        var saved = await ChampionshipWeb.LoadAsync(factory, championship);
        var settings = await admin.GetStringAsync(address);

        Assert.IsTrue(saved.TeamTagNames);
        Assert.AreEqual(45, saved.TeamTagMinutesBefore);
        Assert.AreEqual(2, saved.TeamTagHoursAfter);
        Assert.MatchesRegex("id=\"TeamTagNames\"[^>]*checked=\"checked\"", settings);
        Assert.MatchesRegex("id=\"TeamTagMinutesBefore\"[^>]*value=\"45\"", settings);

        using var server = factory.ServerClient(credentials);

        await ScheduleAsync(factory, series, DateTime.UtcNow.AddMinutes(40));

        var response = await server.GetAsync("/api/forced-names");
        var tagged = await NamesAsync(response);

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual(3, tagged.Count);
        Assert.AreEqual("ALP | Leader", tagged[Leader.ToString()].Name);
        Assert.AreEqual("STEAM_1:0:269867136", tagged[Leader.ToString()].SteamId);
        Assert.AreEqual("BRV | Rival", tagged[Rival.ToString()].Name);
        Assert.AreEqual("Outsider", tagged[Outsider.ToString()].Name);
        Assert.IsFalse(tagged.ContainsKey(Unforced.ToString()));

        await ScheduleAsync(factory, series, DateTime.UtcNow.AddMinutes(50));

        var early = await NamesAsync(await server.GetAsync("/api/forced-names"));

        Assert.AreEqual("Leader", early[Leader.ToString()].Name);
        Assert.AreEqual("Rival", early[Rival.ToString()].Name);
    }

    private static async Task<Dictionary<string, (string SteamId, string Name)>> NamesAsync(HttpResponseMessage response)
    {
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        return body.EnumerateArray().ToDictionary(entry => entry.GetProperty("communityId").GetString()!, entry => (entry.GetProperty("steamId").GetString()!, entry.GetProperty("name").GetString()!));
    }

    private static Task<(int Id, int SeriesId)> SetupAsync(HubWebFactory factory)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teams = services.GetRequiredService<IChampionshipTeamService>();
            var stages = services.GetRequiredService<IChampionshipStageService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var forcedNames = services.GetRequiredService<IForcedNameService>();
            var championship = await championships.CreateAsync("Cup", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 3, ChampionshipCampaignRule.Picks, ChampionshipSeeding.Seeds)], null);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Cup", PlayersPerGame = 2, RosterSize = 2 }, null);

            string[] tags = ["ALP", "BRV"];

            for (var index = 0; index < tags.Length; index++)
            {
                var team = await teams.CreateTeamAsync(championship.Id, $"Team {index}", tags[index], null);

                await teams.SetLeadersAsync(team.Id, FirstPlayer + index * 10, FirstPlayer + index * 10 + 1, null);
            }

            var stage = (await loader.LoadAsync(championship.Id, false))!.Stages.Single();

            await stages.GenerateAsync(stage.Id, null);
            await forcedNames.SaveAsync(Leader, "Leader", null);
            await forcedNames.SaveAsync(Rival, "Rival", null);
            await forcedNames.SaveAsync(Outsider, "Outsider", null);

            var series = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.Single(item => item.HasTeams);

            return (championship.Id, series.Id);
        });
    }

    private static Task ScheduleAsync(HubWebFactory factory, int seriesId, DateTime utc)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(series => series.Id == seriesId).ExecuteUpdateAsync(setters => setters.SetProperty(series => series.ScheduledAtUtc, utc)));
    }
}
