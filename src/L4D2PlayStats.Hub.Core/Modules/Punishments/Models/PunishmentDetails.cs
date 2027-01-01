namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Models;

public record PunishmentDetails(int Points, string? Reason, DateTime AppliesAtUtc, int? MatchId)
{
    public int? AbandonId { get; init; }
    public int? IncidentId { get; init; }
}
