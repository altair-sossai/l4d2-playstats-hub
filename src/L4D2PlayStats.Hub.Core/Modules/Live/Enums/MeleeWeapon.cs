using System.ComponentModel;
using L4D2PlayStats.Hub.Core.Modules.Live.Attributes;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// The melee weapon a survivor carries. The description of each value is the name shown on the site.
/// </summary>
public enum MeleeWeapon
{
    /// <summary>None.</summary>
    [WeaponName("")]
    [Description("None")]
    MeleeNone,

    /// <summary>Knife.</summary>
    [WeaponName("knife")]
    [Description("Knife")]
    Knife,

    /// <summary>Baseball Bat.</summary>
    [WeaponName("baseball_bat")]
    [Description("Baseball Bat")]
    BaseballBat,

    /// <summary>Chainsaw.</summary>
    [WeaponName("chainsaw")]
    [Description("Chainsaw")]
    MeleeChainsaw,

    /// <summary>Cricket Bat.</summary>
    [WeaponName("cricket_bat")]
    [Description("Cricket Bat")]
    CricketBat,

    /// <summary>Crowbar.</summary>
    [WeaponName("crowbar")]
    [Description("Crowbar")]
    Crowbar,

    /// <summary>Didgeridoo.</summary>
    [WeaponName("didgeridoo")]
    [Description("didgeridoo")]
    Didgeridoo,

    /// <summary>Guitar.</summary>
    [WeaponName("electric_guitar")]
    [Description("Guitar")]
    ElectricGuitar,

    /// <summary>Axe.</summary>
    [WeaponName("fireaxe")]
    [Description("Axe")]
    Fireaxe,

    /// <summary>Frying Pan.</summary>
    [WeaponName("frying_pan")]
    [Description("Frying Pan")]
    FryingPan,

    /// <summary>Golf Club.</summary>
    [WeaponName("golfclub")]
    [Description("Golf Club")]
    GolfClub,

    /// <summary>Katana.</summary>
    [WeaponName("katana")]
    [Description("Katana")]
    Katana,

    /// <summary>Machete.</summary>
    [WeaponName("machete")]
    [Description("Machete")]
    Machete,

    /// <summary>Riot Shield.</summary>
    [WeaponName("riotshield")]
    [Description("Riot Shield")]
    RiotShield,

    /// <summary>Tonfa.</summary>
    [WeaponName("tonfa")]
    [Description("Tonfa")]
    Tonfa,

    /// <summary>Shovel.</summary>
    [WeaponName("shovel")]
    [Description("Shovel")]
    Shovel,

    /// <summary>Pitchfork.</summary>
    [WeaponName("pitchfork")]
    [Description("Pitchfork")]
    Pitchfork
}
