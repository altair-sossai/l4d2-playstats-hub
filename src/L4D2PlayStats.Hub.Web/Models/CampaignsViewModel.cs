using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Campaigns;

namespace L4D2PlayStats.Hub.Web.Models;

public class CampaignsViewModel
{
    public Page<Campaign> Campaigns { get; init; } = null!;
    public string ReturnUrl { get; init; } = AppConsts.AdminCampaignsUrl;
}
