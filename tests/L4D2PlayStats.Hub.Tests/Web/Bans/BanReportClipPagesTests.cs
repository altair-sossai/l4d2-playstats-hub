using System.Net;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Bans;

[TestClass]
public class BanReportClipPagesTests
{
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private const string Choices = "/api/ban-requests/clips";

    [TestMethod]
    public async Task TheWindowOffersTheClipsOfThePlayerAndBringsTheOneOfThePage()
    {
        using var factory = await CreateAsync();
        var mine = await ClipAsync(factory, HubWebFactory.Player, false, HubWebFactory.Player, Accused);
        var hidden = await ClipAsync(factory, Second, false, Second, Accused);

        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        var choices = await player.GetStringAsync($"{Choices}?player={Accused}&clip={mine}");
        var none = await player.GetStringAsync($"{Choices}?player={Second}");

        Assert.Contains($"name=\"clipId\" value=\"{mine}\" checked=\"checked\"", choices);
        Assert.DoesNotContain($"value=\"{hidden}\"", choices);
        Assert.Contains("ban-report-no-clip", none);
        Assert.IsFalse((await visitor.GetAsync($"{Choices}?player={Accused}")).IsSuccessStatusCode);
        Assert.Contains($"data-clip=\"{mine}\"", await player.GetStringAsync($"/bans?ask=true&player={Accused}&clip={mine}"));
        Assert.Contains($"/bans?ask=true&amp;player={Accused}&amp;clip={mine}", await player.GetStringAsync($"/clips/{mine}"));
    }

    [TestMethod]
    public async Task ThePageAsksForABanOnlyWithAClipTheWindowOffers()
    {
        using var factory = await CreateAsync();
        var hidden = await ClipAsync(factory, Second, false, Second, Accused);
        var shown = await ClipAsync(factory, Second, true, Second, Accused);

        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var player = factory.Client(HubWebFactory.Player);

        Assert.DoesNotContain("clip-accusable", await administrator.GetStringAsync($"/clips/{hidden}"));
        Assert.Contains("clip-accusable", await administrator.GetStringAsync($"/clips/{shown}"));
        Assert.Contains("clip-accusable", await player.GetStringAsync($"/clips/{shown}"));
    }

    [TestMethod]
    public async Task TheVoteShowsAnEmbeddedClipThatNobodyElseSawBefore()
    {
        using var factory = await CreateAsync();
        var clipId = await ClipAsync(factory, HubWebFactory.Player, false, HubWebFactory.Player, Accused);

        using var player = factory.Client(HubWebFactory.Player);
        using var voter = factory.Client(Second);
        using var visitor = factory.Client();

        await HubWebFactory.PostFormAsync(player, "/bans", "/bans/requests", new Dictionary<string, string> { ["communityId"] = Accused.ToString(), ["reason"] = "Reason", ["clipId"] = clipId.ToString() });

        var reports = await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().PageAsync(PlayerSearch.Of(null), 1, 20));
        var reportId = reports.Items.Single().Id;
        var held = await player.GetStringAsync($"/clips/{clipId}");

        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync($"/clips/{clipId}")).StatusCode);
        Assert.Contains($"href=\"/bans/requests/{reportId}\" class=\"alert-link\"", held);
        Assert.DoesNotContain("id=\"SecondsBefore\"", held);

        await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(reportId, new BanProposal(BanScopes.Servers, 1440, null, "Griefing"), 72, new BanActor(HubWebFactory.Administrator, "Admin")));

        var vote = await visitor.GetStringAsync($"/bans/requests/{reportId}");

        Assert.Contains("id=\"clip-video\"", vote);
        Assert.Contains("\"videoId\": \"dQw4w9WgXcQ\", \"moment\": 300", vote);
        Assert.Contains($"href=\"/clips/{clipId}\"", vote);
        Assert.Contains($"class=\"ban-report-sub\" href=\"/clips/{clipId}\"", await visitor.GetStringAsync("/bans?tab=open"));
        Assert.AreEqual(HttpStatusCode.OK, (await visitor.GetAsync($"/clips/{clipId}")).StatusCode);
        Assert.DoesNotContain("clip-accusable", await voter.GetStringAsync($"/clips/{clipId}"));
    }

    [TestMethod]
    public async Task WithTheModuleOffTheRequestsGoOnWithoutClips()
    {
        using var factory = await CreateAsync();
        var clipId = await ClipAsync(factory, HubWebFactory.Player, true, HubWebFactory.Player, Accused);
        var report = await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().AskAsync(HubWebFactory.Player, "Player", Accused, "Reason", clipId));

        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true });

        using var player = factory.Client(HubWebFactory.Player);

        Assert.DoesNotContain("clip-video", await player.GetStringAsync($"/bans/requests/{report.Id}"));
        Assert.DoesNotContain($"/clips/{clipId}", await player.GetStringAsync("/bans?tab=mine"));
        Assert.AreEqual(HttpStatusCode.NoContent, (await player.GetAsync($"{Choices}?player={Accused}")).StatusCode);
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Clips = true, Bans = true, BanRequests = true });
        await factory.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [HubWebFactory.Player, Accused], [Second]));

        return factory;
    }

    private static Task<int> ClipAsync(HubWebFactory factory, long authorId, bool published, params long[] players)
    {
        return factory.RunAsync(services => services.AddClipAsync(new DateTime(2026, 11, 14, 21, 0, 0, DateTimeKind.Utc), authorId, published, players));
    }
}
