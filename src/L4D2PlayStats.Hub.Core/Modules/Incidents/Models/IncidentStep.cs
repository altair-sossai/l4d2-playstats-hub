namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

/// <summary>Where the player was in one of the seconds before the incident.</summary>
public class IncidentStep
{
    public double Seconds { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
    public int Z { get; init; }
    public int Health { get; init; }
    public bool OnGround { get; init; }
}
