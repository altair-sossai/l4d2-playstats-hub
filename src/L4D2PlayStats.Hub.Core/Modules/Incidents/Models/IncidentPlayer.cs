using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

public class IncidentPlayer
{
    public string? CommunityId { get; init; }
    public string? Name { get; init; }
    public LiveTeam Team { get; init; }
    public string? Infected { get; init; }
    public IncidentPlayerState State { get; init; }
    public int Health { get; init; }
    public int Distance { get; init; }
}
