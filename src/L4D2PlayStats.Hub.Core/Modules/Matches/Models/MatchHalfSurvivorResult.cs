using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A survivor of a round half and the statistics recorded for the player in that half. Weapon groups: shotgun (pellets), SMG and rifle, sniper rifle, and pistol.
/// </summary>
public class MatchHalfSurvivorResult
{
    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Pellets fired with shotguns.</summary>
    public required int ShotsShotgun { get; init; }

    /// <summary>Bullets fired with SMGs and rifles.</summary>
    public required int ShotsSmg { get; init; }

    /// <summary>Bullets fired with sniper rifles.</summary>
    public required int ShotsSniper { get; init; }

    /// <summary>Bullets fired with pistols.</summary>
    public required int ShotsPistol { get; init; }

    /// <summary>Shotgun pellets that hit an infected.</summary>
    public required int HitsShotgun { get; init; }

    /// <summary>SMG and rifle bullets that hit an infected.</summary>
    public required int HitsSmg { get; init; }

    /// <summary>Sniper rifle bullets that hit an infected.</summary>
    public required int HitsSniper { get; init; }

    /// <summary>Pistol bullets that hit an infected.</summary>
    public required int HitsPistol { get; init; }

    /// <summary>Headshots with SMGs and rifles. Hits on the Tank are not headshots, so the site divides it by <c>hitsSmg</c> minus <c>hitsTankSmg</c>.</summary>
    public required int HeadshotsSmg { get; init; }

    /// <summary>Headshots with sniper rifles. Hits on the Tank are not headshots.</summary>
    public required int HeadshotsSniper { get; init; }

    /// <summary>Headshots with pistols. Hits on the Tank are not headshots.</summary>
    public required int HeadshotsPistol { get; init; }

    /// <summary>Headshots on special infected with SMGs and rifles.</summary>
    public required int HeadshotsSiSmg { get; init; }

    /// <summary>Headshots on special infected with sniper rifles.</summary>
    public required int HeadshotsSiSniper { get; init; }

    /// <summary>Headshots on special infected with pistols.</summary>
    public required int HeadshotsSiPistol { get; init; }

    /// <summary>Shotgun pellets that hit a special infected.</summary>
    public required int HitsSiShotgun { get; init; }

    /// <summary>SMG and rifle bullets that hit a special infected.</summary>
    public required int HitsSiSmg { get; init; }

    /// <summary>Sniper rifle bullets that hit a special infected.</summary>
    public required int HitsSiSniper { get; init; }

    /// <summary>Pistol bullets that hit a special infected.</summary>
    public required int HitsSiPistol { get; init; }

    /// <summary>Shotgun pellets that hit the Tank.</summary>
    public required int HitsTankShotgun { get; init; }

    /// <summary>SMG and rifle bullets that hit the Tank.</summary>
    public required int HitsTankSmg { get; init; }

    /// <summary>Sniper rifle bullets that hit the Tank.</summary>
    public required int HitsTankSniper { get; init; }

    /// <summary>Pistol bullets that hit the Tank.</summary>
    public required int HitsTankPistol { get; init; }

    /// <summary>Common infected killed.</summary>
    public required int Common { get; init; }

    /// <summary>Common infected killed while a Tank was alive.</summary>
    public required int CommonTankUp { get; init; }

    /// <summary>Special infected killed.</summary>
    public required int SiKilled { get; init; }

    /// <summary>Special infected killed while a Tank was alive.</summary>
    public required int SiKilledTankUp { get; init; }

    /// <summary>Damage dealt to special infected.</summary>
    public required int SiDamage { get; init; }

    /// <summary>Damage dealt to special infected while a Tank was alive.</summary>
    public required int SiDamageTankUp { get; init; }

    /// <summary>Times incapacitated.</summary>
    public required int Incaps { get; init; }

    /// <summary>Deaths.</summary>
    public required int Died { get; init; }

    /// <summary>Hunters killed in mid-pounce with full damage (skeets).</summary>
    public required int Skeets { get; init; }

    /// <summary>Hunters that were already hurt, killed in mid-pounce.</summary>
    public required int SkeetsHurt { get; init; }

    /// <summary>Hunters killed in mid-pounce with a melee weapon.</summary>
    public required int SkeetsMelee { get; init; }

    /// <summary>Chargers killed in mid-charge with a melee weapon (levels).</summary>
    public required int Levels { get; init; }

