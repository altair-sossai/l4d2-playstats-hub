namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

/// <summary>
/// The vote of the community on a ban request. Each signed-in player has one vote and can change it until the vote ends.
/// </summary>
public class BanRequestVotingResult
{
    /// <summary>When the vote was opened, in UTC.</summary>
    public required DateTime StartedAt { get; init; }

    /// <summary>Deadline of the vote, in UTC.</summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>True while the votes are paused by the administration.</summary>
    /// <example>false</example>
    public required bool IsPaused { get; init; }

    /// <summary>When the vote ended, in UTC. Absent while it is open.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Minimum number of votes for the ban to be approved.</summary>
    /// <example>10</example>
    public required int MinimumVotes { get; init; }

    /// <summary>Minimum percentage of votes in favor for the ban to be approved, from 0 to 100.</summary>
    /// <example>70</example>
    public required int MinimumPercent { get; init; }

    /// <summary>True when the vote ends as soon as it reaches <c>minimumVotes</c>; false when it always runs until the deadline.</summary>
    /// <example>false</example>
    public required bool EndsAtMinimumVotes { get; init; }

    /// <summary>Number of valid votes in favor of the ban.</summary>
    /// <example>8</example>
    public required int InFavor { get; init; }

    /// <summary>Number of valid votes against the ban.</summary>
    /// <example>2</example>
    public required int Against { get; init; }

    /// <summary>Percentage of the valid votes in favor, from 0 to 100, rounded.</summary>
    /// <example>80</example>
    public required int InFavorPercent { get; init; }

    /// <summary>Percentage of the valid votes against, from 0 to 100. <c>inFavorPercent</c> plus <c>againstPercent</c> is 100 when there are votes.</summary>
    /// <example>20</example>
    public required int AgainstPercent { get; init; }

    /// <summary>Votes still missing to reach <c>minimumVotes</c>, 0 when reached.</summary>
    /// <example>0</example>
    public required int MissingVotes { get; init; }

    /// <summary>True when the votes reach the minimum number and the minimum percentage in favor, so the ban would be approved if the vote ended now (or was approved, once it ended).</summary>
    /// <example>true</example>
    public required bool IsApproved { get; init; }

    /// <summary>Who voted and how, in the order of the votes. Absent when the site keeps the names of the voters hidden.</summary>
    public IReadOnlyList<BanRequestVoterResult>? Voters { get; init; }
}
