using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class BanQueryTests
{
    private const long Cheater = 76561198000000011;
    private const long Griefer = 76561198000000012;
    private const long Voted = 76561198000000013;
    private const long Chatter = 76561198000000014;

    [TestMethod]
    public async Task TheListHasTheActiveBansFromTheServersNewestFirst()
    {
        using var hub = await CreateAsync(banRequests: false);

        var page = await ActiveAsync(hub, null);
        var cheater = page.Items.Single(ban => ban.Player.CommunityId == Cheater.ToString());
        var voted = page.Items.Single(ban => ban.Player.CommunityId == Voted.ToString());
        var griefer = page.Items.Single(ban => ban.Player.CommunityId == Griefer.ToString());

        Assert.AreEqual(3, page.Total);
        CollectionAssert.AreEqual(new[] { Voted.ToString(), Griefer.ToString(), Cheater.ToString() }, page.Items.Select(ban => ban.Player.CommunityId).ToList());
        Assert.AreEqual("Cheating", cheater.Reason);
        Assert.AreEqual("The Real Cheater", cheater.Player.Name);
        Assert.AreEqual(BanOrigin.Administrator, cheater.Origin);
        Assert.IsTrue(cheater.IsPermanent);
        Assert.IsNull(cheater.EndsAt);
        Assert.IsNull(cheater.BanRequestId);
        Assert.AreEqual(BanOrigin.Vote, voted.Origin);
        Assert.IsFalse(voted.IsPermanent);
        Assert.AreEqual(hub.Clock.UtcNow.AddMinutes(60), voted.EndsAt);
        Assert.IsNull(griefer.Reason);
        Assert.AreEqual("Griefer", griefer.Player.Name);
    }

    [TestMethod]
    public async Task TheSearchAndThePagesNarrowTheList()
    {
        using var hub = await CreateAsync(banRequests: true);

        var byReason = await ActiveAsync(hub, "cheat");
        var byId = await ActiveAsync(hub, Griefer.ToString());
        var second = await hub.RunAsync(services => services.GetRequiredService<IBanQuery>().ActiveAsync(null, 2, 2));

        Assert.AreEqual(Cheater.ToString(), byReason.Items.Single().Player.CommunityId);
        Assert.AreEqual(7, byReason.Items.Single().BanRequestId);
        Assert.AreEqual(Griefer.ToString(), byId.Items.Single().Player.CommunityId);
        Assert.AreEqual(Cheater.ToString(), second.Items.Single().Player.CommunityId);
        Assert.AreEqual(2, second.TotalPages);
    }

    private static Task<Page<BanResult>> ActiveAsync(TestHub hub, string? search)
    {
        return hub.RunAsync(services => services.GetRequiredService<IBanQuery>().ActiveAsync(search, 1, 25));
    }

    private static async Task<TestHub> CreateAsync(bool banRequests)
    {
        var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Bans = true, BanRequests = banRequests }));
        await hub.RunAsync(async services =>
        {
            var bans = services.GetRequiredService<IBanService>();

            await bans.AddAsync(new BanRequest(Cheater, "Cheater", null, "Cheating") { ReportId = 7 }, new BanActor(HubWebFactory.Administrator, "Admin"));
            hub.Clock.Advance(TimeSpan.FromMinutes(1));
            await bans.AddAsync(new BanRequest(Griefer, "Griefer", null, null), new BanActor(HubWebFactory.Administrator, "Admin"));
            await bans.AddAsync(new BanRequest(Chatter, "Chatter", null, "Spam") { Scopes = BanScopes.SiteChat }, new BanActor(HubWebFactory.Administrator, "Admin"));
            hub.Clock.Advance(TimeSpan.FromMinutes(1));
            await bans.CaptureAsync(new GameBanCommand { Player = Voted.ToString(), Name = "Voted", Minutes = 60, Command = "sm_voteban" }, "Server");
        });

        await hub.RunAsync(services =>
        {
            services.GetRequiredService<IDisplayNameStore>().Set(Cheater, "The Real Cheater");

            return Task.CompletedTask;
        });

        return hub;
    }
}
