namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipServerCandidate(int SeriesId, DateTime? ScheduledAtUtc, int TeamAId, int TeamBId, int? SeriesServerId, bool InProgress, int ChampionshipId, int? ChampionshipServerId, int MinutesBefore, int HoursAfter, int PlayersPerGame);
