using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipEliminatedTeamsTests
{
    [TestMethod]
    public async Task AnAdministratorMarksATeamEliminatedAndThePublicPagesShowItLastInGray()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var (id, out1, alive) = await factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teams = services.GetRequiredService<IChampionshipTeamService>();
            var championship = await championships.CreateAsync("Copa Eliminada", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Eliminada", Slug = "copa-eliminada", PlayersPerGame = 4, RosterSize = 4 }, null);
            await championships.SetStatusAsync(championship.Id, ChampionshipStatus.Running, null, null);

            var first = await teams.CreateTeamAsync(championship.Id, "Aardvarks", null, null);
            var second = await teams.CreateTeamAsync(championship.Id, "Zebras", null, null);

            return (championship.Id, first.Id, second.Id);
        });

        var adminUrl = $"/admin/championships/{id}";
        var saved = await HubWebFactory.PostFormAsync(admin, $"{adminUrl}?tab=teams", $"{adminUrl}/teams/{out1}", new Dictionary<string, string> { ["name"] = "Aardvarks", ["seed"] = "1", ["captain"] = "", ["viceCaptain"] = "", ["eliminated"] = "true" });

        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);

        var championship = await ChampionshipWeb.LoadAsync(factory, id);

        Assert.IsTrue(championship.Teams.Single(team => team.Id == out1).Eliminated);
        Assert.IsFalse(championship.Teams.Single(team => team.Id == alive).Eliminated);

        var adminPage = await admin.GetStringAsync($"{adminUrl}?tab=teams");

        Assert.Contains($"id=\"team-eliminated-{out1}\" name=\"eliminated\" value=\"true\" checked=\"checked\"", adminPage);
        Assert.Contains("<span class=\"label label-default\">Eliminated</span>", adminPage);

        foreach (var page in new[] { "/championships/copa-eliminada", "/championships/copa-eliminada/teams" })
        {
            var html = await visitor.GetStringAsync(page);

            Assert.AreEqual(1, html.Split("championship-team-eliminated").Length - 1, page);
            Assert.Contains("championship-eliminated-label", html, page);
            Assert.IsLessThan(html.IndexOf("Aardvarks", StringComparison.Ordinal), html.IndexOf("Zebras", StringComparison.Ordinal), page);
        }

        await HubWebFactory.PostFormAsync(admin, $"{adminUrl}?tab=teams", $"{adminUrl}/teams/{out1}", new Dictionary<string, string> { ["name"] = "Aardvarks", ["seed"] = "1", ["captain"] = "", ["viceCaptain"] = "", ["eliminated"] = "false" });

        Assert.IsFalse((await ChampionshipWeb.LoadAsync(factory, id)).Teams.Single(team => team.Id == out1).Eliminated);
        Assert.DoesNotContain("championship-eliminated-label", await visitor.GetStringAsync("/championships/copa-eliminada"));
    }
}
