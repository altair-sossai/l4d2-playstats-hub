using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public class AbandonsAdminModel
{
    public required Page<Abandon> Abandons { get; init; }
    public required AbandonSettings Settings { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public required string ReturnUrl { get; init; }
    public string? Search { get; init; }
}
