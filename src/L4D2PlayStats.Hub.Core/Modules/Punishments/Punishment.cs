using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments;

public class Punishment
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public int Points { get; set; }
    public string? Reason { get; set; }
    public DateTime AppliesAtUtc { get; set; }
    public int? MatchId { get; set; }
    public int? AbandonId { get; set; }
    public int? IncidentId { get; set; }
    public PunishmentStatus Status { get; set; }
    public long? CreatedByCommunityId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public long? UpdatedByCommunityId { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public long? RemovedByCommunityId { get; set; }
    public DateTime? RemovedAtUtc { get; set; }
    public string? RemovalReason { get; set; }
}
