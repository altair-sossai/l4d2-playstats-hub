using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Clips;

public class ClipPlayer
{
    public int Id { get; set; }
    public int ClipId { get; set; }
    public long CommunityId { get; set; }
    public string? Name { get; set; }
    public LiveTeam Team { get; set; }
}
