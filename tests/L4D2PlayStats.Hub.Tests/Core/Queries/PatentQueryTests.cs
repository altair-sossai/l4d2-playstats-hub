using L4D2PlayStats.Hub.Core.Modules.Patents.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class PatentQueryTests
{
    [TestMethod]
    public async Task TheScaleHasEveryPatentAndTheRulesOfTheSite()
    {
        using var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new RankingSettings { Win = 100, Loss = -90, Mvp = 9, MvpCommon = 7, TankWipe = 0, RageQuit = -200 }));

        var scale = await hub.RunAsync(services => services.GetRequiredService<IPatentQuery>().ScaleAsync());

        Assert.HasCount(15, scale.Patents);
        CollectionAssert.AreEqual(Enumerable.Range(1, 15).ToList(), scale.Patents.Select(patent => patent.Level).ToList());
        Assert.AreEqual(0, scale.Patents[0].Experience);
        Assert.AreEqual("Global", scale.Patents[^1].Name);
        Assert.AreEqual("Level 15 - Global", scale.Patents[^1].FullName);
        Assert.AreEqual("/imgs/patents/15.png", scale.Patents[^1].ImageUrl);
        Assert.AreEqual(100, scale.Rules.Win);
        Assert.AreEqual(-90, scale.Rules.Loss);
        Assert.AreEqual(9, scale.Rules.MvpSiDamage);
        Assert.AreEqual(7, scale.Rules.MvpCommon);
        Assert.AreEqual(0, scale.Rules.TankWipe);
        Assert.AreEqual(-200, scale.Rules.RageQuit);
        Assert.AreEqual(new SeasonSettings().LengthInMonths, scale.SeasonLengthInMonths);
    }
}
