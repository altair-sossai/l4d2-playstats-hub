using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

public class ClipCommand
{
    public long CommunityId { get; init; }
    public string? Name { get; init; }
    public LiveTeam Team { get; init; }
    public string? Description { get; init; }
}
