using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipNextGame(int ChampionshipId, string Slug, string Championship, int SeriesId, DateTime ScheduledAtUtc, int TeamAId, string TeamA, string? FlagA, int TeamBId, string TeamB, string? FlagB)
{
    public IReadOnlyList<ChampionshipBroadcastLink> Broadcasts { get; init; } = [];

    public int BroadcastMinutesBefore { get; init; }

    public bool InProgress { get; init; }

    public bool OnAir(DateTime nowUtc)
    {
        return Broadcasts.Count > 0 && (InProgress || ChampionshipBroadcasts.IsOnAir(ScheduledAtUtc, BroadcastMinutesBefore, nowUtc));
    }
}
