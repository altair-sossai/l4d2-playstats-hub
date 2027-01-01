using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Incidents;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Models;

/// <summary>A ban with everything the site knows about why it was given.</summary>
public class BanStory
{
    public required Ban Ban { get; init; }
    public Abandon? Abandon { get; init; }
    public Incident? Incident { get; init; }

    /// <summary>The request the ban came from. Null while only the administration may know that the request exists.</summary>
    public BanReport? Report { get; init; }

    /// <summary>The moment in the video of the broadcast. Null when the match was not being broadcast.</summary>
    public Clip? Clip { get; init; }

    public string? ServerName => Abandon?.GameServer?.Name ?? Incident?.GameServer?.Name ?? Clip?.Broadcast.ServerName ?? Ban.GameServerName;
    public string? Map => Abandon?.Map ?? Incident?.Map ?? Clip?.Map;
    public DateTime? HappenedAtUtc => Abandon?.LeftAtUtc ?? Incident?.HappenedAtUtc ?? Clip?.MomentAtUtc;
}
