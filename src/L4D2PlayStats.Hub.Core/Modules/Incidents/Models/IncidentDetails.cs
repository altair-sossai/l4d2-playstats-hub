using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

/// <summary>Everything the game server saw around an incident.</summary>
public class IncidentDetails
{
    public int SecondsOfRound { get; init; }
    public bool SecondHalf { get; init; }
    public int Progress { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
    public int Z { get; init; }
    public int Health { get; init; }
    public int TemporaryHealth { get; init; }
    public bool Down { get; init; }
    public IncidentCause Cause { get; init; }
    public string? Source { get; init; }
    public int Damage { get; init; }
    public int BlockedHits { get; init; }
    public bool Jumped { get; init; }
    public double SecondsInTheAir { get; init; }
    public int FallHeight { get; init; }
    public IReadOnlyList<IncidentHit> Hits { get; init; } = [];
    public IReadOnlyList<IncidentContact> Contacts { get; init; } = [];
    public IReadOnlyList<IncidentStep> Path { get; init; } = [];
    public IReadOnlyList<IncidentPlayer> Players { get; init; } = [];
    public IReadOnlyList<IncidentChatLine> Chat { get; init; } = [];

    public int TeammatesStanding()
    {
        return Players.Count(player => player is { Team: LiveTeam.Survivor, State: IncidentPlayerState.Standing });
    }

    /// <summary>
    ///     The last thing that could have pushed or hurried the player. A scratch of a common infected moves nobody, so it is left out.
    /// </summary>
    public IncidentContact? LastPush()
    {
        return Contacts
            .Where(contact => !contact.Teammate && contact.Seconds >= -AppConsts.IncidentSecondsAlone)
            .Where(contact => contact.Action != IncidentAction.Hit || contact.Damage > AppConsts.IncidentLightDamage)
            .MaxBy(contact => contact.Seconds);
    }
}
