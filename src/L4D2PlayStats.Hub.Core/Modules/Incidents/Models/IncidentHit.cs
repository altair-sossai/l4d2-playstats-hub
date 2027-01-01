namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

/// <summary>A hit of the player on a teammate. The seconds count from the moment of the incident, negative before it.</summary>
public class IncidentHit
{
    public double Seconds { get; init; }
    public string? CommunityId { get; init; }
    public string? Name { get; init; }
    public string? Weapon { get; init; }
    public int Damage { get; init; }
    public int Health { get; init; }
    public bool Down { get; init; }
    public int Distance { get; init; }
}
