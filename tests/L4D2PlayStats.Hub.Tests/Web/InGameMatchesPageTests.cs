using System.Globalization;
using System.Text.Encodings.Web;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;
using Match = L4D2PlayStats.Hub.Core.Modules.Matches.Match;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class InGameMatchesPageTests
{
    [TestMethod]
    public async Task TheMatchesForTheGameListThePlayersOfEachTeamTheScoreAndTheTimeOfTheLastMap()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await StartAsync(factory);
        await factory.SaveAsync(new SiteSettings { DefaultCulture = "pt-BR", TimeZone = "America/Sao_Paulo" });

        var match = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Include(item => item.Players).SingleAsync());
        var teamA = await NamesAsync(factory, match, true);
        var teamB = await NamesAsync(factory, match, false);
        var html = await client.GetStringAsync("/ingame/matches");

        Assert.Contains(match.LastFileDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), html);
        Assert.Contains($"<td style=\"white-space: normal;\">{HtmlEncoder.Default.Encode(teamA)}</td>", html);
        Assert.Contains($"<td style=\"white-space: normal;\">{HtmlEncoder.Default.Encode(teamB)}</td>", html);
        Assert.Contains("<td class=\"num win\">600</td>", html);
        Assert.Contains("<td class=\"num \">500</td>", html);
        Assert.Contains("Dark Carnival", html);
    }

    private static Task<string> NamesAsync(HubWebFactory factory, Match match, bool teamA)
    {
        return factory.RunAsync(services =>
        {
            var displayNames = services.GetRequiredService<IDisplayNameStore>();
            var names = match.Players
                .Where(player => teamA ? player.TeamA : player.TeamB)
                .OrderBy(player => player.Id)
                .Select(player => displayNames.Apply(player.CommunityId, player.Name));

            return Task.FromResult(string.Join(", ", names));
        });
    }
}
