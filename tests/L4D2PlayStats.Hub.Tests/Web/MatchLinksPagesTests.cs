using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Match = L4D2PlayStats.Hub.Core.Modules.Matches.Match;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class MatchLinksPagesTests
{
    private const string TwitchVideo = "https://www.twitch.tv/videos/123?t=1h2m3s";
    private const string OtherChannelVideo = "https://youtu.be/abc?t=600";

    [TestMethod]
    public async Task AnAdministratorAddsTheLinksOfAMatchAndEveryoneSeesThem()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var match = await MatchAsync(factory);
        var page = $"/matches/{match.Id}";

        Assert.DoesNotContain("twitch.tv", await visitor.GetStringAsync(page));
        Assert.Contains($"action=\"/admin/matches/{match.Id}/links\"", await administrator.GetStringAsync(page));

        var response = await SaveAsync(administrator, match.Id,
            (nameof(RecordingLinkType.Twitch), TwitchVideo, "Some <b>caster</b>"),
            (nameof(RecordingLinkType.YouTube), " ", "Left out"),
            (nameof(RecordingLinkType.YouTube), OtherChannelVideo, ""),
            (nameof(RecordingLinkType.Demo), "https://files.example.com/match.dem", ""));

        Assert.AreEqual(page, response.Headers.Location?.OriginalString);

        foreach (var address in new[] { page, "/matches" })
        {
            var body = await visitor.GetStringAsync(address);

            Assert.Contains($"href=\"{TwitchVideo}\" class=\"btn btn-default btn-xs btn-block match-video\" target=\"_blank\" rel=\"noopener noreferrer nofollow\"", body);
            Assert.Contains("Some &lt;b&gt;caster&lt;/b&gt;", body);
            Assert.Contains($"href=\"{OtherChannelVideo}\"", body);
            Assert.Contains("title=\"Download the demo\"", body);
            Assert.DoesNotContain("Left out", body);
            Assert.DoesNotContain("match-links-modal", body);
        }

        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.Kick), "https://kick.com/caster/videos/1", ""));

        var replaced = (await LinksAsync(factory)).Single();

        Assert.AreEqual(RecordingLinkType.Kick, replaced.Type);
        Assert.DoesNotContain("twitch.tv", await visitor.GetStringAsync(page));

        await visitor.GetAsync("/language?culture=pt-BR&returnUrl=/");

        // "Kick" is also a command of the administration, translated to "Expulsar".
        Assert.DoesNotContain("Expulsar", await visitor.GetStringAsync(page));

        await SaveAsync(administrator, match.Id);

        Assert.IsEmpty(await LinksAsync(factory));
    }

    [TestMethod]
    public async Task ARefusedLinkKeepsTheOnesOfBefore()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = await MatchAsync(factory);

        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.Twitch), TwitchVideo, ""));
        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.YouTube), TwitchVideo, ""));

        Assert.Contains("This is not a link to YouTube.", await administrator.GetStringAsync($"/matches/{match.Id}"));
        Assert.AreEqual(RecordingLinkType.Twitch, (await LinksAsync(factory)).Single().Type);
    }

    [TestMethod]
    public async Task TheLinksStayWhenTheMatchIsBuiltAgainAndGoAwayWithIt()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = await MatchAsync(factory);

        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.Twitch), TwitchVideo, "Caster"));
        await factory.RunAsync(services => services.GetRequiredService<IMatchBuildService>().RebuildAllAsync());

        Assert.AreEqual((await MatchAsync(factory)).Id, (await LinksAsync(factory)).Single().MatchId);

        await HubWebFactory.PostFormAsync(administrator, $"/matches/{match.Id}", $"/admin/matches/{match.Id}/delete", new Dictionary<string, string>());

        Assert.IsEmpty(await LinksAsync(factory));
    }

    [TestMethod]
    public async Task ALinkToTheVideoOfTheBroadcastTakesThePlaceOfItsButton()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var match = await MatchAsync(factory);
        var start = match.StartedAtUtc!.Value;

        await factory.RunAsync(services =>
        {
            var dbContext = services.GetRequiredService<HubDbContext>();
            var broadcast = new Broadcast { GameServerId = match.GameServerId, ServerName = "Server", VideoId = BroadcastSamples.Video, CreatedAtUtc = start, RecordedUntilUtc = start.AddHours(2) };

            broadcast.Marks.Add(new BroadcastMark { CapturedAtUtc = start.AddMinutes(-5), PositionInSeconds = 0 });
            dbContext.Broadcasts.Add(broadcast);

            return dbContext.SaveChangesAsync();
        });

        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.Twitch), TwitchVideo, ""));

        Assert.Contains("Watch this match on YouTube", await visitor.GetStringAsync($"/matches/{match.Id}"));

        await SaveAsync(administrator, match.Id, (nameof(RecordingLinkType.YouTube), $"https://youtu.be/{BroadcastSamples.Video}?t=42", ""));

        var body = await visitor.GetStringAsync($"/matches/{match.Id}");

        Assert.DoesNotContain("Watch this match on YouTube", body);
        Assert.Contains($"https://youtu.be/{BroadcastSamples.Video}?t=42", body);
    }

    [TestMethod]
    public async Task OnlyAnAdministratorChangesTheLinks()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var visitor = factory.Client();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = await MatchAsync(factory);
        var url = $"/admin/matches/{match.Id}/links";
        var fields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = await HubWebFactory.TokenAsync(administrator, $"/matches/{match.Id}"),
            ["type"] = nameof(RecordingLinkType.Twitch),
            ["url"] = TwitchVideo
        };

        Assert.AreEqual(HttpStatusCode.Unauthorized, (await visitor.PostAsync(url, new FormUrlEncodedContent(fields))).StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, (await player.PostAsync(url, new FormUrlEncodedContent(fields))).StatusCode);
        Assert.DoesNotContain("match-links-modal", await player.GetStringAsync($"/matches/{match.Id}"));

        fields.Remove("__RequestVerificationToken");

        Assert.AreEqual(HttpStatusCode.BadRequest, (await administrator.PostAsync(url, new FormUrlEncodedContent(fields))).StatusCode);
        Assert.IsEmpty(await LinksAsync(factory));
    }

    [TestMethod]
    public async Task ALinkWithoutATypeIsRefused()
    {
        using var factory = await FactoryWithAMatchAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var match = await MatchAsync(factory);
        var fields = new List<KeyValuePair<string, string>> { new("url", $"https://youtu.be/{BroadcastSamples.Video}") };

        await HubWebFactory.PostFormAsync(administrator, $"/matches/{match.Id}", $"/admin/matches/{match.Id}/links", fields);

        Assert.IsEmpty(await LinksAsync(factory));
    }

    private static Task<HttpResponseMessage> SaveAsync(HttpClient administrator, int matchId, params (string Type, string Url, string Channel)[] links)
    {
        var fields = links.SelectMany(link => new KeyValuePair<string, string>[] { new("type", link.Type), new("url", link.Url), new("channel", link.Channel) }).ToList();

        return HubWebFactory.PostFormAsync(administrator, $"/matches/{matchId}", $"/admin/matches/{matchId}/links", fields);
    }

    private static async Task<HubWebFactory> FactoryWithAMatchAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        using var server = factory.ServerClient(await factory.CreateServerAsync());

        var night = DateTime.UtcNow.Date;

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(15), 2, 900, 450));

        return factory;
    }

    private static Task<Match> MatchAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.AsNoTracking().SingleAsync());
    }

    private static Task<List<MatchRecordingLink>> LinksAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().MatchRecordingLinks.AsNoTracking().OrderBy(link => link.Order).ToListAsync());
    }
}
