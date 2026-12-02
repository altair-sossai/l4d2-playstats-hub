using System.ComponentModel;
using L4D2PlayStats.Hub.Core.Modules.Live.Attributes;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// A weapon or item a survivor carries, or what dealt damage. The description of each value is the name shown on the site.
/// </summary>
public enum Weapon
{
    /// <summary>None.</summary>
    [WeaponName("weapon_none")]
    [Description("None")]
    None,

    /// <summary>Pistol.</summary>
    [WeaponName("weapon_pistol")]
    [Description("Pistol")]
    Pistol,

    /// <summary>Uzi.</summary>
    [WeaponName("weapon_smg")]
    [Description("Uzi")]
    Smg,

    /// <summary>Pump.</summary>
    [WeaponName("weapon_pumpshotgun")]
    [Description("Pump")]
    Pumpshotgun,

    /// <summary>Autoshotgun.</summary>
    [WeaponName("weapon_autoshotgun")]
    [Description("Autoshotgun")]
    Autoshotgun,

    /// <summary>M-16.</summary>
    [WeaponName("weapon_rifle")]
    [Description("M-16")]
    Rifle,

    /// <summary>Hunting Rifle.</summary>
    [WeaponName("weapon_hunting_rifle")]
    [Description("Hunting Rifle")]
    HuntingRifle,

    /// <summary>Mac.</summary>
    [WeaponName("weapon_smg_silenced")]
    [Description("Mac")]
    SmgSilenced,

    /// <summary>Chrome.</summary>
    [WeaponName("weapon_shotgun_chrome")]
    [Description("Chrome")]
    ShotgunChrome,

    /// <summary>Desert Rifle.</summary>
    [WeaponName("weapon_rifle_desert")]
    [Description("Desert Rifle")]
    RifleDesert,

    /// <summary>Military Sniper.</summary>
    [WeaponName("weapon_sniper_military")]
    [Description("Military Sniper")]
    SniperMilitary,

    /// <summary>SPAS Shotgun.</summary>
    [WeaponName("weapon_shotgun_spas")]
    [Description("SPAS Shotgun")]
    ShotgunSpas,

    /// <summary>First Aid Kit.</summary>
    [WeaponName("weapon_first_aid_kit")]
    [Description("First Aid Kit")]
    FirstAidKit,

    /// <summary>Molotov.</summary>
    [WeaponName("weapon_molotov")]
    [Description("Molotov")]
    Molotov,

    /// <summary>Pipe Bomb.</summary>
    [WeaponName("weapon_pipe_bomb")]
    [Description("Pipe Bomb")]
    PipeBomb,

    /// <summary>Pills.</summary>
    [WeaponName("weapon_pain_pills")]
    [Description("Pills")]
    PainPills,

    /// <summary>Gascan.</summary>
    [WeaponName("weapon_gascan")]
    [Description("Gascan")]
    Gascan,

    /// <summary>Propane Tank.</summary>
    [WeaponName("weapon_propanetank")]
    [Description("Propane Tank")]
    PropaneTank,

    /// <summary>Oxygen Tank.</summary>
    [WeaponName("weapon_oxygentank")]
    [Description("Oxygen Tank")]
    OxygenTank,

    /// <summary>Melee.</summary>
    [WeaponName("weapon_melee")]
    [Description("Melee")]
    Melee,

    /// <summary>Chainsaw.</summary>
    [WeaponName("weapon_chainsaw")]
    [Description("Chainsaw")]
    Chainsaw,

    /// <summary>Grenade Launcher.</summary>
    [WeaponName("weapon_grenade_launcher")]
    [Description("Grenade Launcher")]
    GrenadeLauncher,

    /// <summary>Ammo Pack.</summary>
    [WeaponName("weapon_ammo_pack")]
    [Description("Ammo Pack")]
    AmmoPack,

    /// <summary>Adrenaline.</summary>
    [WeaponName("weapon_adrenaline")]
    [Description("Adrenaline")]
    Adrenaline,

    /// <summary>Defibrillator.</summary>
    [WeaponName("weapon_defibrillator")]
    [Description("Defibrillator")]
    Defibrillator,

    /// <summary>Bile Bomb.</summary>
    [WeaponName("weapon_vomitjar")]
    [Description("Bile Bomb")]
    Vomitjar,

    /// <summary>AK-47.</summary>
    [WeaponName("weapon_rifle_ak47")]
    [Description("AK-47")]
    RifleAk47,

