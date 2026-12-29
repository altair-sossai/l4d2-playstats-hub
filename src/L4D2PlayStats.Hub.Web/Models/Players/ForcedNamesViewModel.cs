using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class ForcedNamesViewModel
{
    public required Page<ForcedNameEntry> Names { get; init; }
    public required Page<NameRequest> Requests { get; init; }
    public int PendingRequests { get; init; }
    public string? Search { get; init; }
    public string ReturnUrl { get; init; } = AppConsts.ForcedNamesUrl;
    public string RequestsReturnUrl { get; init; } = AppConsts.ForcedNamesUrl;
}
