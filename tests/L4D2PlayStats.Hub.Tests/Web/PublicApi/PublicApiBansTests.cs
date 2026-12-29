using System.Net;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiBansTests
{
    private const long Cheater = 76561198000000011;
    private const long Chatter = 76561198000000012;
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private const string SecretAdmin = "Secret Admin";

    [TestMethod]
    public async Task TheListHasTheActiveBansWithoutWhoAddedThem()
    {
        using var factory = await CreateAsync();
        using var client = factory.Client();
        using var signedIn = factory.Client(Cheater);

        await factory.RunAsync(services => services.BanAsync(Cheater, BanScopes.Servers, "Cheating", "Cheater", administratorName: SecretAdmin));
        await factory.RunAsync(services => services.BanAsync(Chatter, BanScopes.SiteChat, "Spam", "Chatter", administratorName: SecretAdmin));

        using var response = await client.GetAsync("/api/v1/bans");
        var body = await response.Content.ReadAsStringAsync();
        var page = await JsonAsync(client, "/api/v1/bans");
        var ban = page.GetProperty("items")[0];
        var mine = await JsonAsync(signedIn, "/api/v1/bans");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        CollectionAssert.AreEqual(Sorted("items", "page", "pageSize", "total", "totalPages"), Keys(page));
        Assert.AreEqual(1, page.GetProperty("total").GetInt32());
        CollectionAssert.AreEqual(Sorted("id", "player", "reason", "bannedAt", "isPermanent", "origin"), Keys(ban));
        Assert.AreEqual(Cheater.ToString(), ban.GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual("Cheater", ban.GetProperty("player").GetProperty("name").GetString());
        Assert.AreEqual("Cheating", ban.GetProperty("reason").GetString());
        Assert.AreEqual("Administrator", ban.GetProperty("origin").GetString());
        Assert.IsTrue(ban.GetProperty("isPermanent").GetBoolean());
        StringAssert.EndsWith(ban.GetProperty("bannedAt").GetString(), "Z");
        Assert.DoesNotContain(SecretAdmin, body);
        Assert.DoesNotContain("Spam", body);
        Assert.AreEqual(page.ToString(), mine.ToString());
    }

    [TestMethod]
    public async Task TheSearchAndThePagesWorkLikeTheBansPage()
    {
        using var factory = await CreateAsync();
        using var client = factory.Client();

        await factory.RunAsync(services => services.BanAsync(Cheater, BanScopes.Servers, "Cheating", "Cheater"));
        await factory.RunAsync(services => services.BanAsync(Chatter, BanScopes.Servers, "Griefing", "Griefer"));

        var found = await JsonAsync(client, "/api/v1/bans?q=cheat");
        var missing = await JsonAsync(client, "/api/v1/bans?q=nobody");
        var second = await JsonAsync(client, "/api/v1/bans?pageSize=1&page=2");
        var past = await JsonAsync(client, "/api/v1/bans?pageSize=1&page=5");
        var longSearch = await ProblemAsync(client, $"/api/v1/bans?q={new string('x', 101)}", HttpStatusCode.BadRequest);
        var badSize = await ProblemAsync(client, "/api/v1/bans?pageSize=0", HttpStatusCode.BadRequest);

        Assert.AreEqual(1, found.GetProperty("total").GetInt32());
        Assert.AreEqual(Cheater.ToString(), found.GetProperty("items")[0].GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual(0, missing.GetProperty("total").GetInt32());
        Assert.AreEqual(2, second.GetProperty("totalPages").GetInt32());
        Assert.AreEqual(1, second.GetProperty("items").GetArrayLength());
        Assert.AreEqual(0, past.GetProperty("items").GetArrayLength());
        Assert.AreEqual(5, past.GetProperty("page").GetInt32());
        Assert.AreEqual(2, past.GetProperty("total").GetInt32());
        Assert.AreEqual(2, past.GetProperty("totalPages").GetInt32());
        Assert.IsTrue(longSearch.GetProperty("errors").TryGetProperty("q", out _));
        Assert.IsTrue(badSize.GetProperty("errors").TryGetProperty("pageSize", out _));
    }

    [TestMethod]
    public async Task ABanRequestIsReadOnlyOnceItIsPublic()
    {
        using var factory = await CreateAsync();
        using var client = factory.Client();
        using var requester = factory.Client(HubWebFactory.Player);

        var report = await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().AskAsync(HubWebFactory.Player, "Player", Accused, "He blocked the door.", null));

        await ProblemAsync(client, $"/api/v1/ban-requests/{report.Id}", HttpStatusCode.NotFound);
        await ProblemAsync(requester, $"/api/v1/ban-requests/{report.Id}", HttpStatusCode.NotFound);

        await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report.Id, new BanProposal(BanScopes.Servers, 1440, null, "Griefing"), 72, new BanActor(HubWebFactory.Administrator, SecretAdmin)));
        await factory.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().VoteAsync(report.Id, Second, true));

        using var response = await client.GetAsync($"/api/v1/ban-requests/{report.Id}");
        var body = await response.Content.ReadAsStringAsync();
        var request = await JsonAsync(client, $"/api/v1/ban-requests/{report.Id}");
        var voting = request.GetProperty("voting");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        CollectionAssert.AreEqual(Sorted("id", "player", "status", "reason", "requestedBy", "requestedAt", "matchesTogether", "matchesAgainst", "lastMatchAt", "proposal", "voting"), Keys(request));
        Assert.AreEqual("Voting", request.GetProperty("status").GetString());
        Assert.AreEqual(Accused.ToString(), request.GetProperty("player").GetProperty("communityId").GetString());
        Assert.AreEqual("Servers", request.GetProperty("proposal").GetProperty("scopes")[0].GetString());
        Assert.AreEqual(1, voting.GetProperty("inFavor").GetInt32());
        Assert.AreEqual(Second.ToString(), voting.GetProperty("voters")[0].GetProperty("player").GetProperty("communityId").GetString());
        StringAssert.EndsWith(request.GetProperty("requestedAt").GetString(), "Z");
        StringAssert.EndsWith(request.GetProperty("lastMatchAt").GetString(), "Z");
        StringAssert.EndsWith(voting.GetProperty("startedAt").GetString(), "Z");
        StringAssert.EndsWith(voting.GetProperty("endsAt").GetString(), "Z");
        StringAssert.EndsWith(voting.GetProperty("voters")[0].GetProperty("votedAt").GetString(), "Z");
        Assert.DoesNotContain(SecretAdmin, body);
        Assert.DoesNotContain("openedBy", body);
        Assert.DoesNotContain("relatedAccounts", body);
        await ProblemAsync(client, "/api/v1/ban-requests/999", HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task TheVotersAreHiddenWhenTheSiteHidesTheirNames()
    {
        using var factory = await CreateAsync();
        using var client = factory.Client();

        await factory.SaveAsync(new BanReportSettings { MinimumVotes = 1, ShowVoterNames = false });

        var report = await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().AskAsync(HubWebFactory.Player, "Player", Accused, "He blocked the door.", null));

        await factory.RunAsync(services => services.GetRequiredService<IBanReportService>().OpenVoteAsync(report.Id, new BanProposal(BanScopes.Servers, 1440, null, null), 72, new BanActor(HubWebFactory.Administrator, SecretAdmin)));
        await factory.RunAsync(services => services.GetRequiredService<IBanReportVoteService>().VoteAsync(report.Id, Second, true));

        var request = await JsonAsync(client, $"/api/v1/ban-requests/{report.Id}");

        Assert.AreEqual(1, request.GetProperty("voting").GetProperty("inFavor").GetInt32());
        Assert.IsFalse(request.GetProperty("voting").TryGetProperty("voters", out _));
    }

    [TestMethod]
    public async Task TheBansAndTheRequestsAreNotFoundWhileTheirModulesAreOff()
    {
        using var factory = await CreateAsync();
        using var client = factory.Client();

        await factory.SaveAsync(new ModuleSettings { Ranking = true, Bans = false, BanRequests = false });

        await ProblemAsync(client, "/api/v1/bans", HttpStatusCode.NotFound);
        await ProblemAsync(client, "/api/v1/ban-requests/1", HttpStatusCode.NotFound);
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Bans = true, BanRequests = true });
        await factory.SaveAsync(new BanReportSettings { MinimumVotes = 1 });
        await factory.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [HubWebFactory.Player, Accused], [Second]));

        return factory;
    }
}