    /// <summary>Chargers that were already hurt, killed in mid-charge with a melee weapon.</summary>
    public required int LevelsHurt { get; init; }

    /// <summary>Boomers killed before they could cover anyone in bile.</summary>
    public required int Pops { get; init; }

    /// <summary>Witches killed before they could attack (crowns).</summary>
    public required int Crowns { get; init; }

    /// <summary>Witches that were already hurt, killed before they could attack.</summary>
    public required int CrownsHurt { get; init; }

    /// <summary>Special infected pushed away with a shove.</summary>
    public required int Shoves { get; init; }

    /// <summary>Hunters stopped with a shove in mid-pounce.</summary>
    public required int DeadStops { get; init; }

    /// <summary>Smoker tongues cut before the player was pulled.</summary>
    public required int TongueCuts { get; init; }

    /// <summary>Times the player got free from a special infected without the help of a teammate.</summary>
    public required int SelfClears { get; init; }

    /// <summary>Damage taken from falls.</summary>
    public required int FallDamage { get; init; }

    /// <summary>Damage taken from special infected and from commons attributed to a Boomer. Regular common damage is excluded.</summary>
    public required int DmgTaken { get; init; }

    /// <summary>Friendly fire damage dealt to teammates who were not incapacitated.</summary>
    public required int FfGiven { get; init; }

    /// <summary>Friendly fire damage taken while not incapacitated.</summary>
    public required int FfTaken { get; init; }

    /// <summary>Friendly fire hits dealt to teammates.</summary>
    public required int FfHits { get; init; }

    /// <summary>Damage dealt to the Tank.</summary>
    public required int TankDamage { get; init; }

    /// <summary>Damage dealt to the Witch.</summary>
    public required int WitchDamage { get; init; }

    /// <summary>Melee hits on the Tank.</summary>
    public required int MeleesOnTank { get; init; }

    /// <summary>Tank rocks destroyed in the air.</summary>
    public required int RockSkeets { get; init; }

    /// <summary>Tank rocks that hit the player.</summary>
    public required int RockEats { get; init; }

    /// <summary>Friendly fire damage dealt with shotgun pellets.</summary>
    public required int FfGivenPellet { get; init; }

    /// <summary>Friendly fire damage dealt with bullets.</summary>
    public required int FfGivenBullet { get; init; }

    /// <summary>Friendly fire damage dealt with sniper rifles.</summary>
    public required int FfGivenSniper { get; init; }

    /// <summary>Friendly fire damage dealt with melee weapons.</summary>
    public required int FfGivenMelee { get; init; }

    /// <summary>Friendly fire damage dealt with fire.</summary>
    public required int FfGivenFire { get; init; }

    /// <summary>Friendly fire damage dealt to incapacitated teammates.</summary>
    public required int FfGivenIncap { get; init; }

    /// <summary>Friendly fire damage dealt in other ways.</summary>
    public required int FfGivenOther { get; init; }

    /// <summary>Damage the player dealt to himself.</summary>
    public required int FfGivenSelf { get; init; }

    /// <summary>Friendly fire damage taken from shotgun pellets.</summary>
    public required int FfTakenPellet { get; init; }

    /// <summary>Friendly fire damage taken from bullets.</summary>
    public required int FfTakenBullet { get; init; }

    /// <summary>Friendly fire damage taken from sniper rifles.</summary>
    public required int FfTakenSniper { get; init; }

    /// <summary>Friendly fire damage taken from melee weapons.</summary>
    public required int FfTakenMelee { get; init; }

    /// <summary>Friendly fire damage taken from fire.</summary>
    public required int FfTakenFire { get; init; }

    /// <summary>Friendly fire damage taken while incapacitated.</summary>
    public required int FfTakenIncap { get; init; }

    /// <summary>Friendly fire damage taken in other ways.</summary>
    public required int FfTakenOther { get; init; }

    /// <summary>All the friendly fire damage dealt.</summary>
    public required int FfGivenTotal { get; init; }

    /// <summary>All the friendly fire damage taken.</summary>
    public required int FfTakenTotal { get; init; }

    /// <summary>Times the player freed a teammate held by a special infected.</summary>
    public required int Clears { get; init; }

    /// <summary>Average time the player took to free a held teammate, in milliseconds.</summary>
    /// <example>1250</example>
    public required int AvgClearTime { get; init; }
}
