using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries;

public class CampaignQuery(ICampaignService campaignService, ICampaignImages campaignImages) : ICampaignQuery
{
    public async Task<IReadOnlyList<CampaignResult>> ListAsync(CancellationToken cancellationToken = default)
    {
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);

        return [.. catalog.Campaigns.Select(campaign => new CampaignResult { Name = campaign.Name, Maps = campaign.Maps, ImageUrl = campaignImages.Url(campaign.Name) })];
    }
}
