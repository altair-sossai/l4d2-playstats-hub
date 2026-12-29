using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;

namespace L4D2PlayStats.Hub.Web.Models.Bans;

public class BansAdminModel
{
    public required Page<Ban> Active { get; init; }
    public required Page<Ban> Ended { get; init; }
    public required Page<BanAlertEntry> Alerts { get; init; }
    public required int ActiveCount { get; init; }
    public required string Tab { get; init; }
    public required string ReturnUrl { get; init; }
    public required string AlertsReturnUrl { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public required BanScopes Available { get; init; }
    public required BanScopes Scope { get; init; }
    public string? Search { get; init; }
}
