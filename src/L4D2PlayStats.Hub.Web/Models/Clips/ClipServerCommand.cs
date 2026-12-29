using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipServerCommand
{
    public string? CommunityId { get; init; }
    public string? Name { get; init; }
    public LiveTeam Team { get; init; }
    public string? Description { get; init; }
}
