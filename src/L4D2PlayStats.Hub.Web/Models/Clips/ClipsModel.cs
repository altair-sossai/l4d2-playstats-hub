using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipsModel
{
    public Page<Clip> Clips { get; init; } = null!;
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
    public string? Search { get; init; }
}
