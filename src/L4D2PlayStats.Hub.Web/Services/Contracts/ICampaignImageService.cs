using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface ICampaignImageService : ICampaignImages
{
    string NoImage { get; }
}
