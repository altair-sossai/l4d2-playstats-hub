using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A player of a championship.
/// </summary>
public class ChampionshipPlayerResult
{
    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>The role of the player in the team. Absent for participants without a team.</summary>
    /// <example>Captain</example>
    public ChampionshipTeamRole? Role { get; init; }

    /// <summary>Hours the player has played Left 4 Dead 2, as public on the Steam profile. Absent when Steam does not show it.</summary>
    /// <example>3120</example>
    public int? HoursPlayed { get; init; }
}
