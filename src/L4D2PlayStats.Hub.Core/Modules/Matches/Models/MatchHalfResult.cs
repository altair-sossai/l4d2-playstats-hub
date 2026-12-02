using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A round half of a map: one team plays as survivors while the other plays as infected.
/// </summary>
public class MatchHalfResult
{
    /// <summary>Position of the half in the map: 1 or 2.</summary>
    /// <example>1</example>
    public required int Number { get; init; }

    /// <summary>The team that played as survivors in this half. The other team played as infected. Absent when the statistics file does not say.</summary>
    public MatchTeamCode? SurvivorTeam { get; init; }

    /// <summary>When the round started, in UTC. Absent when the statistics file does not have it.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>When the round ended, in UTC. Absent when the statistics file does not have it.</summary>
    public DateTime? EndedAt { get; init; }

    /// <summary>When the game was paused in the round, in UTC. Absent when there was no pause.</summary>
    public DateTime? PauseStartedAt { get; init; }

    /// <summary>When the pause of the round ended, in UTC. Absent when there was no pause.</summary>
    public DateTime? PauseEndedAt { get; init; }

    /// <summary>When the Tank of the round appeared, in UTC. Absent when there was no Tank.</summary>
    public DateTime? TankStartedAt { get; init; }

    /// <summary>When the Tank of the round died or the round ended with it alive, in UTC. Absent when there was no Tank.</summary>
    public DateTime? TankEndedAt { get; init; }

    /// <summary>Times the round was restarted.</summary>
    public required int Restarts { get; init; }

    /// <summary>Pain pills and adrenaline shots used by the survivors.</summary>
    public required int PillsUsed { get; init; }

    /// <summary>First aid kits used by the survivors.</summary>
    public required int KitsUsed { get; init; }

    /// <summary>Defibrillators used by the survivors.</summary>
    public required int DefibsUsed { get; init; }

    /// <summary>Common infected killed by the survivors.</summary>
    public required int Common { get; init; }

    /// <summary>Special infected killed by the survivors.</summary>
    public required int SiKilled { get; init; }

    /// <summary>Damage dealt to special infected by the survivors.</summary>
    public required int SiDamage { get; init; }

    /// <summary>Special infected spawned by the infected team.</summary>
    public required int SiSpawned { get; init; }

    /// <summary>Witches killed by the survivors.</summary>
    public required int WitchKilled { get; init; }

    /// <summary>Tanks killed by the survivors.</summary>
    public required int TankKilled { get; init; }

    /// <summary>Times a survivor was incapacitated.</summary>
    public required int Incaps { get; init; }

    /// <summary>Survivor deaths.</summary>
    public required int Deaths { get; init; }

    /// <summary>Friendly fire damage among the survivors.</summary>
    public required int FfDamageTotal { get; init; }

    /// <summary>SteamID64 of the survivor who dealt the most damage to special infected in the half (the SI MVP). Absent when no survivor dealt any.</summary>
    /// <example>76561198000000001</example>
    public string? MvpSiDamage { get; init; }

    /// <summary>SteamID64 of the survivor who killed the most common infected in the half (the CI MVP). Absent when no survivor killed any.</summary>
    /// <example>76561198000000002</example>
    public string? MvpCommon { get; init; }

    /// <summary>SteamID64 of the survivor who dealt the most friendly fire in the half (the LVP). Absent when there was no friendly fire.</summary>
    /// <example>76561198000000003</example>
    public string? LvpFfGiven { get; init; }

    /// <summary>SteamID64 of the infected player who, as Tank, took down all the survivors and was still alive when the round ended (a tank wipe). Absent when it did not happen.</summary>
    /// <example>76561198000000004</example>
    public string? TankWipe { get; init; }

    /// <summary>The survivors of the half with their statistics: the SI MVP first, then the CI MVP, and the LVP last.</summary>
    public required IReadOnlyList<MatchHalfSurvivorResult> Survivors { get; init; }

    /// <summary>The infected players of the half with their statistics, the one who dealt the most damage first.</summary>
    public required IReadOnlyList<MatchHalfInfectedResult> Infected { get; init; }
}
