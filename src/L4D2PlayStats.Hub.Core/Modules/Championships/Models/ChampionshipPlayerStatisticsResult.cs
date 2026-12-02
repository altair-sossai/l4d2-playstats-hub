using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The totals of a player in the games of a championship linked to matches of the game server.
/// </summary>
public class ChampionshipPlayerStatisticsResult
{
    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Identifier of the team of the player.</summary>
    /// <example>42</example>
    public required int TeamId { get; init; }

    /// <summary>Games played.</summary>
    /// <example>9</example>
    public required int Games { get; init; }

    /// <summary>Games won.</summary>
    /// <example>6</example>
    public required int Wins { get; init; }

    /// <summary>SI MVP awards: maps in which the player dealt the most damage to special infected.</summary>
    /// <example>4</example>
    public required int MvpSiDamage { get; init; }

    /// <summary>CI MVP awards: maps in which the player killed the most common infected.</summary>
    /// <example>3</example>
    public required int MvpCommon { get; init; }

    /// <summary>Damage dealt to special infected.</summary>
    /// <example>48210</example>
    public required int SiDamage { get; init; }

    /// <summary>Common infected killed.</summary>
    /// <example>1820</example>
    public required int CommonKills { get; init; }

    /// <summary>Hunters skeeted (killed in the air while pouncing).</summary>
    /// <example>12</example>
    public required int Skeets { get; init; }

    /// <summary>Chargers leveled (killed with melee while charging).</summary>
    /// <example>2</example>
    public required int Levels { get; init; }

    /// <summary>Witches crowned (killed quickly before they attack).</summary>
    /// <example>1</example>
    public required int Crowns { get; init; }

    /// <summary>Damage dealt to tanks.</summary>
    /// <example>21400</example>
    public required int TankDamage { get; init; }

    /// <summary>Deaths as a survivor.</summary>
    /// <example>5</example>
    public required int Deaths { get; init; }
}
