using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipMenuTests
{
    [TestMethod]
    public async Task TheMenuOpensTheOnlyCurrentChampionshipListsSeveralAndFallsBackToTheList()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        await CreateAsync(factory, "Copa Rascunho", "copa-rascunho", ChampionshipStatus.Draft);
        await CreateAsync(factory, "Copa Antiga", "copa-antiga", ChampionshipStatus.Finished);

        var none = await visitor.GetStringAsync("/championships");

        Assert.Contains("<a href=\"/championships\">Championships</a>", none);
        Assert.DoesNotContain("id=\"nav-championships\"", none);

        await CreateAsync(factory, "Copa Atual", "copa-atual", ChampionshipStatus.Running);

        var one = await visitor.GetStringAsync("/championships");

        Assert.Contains("<a href=\"/championships/copa-atual\">Championships</a>", one);
        Assert.DoesNotContain("id=\"nav-championships\"", one);

        var page = await visitor.GetStringAsync("/championships/copa-atual");

        Assert.Contains("championship-breadcrumb-all\"><a href=\"/championships\">All championships", page);

        await CreateAsync(factory, "Copa Inscricoes", "copa-inscricoes", ChampionshipStatus.Participants);

        var several = await visitor.GetStringAsync("/championships");
        var menu = several[several.IndexOf("id=\"nav-championships\"", StringComparison.Ordinal)..];

        menu = menu[..menu.IndexOf("</li>\n", menu.IndexOf("All championships", StringComparison.Ordinal), StringComparison.Ordinal)];

        Assert.Contains("href=\"/championships/copa-atual\">Copa Atual</a>", menu);
        Assert.Contains("href=\"/championships/copa-inscricoes\">Copa Inscricoes</a>", menu);
        Assert.Contains("href=\"/championships\">All championships</a>", menu);
        Assert.DoesNotContain("copa-antiga", menu);
        Assert.DoesNotContain("copa-rascunho", menu);
    }

    private static Task CreateAsync(HubWebFactory factory, string name, string slug, ChampionshipStatus status)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var championship = await championships.CreateAsync(name, [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = name, Slug = slug, PlayersPerGame = 4, RosterSize = 4 }, null);

            if (status != ChampionshipStatus.Draft)
                await championships.SetStatusAsync(championship.Id, status, null, null);
        });
    }
}
