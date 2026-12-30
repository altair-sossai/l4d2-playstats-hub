using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public class AbandonServerCommand
{
    public string? CommunityId { get; init; }
    public string? Name { get; init; }
    public string? Map { get; init; }
    public AbandonKind? Kind { get; init; }
    public int SecondsAgo { get; init; }
}
