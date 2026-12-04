using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Administrators;

[TestClass]
public class AdministratorsPagesTests
{
    private const long Alice = 76561198000000001;
    private const long Bob = 76561198000000002;

    [TestMethod]
    public async Task AnAdministratorOfTheGameServersCannotOpenTheAdministration()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await SaveAsync(factory, new AdministratorChange(Alice, "Alice", false, "z", 99));

        using var alice = factory.Client(Alice);

        Assert.AreEqual(HttpStatusCode.Forbidden, (await alice.GetAsync("/admin")).StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, (await alice.GetAsync("/admin/administrators")).StatusCode);
    }

    [TestMethod]
    public async Task ThePageShowsTheAccessOfEachAdministratorAndFiltersIt()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();
        await SaveAsync(factory, new AdministratorChange(Alice, "Alice", false, "cdj", 50));
        await SaveAsync(factory, new AdministratorChange(Bob, "Bob", true, "z", 99));

        using var client = factory.Client(HubWebFactory.Administrator);

        var all = WebUtility.HtmlDecode(await client.GetStringAsync("/admin/administrators"));
        var servers = WebUtility.HtmlDecode(await client.GetStringAsync("/admin/administrators?access=servers"));
        var site = WebUtility.HtmlDecode(await client.GetStringAsync("/admin/administrators?access=site"));

        Assert.Contains($"data-admin-edit=\"{Alice}\" data-admin-name=\"Alice\" data-admin-site=\"false\" data-admin-flags=\"cdj\" data-admin-immunity=\"50\"", all);
        Assert.Contains("<code title=\"Kick, Ban, Chat\">cdj</code>", all);
        Assert.Contains("label label-danger\">Root", all);
        Assert.Contains("!forcestart, !forcepause, !forceunpause, !swapto", all);
        Assert.Contains("Every command", all);
        Assert.Contains("<code>!crash</code>", all);
        Assert.Contains($"id=\"administrator-details-{Bob}\"", all);
        Assert.Contains("The Game server administrators module is off", all);
        Assert.Contains("id=\"admin-import-modal\"", all);
        Assert.Contains($"data-admin-edit=\"{Alice}\"", servers);
        Assert.DoesNotContain($"data-admin-edit=\"{HubWebFactory.Administrator}\"", servers);
        Assert.DoesNotContain($"data-admin-edit=\"{Alice}\"", site);
        Assert.Contains($"data-admin-edit=\"{HubWebFactory.Administrator}\"", site);
    }

    [TestMethod]
    public async Task AnAdministratorCannotTakeTheirOwnAccessToTheSiteAway()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        using var client = factory.Client(HubWebFactory.Administrator);

        var response = await HubWebFactory.PostFormAsync(client, "/admin/administrators", "/admin/administrators", new Dictionary<string, string> { ["communityId"] = HubWebFactory.Administrator.ToString(), ["siteAccess"] = "false", ["serverAccess"] = "true", ["flags"] = "z", ["immunity"] = "0" });
        var page = WebUtility.HtmlDecode(await client.GetStringAsync(response.Headers.Location!.OriginalString));

        Assert.Contains("You cannot take your own access to the site away.", page);
        Assert.IsTrue(await factory.RunAsync(services => services.GetRequiredService<IAdministratorService>().IsAdministratorAsync(HubWebFactory.Administrator)));
    }

    [TestMethod]
    public async Task TheImportOfAdminsSimpleTellsWhatHappenedAndShowsTheGameServers()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        using var client = factory.Client(HubWebFactory.Administrator);

        var response = await HubWebFactory.PostFormAsync(client, "/admin/administrators", "/admin/administrators/import", new Dictionary<string, string> { ["text"] = $"// Alice\n\"{Alice}\" \"99:z\"\n\"!127.0.0.1\" \"z\"" });
        var page = WebUtility.HtmlDecode(await client.GetStringAsync(response.Headers.Location!.OriginalString));

        Assert.AreEqual("/admin/administrators?access=servers", response.Headers.Location!.OriginalString);
        Assert.Contains("Import finished: 1 added, 0 updated, 0 already the same, 1 lines left out.", page);
        Assert.Contains("<code>\"!127.0.0.1\" \"z\"</code>", page);
        Assert.Contains($"data-admin-edit=\"{Alice}\" data-admin-name=\"Alice\"", page);
    }

    private static Task SaveAsync(HubWebFactory factory, AdministratorChange change)
    {
        return factory.RunAsync(services => services.GetRequiredService<IAdministratorService>().SaveAsync(change, new AdministratorActor(HubWebFactory.Administrator, "Admin")));
    }
}
