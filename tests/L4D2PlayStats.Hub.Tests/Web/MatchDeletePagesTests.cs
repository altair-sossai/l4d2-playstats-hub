using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Match = L4D2PlayStats.Hub.Core.Modules.Matches.Match;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class MatchDeletePagesTests
{
    private static readonly Dictionary<string, string> NoFields = [];

    [TestMethod]
    public async Task AnAdministratorDeletesTheWholeMatchFromItsPageAfterAConfirmation()
    {
        using var factory = await FactoryWithMapsAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = (await MatchesAsync(factory)).Single();
        var page = $"/matches/{match.Id}";
        var body = await administrator.GetStringAsync(page);

        Assert.Contains($"action=\"/admin/matches/{match.Id}/delete\" data-confirm=\"Delete the match on Dark Carnival, played on ", body);
        Assert.Contains("data-confirm-title=\"Delete the whole match\" data-confirm-ok=\"Delete the match\" data-confirm-danger", body);
        Assert.DoesNotContain("match-delete-map-form", body);

        var response = await HubWebFactory.PostFormAsync(administrator, page, $"/admin/matches/{match.Id}/delete", NoFields);

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.AreEqual("/matches", response.Headers.Location?.OriginalString);
        Assert.IsEmpty(await MatchesAsync(factory));
        Assert.IsEmpty(await FilesAsync(factory));
        Assert.Contains("The match was deleted. The ranking is calculated again.", await administrator.GetStringAsync("/matches"));
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync(page)).StatusCode);
    }

    [TestMethod]
    public async Task AnAdministratorDeletesOneMapAndGoesBackToTheMatch()
    {
        using var factory = await FactoryWithMapsAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = (await MatchesAsync(factory)).Single();
        var files = await FilesAsync(factory);
        var page = $"/matches/{match.Id}/statistics/{files[2].Id}";
        var body = await administrator.GetStringAsync(page);

        Assert.Contains($"id=\"match-delete-map-form\" method=\"post\" action=\"/admin/matches/{match.Id}/maps/{files[2].Id}/delete\"", body);
        Assert.Contains($"id=\"match-delete-form\" method=\"post\" action=\"/admin/matches/{match.Id}/delete\"", body);
        Assert.Contains("form=\"match-delete-map-form\" data-confirm=\"Delete the map c2m3_coaster of the match on Dark Carnival, played on ", body);
        Assert.Contains("form=\"match-delete-form\" data-confirm=\"Delete the match on Dark Carnival", body);

        var response = await HubWebFactory.PostFormAsync(administrator, page, $"/admin/matches/{match.Id}/maps/{files[2].Id}/delete", NoFields);
        var after = (await MatchesAsync(factory)).Single();

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.AreEqual($"/matches/{match.Id}", response.Headers.Location?.OriginalString);
        Assert.AreEqual(match.Id, after.Id);
        Assert.AreEqual(2, after.MapCount);
        Assert.Contains("The map was deleted. The match and the ranking are calculated again.", await administrator.GetStringAsync($"/matches/{match.Id}"));
    }

    [TestMethod]
    public async Task AMapThatIsNoLongerThereIsReported()
    {
        using var factory = await FactoryWithMapsAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = (await MatchesAsync(factory)).Single();
        var files = await FilesAsync(factory);

        var response = await HubWebFactory.PostFormAsync(administrator, $"/matches/{match.Id}", $"/admin/matches/{match.Id}/maps/{files[2].Id + 1000}/delete", NoFields);

        Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        Assert.AreEqual($"/matches/{match.Id}", response.Headers.Location?.OriginalString);
        Assert.Contains("The map was not found. Reload the page and try again.", await administrator.GetStringAsync($"/matches/{match.Id}"));
        Assert.HasCount(3, await FilesAsync(factory));
    }

    [TestMethod]
    public async Task NobodyButAnAdministratorSeesOrUsesTheDeleteButton()
    {
        using var factory = await FactoryWithMapsAsync();
        using var visitor = factory.Client();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = (await MatchesAsync(factory)).Single();
        var files = await FilesAsync(factory);
        var token = await HubWebFactory.TokenAsync(administrator, $"/matches/{match.Id}");

        foreach (var page in new[] { $"/matches/{match.Id}", $"/matches/{match.Id}/statistics/{files[0].Id}" })
        {
            Assert.DoesNotContain("match-admin-toolbar", await visitor.GetStringAsync(page));
            Assert.DoesNotContain("match-admin-toolbar", await player.GetStringAsync(page));
        }

        var anonymous = await visitor.PostAsync($"/admin/matches/{match.Id}/delete", Form(token));
        var forbidden = await player.PostAsync($"/admin/matches/{match.Id}/delete", Form(token));
        var withoutToken = await administrator.PostAsync($"/admin/matches/{match.Id}/delete", new FormUrlEncodedContent(NoFields));

        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, withoutToken.StatusCode);
        Assert.HasCount(1, await MatchesAsync(factory));
        Assert.HasCount(3, await FilesAsync(factory));
    }

    [TestMethod]
    public async Task TheDeleteButtonIsOffWhileAGameHoldsTheMatchEvenInADraftChampionshipOrWithTheModuleOff()
    {
        using var factory = await FactoryWithMapsAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = (await MatchesAsync(factory)).Single();
        var files = await FilesAsync(factory);
        var pages = new[] { $"/matches/{match.Id}", $"/matches/{match.Id}/statistics/{files[0].Id}" };

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Championships = true });
        await HoldInADraftChampionshipAsync(factory, match.Id);

        foreach (var page in pages)
        {
            var body = await administrator.GetStringAsync(page);

            Assert.Contains("This match is the result of game 1 of a series of Cup.", body);
            Assert.DoesNotContain($"action=\"/admin/matches/{match.Id}/delete\"", body);
        }

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true });

        foreach (var page in pages)
        {
            var body = await administrator.GetStringAsync(page);

            Assert.Contains("This match is the result of game 1 of a series of Cup.", body);
            Assert.DoesNotContain($"action=\"/admin/matches/{match.Id}/delete\"", body);
        }

        var response = await HubWebFactory.PostFormAsync(administrator, pages[0], $"/admin/matches/{match.Id}/delete", NoFields);

        Assert.AreEqual($"/matches/{match.Id}", response.Headers.Location?.OriginalString);
        Assert.HasCount(1, await MatchesAsync(factory));
    }

    private static Task HoldInADraftChampionshipAsync(HubWebFactory factory, int matchId)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teams = services.GetRequiredService<IChampionshipTeamService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var players = await services.GetRequiredService<HubDbContext>().MatchPlayers.AsNoTracking().Where(player => player.MatchId == matchId).ToListAsync();
            var championship = await championships.CreateAsync("Cup", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);
            var blue = await teams.CreateTeamAsync(championship.Id, "Blue", null, null);
            var red = await teams.CreateTeamAsync(championship.Id, "Red", null, null);

            foreach (var player in players.Where(player => player.TeamA))
                await teams.AddMemberAsync(blue.Id, player.CommunityId, null);

            foreach (var player in players.Where(player => player.TeamB))
                await teams.AddMemberAsync(red.Id, player.CommunityId, null);

            var created = await loader.LoadAsync(championship.Id, false);

            await services.GetRequiredService<IChampionshipStageService>().GenerateAsync(created!.Stages.Single().Id, null);

            var generated = await loader.LoadAsync(championship.Id, false);
            var game = generated!.Stages.Single().Series.Single().Games.Single(item => item.Number == 1);

            await services.GetRequiredService<IChampionshipSeriesService>().LinkMatchAsync(game.Id, matchId, null);
            await championships.SetStatusAsync(championship.Id, ChampionshipStatus.Draft, null, null);
        });
    }

    private static FormUrlEncodedContent Form(string token)
    {
        return new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token });
    }

    private static async Task<HubWebFactory> FactoryWithMapsAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        var now = DateTime.UtcNow;
        var night = new DateTime(now.Year, now.Month, Math.Min(now.Day, 20), 12, 0, 0);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(15), 2, 900, 450));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m3_coaster", night.AddMinutes(30), 3, 1500, 700));

        return factory;
    }

    private static Task<List<Match>> MatchesAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.AsNoTracking().ToListAsync());
    }

    private static Task<List<StatisticsFile>> FilesAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().StatisticsFiles.AsNoTracking().OrderBy(file => file.FileDate).ToListAsync());
    }
}
