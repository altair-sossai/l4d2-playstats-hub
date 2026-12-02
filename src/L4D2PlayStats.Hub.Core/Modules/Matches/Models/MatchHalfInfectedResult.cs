using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// An infected player of a round half and the statistics recorded for the player in that half.
/// </summary>
public class MatchHalfInfectedResult
{
    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Damage dealt to survivors as special infected, including incapacitated survivors and common damage after a Boomer bile. Damage as Tank is excluded.</summary>
    public required int DmgTotal { get; init; }

    /// <summary>Damage dealt as special infected to survivors who were not incapacitated.</summary>
    public required int DmgUpright { get; init; }

    /// <summary>Damage dealt as Tank to survivors who were not incapacitated.</summary>
    public required int DmgTank { get; init; }

    /// <summary>Damage dealt as Tank to incapacitated survivors.</summary>
    public required int DmgTankIncap { get; init; }

    /// <summary>Scratch damage dealt to survivors who were not incapacitated.</summary>
    public required int DmgScratch { get; init; }

    /// <summary>Damage dealt by Spitter acid to survivors who were not incapacitated.</summary>
    public required int DmgSpit { get; init; }

    /// <summary>Damage dealt by common infected to survivors who were not incapacitated, after the player covered them in Boomer bile.</summary>
    public required int DmgBoom { get; init; }

    /// <summary>Damage dealt as special infected while a Tank was alive.</summary>
    public required int DmgTankUp { get; init; }

    /// <summary>High pounces as Hunter.</summary>
    public required int HunterDPs { get; init; }

    /// <summary>Damage of every high pounce as Hunter, added up.</summary>
    public required int HunterDpDmg { get; init; }

    /// <summary>High pounces as Jockey.</summary>
    public required int JockeyDPs { get; init; }

    /// <summary>Survivors killed at once by a Charger charge, such as off a ledge.</summary>
    public required int DeathCharges { get; init; }

    /// <summary>Survivors covered in Boomer bile.</summary>
    public required int Booms { get; init; }

    /// <summary>Survivors left hanging from a ledge.</summary>
    public required int Ledged { get; init; }

    /// <summary>Common infected killed, as recorded for the infected player.</summary>
    public required int Common { get; init; }

    /// <summary>Times the player spawned as a special infected.</summary>
    public required int Spawns { get; init; }

    /// <summary>Times the player spawned as Smoker.</summary>
    public required int SpawnSmoker { get; init; }

    /// <summary>Times the player spawned as Boomer.</summary>
    public required int SpawnBoomer { get; init; }

    /// <summary>Times the player spawned as Hunter.</summary>
    public required int SpawnHunter { get; init; }

    /// <summary>Times the player spawned as Charger.</summary>
    public required int SpawnCharger { get; init; }

    /// <summary>Times the player spawned as Spitter.</summary>
    public required int SpawnSpitter { get; init; }

    /// <summary>Times the player spawned as Jockey.</summary>
    public required int SpawnJockey { get; init; }

    /// <summary>Times the control of the Tank passed from the player to another one.</summary>
    public required int TankPasses { get; init; }
}
