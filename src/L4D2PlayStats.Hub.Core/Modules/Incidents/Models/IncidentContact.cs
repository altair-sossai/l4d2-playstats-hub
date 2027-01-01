using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

/// <summary>Something that acted on the player before the incident.</summary>
public class IncidentContact
{
    public double Seconds { get; init; }
    public IncidentAction Action { get; init; }
    public string? What { get; init; }
    public string? Name { get; init; }
    public int Damage { get; init; }
    public bool Teammate { get; init; }
}
