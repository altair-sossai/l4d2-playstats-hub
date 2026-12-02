using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// A player of the survivor team, with health, items and progress, as the live page shows it.
/// </summary>
public class LiveSurvivorResult : LivePlayerResult
{
    /// <summary>Character of the survivor.</summary>
    /// <example>Ellis</example>
    public required SurvivorCharacter Character { get; init; }

    /// <summary>True while the survivor is alive.</summary>
    /// <example>true</example>
    public required bool IsAlive { get; init; }

    /// <summary>True when the survivor is down and needs help to get up. Absent when the server did not send it.</summary>
    /// <example>false</example>
    public bool? IsIncapacitated { get; init; }

    /// <summary>True when the survivor is on the last life (black and white screen): the next incapacitation kills. Absent when the server did not send it.</summary>
    /// <example>false</example>
    public bool? IsBlackAndWhite { get; init; }

    /// <summary>Permanent health points. Absent when the server did not send it.</summary>
    /// <example>80</example>
    public int? PermanentHealth { get; init; }

    /// <summary>Temporary health points, from pills, adrenaline or a revive, which go down over time. Absent when the server did not send it.</summary>
    /// <example>10</example>
    public int? TemporaryHealth { get; init; }

    /// <summary>Permanent plus temporary health points.</summary>
    /// <example>90</example>
    public required int Health { get; init; }

    /// <summary>Maximum health points of the current state: 100 standing, 300 while incapacitated and 0 when dead.</summary>
    /// <example>100</example>
    public required int MaxHealth { get; init; }

    /// <summary>Color of the health bar in the game. Absent when the permanent health is unknown.</summary>
    /// <example>Green</example>
    public HealthColor? HealthColor { get; init; }

    /// <summary>Weapon in the primary slot. Absent when the slot is empty or unknown.</summary>
    /// <example>RifleAk47</example>
    public Weapon? PrimaryWeapon { get; init; }

    /// <summary>Weapon in the secondary slot: pistols, a melee weapon (see <c>meleeWeapon</c>) or a chainsaw. Absent when unknown.</summary>
    /// <example>Melee</example>
    public Weapon? SecondaryWeapon { get; init; }

    /// <summary>The melee weapon, when <c>secondaryWeapon</c> is <c>Melee</c>.</summary>
    /// <example>Katana</example>
    public MeleeWeapon? MeleeWeapon { get; init; }

    /// <summary>Throwable item: molotov, pipe bomb or bile bomb. Absent when the slot is empty or unknown.</summary>
    /// <example>Molotov</example>
    public Weapon? Throwable { get; init; }

    /// <summary>Health item: first aid kit, defibrillator or an ammo pack. Absent when the slot is empty or unknown.</summary>
    /// <example>FirstAidKit</example>
    public Weapon? HealthItem { get; init; }

    /// <summary>Temporary health item: pills or adrenaline. Absent when the slot is empty or unknown.</summary>
    /// <example>PainPills</example>
    public Weapon? TemporaryHealthItem { get; init; }

    /// <summary>How far the survivor went in the map, from 0 to 1.</summary>
    /// <example>0.42</example>
    public required decimal Progress { get; init; }
}
