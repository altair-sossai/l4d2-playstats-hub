using System.Net;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Web.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class NameRequestTests
{
    private const string Page = "/name-requests";
    private const string AdminPage = "/admin/forced-names";
    private const string RequestsTab = "/admin/forced-names?tab=requests";
    private const string Wanted = "The Boss";
    private const long Other = 76561198000000300;

    [TestMethod]
    public async Task APlayerAsksForANameThatIsOnlyUsedAfterAnAdministratorApprovesIt()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var empty = await player.GetStringAsync(Page);

        Assert.Contains("You have not asked for a new name yet.", empty);
        Assert.Contains("data-target=\"#name-request-modal\"", empty);
        Assert.Contains("data-confirm=\"Ask for this name?", empty);

        var asked = await AskAsync(player, $"  {Wanted}  ");
        var waiting = await player.GetStringAsync(Page);
        var list = await administrator.GetStringAsync(RequestsTab);
        var request = await SingleAsync(factory);

        Assert.AreEqual(Page, asked.Headers.Location!.OriginalString);
        Assert.AreEqual(Wanted, request.Name);
        Assert.Contains($"<strong>{Wanted}</strong>", waiting);
        Assert.Contains($"action=\"{Page}/{request.Id}/cancel\"", waiting);
        Assert.Contains("disabled=\"disabled\"", waiting);
        Assert.Contains($"action=\"{AdminPage}/requests/{request.Id}/approve\" data-confirm=\"", list);
        Assert.Contains($"action=\"{AdminPage}/requests/{request.Id}/refuse\" data-confirm=\"", list);
        Assert.IsNull(await ForcedAsync(factory, HubWebFactory.Player));
        Assert.AreEqual("{0} asked to change the name to {1}.", (await TextsAsync(factory, HubWebFactory.Administrator, true))[0]);

        var approved = await HubWebFactory.PostFormAsync(administrator, RequestsTab, $"{AdminPage}/requests/{request.Id}/approve", new Dictionary<string, string> { ["returnUrl"] = RequestsTab });
        var answered = await SingleAsync(factory);

        Assert.AreEqual(RequestsTab, approved.Headers.Location!.OriginalString);
        Assert.AreEqual(Wanted, await ForcedAsync(factory, HubWebFactory.Player));
        Assert.AreEqual(NameRequestStatus.Approved, answered.Status);
        Assert.AreEqual(HubWebFactory.Administrator, answered.AnsweredBy);
        Assert.IsNotNull(answered.AnsweredAtUtc);
        CollectionAssert.AreEqual(new[] { "Your name on the servers and on the site is now {0}." }, await TextsAsync(factory, HubWebFactory.Player, false));
        Assert.DoesNotContain($"/requests/{request.Id}/approve", await administrator.GetStringAsync(RequestsTab));
        Assert.Contains($"Your name on the site is {Wanted}.", await player.GetStringAsync(Page));
    }

    [TestMethod]
    public async Task ARefusedPlayerKeepsTheNameIsToldAndCanAskAgain()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await AskAsync(player, Wanted);

        var request = await SingleAsync(factory);

        await HubWebFactory.PostFormAsync(administrator, RequestsTab, $"{AdminPage}/requests/{request.Id}/refuse", []);

        Assert.IsNull(await ForcedAsync(factory, HubWebFactory.Player));
        CollectionAssert.AreEqual(new[] { "The administration refused your request to change the name to {0}." }, await TextsAsync(factory, HubWebFactory.Player, false));
        Assert.Contains("Refused", await player.GetStringAsync(Page));

        await HubWebFactory.PostFormAsync(administrator, RequestsTab, $"{AdminPage}/requests/{request.Id}/approve", []);

        Assert.Contains("The request was already answered.", await administrator.GetStringAsync(RequestsTab));
        Assert.IsNull(await ForcedAsync(factory, HubWebFactory.Player));

        await AskAsync(player, "Another");

        Assert.AreEqual(2, await CountAsync(factory));
    }

    [TestMethod]
    public async Task APlayerCancelsOnlyTheirOwnPendingRequest()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Other);

        await AskAsync(player, Wanted);

        var request = await SingleAsync(factory);

        await HubWebFactory.PostFormAsync(other, Page, $"{Page}/{request.Id}/cancel", []);

        Assert.Contains("There is no request to cancel.", await other.GetStringAsync(Page));
        Assert.AreEqual(1, await CountAsync(factory));

        await HubWebFactory.PostFormAsync(player, Page, $"{Page}/{request.Id}/cancel", []);

        Assert.AreEqual(0, await CountAsync(factory));
        Assert.Contains("{0} cancelled the request to change the name to {1}.", await TextsAsync(factory, HubWebFactory.Administrator, true));

        await AskAsync(player, Wanted);
        await factory.RunAsync(async services => await services.GetRequiredService<INameRequestService>().ApproveAsync((await services.GetRequiredService<HubDbContext>().NameRequests.SingleAsync()).Id, null));

        var approved = await SingleAsync(factory);

        await HubWebFactory.PostFormAsync(player, Page, $"{Page}/{approved.Id}/cancel", []);

        Assert.AreEqual(1, await CountAsync(factory));
    }

    [TestMethod]
    public async Task AnEmptyNameTheSameNameAndASecondPendingRequestAreRefused()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);

        await AskAsync(player, "   ");

        Assert.Contains("Write the name you want to use.", await player.GetStringAsync(Page));

        await factory.RunAsync(services => services.GetRequiredService<IForcedNameService>().SaveAsync(HubWebFactory.Player, Wanted, null));
        await AskAsync(player, Wanted);

        Assert.Contains("You already use this name.", await player.GetStringAsync(Page));
        Assert.AreEqual(0, await CountAsync(factory));

        await AskAsync(player, "Another");
        await Assert.ThrowsExactlyAsync<NameRequestException>(() => factory.RunAsync(services => services.GetRequiredService<INameRequestService>().AskAsync(HubWebFactory.Player, "Third")));

        Assert.AreEqual("Another", (await SingleAsync(factory)).Name);

        await factory.RunAsync(services => services.GetRequiredService<INameRequestService>().AskAsync(Other, new string('a', 200)));

        Assert.AreEqual(64, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().NameRequests.Where(request => request.CommunityId == Other).Select(request => request.Name.Length).SingleAsync()));
    }

    [TestMethod]
    public async Task OnlySignedInPlayersAskAndOnlyAdministratorsAnswer()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        Assert.AreEqual(HttpStatusCode.Unauthorized, (await visitor.GetAsync(Page)).StatusCode);

        await AskAsync(player, Wanted);

        var request = await SingleAsync(factory);

        await HubWebFactory.PostFormAsync(player, Page, $"{AdminPage}/requests/{request.Id}/approve", []);

        Assert.AreEqual(NameRequestStatus.Pending, (await SingleAsync(factory)).Status);
        Assert.IsNull(await ForcedAsync(factory, HubWebFactory.Player));
    }

    [TestMethod]
    public async Task TheListIsPagedSearchedAndShowsThePendingRequestsFirst()
    {
        using var factory = await FactoryAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        for (var index = 0; index < 25; index++)
        {
            var communityId = Other + index;
            var name = $"Wanted {index:00}";

            await factory.RunAsync(services => services.GetRequiredService<INameRequestService>().AskAsync(communityId, name));
        }

        var last = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().NameRequests.Where(request => request.CommunityId == Other + 24).Select(request => request.Id).SingleAsync());

        await factory.RunAsync(services => services.GetRequiredService<IForcedNameService>().SaveAsync(Other + 3, "Known Player", null));
        await factory.RunAsync(services => services.GetRequiredService<INameRequestService>().RefuseAsync(last, null));

        var first = await administrator.GetStringAsync(RequestsTab);
        var second = await administrator.GetStringAsync($"{RequestsTab}&requestsPage=2");
        var found = await administrator.GetStringAsync($"{RequestsTab}&q=wanted%2007");
        var known = await administrator.GetStringAsync($"{RequestsTab}&q=known%20player");
        var none = await administrator.GetStringAsync($"{RequestsTab}&q=nobody");
        var rows = await factory.RunAsync(services => services.GetRequiredService<INameRequestService>().PageAsync(PlayerSearch.Of(null), 2, 20));

        Assert.Contains("href=\"/admin/forced-names?tab=requests&amp;requestsPage=2\"", first);
        Assert.Contains("<strong>Wanted 23</strong>", first);
        Assert.DoesNotContain("<strong>Wanted 24</strong>", first);
        Assert.Contains("<strong>Wanted 24</strong>", second);
        Assert.AreEqual(last, rows.Items[^1].Id);
        Assert.Contains("<strong>Wanted 07</strong>", found);
        Assert.DoesNotContain("<strong>Wanted 08</strong>", found);
        Assert.Contains("<strong>Wanted 03</strong>", known);
        Assert.DoesNotContain("<strong>Wanted 04</strong>", known);
        Assert.Contains("No name request matches the search.", none);
        Assert.AreEqual("/admin/forced-names?q=Ellis&tab=requests&requestsPage=2", ForcedNameUrls.Requests(" Ellis ", 2));
    }

    [TestMethod]
    public async Task ThePlayerPageLinksToTheNameOnlyForItsOwner()
    {
        using var factory = await FactoryAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var other = factory.Client(Other);

        await factory.RunAsync(services => services.GetRequiredService<IForcedNameService>().SaveAsync(HubWebFactory.Player, "Known", null));

        Assert.Contains(">Change name</a>", await player.GetStringAsync($"/player/{HubWebFactory.Player}"));
        Assert.DoesNotContain(">Change name</a>", await other.GetStringAsync($"/player/{HubWebFactory.Player}"));
    }

    private static async Task<HubWebFactory> FactoryAsync()
    {
        var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        return factory;
    }

    private static Task<HttpResponseMessage> AskAsync(HttpClient client, string name)
    {
        return HubWebFactory.PostFormAsync(client, Page, Page, new Dictionary<string, string> { ["name"] = name });
    }

    private static Task<NameRequest> SingleAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().NameRequests.AsNoTracking().SingleAsync());
    }

    private static Task<int> CountAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().NameRequests.CountAsync());
    }

    private static Task<string?> ForcedAsync(HubWebFactory factory, long communityId)
    {
        return factory.RunAsync(services => Task.FromResult(services.GetRequiredService<IForcedNameStore>().Find(communityId)));
    }

    private static async Task<List<string>> TextsAsync(HubWebFactory factory, long communityId, bool administrator)
    {
        var latest = await factory.RunAsync(services => services.GetRequiredService<INotificationService>().LatestAsync(communityId, administrator, 50));

        return latest.Select(item => item.Text).ToList();
    }
}
