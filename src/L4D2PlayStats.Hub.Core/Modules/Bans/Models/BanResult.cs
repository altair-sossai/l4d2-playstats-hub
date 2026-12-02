using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Models;

/// <summary>
/// An active ban that keeps a player out of the game servers, as the public bans page shows it.
/// </summary>
public class BanResult
{
    /// <summary>Identifier of the ban.</summary>
    /// <example>17</example>
    public required int Id { get; init; }

    /// <summary>The banned player. The name is the one set by an administrator, or else the name the player had when banned.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Why the player was banned. Absent when no reason was given.</summary>
    /// <example>Cheating</example>
    public string? Reason { get; init; }

    /// <summary>When the ban started, in UTC.</summary>
    public required DateTime BannedAt { get; init; }

    /// <summary>When the ban ends, in UTC. Absent for a permanent ban.</summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>True when the ban never ends.</summary>
    /// <example>false</example>
    public required bool IsPermanent { get; init; }

    /// <summary>Who added the ban.</summary>
    /// <example>Administrator</example>
    public required BanOrigin Origin { get; init; }

    /// <summary>Identifier of the ban request that led to the ban, to read it with <c>GET /api/v1/ban-requests/{id}</c>. Absent when the ban did not come from a request or the ban requests are turned off.</summary>
    /// <example>5</example>
    public int? BanRequestId { get; init; }
}
