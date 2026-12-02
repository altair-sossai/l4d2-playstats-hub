using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// A play of the match reported by the game server. <c>type</c> says which of the other fields apply; the fields that do not apply are absent.
/// </summary>
public class LiveEventResult
{
    /// <summary>Kind of the play.</summary>
    /// <example>Skeet</example>
    public required GameEventType Type { get; init; }

    /// <summary>How remarkable the play is, from 0 to 4 stars, as the live page shows it.</summary>
    /// <example>2</example>
    public required int Stars { get; init; }

    /// <summary>Who made the play. See <c>type</c> for its role in each kind of play.</summary>
    public LivePlayerResult? Actor { get; init; }

    /// <summary>The survivor who suffered the play (<c>DeathCharge</c>, <c>HunterHighPounce</c>, <c>TankRockEaten</c>).</summary>
    public LivePlayerResult? Victim { get; init; }

    /// <summary>The hunter that was skeeted (<c>Skeet</c>, <c>SkeetHurt</c>).</summary>
    public LivePlayerResult? Hunter { get; init; }

    /// <summary>The charger that was stopped (<c>ChargerLevel</c>, <c>ChargerLevelHurt</c>).</summary>
    public LivePlayerResult? Charger { get; init; }

    /// <summary>The smoker whose tongue was cut (<c>TongueCut</c>).</summary>
    public LivePlayerResult? Smoker { get; init; }

    /// <summary>The tank whose rock was destroyed (<c>TankRockSkeeted</c>).</summary>
    public LivePlayerResult? Tank { get; init; }

    /// <summary>The special infected that helped set off a car alarm (<c>CarAlarmTriggered</c>). Absent when none did.</summary>
    public LivePlayerResult? Infected { get; init; }

    /// <summary>Number of survivors covered by the bile (<c>BoomerVomitLanded</c>).</summary>
    /// <example>3</example>
    public int? Amount { get; init; }

    /// <summary>Damage dealt in the play (<c>ChargerLevelHurt</c>, <c>SkeetHurt</c>, <c>WitchCrown</c>, <c>WitchCrownHurt</c>).</summary>
    /// <example>150</example>
    public int? Damage { get; init; }

    /// <summary>Damage dealt to the witch before the final blast (<c>WitchCrownHurt</c>).</summary>
    /// <example>320</example>
    public int? ChipDamage { get; init; }

    /// <summary>Height of the fall or of the pounce, in game units (<c>DeathCharge</c>, <c>HunterHighPounce</c>).</summary>
    /// <example>650.5</example>
    public double? Height { get; init; }

    /// <summary>Distance of the charge, in game units (<c>DeathCharge</c>).</summary>
    /// <example>420.3</example>
    public double? Distance { get; init; }

    /// <summary>Damage of the pounce (<c>HunterHighPounce</c>).</summary>
    /// <example>25</example>
    public double? CalculatedDamage { get; init; }

    /// <summary>True when the charger carried the victim off the height; false when it knocked the victim off (<c>DeathCharge</c>).</summary>
    /// <example>true</example>
    public bool? WasCarried { get; init; }

    /// <summary>True when several survivors killed the hunter together (<c>Skeet</c>).</summary>
    /// <example>false</example>
    public bool? IsTeamSkeet { get; init; }

    /// <summary>True when the damage was more than the hunter needed to die (<c>SkeetHurt</c>).</summary>
    /// <example>false</example>
    public bool? IsOverkill { get; init; }

    /// <summary>What killed or hurt the hunter (<c>Skeet</c>, <c>SkeetHurt</c>).</summary>
    /// <example>Shotgun</example>
    public SkeetType? SkeetType { get; init; }

    /// <summary>What set off the car alarm (<c>CarAlarmTriggered</c>).</summary>
    /// <example>Hit</example>
    public CarAlarmReason? Reason { get; init; }

    /// <summary>True when the game was paused, false when it was resumed (<c>Pause</c>).</summary>
    /// <example>true</example>
    public bool? Paused { get; init; }

    /// <summary>True when the live round is the second half of the map (<c>RoundLive</c>).</summary>
    /// <example>false</example>
    public bool? SecondHalf { get; init; }

    /// <summary>Score of the team playing as survivors at the end of the round (<c>RoundEnded</c>).</summary>
    /// <example>812</example>
    public int? SurvivorScore { get; init; }

    /// <summary>Score of the team playing as infected at the end of the round (<c>RoundEnded</c>).</summary>
    /// <example>640</example>
    public int? InfectedScore { get; init; }
}
