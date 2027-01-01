namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Models;

public class PenaltyOrder
{
    public required long CommunityId { get; init; }
    public string? Name { get; init; }
    public required int Points { get; init; }
    public required int BanInHours { get; init; }
    public required string Reason { get; init; }
    public required DateTime AppliesAtUtc { get; init; }
    public required PenaltySource Source { get; init; }
}
