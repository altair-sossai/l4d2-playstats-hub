using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Enums;
using L4D2PlayStats.Hub.Core.Modules.Skins.Queries;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Settings;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.PublicApi;
using L4D2PlayStats.Hub.Tests.Support.Skins;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class SkinQueryTests
{
    [TestMethod]
    public async Task TheCatalogHasTheSkinsOnSaleInTheOrderOfTheShop()
    {
        using var hub = new TestHub();

        await hub.EnableSkinShopAsync();
        await hub.ImportSkinsAsync();
        await hub.ImportSkinsAsync(SkinSamples.Catalog(skins => skins.Remove(SkinSamples.Find(skins, SkinSamples.DesertSmg))));
        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new SkinShopSettings { AssetsUrl = "https://assets.example.test" }));

        var catalog = await hub.RunAsync(services => Query(services).CatalogAsync(CultureInfo.GetCultureInfo("en-US")));
        var magnum = catalog.Skins.Single(skin => skin.Id == SkinSamples.GoldMagnum);
        var katana = catalog.Skins.Single(skin => skin.Id == FakeSkinThumbnails.WithoutPicture);

        CollectionAssert.AreEqual(new[] { SkinSamples.GalaxyPump, SkinSamples.GoldMagnum, SkinSamples.DragonKatana, SkinSamples.NeonSmg }, catalog.Skins.Select(skin => skin.Id).ToList());
        Assert.AreEqual("Golden Magnum", magnum.Title);
        Assert.AreEqual("A Magnum plated in gold.", magnum.Description);
        Assert.AreEqual("Gold Desert Eagle", magnum.OriginalTitle);
        Assert.AreEqual(SkinSamples.Magnum, magnum.Weapon);
        Assert.AreEqual("Magnum", magnum.WeaponName);
        Assert.AreEqual(SkinRarity.Legendary, magnum.Rarity);
        Assert.AreEqual(3, magnum.Price);
        Assert.AreEqual("/thumbnails/gold-magnum.jpg", magnum.ImageUrl);
        Assert.HasCount(6, magnum.Screenshots);
        Assert.AreEqual("https://assets.example.test/skin-shots/gold-magnum/1.webp?v=2", magnum.Screenshots[0]);
        Assert.AreEqual("https://steamcommunity.com/sharedfiles/filedetails/?id=1000000003", magnum.WorkshopUrl);
        Assert.AreEqual("Another Author", magnum.AuthorName);
        Assert.AreEqual("https://steamcommunity.com/profiles/76561198000000002", magnum.AuthorProfileUrl);
        Assert.IsNull(katana.ImageUrl);
        Assert.IsEmpty(katana.Screenshots);
    }

    [TestMethod]
    public async Task TheTextsComeInTheLanguageAskedFor()
    {
        using var hub = new TestHub();

        await hub.EnableSkinShopAsync();
        await hub.ImportSkinsAsync();

        var portuguese = await hub.RunAsync(services => Query(services).CatalogAsync(CultureInfo.GetCultureInfo("pt-BR")));
        var spanish = await hub.RunAsync(services => Query(services).CatalogAsync(CultureInfo.GetCultureInfo("es-ES")));

        Assert.AreEqual("Magnum Dourada", portuguese.Skins.Single(skin => skin.Id == SkinSamples.GoldMagnum).Title);
        Assert.AreEqual("Magnum Dorada", spanish.Skins.Single(skin => skin.Id == SkinSamples.GoldMagnum).Title);
    }

    [TestMethod]
    public async Task TheSeasonSaysWhenTheSkinsAreRefunded()
    {
        using var hub = new TestHub();

        var season = await hub.RunAsync(services => services.GetRequiredService<ISeasonService>().GetCurrentAsync());
        var result = await hub.RunAsync(services => Query(services).SeasonAsync());

        Assert.AreEqual(DateOnly.FromDateTime(season.EndsAt.AddDays(-1)), result.LastDay);
        Assert.IsTrue(result.RefundsAtSeasonEnd);
        Assert.IsGreaterThan(0, result.LengthInMonths);
        Assert.IsGreaterThanOrEqualTo(0, result.DaysLeft);
        Assert.AreEqual(DateTimeKind.Utc, result.EndsAt.Kind);
    }

    private static SkinQuery Query(IServiceProvider services)
    {
        return new SkinQuery(services.GetRequiredService<ISkinService>(), services.GetRequiredService<ISeasonService>(), services.GetRequiredService<ISettingsService>(), services.GetRequiredService<ISiteClock>(), new FakeSkinThumbnails());
    }
}
