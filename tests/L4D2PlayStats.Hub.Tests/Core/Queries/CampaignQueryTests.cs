using L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.PublicApi;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Core.Queries;

[TestClass]
public class CampaignQueryTests
{
    [TestMethod]
    public async Task EveryCampaignComesWithItsMapsInOrderAndItsPicture()
    {
        using var hub = new TestHub();

        var campaigns = await hub.RunAsync(services => new CampaignQuery(services.GetRequiredService<ICampaignService>(), new FakeCampaignImages()).ListAsync());
        var carnival = campaigns.Single(campaign => campaign.Name == "Dark Carnival");

        Assert.IsGreaterThan(10, campaigns.Count);
        CollectionAssert.AreEqual(new[] { "c2m1_highway", "c2m2_fairgrounds", "c2m3_coaster", "c2m4_barns", "c2m5_concert" }, carnival.Maps.ToList());
        Assert.AreEqual("/pictures/Dark Carnival", carnival.ImageUrl);
    }
}
