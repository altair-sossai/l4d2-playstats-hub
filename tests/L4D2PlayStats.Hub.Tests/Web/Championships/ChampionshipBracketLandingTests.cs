using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipBracketLandingTests
{
    private const long FirstPlayer = 76561198100000000;

    [TestMethod]
    public async Task TheBracketOfTheLandingTellsWhoWaitsForWhomAndOpensTheTeamsWithTheirPlayers()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        var (slug, series) = await factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var stageService = services.GetRequiredService<IChampionshipStageService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var championship = await championships.CreateAsync("Copa Chave", [new ChampionshipStageTemplate("Playoffs", ChampionshipStageType.Knockout, 1, 0, 3, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Chave", Description = "Three teams, one bye.", PlayersPerGame = 2, RosterSize = 2 }, null);
            await teamService.AddParticipantsAsync(championship.Id, Enumerable.Range(0, 6).Select(index => FirstPlayer + index).ToList(), null);

            foreach (var (name, index) in new[] { "Alpha", "Bravo", "Charlie" }.Select((name, index) => (name, index)))
            {
                var team = await teamService.CreateTeamAsync(championship.Id, name, null, null);

                await teamService.AddMemberAsync(team.Id, FirstPlayer + index * 2, null);
                await teamService.AddMemberAsync(team.Id, FirstPlayer + index * 2 + 1, null);
                await teamService.SetLeadersAsync(team.Id, FirstPlayer + index * 2, null, null);
            }

            var stage = (await loader.LoadAsync(championship.Id, false))!.Stages.Single();

            await stageService.GenerateAsync(stage.Id, null);

            return (championship.Slug, (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.OrderBy(item => item.Round).ThenBy(item => item.Position).ToList());
        });

        var landing = await visitor.GetStringAsync($"/championships/{slug}");
        var bracket = landing[landing.IndexOf("id=\"bracket\"", StringComparison.Ordinal)..landing.IndexOf("id=\"teams\"", StringComparison.Ordinal)];
        var bye = series.Single(item => item.Bye);
        var played = series.Single(item => item is { Bye: false, Round: 1 });
        var final = series.Single(item => item.Round == 2);

        Assert.HasCount(3, series);
        Assert.AreEqual(3, Regex.Matches(bracket, "class=\"bracket-match ").Count);
        Assert.Contains("class=\"bracket-match status-bye\"", bracket);
        Assert.Contains("has a bye in this round and goes straight to the next one.", landing);
        Assert.Contains("Date to be agreed", bracket);
        Assert.MatchesRegex("Winner of (Alpha|Bravo|Charlie) vs (Alpha|Bravo|Charlie)", bracket);
        Assert.Contains("The players appear once the team is known.", landing);

        foreach (var item in new[] { bye, played, final })
        {
            Assert.Contains($"data-details=\"#series-details-{item.Id}\"", bracket);
            Assert.Contains($"<template id=\"series-details-{item.Id}\">", landing);
        }

        var details = landing[landing.IndexOf($"<template id=\"series-details-{played.Id}\">", StringComparison.Ordinal)..];

        details = details[..details.IndexOf("</template>", StringComparison.Ordinal)];

        Assert.AreEqual(4, Regex.Matches(details, "class=\"player-chip-avatar\"").Count);
        Assert.AreEqual(2, Regex.Matches(details, "championship-role-captain\" title=\"Captain\"").Count);
        Assert.Contains($"href=\"/championships/{slug}/series/{played.Id}\"", details);

        foreach (var tab in new[] { "bracket", "games" })
        {
            var page = await visitor.GetStringAsync($"/championships/{slug}/{tab}");

            Assert.Contains($"class=\"bracket-match status-pending\" data-details=\"#series-details-{played.Id}\"", page);
            Assert.Contains($"<template id=\"series-details-{played.Id}\">", page);
            Assert.Contains($"<template id=\"series-details-{final.Id}\">", page);
            Assert.Contains("id=\"details-modal\"", page);
            Assert.Contains("/js/pages/championships-overview.js", page);
            Assert.DoesNotContain("class=\"championship-series ", page);
        }

        var rules = await visitor.GetStringAsync($"/championships/{slug}/rules");

        Assert.Contains("class=\"panel panel-info championship-rules-summary\"", rules);
        Assert.Contains("How it works", rules);
        Assert.Contains($"href=\"/championships/{slug}/rules\"", landing);

        var statistics = await visitor.GetStringAsync($"/championships/{slug}/statistics");

        Assert.Contains("class=\"record-pill record-win\"", statistics);
        Assert.Contains("record-balance", statistics);
        Assert.DoesNotContain("team-statistics-", statistics);

        var teams = await visitor.GetStringAsync($"/championships/{slug}/teams");

        Assert.Contains("title=\"Hours hidden on Steam\"", teams);
        Assert.Contains("class=\"championship-teams\"", teams);
        Assert.Contains("championship-role-legend", teams);
    }

    [TestMethod]
    public async Task OnlyTheTeamKnockedOutInASeriesHasItsNameStruckThroughWhileTheSemifinalLoserWaitsForTheThirdPlace()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        var (slug, championshipId) = await factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var stageService = services.GetRequiredService<IChampionshipStageService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var championship = await championships.CreateAsync("Copa Riscada", [new ChampionshipStageTemplate("Playoffs", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Riscada", Description = "Four teams and a third place.", PlayersPerGame = 1, RosterSize = 1 }, null);
            await teamService.AddParticipantsAsync(championship.Id, Enumerable.Range(0, 4).Select(index => FirstPlayer + index).ToList(), null);

            foreach (var (name, index) in new[] { "Alpha", "Bravo", "Charlie", "Delta" }.Select((name, index) => (name, index)))
            {
                var team = await teamService.CreateTeamAsync(championship.Id, name, null, null);

                await teamService.AddMemberAsync(team.Id, FirstPlayer + index, null);
                await teamService.SetLeadersAsync(team.Id, FirstPlayer + index, null, null);
            }

            var stage = (await loader.LoadAsync(championship.Id, false))!.Stages.Single();

            await stageService.UpdateAsync(stage.Id, new ChampionshipStageForm { Name = "Playoffs", Type = ChampionshipStageType.Knockout, ThirdPlace = true, CampaignRule = ChampionshipCampaignRule.Manual, Seeding = ChampionshipSeeding.Seeds }, null);
            await stageService.GenerateAsync(stage.Id, null);

            return (championship.Slug, championship.Id);
        });

        foreach (var semifinal in (await SeriesAsync(factory, championshipId)).Where(item => item.Round == 1))
            await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().WalkoverAsync(semifinal.Id, semifinal.TeamAId, null));

        var series = await SeriesAsync(factory, championshipId);
        var semifinals = series.Where(item => item.Round == 1).ToList();
        var bracket = await visitor.GetStringAsync($"/championships/{slug}/bracket");

        Assert.HasCount(2, semifinals);

        foreach (var semifinal in semifinals)
        {
            var teams = Teams(bracket, semifinal.Id);

            Assert.HasCount(2, teams);
            Assert.Contains("winner", teams[0]);
            Assert.Contains("loser", teams[1]);
            Assert.DoesNotContain("eliminated", teams[1]);
        }

        var final = series.Single(item => item is { Round: 2, ThirdPlace: false });
        var third = series.Single(item => item.ThirdPlace);

        await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().WalkoverAsync(final.Id, final.TeamBId, null));
        await factory.RunAsync(services => services.GetRequiredService<IChampionshipSeriesService>().WalkoverAsync(third.Id, third.TeamAId, null));

        bracket = await visitor.GetStringAsync($"/championships/{slug}/bracket");

        var finalTeams = Teams(bracket, final.Id);
        var thirdTeams = Teams(bracket, third.Id);

        Assert.Contains("eliminated", finalTeams[0]);
        Assert.DoesNotContain("eliminated", finalTeams[1]);
        Assert.DoesNotContain("eliminated", thirdTeams[0]);
        Assert.Contains("eliminated", thirdTeams[1]);
        Assert.AreEqual(2, Regex.Matches(bracket, "class=\"bracket-match-team [^\"]*eliminated").Count);
        Assert.Contains(".bracket-match-team.eliminated .bracket-match-name", await visitor.GetStringAsync("/css/pages/championships.css"));
    }

    private static Task<List<ChampionshipSeries>> SeriesAsync(HubWebFactory factory, int championshipId)
    {
        return factory.RunAsync(async services => (await services.GetRequiredService<IChampionshipLoadService>().LoadAsync(championshipId, false))!.Stages.Single().Series.OrderBy(item => item.Round).ThenBy(item => item.Position).ToList());
    }

    private static List<string> Teams(string page, int seriesId)
    {
        var card = page[page.IndexOf($"data-details=\"#series-details-{seriesId}\"", StringComparison.Ordinal)..];

        card = card[..card.IndexOf("bracket-match-foot", StringComparison.Ordinal)];

        return Regex.Matches(card, "class=\"bracket-match-team ([^\"]*)\"").Select(item => item.Groups[1].Value).ToList();
    }
}
