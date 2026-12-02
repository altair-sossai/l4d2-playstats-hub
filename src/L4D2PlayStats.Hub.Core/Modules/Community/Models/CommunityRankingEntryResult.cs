using L4D2PlayStats.Hub.Core.Modules.Patents.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Models;

/// <summary>
/// A player in the community ranking: a ranking built from the votes of the players, who are shown two players at a time and say which one plays better. It does not reset with the season.
/// </summary>
public class CommunityRankingEntryResult
{
    /// <summary>
    /// Position in the community ranking, starting at 1. Players are ordered by their conservative rating (<c>rating</c> minus twice the <c>deviation</c>), then by more comparisons. Only players with the minimum number of comparisons and of matches set by the site are listed, and the site may limit how many players are listed.
    /// </summary>
    /// <example>1</example>
    public required int Position { get; init; }

    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>
    /// Rating of the player calculated from every vote in which the player was compared, with 2 decimal places. Winning a comparison raises it and losing lowers it, more so against a player with a very different rating. The site shows it rounded to a whole number.
    /// </summary>
    /// <example>1612.48</example>
    public required decimal Rating { get; init; }

    /// <summary>
    /// Margin of uncertainty of the rating, with 2 decimal places: the more comparisons, the smaller it is. The site shows the rating as <c>rating ± deviation</c>.
    /// </summary>
    /// <example>48.2</example>
    public required decimal Deviation { get; init; }

    /// <summary>Number of votes in which the player was one of the two players compared and the voter chose a side or the same level.</summary>
    /// <example>57</example>
    public required int Comparisons { get; init; }

    /// <summary>Comparisons in which the voter said the player plays better.</summary>
    /// <example>31</example>
    public required int Wins { get; init; }

    /// <summary>Comparisons in which the voter said both players are at the same level.</summary>
    /// <example>9</example>
    public required int Draws { get; init; }

    /// <summary>Comparisons in which the voter said the other player plays better.</summary>
    /// <example>17</example>
    public required int Losses { get; init; }

    /// <summary>Patent the player has in the competitive ranking of the current season (level 1 when the player has no experience in it). Absent when the competitive ranking is turned off on the site.</summary>
    public PatentResult? Patent { get; init; }
}
