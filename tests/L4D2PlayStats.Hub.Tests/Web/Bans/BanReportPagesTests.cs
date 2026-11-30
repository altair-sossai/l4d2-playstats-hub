using System.Net;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Bans;

[TestClass]
public class BanReportPagesTests
{
    private const string Page = "/bans/requests";
    private const string List = "/bans";
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private const long Stranger = 76561198000000009;
    private const string Reason = "He <b>blocked</b> the door. See https://example.com/clip?a=1&b=2.";

    [TestMethod]
    public async Task ThePagesAnswerNotFoundWhileTheModuleIsOff()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, Bans = true });

        using var player = factory.Client(HubWebFactory.Player);

        Assert.AreEqual(HttpStatusCode.NotFound, (await player.GetAsync(Page)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await player.GetAsync("/api/ban-requests/players")).StatusCode);
        Assert.DoesNotContain(Page, await player.GetStringAsync("/bans"));
    }

    [TestMethod]
    public async Task OnlyTheRequesterAndTheAdministratorsSeeAPendingRequest()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Second);
        using var accused = factory.Client(Accused);
        using var visitor = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var sent = await AskAsync(player);
        var report = await SingleAsync(factory);
        var url = $"{Page}/{report.Id}";
        var mine = await player.GetStringAsync($"{List}?tab=mine");
        var details = await player.GetStringAsync(url);

        Assert.AreEqual("/bans?tab=mine", sent.Headers.Location!.OriginalString);
        Assert.Contains($"href=\"{url}\"", mine);
        Assert.Contains("He &lt;b&gt;blocked&lt;/b&gt; the door.", details);
        Assert.Contains("<a href=\"https://example.com/clip?a=1&amp;b=2\" target=\"_blank\" rel=\"nofollow ugc noopener noreferrer\">", details);
        Assert.Contains($"action=\"{url}/cancel\"", details);
        Assert.AreEqual(HttpStatusCode.OK, (await administrator.GetAsync(url)).StatusCode);

        foreach (var client in new[] { other, accused, visitor })
        {
            Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
            Assert.DoesNotContain($"data-report-id=\"{report.Id}\"", await client.GetStringAsync(List));
        }

        Assert.Contains($"data-request-id=\"{report.Id}\"", await administrator.GetStringAsync("/admin/bans/requests"));
        Assert.Contains("1 together, 0 against", details);
    }

    [TestMethod]
    public async Task TheRequesterCancelsAPendingRequestAndNobodyElseDoes()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Second);

        await AskAsync(player);

        var report = await SingleAsync(factory);

        await HubWebFactory.PostFormAsync(other, List, $"{Page}/{report.Id}/cancel", []);
        Assert.AreEqual(BanReportStatus.Pending, (await SingleAsync(factory)).Status);

        await HubWebFactory.PostFormAsync(player, List, $"{Page}/{report.Id}/cancel", []);
        Assert.AreEqual(BanReportStatus.Cancelled, (await SingleAsync(factory)).Status);
    }

    [TestMethod]
    public async Task TheSearchOffersOnlyWhoPlayedWithOrAgainstThePlayer()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        var all = await player.GetStringAsync("/api/ban-requests/players");
        var stranger = await player.GetStringAsync($"/api/ban-requests/players?q={Stranger}");

        Assert.Contains(Accused.ToString(), all);
        Assert.Contains(Second.ToString(), all);
        Assert.DoesNotContain(Stranger.ToString(), all);
        Assert.DoesNotContain(HubWebFactory.Player.ToString(), all);
        Assert.Contains("\"players\":[]", stranger);
        Assert.IsFalse((await visitor.GetAsync("/api/ban-requests/players")).IsSuccessStatusCode);
    }

    [TestMethod]
    public async Task TheBansPageHasTheButtonAndTheRequestsOfThePlayers()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        var signedOut = await visitor.GetStringAsync("/bans");
        var signedIn = await player.GetStringAsync("/bans");
        var asking = await player.GetStringAsync("/bans?ask=true");

        Assert.Contains("href=\"/login?returnUrl=%2Fbans%3Fask%3Dtrue\"", signedOut);
        Assert.DoesNotContain("id=\"ban-report-modal\"", signedOut);
        Assert.DoesNotContain("id=\"tab-mine\"", signedOut);
        Assert.Contains("id=\"tab-open\"", signedOut);
        Assert.Contains("data-target=\"#ban-report-modal\"", signedIn);
        Assert.Contains("data-open=\"false\"", signedIn);
        Assert.Contains("class=\"tab-pane active\" id=\"tab-banned\"", signedIn);
        Assert.Contains("id=\"tab-mine\"", signedIn);
        Assert.Contains("data-open=\"true\"", asking);
    }

    [TestMethod]
    [DataRow("", "/bans?tab=open")]
    [DataRow("?tab=closed", "/bans?tab=closed")]
    [DataRow("?tab=mine", "/bans?tab=mine")]
    [DataRow("?player=76561198000000002", "/bans?ask=true&player=76561198000000002")]
    public async Task TheOldAddressOfTheRequestsLeadsToTheBansPage(string query, string target)
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);

        Assert.AreEqual(target, (await player.GetAsync($"{Page}{query}")).Headers.Location!.OriginalString);
    }

    [TestMethod]
    public async Task TheWindowLearnsWhyAPlayerCannotBeReported()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Second);
        using var visitor = factory.Client();

        var free = await player.GetStringAsync($"/api/ban-requests/check?player={Accused}");

        await AskAsync(player);

        var open = await other.GetStringAsync($"/api/ban-requests/check?player={Accused}");
        var stranger = await other.GetStringAsync($"/api/ban-requests/check?player={Stranger}");

        Assert.DoesNotContain("obstacle", free);
        Assert.Contains("There is already an open request about this player.", open);
        Assert.Contains("You can only ask for the ban of a player you have played with or against.", stranger);
        Assert.IsFalse((await visitor.GetAsync($"/api/ban-requests/check?player={Accused}")).IsSuccessStatusCode);
    }

    [TestMethod]
    public async Task ThePlayerPageOffersTheRequestOnlyToWhoCanAsk()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var stranger = factory.Client(Stranger);
        using var visitor = factory.Client();

        var offered = await player.GetStringAsync($"{List}?player={Accused}");
        var refused = await stranger.GetStringAsync($"{List}?player={Accused}");

        Assert.Contains("data-open=\"true\"", offered);
        Assert.Contains($"name=\"communityId\" value=\"{Accused}\"", offered);
        Assert.DoesNotContain("data-open=\"true\"", refused);
        Assert.Contains("You can only ask for the ban of a player you have played with or against.", refused);
        Assert.Contains("/login?returnUrl=", await visitor.GetStringAsync(List));
    }

    [TestMethod]
    public async Task TheAdministrationOpensAVoteAndThePlayersVoteYesOrNo()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Second);
        using var accused = factory.Client(Accused);
        using var visitor = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await AskAsync(player);

        var url = $"{Page}/{(await SingleAsync(factory)).Id}";
        var admin = $"/admin/bans/requests/{(await SingleAsync(factory)).Id}";

        await HubWebFactory.PostFormAsync(administrator, url, $"{admin}/open", new Dictionary<string, string> { ["scopes"] = "Servers", ["duration"] = "10080", ["hours"] = "48", ["reason"] = "Griefing" });

        var asVisitor = await visitor.GetStringAsync(url);
        var asAccused = await accused.GetStringAsync(url);
        var list = await visitor.GetStringAsync(List);

        await HubWebFactory.PostFormAsync(player, url, $"{url}/vote", new Dictionary<string, string> { ["inFavor"] = "true" });
        await HubWebFactory.PostFormAsync(other, url, $"{url}/vote", new Dictionary<string, string> { ["inFavor"] = "false" });

        var voted = await player.GetStringAsync(url);
        var report = await SingleAsync(factory);
        var tally = await factory.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().TallyAsync(report.Id));

        var progress = await visitor.GetStringAsync(List);

        var mine = await player.GetStringAsync(List);
        var theirs = await other.GetStringAsync(List);

        Assert.DoesNotContain("ban-report-mine", progress);
        Assert.Contains("text-danger ban-report-mine\" title=\"You voted in favor\"", mine);
        Assert.DoesNotContain("text-success ban-report-mine", mine);
        Assert.Contains("title=\"Change my vote\"", mine);
        Assert.Contains("text-success ban-report-mine\" title=\"You voted against\"", theirs);
        Assert.Contains("data-approved=\"false\"", progress);
        Assert.Contains("title=\"1 in favor, 1 against\"", progress);
        Assert.Contains("50% in favor, needs 60%", progress);
        Assert.Contains("glyphicon-time\"></span> 1d 23h", progress);
        Assert.Contains("He &lt;b&gt;blocked&lt;/b&gt; the door.", progress);
        Assert.Contains("data-approved=\"false\"", await administrator.GetStringAsync("/admin/bans/requests"));
        Assert.Contains("If the vote ended now, the ban would not be approved.", voted);

        await HubWebFactory.PostFormAsync(administrator, "/admin/bans/requests", "/admin/bans/requests/settings", new Dictionary<string, string> { ["MinimumVotes"] = "1", ["MinimumPercent"] = "50", ["MinimumMatchesToVote"] = "1", ["applyToOpenVotes"] = "true", ["ShowVoterNames"] = "true" });

        Assert.Contains("Votes in progress changed: 1.", await administrator.GetStringAsync("/admin/bans/requests?tab=settings"));
        Assert.Contains("data-approved=\"true\"", await visitor.GetStringAsync(List));
        Assert.AreEqual(BanReportStatus.Voting, report.Status);
        Assert.AreEqual(1, tally.Yes);
        Assert.AreEqual(1, tally.No);
        Assert.Contains($"data-report-id=\"{report.Id}\"", list);
        Assert.Contains("Sign in with Steam to vote.", asVisitor);
        Assert.Contains("1 week", asVisitor);
        Assert.Contains("You cannot vote on a request about yourself.", asAccused);
        Assert.DoesNotContain($"action=\"{url}/vote\"", asAccused);
        Assert.Contains("You voted in favor.", voted);
        Assert.DoesNotContain("admin-tabs", voted);
        Assert.Contains($"ban-report-voter-me\" data-voter-id=\"{HubWebFactory.Player}\"", Side(voted, "yes"));
        Assert.DoesNotContain($"data-voter-id=\"{Second}\"", Side(voted, "yes"));
        Assert.Contains($"class=\"ban-report-voter\" data-voter-id=\"{Second}\"", Side(voted, "no"));
        Assert.DoesNotContain("ban-report-voters-annulled", voted);
        Assert.DoesNotContain("/annul", voted);
        Assert.Contains("/annul", await administrator.GetStringAsync(url));

        var theirVote = (await factory.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().AllAsync(report.Id))).Single(vote => vote.VoterId == Second);
        var annulled = await HubWebFactory.PostFormAsync(administrator, url, $"{admin}/votes/{theirVote.Id}/annul", new Dictionary<string, string> { ["annulled"] = "true" });
        var afterAnnulled = await player.GetStringAsync(url);

        Assert.AreEqual(url, annulled.Headers.Location!.OriginalString);
        Assert.DoesNotContain("data-voter-id", Side(afterAnnulled, "no"));
        Assert.Contains($"data-voter-id=\"{Second}\"", Side(afterAnnulled, "annulled"));

        await factory.SaveAsync(new BanReportSettings { ShowVoterNames = false });

        Assert.DoesNotContain("data-voter-id", await player.GetStringAsync(url));
        Assert.Contains("ban-report-versus", await player.GetStringAsync(url));
        Assert.Contains("data-voter-id", await administrator.GetStringAsync(url));
    }

    [TestMethod]
    public async Task TheAdministrationBansAtOnceAndTheBanLeadsToTheRequest()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        await AskAsync(player);

        var id = (await SingleAsync(factory)).Id;

        await HubWebFactory.PostFormAsync(administrator, $"{Page}/{id}", $"/admin/bans/requests/{id}/ban", new Dictionary<string, string> { ["scopes"] = "Servers", ["duration"] = "0", ["reason"] = "Griefing", ["note"] = "Clear" });

        Assert.AreEqual(BanReportStatus.Banned, (await SingleAsync(factory)).Status);
        Assert.Contains($"href=\"{Page}/{id}\"", await visitor.GetStringAsync("/bans"));
        Assert.Contains("Clear", await visitor.GetStringAsync($"{Page}/{id}"));
        Assert.Contains($"href=\"{Page}/{id}\"", await administrator.GetStringAsync("/admin/bans"));
    }

    [TestMethod]
    public async Task TheAdministrationRefusesAndTheRequesterReadsWhy()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await AskAsync(player);

        var id = (await SingleAsync(factory)).Id;

        await HubWebFactory.PostFormAsync(administrator, $"{Page}/{id}", $"/admin/bans/requests/{id}/refuse", new Dictionary<string, string> { ["reason"] = "No proof at all" });

        Assert.Contains("No proof at all", await player.GetStringAsync($"{Page}/{id}"));
        Assert.Contains("No proof at all", await player.GetStringAsync("/notifications"));
        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync($"{Page}/{id}")).StatusCode);
    }

    [TestMethod]
    public async Task OnlyAdministratorsDecideAndOnlyWithTheToken()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        await AskAsync(player);

        var id = (await SingleAsync(factory)).Id;

        foreach (var action in new[] { "open", "close", "ban", "refuse", "votes/1/annul" })
        {
            Assert.AreEqual(HttpStatusCode.Forbidden, (await player.PostAsync($"/admin/bans/requests/{id}/{action}", new FormUrlEncodedContent([]))).StatusCode, action);
            Assert.IsFalse((await visitor.PostAsync($"/admin/bans/requests/{id}/{action}", new FormUrlEncodedContent([]))).IsSuccessStatusCode, action);
            Assert.AreEqual(HttpStatusCode.BadRequest, (await administrator.PostAsync($"/admin/bans/requests/{id}/{action}", new FormUrlEncodedContent([]))).StatusCode, action);
        }

        Assert.AreEqual(HttpStatusCode.BadRequest, (await player.PostAsync(Page, new FormUrlEncodedContent([]))).StatusCode);
        Assert.AreEqual(BanReportStatus.Pending, (await SingleAsync(factory)).Status);
    }

    [TestMethod]
    public async Task BlockingFromTheBansPageCanRefuseThePendingRequests()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await AskAsync(player);

        var id = (await SingleAsync(factory)).Id;

        Assert.Contains($"/admin/bans?add={HubWebFactory.Player}&amp;blocks=BanRequests", await administrator.GetStringAsync($"{Page}/{id}"));

        await HubWebFactory.PostFormAsync(administrator, "/admin/bans", "/admin/bans/save", new Dictionary<string, string> { ["communityId"] = HubWebFactory.Player.ToString(), ["scopes"] = "BanRequests", ["duration"] = "0", ["reason"] = "Abuse", ["refuseRequests"] = "true" });

        var page = await player.GetStringAsync(List);

        Assert.AreEqual(BanReportStatus.Refused, (await SingleAsync(factory)).Status);
        Assert.Contains("The administration blocked you from asking for bans.", page);
        Assert.Contains("Pending requests refused: 1.", await administrator.GetStringAsync("/admin/bans"));
        Assert.DoesNotContain("id=\"ban-report-modal\"", page);
        Assert.Contains("is blocked from asking for bans", await administrator.GetStringAsync($"{Page}/{id}"));
    }

    [TestMethod]
    public async Task TheSettingsAreKeptWithinTheirLimits()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/admin/bans/requests", "/admin/bans/requests/settings", new Dictionary<string, string> { ["OpenPerPlayer"] = "0", ["DaysBetween"] = "-3", ["VotingHours"] = "99999", ["MinimumVotes"] = "0", ["MinimumPercent"] = "400", ["EndsAtMinimumVotes"] = "true", ["ShowVoterNames"] = "false" });

        var page = await administrator.GetStringAsync("/admin/bans/requests?tab=settings");

        Assert.Contains("name=\"OpenPerPlayer\" type=\"number\" min=\"1\" max=\"50\" value=\"1\"", page);
        Assert.Contains("name=\"DaysBetween\" type=\"number\" min=\"0\" max=\"3650\" value=\"0\"", page);
        Assert.Contains("name=\"VotingHours\" type=\"number\" min=\"1\" max=\"720\" value=\"720\"", page);
        Assert.Contains("name=\"MinimumPercent\" type=\"number\" min=\"1\" max=\"100\" value=\"100\"", page);
        Assert.Contains("<option value=\"true\" selected=\"selected\">", page);
    }

    private static string Side(string page, string side)
    {
        var start = page.IndexOf($"ban-report-voters-{side}\"", StringComparison.Ordinal);

        Assert.AreNotEqual(-1, start, side);

        var end = page.IndexOf("<div class=\"ban-report-voters ", start, StringComparison.Ordinal);

        return end == -1 ? page[start..] : page[start..end];
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true });
        await factory.SaveAsync(new BanReportSettings { MinimumVotes = 1 });
        await factory.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [HubWebFactory.Player, Accused], [Second]));
        await factory.RunAsync(async services =>
        {
            var registry = services.GetRequiredService<L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts.IPlayerRegistryService>();

            foreach (var id in new[] { HubWebFactory.Player, Accused, Second, Stranger })
                await registry.SeenAsync(id, $"Player {id % 1000}");
        });

        return factory;
    }

    private static Task<HttpResponseMessage> AskAsync(HttpClient client)
    {
        return HubWebFactory.PostFormAsync(client, List, Page, new Dictionary<string, string> { ["communityId"] = Accused.ToString(), ["reason"] = Reason });
    }

    private static async Task<BanReport> SingleAsync(HubWebFactory factory)
    {
        var page = await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().PageAsync(PlayerSearch.Of(null), 1, 20));

        return page.Items.Single();
    }
}
