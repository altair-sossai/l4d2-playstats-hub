using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Models;

public record BanRequest(long CommunityId, string? Name, DateTime? EndsAtUtc, string? Reason, int? RelatedToBanId = null)
{
    public BanScopes Scopes { get; init; } = BanScopes.Servers;
    public int? ReportId { get; init; }
    public int? AbandonId { get; init; }
    public int? IncidentId { get; init; }
    public bool OnlyMissingScopes { get; init; }
}
