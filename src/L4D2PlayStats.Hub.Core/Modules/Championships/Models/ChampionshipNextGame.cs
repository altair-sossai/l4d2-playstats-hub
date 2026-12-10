namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipNextGame(int ChampionshipId, string Slug, string Championship, int SeriesId, DateTime ScheduledAtUtc, int TeamAId, string TeamA, string? FlagA, int TeamBId, string TeamB, string? FlagB);
