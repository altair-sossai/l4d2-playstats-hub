using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class GameServerAddressPageTests
{
    private const string NotAnAddress = "javascript:alert(1)";

    [TestMethod]
    public async Task TheServerPageRefusesAnAddressThatIsNotOneAndSavesNothing()
    {
        using var factory = new HubWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        var serverPage = $"/admin/servers/{credentials.Server.Id}";

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form("Test Server", "play.example.com:27015", "server.example.com"));

        var refusedAddress = await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form("Renamed", NotAnAddress, "server.example.com"));
        var page = await administrator.GetStringAsync(refusedAddress.Headers.Location!.OriginalString);

        await HubWebFactory.PostFormAsync(administrator, serverPage, serverPage, Form("Renamed", "play.example.com:27015", NotAnAddress));

        var server = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().FindAsync(credentials.Server.Id));

        Assert.Contains(WebConsts.ServerAddressInvalidMessage, page);
        Assert.AreEqual("Test Server", server!.Name);
        Assert.AreEqual("play.example.com:27015", server.Address);
        Assert.AreEqual("server.example.com", server.AlternativeAddress);
    }

    [TestMethod]
    public async Task AServerIsNotAddedWithAnAddressThatIsNotOne()
    {
        using var factory = new HubWebFactory();

        await factory.RunAsync(services => services.GetRequiredService<IAdministratorService>().AddAsync(HubWebFactory.Administrator, "Admin"));

        using var administrator = factory.Client(HubWebFactory.Administrator);

        await HubWebFactory.PostFormAsync(administrator, "/setup?step=server", "/setup/server", new Dictionary<string, string> { ["Name"] = "Wizard Server", ["Address"] = NotAnAddress });

        var afterTheWizard = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().ListAsync());

        await factory.CompleteSetupAsync();
        await HubWebFactory.PostFormAsync(administrator, "/admin/servers", "/admin/servers", Form("My Server", NotAnAddress, ""));

        var afterTheAdministration = await factory.RunAsync(services => services.GetRequiredService<IGameServerService>().ListAsync());

        Assert.IsEmpty(afterTheWizard);
        Assert.IsEmpty(afterTheAdministration);
    }

    private static Dictionary<string, string> Form(string name, string address, string alternativeAddress)
    {
        return new Dictionary<string, string>
        {
            ["Name"] = name,
            ["Address"] = address,
            ["AlternativeAddress"] = alternativeAddress,
            ["Enabled"] = "true"
        };
    }
}
