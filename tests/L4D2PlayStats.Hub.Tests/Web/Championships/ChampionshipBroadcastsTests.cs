using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public class ChampionshipBroadcastsTests
{
    private const long FirstPlayer = 76561198700000000;

    [TestMethod]
    public async Task TheAdministrationAddsChangesOrdersAndRemovesTheBroadcastsOnTheirTab()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);

        var (id, slug, _) = await SetupAsync(factory, TimeSpan.FromDays(3));
        var url = $"/admin/championships/{id}";
        var tab = $"{url}?tab=broadcasts";

        var added = await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts", new Dictionary<string, string> { ["title"] = "Official Twitch", ["url"] = "https://www.twitch.tv/example" });

        Assert.AreEqual(tab, added.Headers.Location!.OriginalString);

        await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts", new Dictionary<string, string> { ["title"] = "Commentary", ["url"] = "https://example.com/live" });

        var refused = await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts", new Dictionary<string, string> { ["title"] = "Bad", ["url"] = "ftp://example.com" });

        Assert.AreEqual(HttpStatusCode.Redirect, refused.StatusCode);

        var page = await admin.GetStringAsync(tab);
        var broadcasts = ChampionshipBroadcasts.Ordered(await ChampionshipWeb.LoadAsync(factory, id));

        Assert.HasCount(2, broadcasts);
        Assert.Contains("data-admin-tab=\"broadcasts\"", page);
        Assert.Contains("<strong>Official Twitch</strong>", page);
        Assert.Contains("src=\"/imgs/streams/twitch.svg\"", page);
        Assert.Contains("glyphicon-facetime-video broadcast-icon", page);
        Assert.Contains($"id=\"broadcast-edit-modal-{broadcasts[1].Id}\"", page);
        Assert.DoesNotContain("name=\"StreamUrl\"", await admin.GetStringAsync(url));

        await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts/{broadcasts[1].Id}/up", []);
        await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts/{broadcasts[0].Id}", new Dictionary<string, string> { ["title"] = "Twitch", ["url"] = "https://www.twitch.tv/other" });

        var moved = ChampionshipBroadcasts.Ordered(await ChampionshipWeb.LoadAsync(factory, id));

        CollectionAssert.AreEqual(new[] { "Commentary", "Twitch" }, moved.Select(broadcast => broadcast.Title).ToArray());
        Assert.AreEqual("https://www.twitch.tv/other", moved[1].Url);

        await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts/{moved[0].Id}/delete", []);

        Assert.HasCount(1, (await ChampionshipWeb.LoadAsync(factory, id)).Broadcasts);
        Assert.AreEqual(HttpStatusCode.NotFound, (await HubWebFactory.PostFormAsync(admin, tab, $"{url}/broadcasts/{moved[1].Id}/sideways", [])).StatusCode);
        Assert.Contains("Removed the broadcast", await admin.GetStringAsync($"{url}?tab=history"));

        using var visitor = factory.Client();

        var overview = await visitor.GetStringAsync($"/championships/{slug}");

        Assert.Contains("<strong>Twitch</strong>", overview);
        Assert.Contains("class=\"next-game-broadcasts\"", overview);
        Assert.DoesNotContain("id=\"watch-now\"", overview);
    }

    [TestMethod]
    public async Task TheBroadcastsStandOutOnThePagesAndTheBannerWhenTheGameIsAboutToStart()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        var (id, slug, seriesId) = await SetupAsync(factory, TimeSpan.FromMinutes(10));

        await factory.RunAsync(async services =>
        {
            var broadcasts = services.GetRequiredService<IChampionshipBroadcastService>();

            await broadcasts.AddAsync(id, "Official Twitch", "https://www.twitch.tv/example", null);
            await broadcasts.AddAsync(id, "YouTube PT", "https://www.youtube.com/@example", null);
        });

        var overview = await visitor.GetStringAsync($"/championships/{slug}");
        var series = await visitor.GetStringAsync($"/championships/{slug}/series/{seriesId}");
        var teams = await visitor.GetStringAsync($"/championships/{slug}/teams");
        var home = await visitor.GetStringAsync("/championships");
        var calendar = await visitor.GetStringAsync($"/championships/{slug}/series/{seriesId}/calendar.ics");

        Assert.Contains("id=\"watch-now\"", overview);
        Assert.Contains("Starts soon", overview);
        Assert.DoesNotContain("class=\"next-game-broadcasts\"", overview);
        Assert.Contains("id=\"watch\"", overview);
        Assert.Contains("src=\"/imgs/streams/youtube.svg\"", overview);
        Assert.Contains("id=\"watch-now\"", series);
        Assert.Contains("href=\"https://www.youtube.com/@example\"", series);
        Assert.Contains($"href=\"/championships/{slug}#watch\"", teams);
        Assert.Contains("2 broadcasts", teams);
        Assert.Contains("next-game-banner-onair", home);
        Assert.Contains($"data-draft-banner=\"next-{seriesId}-", home);
        Assert.Contains("-onair\"", home);
        Assert.Contains("Watch it on:", home);
        Assert.Contains("href=\"https://www.twitch.tv/example\"", home);
        Assert.Contains("Official Twitch: https://www.twitch.tv/example\\nYouTube PT: https://www.youtube.com/@example", calendar);

        var api = await visitor.GetStringAsync($"/api/v1/championships/{slug}");

        Assert.Contains("\"streamUrl\":\"https://www.twitch.tv/example\"", api);
        Assert.Contains("\"broadcasts\":[{\"title\":\"Official Twitch\",\"url\":\"https://www.twitch.tv/example\"},{\"title\":\"YouTube PT\",\"url\":\"https://www.youtube.com/@example\"}]", api);
    }

    [TestMethod]
    public async Task TheCalendarFileLinksToThePublicAddressOfTheSite()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var visitor = factory.Client();

        var (_, slug, seriesId) = await SetupAsync(factory, TimeSpan.FromDays(2));
        var file = $"/championships/{slug}/series/{seriesId}/calendar.ics";

        Assert.Contains($"URL:http://localhost/championships/{slug}/series/{seriesId}", await visitor.GetStringAsync(file));

        await factory.RunAsync(async services =>
        {
            var settings = services.GetRequiredService<ISettingsService>();
            var site = await settings.GetAsync<SiteSettings>();

            site.PublicUrl = "https://cup.example/";

            await settings.SaveAsync(site);
        });

        Assert.Contains($"URL:https://cup.example/championships/{slug}/series/{seriesId}", await visitor.GetStringAsync(file));
    }

    private static Task<(int Id, string Slug, int SeriesId)> SetupAsync(HubWebFactory factory, TimeSpan startsIn)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var teamService = services.GetRequiredService<IChampionshipTeamService>();
            var stageService = services.GetRequiredService<IChampionshipStageService>();
            var seriesService = services.GetRequiredService<IChampionshipSeriesService>();
            var loader = services.GetRequiredService<IChampionshipLoadService>();
            var championship = await championships.CreateAsync("Copa Live", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 1, ChampionshipCampaignRule.Manual, ChampionshipSeeding.Seeds)], HubWebFactory.Administrator);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Copa Live", PlayersPerGame = 2, RosterSize = 2 }, null);
            await teamService.AddParticipantsAsync(championship.Id, Enumerable.Range(0, 4).Select(index => FirstPlayer + index).ToList(), null);

            var teamA = await teamService.CreateTeamAsync(championship.Id, "Alpha", "ALP", null);
            var teamB = await teamService.CreateTeamAsync(championship.Id, "Bravo", "BRV", null);

            for (var index = 0; index < 4; index++)
                await teamService.AddMemberAsync(index < 2 ? teamA.Id : teamB.Id, FirstPlayer + index, null);

            await stageService.GenerateAsync((await loader.LoadAsync(championship.Id, false))!.Stages.Single().Id, null);

            var series = (await loader.LoadAsync(championship.Id, false))!.Stages.Single().Series.Single();

            await seriesService.SetScheduleAsync(series.Id, DateTime.UtcNow.Add(startsIn), null, null, null);

            return (championship.Id, championship.Slug, series.Id);
        });
    }
}
