namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;

/// <summary>
/// Where a ban request is.
/// </summary>
public enum BanReportStatus
{
    /// <summary>Waiting for the administration, which can refuse it, ban the player or open a vote.</summary>
    Pending,

    /// <summary>The players of the community are voting.</summary>
    Voting,

    /// <summary>The vote ended in favor and the administration decides now.</summary>
    AwaitingDecision,

    /// <summary>The player was banned.</summary>
    Banned,

    /// <summary>The administration refused the request.</summary>
    Refused,

    /// <summary>The vote ended without enough votes in favor, so the player was not banned.</summary>
    Rejected,

    /// <summary>Withdrawn by the player who asked for it.</summary>
    Cancelled,

    /// <summary>Closed because the player was already banned from everything the request proposed.</summary>
    Superseded
}
