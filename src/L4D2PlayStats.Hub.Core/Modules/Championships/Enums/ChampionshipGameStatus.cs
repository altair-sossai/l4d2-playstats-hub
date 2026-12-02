namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// The state of a game of a series.
/// </summary>
public enum ChampionshipGameStatus
{
    /// <summary>Not played yet.</summary>
    Pending,

    /// <summary>Played, with its final score.</summary>
    Played,

    /// <summary>Not needed, because a team had already won the series.</summary>
    NotNeeded,

    /// <summary>Being played now; the score is the partial one.</summary>
    InProgress
}
