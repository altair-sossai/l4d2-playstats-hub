namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The nearest scheduled series of all the running championships, shown in the banner at the top of the site.
/// </summary>
public record ChampionshipNextGame(int ChampionshipId, string Slug, string Championship, int SeriesId, DateTime ScheduledAtUtc, int TeamAId, string TeamA, string? FlagA, int TeamBId, string TeamB, string? FlagB);
