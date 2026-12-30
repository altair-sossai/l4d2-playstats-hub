using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Models;

public class AbandonReport
{
    public required long CommunityId { get; init; }
    public string? Name { get; init; }
    public string? Map { get; init; }
    public required AbandonKind Kind { get; init; }
    public required int SecondsAgo { get; init; }
    public required string Reason { get; init; }
}
