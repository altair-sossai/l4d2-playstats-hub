using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents;

public class Incident
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public string? Name { get; set; }
    public int GameServerId { get; set; }
    public GameServer? GameServer { get; set; }
    public string? Map { get; set; }
    public IncidentKind Kind { get; set; }
    public PenaltyStatus Status { get; set; }
    public DateTime HappenedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Details { get; set; } = null!;
    public int? ClipId { get; set; }
    public Clip? Clip { get; set; }
    public int Step { get; set; }
    public int Points { get; set; }
    public int BanInHours { get; set; }
    public long? RevokedByCommunityId { get; set; }
    public string? RevokedByName { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }

    public IncidentDetails ReadDetails()
    {
        return JsonSerializer.Deserialize<IncidentDetails>(Details) ?? new IncidentDetails();
    }
}
