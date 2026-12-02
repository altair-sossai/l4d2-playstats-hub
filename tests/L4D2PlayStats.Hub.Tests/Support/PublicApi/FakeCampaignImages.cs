using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public class FakeCampaignImages : ICampaignImages
{
    public string Url(string? campaign)
    {
        return $"/pictures/{campaign}";
    }
}
