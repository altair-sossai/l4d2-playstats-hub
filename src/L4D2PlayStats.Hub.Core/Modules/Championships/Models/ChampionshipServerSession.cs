namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public class ChampionshipServerSession
{
    public required int ChampionshipId { get; init; }
    public required string ChampionshipName { get; init; }
    public required string ChampionshipSlug { get; init; }
    public required int SeriesId { get; init; }
    public required int ServerId { get; init; }
    public string? FirstMap { get; init; }
    public required bool AntiCheatRequired { get; init; }
    public required bool CloseSiteChat { get; init; }
    public required bool RestrictAccess { get; init; }
    public required IReadOnlyList<long> Players { get; init; }
    public required IReadOnlyList<long> Staff { get; init; }
    public required IReadOnlyDictionary<long, string> AntiCheatExemptions { get; init; }

    public IReadOnlyList<long> Allowed => [.. Players.Concat(Staff).Distinct()];

    public bool IsAllowed(long communityId)
    {
        return Players.Contains(communityId) || Staff.Contains(communityId);
    }
}