    /// <summary>Gnome.</summary>
    [WeaponName("weapon_gnome")]
    [Description("Gnome")]
    GnomeChompski,

    /// <summary>Cola Bottles.</summary>
    [WeaponName("weapon_cola_bottles")]
    [Description("Cola Bottles")]
    ColaBottles,

    /// <summary>Fireworks.</summary>
    [WeaponName("weapon_fireworkcrate")]
    [Description("Fireworks")]
    FireworksBox,

    /// <summary>Incendiary Ammo Pack.</summary>
    [WeaponName("weapon_upgradepack_incendiary")]
    [Description("Incendiary Ammo Pack")]
    IncendiaryAmmo,

    /// <summary>Explosive Ammo Pack.</summary>
    [WeaponName("weapon_upgradepack_explosive")]
    [Description("Explosive Ammo Pack")]
    FragAmmo,

    /// <summary>Deagle.</summary>
    [WeaponName("weapon_pistol_magnum")]
    [Description("Deagle")]
    PistolMagnum,

    /// <summary>MP5.</summary>
    [WeaponName("weapon_smg_mp5")]
    [Description("MP5")]
    SmgMp5,

    /// <summary>SG552.</summary>
    [WeaponName("weapon_rifle_sg552")]
    [Description("SG552")]
    RifleSg552,

    /// <summary>AWP.</summary>
    [WeaponName("weapon_sniper_awp")]
    [Description("AWP")]
    SniperAwp,

    /// <summary>Scout.</summary>
    [WeaponName("weapon_sniper_scout")]
    [Description("Scout")]
    SniperScout,

    /// <summary>M60.</summary>
    [WeaponName("weapon_rifle_m60")]
    [Description("M60")]
    RifleM60,

    /// <summary>Tank Claw.</summary>
    [WeaponName("weapon_tank_claw")]
    [Description("Tank Claw")]
    TankClaw,

    /// <summary>Hunter Claw.</summary>
    [WeaponName("weapon_hunter_claw")]
    [Description("Hunter Claw")]
    HunterClaw,

    /// <summary>Charger Claw.</summary>
    [WeaponName("weapon_charger_claw")]
    [Description("Charger Claw")]
    ChargerClaw,

    /// <summary>Boomer Claw.</summary>
    [WeaponName("weapon_boomer_claw")]
    [Description("Boomer Claw")]
    BoomerClaw,

    /// <summary>Smoker Claw.</summary>
    [WeaponName("weapon_smoker_claw")]
    [Description("Smoker Claw")]
    SmokerClaw,

    /// <summary>Spitter Claw.</summary>
    [WeaponName("weapon_spitter_claw")]
    [Description("Spitter Claw")]
    SpitterClaw,

    /// <summary>Jockey Claw.</summary>
    [WeaponName("weapon_jockey_claw")]
    [Description("Jockey Claw")]
    JockeyClaw,

    /// <summary>Turret.</summary>
    [WeaponName("weapon_machinegun")]
    [Description("Turret")]
    Machinegun,

    /// <summary>Damage source: the vomit of a boomer.</summary>
    [WeaponName("vomit")]
    [Description("vomit")]
    Vomit,

    /// <summary>Damage source: a splat.</summary>
    [WeaponName("splat")]
    [Description("splat")]
    Splat,

    /// <summary>Damage source: the pounce of a hunter.</summary>
    [WeaponName("pounce")]
    [Description("pounce")]
    Pounce,

    /// <summary>Damage source: the ride of a jockey.</summary>
    [WeaponName("lounge")]
    [Description("lounge")]
    Lounge,

    /// <summary>Damage source: the pull of a smoker.</summary>
    [WeaponName("pull")]
    [Description("pull")]
    Pull,

    /// <summary>Damage source: the choke of a smoker.</summary>
    [WeaponName("choke")]
    [Description("choke")]
    Choke,

    /// <summary>Damage source: a rock thrown by the tank.</summary>
    [WeaponName("rock")]
    [Description("rock")]
    Rock,

    /// <summary>Damage source: a physics object, such as a car hit by the tank.</summary>
    [WeaponName("physics")]
    [Description("physics")]
    Physics,

    /// <summary>Damage source: ammo.</summary>
    [WeaponName("ammo")]
    [Description("ammo")]
    Ammo,

    /// <summary>Damage source: an upgrade item.</summary>
    [WeaponName("upgrade_item")]
    [Description("upgrade_item")]
    UpgradeItem
}
