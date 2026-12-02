namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// The state of a series between two teams.
/// </summary>
public enum ChampionshipSeriesStatus
{
    /// <summary>At least one of the two teams is not known yet, because it comes from a series not finished yet.</summary>
    Waiting,

    /// <summary>A team has no opponent and moves on without playing.</summary>
    Bye,

    /// <summary>Both teams are known and no game has started yet.</summary>
    Pending,

    /// <summary>At least one game was played or is being played and the series is not over.</summary>
    InProgress,

    /// <summary>The series is over.</summary>
    Finished
}
