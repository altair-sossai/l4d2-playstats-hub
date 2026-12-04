using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Administrators;

[TestClass]
public class AdministratorTests
{
    private const long Owner = 76561198000000100;
    private const long Alice = 76561198000000001;
    private const long Bob = 76561198000000002;
    private static readonly AdministratorActor Actor = new(Owner, "Owner");

    [TestMethod]
    public async Task AnAdministratorOfTheGameServersIsNotAnAdministratorOfTheSite()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);

        var result = await SaveAsync(hub, new AdministratorChange(Alice, " Alice ", false, "kdcbj", 50));
        var alice = await FindAsync(hub, Alice);

        Assert.AreEqual(AdministratorSaveResult.Saved, result);
        Assert.IsFalse(await IsSiteAdministratorAsync(hub, Alice));
        Assert.IsTrue(await IsSiteAdministratorAsync(hub, Owner));
        Assert.AreEqual("Alice", alice.Name);
        Assert.AreEqual("bcdjk", alice.ServerFlags);
        Assert.AreEqual(50, alice.ServerImmunity);
        Assert.AreEqual(Owner, alice.UpdatedByCommunityId);
        Assert.AreEqual("Owner", alice.UpdatedByName);
        Assert.AreEqual(hub.Clock.UtcNow, alice.UpdatedAtUtc);
    }

    [TestMethod]
    public async Task OnlyAdministratorsOfTheGameServersAreGivenToTheServers()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);
        await SaveAsync(hub, new AdministratorChange(Alice, null, true, "z", 99));
        await SaveAsync(hub, new AdministratorChange(Bob, null, false, "c", 0));

        var servers = await hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().ServerAdministratorsAsync());
        var site = await PageAsync(hub, AdministratorListFilter.Site);
        var all = await PageAsync(hub, AdministratorListFilter.All);

        CollectionAssert.AreEqual(new[] { Alice, Bob }, servers.Select(administrator => administrator.CommunityId).ToArray());
        Assert.AreEqual(2, site.Total);
        Assert.AreEqual(3, all.Total);
    }

    [TestMethod]
    public async Task AChangeWithoutAnyAccessOrWithoutFlagsIsRefused()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);

        Assert.AreEqual(AdministratorSaveResult.NoAccess, await SaveAsync(hub, new AdministratorChange(Alice, null, false, null, 0)));
        Assert.AreEqual(AdministratorSaveResult.InvalidFlags, await SaveAsync(hub, new AdministratorChange(Alice, null, false, "xy", 0)));
        Assert.AreEqual(AdministratorSaveResult.InvalidFlags, await SaveAsync(hub, new AdministratorChange(Alice, null, false, "z", 101)));
        Assert.AreEqual(AdministratorSaveResult.InvalidPlayer, await SaveAsync(hub, new AdministratorChange(12, null, true, null, 0)));
        Assert.AreEqual(1, (await PageAsync(hub, AdministratorListFilter.All)).Total);
    }

    [TestMethod]
    public async Task TheLastAdministratorOfTheSiteKeepsTheAccessToTheSite()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);
        await SaveAsync(hub, new AdministratorChange(Alice, null, false, "z", 0));

        var dropped = await SaveAsync(hub, new AdministratorChange(Owner, null, false, "z", 0));
        var removed = await RemoveAsync(hub, Owner);
        var serverOnly = await RemoveAsync(hub, Alice);

        Assert.AreEqual(AdministratorSaveResult.LastSiteAdministrator, dropped);
        Assert.IsFalse(removed);
        Assert.IsTrue(serverOnly);
        Assert.IsTrue(await IsSiteAdministratorAsync(hub, Owner));
    }

    [TestMethod]
    public async Task AnAdministratorOfTheSiteCanLeaveTheSiteWhenAnotherOneStays()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);
        await AddSiteAsync(hub, Alice);

        var result = await SaveAsync(hub, new AdministratorChange(Alice, null, false, "z", 0));

        Assert.AreEqual(AdministratorSaveResult.Saved, result);
        Assert.IsFalse(await IsSiteAdministratorAsync(hub, Alice));
        Assert.AreEqual("z", (await FindAsync(hub, Alice)).ServerFlags);
    }

    [TestMethod]
    public async Task TheImportAddsAndUpdatesTheGameServersWithoutTouchingTheSite()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);
        await SaveAsync(hub, new AdministratorChange(Bob, "Bob", false, "z", 90));

        var text = $"// Owner\n\"{Owner}\" \"99:z\"\n\n// Alice\n\"{Alice}\" \"50:cdj\"\n\n// Robert\n\"{Bob}\" \"90:z\"\n\"STEAM_0:0:1\" \"@Full Admins\"";
        var import = await hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().ImportAsync(text, Actor));
        var again = await hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().ImportAsync(text, Actor));
        var owner = await FindAsync(hub, Owner);
        var alice = await FindAsync(hub, Alice);
        var bob = await FindAsync(hub, Bob);

        Assert.AreEqual(new AdministratorImport(1, 1, 1, import.Invalid), import);
        Assert.HasCount(1, import.Invalid);
        Assert.AreEqual(0, again.Added + again.Updated);
        Assert.AreEqual(3, again.Unchanged);
        Assert.IsTrue(owner.SiteAccess);
        Assert.AreEqual("z", owner.ServerFlags);
        Assert.AreEqual(99, owner.ServerImmunity);
        Assert.IsFalse(alice.SiteAccess);
        Assert.AreEqual("Alice", alice.Name);
        Assert.AreEqual("cdj", alice.ServerFlags);
        Assert.AreEqual("Bob", bob.Name);
    }

    [TestMethod]
    public async Task AdministratorsAreToldWhenTheyGetOrLoseTheGameServers()
    {
        using var hub = new TestHub();

        await AddSiteAsync(hub, Owner);
        await SaveAsync(hub, new AdministratorChange(Alice, null, false, "z", 0));
        await SaveAsync(hub, new AdministratorChange(Alice, null, true, null, 0));

        var texts = await TextsAsync(hub, Alice);

        CollectionAssert.AreEquivalent(new[] { "You are an administrator of the game servers now.", "You are an administrator of the site now.", "You are no longer an administrator of the game servers." }, texts);
    }

    private static Task AddSiteAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().AddAsync(communityId, null));
    }

    private static Task<AdministratorSaveResult> SaveAsync(TestHub hub, AdministratorChange change)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().SaveAsync(change, Actor));
    }

    private static Task<bool> RemoveAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().RemoveAsync(communityId));
    }

    private static Task<bool> IsSiteAdministratorAsync(TestHub hub, long communityId)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().IsAdministratorAsync(communityId));
    }

    private static Task<Page<Administrator>> PageAsync(TestHub hub, AdministratorListFilter filter)
    {
        return hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().PageAsync(filter, 1, 20));
    }

    private static async Task<Administrator> FindAsync(TestHub hub, long communityId)
    {
        var administrators = await hub.RunAsync(services => services.GetRequiredService<IAdministratorService>().ListAsync());

        return administrators.Single(administrator => administrator.CommunityId == communityId);
    }

    private static async Task<List<string>> TextsAsync(TestHub hub, long communityId)
    {
        var items = await hub.RunAsync(services => services.GetRequiredService<INotificationService>().LatestAsync(communityId, false, 10));

        return [.. items.Select(item => item.Text)];
    }
}
