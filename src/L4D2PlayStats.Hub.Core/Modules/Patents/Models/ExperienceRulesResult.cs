namespace L4D2PlayStats.Hub.Core.Modules.Patents.Models;

/// <summary>
/// Experience points (XP) each event of a match adds or removes, as set by the site.
/// </summary>
public class ExperienceRulesResult
{
    /// <summary>Points added for a win.</summary>
    /// <example>85</example>
    public required int Win { get; init; }

    /// <summary>Points for a loss, usually negative.</summary>
    /// <example>-80</example>
    public required int Loss { get; init; }

    /// <summary>Points for a rage quit (leaving a match before the end), usually negative. It replaces every other point of that match.</summary>
    /// <example>-150</example>
    public required int RageQuit { get; init; }

    /// <summary>Points added for each SI MVP award (most damage to special infected in a map).</summary>
    /// <example>8</example>
    public required int MvpSiDamage { get; init; }

    /// <summary>Points added for each CI MVP award (most common infected killed in a map).</summary>
    /// <example>6</example>
    public required int MvpCommon { get; init; }

    /// <summary>Points added for each tank wipe. 0 when tank wipes give no experience.</summary>
    /// <example>50</example>
    public required int TankWipe { get; init; }
}
