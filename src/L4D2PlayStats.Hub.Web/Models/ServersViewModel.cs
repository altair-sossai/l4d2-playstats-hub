using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Web.Models;

public class ServersViewModel
{
    public Page<ServerStatusViewModel> Servers { get; init; } = null!;
    public string ReturnUrl { get; init; } = AppConsts.AdminServersUrl;
}
