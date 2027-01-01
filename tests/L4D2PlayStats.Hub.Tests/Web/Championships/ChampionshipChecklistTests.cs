using System.Net;
using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public partial class ChampionshipChecklistTests
{
    private const long FirstPlayer = 76561198500000000;
    private const long Stranger = 76561198599999999;

    [TestMethod]
    public async Task TheTasksTabSaysWhatEachCaptainHasToDoAndWhoTheyWaitFor()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, series) = await KnockoutAsync(factory, 2);
        var seriesId = series[0];
        var area = $"/championships/{slug}/captain";

        using var captainA = factory.Client(FirstPlayer);
        using var captainB = factory.Client(FirstPlayer + 2);
        using var stranger = factory.Client(Stranger);

        var first = await captainA.GetStringAsync(area);

        Assert.Contains("class=\"tab-pane active\" id=\"tab-tasks\"", first);
        Assert.Contains($"data-checklist=\"{seriesId}\"", first);
        Assert.Contains("Click here to propose a date", first);
        Assert.Contains($"data-target=\"#captain-dates-modal-{seriesId}\"", first);
        Assert.Contains("Click here to veto a campaign", first);
        Assert.Contains($"data-target=\"#captain-veto-modal-{seriesId}\"", first);
        Assert.Contains("data-step=\"OpponentVeto\" data-state=\"Theirs\"", first);
        Assert.Contains("data-step=\"Pick\" data-state=\"Locked\"", first);
        Assert.Contains("Now the one who needs to do this is the team", first);
        Assert.Contains("Remind these players to do their part, so the turn comes back to your team.", first);
        Assert.Contains($"/avatar/{FirstPlayer + 2}", first);
        Assert.Contains($"/avatar/{FirstPlayer + 3}", first);
        Assert.Contains("Your team has 2 pending task(s).", first);
        Assert.DoesNotContain("captain-banner", first);

        var home = await captainA.GetStringAsync("/");

        Assert.Contains("captain-banner", home);
        Assert.Contains("See the task list", home);
        Assert.Contains($"href=\"{area}\"", home);
        Assert.DoesNotContain("captain-banner", await stranger.GetStringAsync("/"));

        var campaignId = Regex.Match(first, $"id=\"captain-veto-{seriesId}\">\\s*<option value=\"(\\d+)\"").Groups[1].Value;
        var vetoed = await HubWebFactory.PostFormAsync(captainA, area, $"{area}/series/{seriesId}/veto", new Dictionary<string, string> { ["campaignId"] = campaignId, ["tab"] = "tasks" });

        Assert.AreEqual(HttpStatusCode.Redirect, vetoed.StatusCode);
        Assert.AreEqual($"{area}?tab=tasks", vetoed.Headers.Location!.OriginalString);

        var afterVeto = await captainA.GetStringAsync(area);
        var waitingB = await captainB.GetStringAsync(area);

        Assert.Contains("data-step=\"Veto\" data-state=\"Done\"", afterVeto);
        Assert.Contains("Your team vetoed", afterVeto);
        Assert.Contains("data-step=\"OpponentVeto\" data-state=\"Theirs\"", afterVeto);
        Assert.Contains("data-step=\"Veto\" data-state=\"Ours\"", waitingB);
        Assert.Contains("data-step=\"OpponentVeto\" data-state=\"Done\"", waitingB);
        Assert.Contains("Team A vetoed", waitingB);

        var otherCampaign = Regex.Match(waitingB, $"id=\"captain-veto-{seriesId}\">\\s*<option value=\"(\\d+)\"").Groups[1].Value;

        await HubWebFactory.PostFormAsync(captainB, area, $"{area}/series/{seriesId}/veto", new Dictionary<string, string> { ["campaignId"] = otherCampaign });

        var picksA = await captainA.GetStringAsync(area);
        var picksB = await captainB.GetStringAsync(area);

        Assert.Contains("Click here to choose the campaign", picksA);
        Assert.Contains("data-step=\"Pick\" data-state=\"Ours\"", picksA);
        Assert.Contains("data-step=\"Pick\" data-state=\"Theirs\"", picksA);
        Assert.Contains("Choose the campaign of game 1 against Team B", picksA);
        Assert.Contains("Choose the campaign of game 2 against Team A", picksB);
        Assert.Contains($"/avatar/{FirstPlayer}", picksB);
    }

    [TestMethod]
    public async Task TheCaptainsSeeUntilWhenTheyCanVetoAndChooseAndWhatTheSiteDrew()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, series) = await KnockoutAsync(factory, 2);
        var seriesId = series[0];
        var area = $"/championships/{slug}/captain";

        using var captainA = factory.Client(FirstPlayer);

        var undated = await captainA.GetStringAsync(area);

        Assert.Contains("captain-step-deadline", undated);
        Assert.Contains("Once the date of the series is set, the vetoes close 72 hours before it.", undated);
        Assert.Contains("Once the date of the series is set, the choice of the campaigns closes 24 hours before it.", undated);

        await ScheduleAsync(factory, seriesId, DateTime.UtcNow.AddDays(5));

        var dated = await captainA.GetStringAsync(area);

        Assert.Contains("Your team has until", dated);
        Assert.Contains("After that, the site draws the veto of your team.", dated);
        Assert.Contains("Veto until", dated);
        Assert.Contains("captain-deadline-alert", dated);

        await ScheduleAsync(factory, seriesId, DateTime.UtcNow.AddHours(2));
        await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().DrawLateChoicesAsync());

        var drawn = await captainA.GetStringAsync(area);

        Assert.Contains("The time to veto ran out and the site drew", drawn);
        Assert.Contains("drawn by the site because the time of Team A to choose ran out", drawn);
        Assert.DoesNotContain($"data-target=\"#captain-veto-modal-{seriesId}\"", drawn);
        Assert.Contains("The time to choose the campaigns of this series is over.", drawn);

        using var visitor = factory.Client(Stranger);

        var page = await visitor.GetStringAsync($"/championships/{slug}/series/{seriesId}");

        Assert.Contains("drawn by the site", page);
        Assert.Contains("Drawn by the site: Team A did not choose in time", page);
    }

    [TestMethod]
    public async Task TheCaptainChoosesTheViceCaptainFromTheTaskList()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, _) = await KnockoutAsync(factory, 2, false);
        var area = $"/championships/{slug}/captain";

        using var captain = factory.Client(FirstPlayer);

        var page = await captain.GetStringAsync(area);

        Assert.Contains("data-step=\"ViceCaptain\" data-state=\"Optional\"", page);
        Assert.Contains("data-target=\"#captain-vice-modal\"", page);
        Assert.Contains("id=\"captain-vice-modal\"", page);

        var response = await HubWebFactory.PostFormAsync(captain, area, $"{area}/vice", new Dictionary<string, string> { ["communityId"] = (FirstPlayer + 1).ToString(), ["tab"] = "tasks" });

        Assert.AreEqual($"{area}?tab=tasks", response.Headers.Location!.OriginalString);
        Assert.Contains("data-step=\"ViceCaptain\" data-state=\"Done\"", await captain.GetStringAsync(area));
    }

    [TestMethod]
    public async Task ACaptainOfAnotherSeriesAndAStrangerCannotVetoOrChooseInASeries()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, series) = await KnockoutAsync(factory, 4);
        var seriesId = series[0];
        var otherSeriesId = series[1];
        var area = $"/championships/{slug}/captain";
        var (captainOfTheOther, gameId, campaignId) = await factory.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();
            var other = await dbContext.ChampionshipSeries.AsNoTracking().SingleAsync(item => item.Id == otherSeriesId);
            var team = await dbContext.ChampionshipTeams.AsNoTracking().SingleAsync(item => item.Id == other.TeamAId);
            var game = await dbContext.ChampionshipGames.AsNoTracking().SingleAsync(item => item.SeriesId == seriesId && item.Number == 1);
            var campaigns = await services.GetRequiredService<IChampionshipLoadService>().CampaignsAsync();

            return (team.CaptainCommunityId!.Value, game.Id, campaigns[0].Id.ToString());
        });
        var fields = new Dictionary<string, string> { ["campaignId"] = campaignId };

        using var captain = factory.Client(captainOfTheOther);
        using var stranger = factory.Client(Stranger);

        var veto = await HubWebFactory.PostFormAsync(captain, area, $"{area}/series/{seriesId}/veto", fields);

        Assert.AreEqual(HttpStatusCode.Redirect, veto.StatusCode);
        Assert.Contains("Only the captain or the vice-captain of the teams of this series can do this.", await captain.GetStringAsync(area));

        var pick = await HubWebFactory.PostFormAsync(captain, area, $"{area}/series/{seriesId}/games/{gameId}/pick", fields);

        Assert.AreEqual(HttpStatusCode.Redirect, pick.StatusCode);
        Assert.Contains("Only the captain or the vice-captain of the teams of this series can do this.", await captain.GetStringAsync(area));

        var page = $"/championships/{slug}";

        Assert.AreEqual(HttpStatusCode.NotFound, (await HubWebFactory.PostFormAsync(stranger, page, $"{area}/series/{seriesId}/veto", fields)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await HubWebFactory.PostFormAsync(stranger, page, $"{area}/series/{seriesId}/games/{gameId}/pick", fields)).StatusCode);

        var saved = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.AsNoTracking().Include(item => item.Games).SingleAsync(item => item.Id == seriesId));

        Assert.IsNull(saved.TeamAVetoCampaignId);
        Assert.IsNull(saved.TeamBVetoCampaignId);
        Assert.IsTrue(saved.Games.All(game => game.CampaignId == null));
    }

    [TestMethod]
    public async Task TheBannerShowsOnlyTheNearestScheduledGameAndOpensItOnThePageOfTheChampionship()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, series) = await KnockoutAsync(factory, 4);

        await ScheduleAsync(factory, series[0], DateTime.UtcNow.AddDays(2));
        await ScheduleAsync(factory, series[1], DateTime.UtcNow.AddDays(1));

        using var visitor = factory.Client();

        var home = await visitor.GetStringAsync("/");
        var nearest = await TeamsAsync(factory, series[1]);
        var later = await TeamsAsync(factory, series[0]);

        Assert.AreEqual(1, Regex.Matches(home, "class=\"next-game-banner hidden\"").Count);
        Assert.Contains($"href=\"/championships/{slug}?series={series[1]}\"", home);
        Assert.Contains(nearest.A, home);
        Assert.Contains(nearest.B, home);
        Assert.DoesNotContain($"?series={series[0]}", home);
        Assert.DoesNotContain(later.A, home);
        Assert.Contains("Tomorrow", home);

        var overview = await visitor.GetStringAsync($"/championships/{slug}?series={series[1]}");

        Assert.DoesNotContain("next-game-banner", overview);
        Assert.Contains("id=\"next-game\"", overview);
        Assert.Contains($"data-details=\"#series-details-{series[1]}\"", overview);
        Assert.Contains($"<template id=\"series-details-{series[1]}\">", overview);
        Assert.Contains($"<template id=\"series-details-{series[0]}\">", overview);
        Assert.Contains("\"seriesQuery\": \"series\"", overview);
        Assert.Contains("class=\"series-maps\"", overview);
        Assert.Contains("Team 1 chooses", overview.Replace(nearest.A, "Team 1"));
        Assert.IsLessThan(overview.IndexOf("id=\"bracket\"", StringComparison.Ordinal), overview.IndexOf("id=\"next-game\"", StringComparison.Ordinal));

        foreach (var tab in new[] { "rules", "teams", "bracket", "games", "statistics" })
            Assert.DoesNotContain("next-game-banner", await visitor.GetStringAsync($"/championships/{slug}/{tab}"));

        var list = await visitor.GetStringAsync("/championships");

        Assert.Contains("class=\"championship-card-next\"", list);
        Assert.Contains(nearest.A, list[list.IndexOf("class=\"championship-card-next\"", StringComparison.Ordinal)..]);
        Assert.Contains("class=\"championship-card-progress\"", list);
        Assert.Contains("0 of 3 series", list);

        await ScheduleAsync(factory, series[1], DateTime.UtcNow.AddDays(5));
        await ScheduleAsync(factory, series[0], DateTime.UtcNow.AddDays(4));
        await factory.RunAsync(services =>
        {
            services.GetRequiredService<IMemoryCache>().Remove("next-game-banner");
            return Task.CompletedTask;
        });

        Assert.DoesNotContain("next-game-banner", await visitor.GetStringAsync("/"));

        await factory.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();

            await dbContext.Championships.Where(item => item.Slug == slug).ExecuteUpdateAsync(setters => setters.SetProperty(item => item.NextGameBannerDays, 4));
            services.GetRequiredService<IMemoryCache>().Remove("next-game-banner");
        });

        var shown = await visitor.GetStringAsync("/");

        Assert.Contains($"?series={series[0]}", shown);
        Assert.Contains("In 4 days", shown);
    }

    [TestMethod]
    public async Task TheWindowOfTheSeriesKeepsAVetoACaptainMadeWhileItWasOpen()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();

        var (slug, series) = await KnockoutAsync(factory, 2);
        var seriesId = series[0];
        var area = $"/championships/{slug}/captain";
        var championshipId = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Championships.Where(championship => championship.Slug == slug).Select(championship => championship.Id).SingleAsync());
        var games = $"/admin/championships/{championshipId}?tab=games";

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var captainA = factory.Client(FirstPlayer);

        var window = await administrator.GetStringAsync(games);
        var tasks = await captainA.GetStringAsync(area);
        var campaignId = Regex.Match(tasks, $"id=\"captain-veto-{seriesId}\">\\s*<option value=\"(\\d+)\"").Groups[1].Value;

        await HubWebFactory.PostFormAsync(captainA, area, $"{area}/series/{seriesId}/veto", new Dictionary<string, string> { ["campaignId"] = campaignId });

        var fields = new Dictionary<string, string> { ["veto"] = "true", ["teamAVeto"] = string.Empty, ["teamAVetoShown"] = string.Empty, ["teamBVeto"] = string.Empty, ["teamBVetoShown"] = string.Empty };
        var saved = await HubWebFactory.PostFormAsync(administrator, games, $"/admin/championships/{championshipId}/series/{seriesId}", fields);
        var vetoed = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(item => item.Id == seriesId).Select(item => item.TeamAVetoCampaignId).SingleAsync());
        var reopened = await administrator.GetStringAsync(games);

        Assert.Contains("<input type=\"hidden\" name=\"teamAVetoShown\">", window);
        Assert.Contains("<input type=\"hidden\" name=\"teamBVetoShown\">", window);
        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.AreEqual(int.Parse(campaignId), vetoed);
        Assert.Contains($"name=\"teamAVetoShown\" value=\"{campaignId}\"", reopened);
    }

    private static async Task<(string Slug, List<int> Series)> KnockoutAsync(HubWebFactory factory, int teams, bool veto = true)
    {
        return await factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var stageService = services.GetRequiredService<IChampionshipStageService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var dbContext = services.GetRequiredService<HubDbContext>();
            var championship = await championships.CreateAsync("Copa Lista", [new ChampionshipStageTemplate("Mata-mata", ChampionshipStageType.Knockout, 1, 0, 3, ChampionshipCampaignRule.Picks, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Lista", PlayersPerGame = 2, RosterSize = 2 }, null);

            for (var index = 0; index < teams; index++)
            {
                var team = await teamService.CreateTeamAsync(championship.Id, $"Team {(char)('A' + index)}", null, null);

                await teamService.SetLeadersAsync(team.Id, FirstPlayer + index * 2, veto ? FirstPlayer + index * 2 + 1 : null, null);

                if (!veto)
                    await teamService.AddMemberAsync(team.Id, FirstPlayer + index * 2 + 1, null);
            }

            await dbContext.ChampionshipStages.Where(stage => stage.ChampionshipId == championship.Id).ExecuteUpdateAsync(setters => setters.SetProperty(stage => stage.Veto, veto));

            var stageId = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Id;

            await stageService.GenerateAsync(stageId, null);

            var series = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.Where(item => item.HasTeams).OrderBy(item => item.Position).Select(item => item.Id).ToList();

            return (championship.Slug, series);
        });
    }

    private static Task ScheduleAsync(HubWebFactory factory, int seriesId, DateTime utc)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().ChampionshipSeries.Where(series => series.Id == seriesId).ExecuteUpdateAsync(setters => setters.SetProperty(series => series.ScheduledAtUtc, utc)));
    }

    private static Task<(string A, string B)> TeamsAsync(HubWebFactory factory, int seriesId)
    {
        return factory.RunAsync(async services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();
            var series = await dbContext.ChampionshipSeries.AsNoTracking().SingleAsync(item => item.Id == seriesId);
            var names = await dbContext.ChampionshipTeams.AsNoTracking().Where(team => team.Id == series.TeamAId || team.Id == series.TeamBId).ToDictionaryAsync(team => team.Id, team => team.Name);

            return (names[series.TeamAId!.Value], names[series.TeamBId!.Value]);
        });
    }
}
