namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// What set off a car alarm.
/// </summary>
public enum CarAlarmReason
{
    /// <summary>The game did not say.</summary>
    Unknown = 0,

    /// <summary>A survivor shot or hit the car.</summary>
    Hit = 1,

    /// <summary>A survivor touched the car.</summary>
    Touched = 2,

    /// <summary>An explosion near the car.</summary>
    Explosion = 3,

    /// <summary>A boomer exploded on the car.</summary>
    Boomer = 4
}
