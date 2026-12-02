using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Skins;
using static L4D2PlayStats.Hub.Tests.Support.PublicApi.PublicApiSamples;

namespace L4D2PlayStats.Hub.Tests.Web.PublicApi;

[TestClass]
public class PublicApiCatalogTests
{
    [TestMethod]
    public async Task TheSkinShopHasTheCatalogAndTheSeasonButNoWallet()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();
        using var signedIn = factory.Client(HubWebFactory.Player);

        await factory.StartSkinShopAsync();

        var catalog = await JsonAsync(client, "/api/v1/skins");
        var mine = await JsonAsync(signedIn, "/api/v1/skins");
        var portuguese = await JsonAsync(client, "/api/v1/skins?culture=pt-BR");
        var skins = catalog.GetProperty("skins");
        var magnum = skins.EnumerateArray().Single(skin => skin.GetProperty("id").GetString() == SkinSamples.GoldMagnum);

        CollectionAssert.AreEqual(Sorted("season", "skins"), Keys(catalog));
        CollectionAssert.AreEqual(Sorted("endsAt", "lastDay", "daysLeft", "lengthInMonths", "refundsAtSeasonEnd"), Keys(catalog.GetProperty("season")));
        Assert.AreEqual(SkinSamples.Count, skins.GetArrayLength());
        Assert.AreEqual(SkinSamples.GalaxyPump, skins[0].GetProperty("id").GetString());
        CollectionAssert.AreEqual(Sorted("id", "title", "description", "originalTitle", "originalDescription", "weapon", "weaponName", "rarity", "price", "imageUrl", "screenshots", "workshopUrl", "authorName", "authorProfileUrl"), Keys(magnum));
        Assert.AreEqual("Golden Magnum", magnum.GetProperty("title").GetString());
        Assert.AreEqual("Legendary", magnum.GetProperty("rarity").GetString());
        Assert.AreEqual("Magnum Dourada", portuguese.GetProperty("skins").EnumerateArray().Single(skin => skin.GetProperty("id").GetString() == SkinSamples.GoldMagnum).GetProperty("title").GetString());
        Assert.AreEqual(catalog.ToString(), mine.ToString());
        Assert.DoesNotContain("balance", mine.ToString());
    }

    [TestMethod]
    public async Task TheSkinsAreNotFoundWhileTheShopIsOffAndTheCultureIsChecked()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.StartSkinShopAsync();

        var culture = await ProblemAsync(client, "/api/v1/skins?culture=fr", HttpStatusCode.BadRequest);

        await factory.SaveAsync(new ModuleSettings { SkinShop = false });

        Assert.IsTrue(culture.GetProperty("errors").TryGetProperty("culture", out _));
        await ProblemAsync(client, "/api/v1/skins", HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task TheCampaignsComeWithTheirMapsAndPictures()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var campaigns = await JsonAsync(client, "/api/v1/campaigns");
        var carnival = campaigns.EnumerateArray().Single(campaign => campaign.GetProperty("name").GetString() == "Dark Carnival");

        CollectionAssert.AreEqual(Sorted("name", "maps", "imageUrl"), Keys(carnival));
        Assert.AreEqual("c2m1_highway", carnival.GetProperty("maps")[0].GetString());
        Assert.AreEqual("/imgs/campaigns/dark-carnival.jpg", carnival.GetProperty("imageUrl").GetString());
    }

    [TestMethod]
    public async Task TheCommandsFollowTheModulesAndTheLanguage()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        await factory.CompleteSetupAsync();

        var english = await JsonAsync(client, "/api/v1/commands");
        var spanish = await JsonAsync(client, "/api/v1/commands?culture=es");

        await factory.SaveAsync(new ModuleSettings { AntiCheat = true });

        var withAntiCheat = await JsonAsync(client, "/api/v1/commands");
        var queue = english.EnumerateArray().Single(section => section.GetProperty("id").GetString() == "queue");
        var admin = english.EnumerateArray().Single(section => section.GetProperty("id").GetString() == "admin");
        var command = queue.GetProperty("commands")[0];

        CollectionAssert.AreEqual(Sorted("id", "title", "intro", "admin", "commands"), Keys(queue));
        Assert.AreEqual("Queue and slots", queue.GetProperty("title").GetString());
        Assert.AreEqual("Cola y plazas", spanish.EnumerateArray().Single(section => section.GetProperty("id").GetString() == "queue").GetProperty("title").GetString());
        Assert.IsFalse(queue.GetProperty("admin").GetBoolean());
        Assert.IsTrue(admin.GetProperty("admin").GetBoolean());
        Assert.IsTrue(admin.GetProperty("commands")[0].GetProperty("admin").GetBoolean());
        Assert.AreEqual("queue-list", command.GetProperty("id").GetString());
        CollectionAssert.Contains(command.GetProperty("names").EnumerateArray().Select(name => name.GetString()).ToList(), "!queue");
        Assert.IsFalse(english.EnumerateArray().Any(section => section.GetProperty("id").GetString() == "anticheat"));
        Assert.IsTrue(withAntiCheat.EnumerateArray().Any(section => section.GetProperty("id").GetString() == "anticheat"));
        await ProblemAsync(client, "/api/v1/commands?culture=pt", HttpStatusCode.BadRequest);
    }
}
