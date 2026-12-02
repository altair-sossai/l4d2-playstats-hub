namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Kind of a play reported by the game server. The fields of the event that apply to each kind are listed with each field.
/// </summary>
public enum GameEventType
{
    /// <summary>A play the site does not know.</summary>
    Unknown = 0,

    /// <summary>The bile of a boomer covered several survivors (<c>actor</c> is the boomer, <c>amount</c> the number of survivors).</summary>
    BoomerVomitLanded,

    /// <summary>A survivor set off a car alarm (<c>actor</c> the survivor, <c>infected</c> the special infected that helped, <c>reason</c> what set it off).</summary>
    CarAlarmTriggered,

    /// <summary>A survivor killed a charging charger with a melee hit (<c>actor</c> the survivor, <c>charger</c> the charger).</summary>
    ChargerLevel,

    /// <summary>A survivor stopped a charging charger with a melee hit without killing it (<c>actor</c>, <c>charger</c>, <c>damage</c>).</summary>
    ChargerLevelHurt,

    /// <summary>A charger killed a survivor by carrying or knocking them off a height (<c>actor</c> the charger, <c>victim</c>, <c>height</c>, <c>distance</c>, <c>wasCarried</c>).</summary>
    DeathCharge,

    /// <summary>A hunter landed a high pounce (<c>actor</c> the hunter, <c>victim</c>, <c>calculatedDamage</c>, <c>height</c>).</summary>
    HunterHighPounce,

    /// <summary>A mix started: the players were split into two teams by a vote in the game.</summary>
    MixStarted,

    /// <summary>The game was paused or resumed (<c>paused</c>).</summary>
    Pause,

    /// <summary>A player died (<c>actor</c> the player).</summary>
    PlayerDeath,

    /// <summary>A round ended (<c>survivorScore</c>, <c>infectedScore</c>).</summary>
    RoundEnded,

    /// <summary>A round went live (<c>secondHalf</c>).</summary>
    RoundLive,

    /// <summary>A survivor killed a pouncing hunter (<c>actor</c> the survivor, <c>hunter</c>, <c>skeetType</c>, <c>isTeamSkeet</c>).</summary>
    Skeet,

    /// <summary>A survivor hurt a pouncing hunter without killing it (<c>actor</c>, <c>hunter</c>, <c>skeetType</c>, <c>damage</c>, <c>isOverkill</c>).</summary>
    SkeetHurt,

    /// <summary>The tank lost its player and became a bot (<c>actor</c> the tank).</summary>
    TankBecameBot,

    /// <summary>The tank died (<c>actor</c> the tank).</summary>
    TankDied,

    /// <summary>A rock thrown by the tank hit a survivor (<c>actor</c> the tank, <c>victim</c>).</summary>
    TankRockEaten,

    /// <summary>A survivor destroyed a rock thrown by the tank (<c>actor</c> the survivor, <c>tank</c>).</summary>
    TankRockSkeeted,

    /// <summary>A tank spawned (<c>actor</c> the tank).</summary>
    TankSpawned,

    /// <summary>A survivor cut the tongue of a smoker (<c>actor</c> the survivor, <c>smoker</c>).</summary>
    TongueCut,

    /// <summary>A survivor killed the witch with one blast (<c>actor</c> the survivor, <c>damage</c>).</summary>
    WitchCrown,

    /// <summary>A survivor killed the witch after hurting her first (<c>actor</c> the survivor, <c>damage</c>, <c>chipDamage</c>).</summary>
    WitchCrownHurt
}
