using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

public record BanProposal(BanScopes Scopes, int? Minutes, DateTime? EndsAtUtc, string? Reason)
{
    public DateTime? EndsAt(DateTime now)
    {
        return EndsAtUtc ?? (Minutes > 0 ? now.AddMinutes(Minutes.Value) : null);
    }
}
