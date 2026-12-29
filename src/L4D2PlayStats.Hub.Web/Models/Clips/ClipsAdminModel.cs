using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipsAdminModel
{
    public Page<Clip> Clips { get; init; } = null!;
    public ClipSettings Settings { get; init; } = null!;
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
    public string? Search { get; init; }
    public string ReturnUrl { get; init; } = null!;
}
