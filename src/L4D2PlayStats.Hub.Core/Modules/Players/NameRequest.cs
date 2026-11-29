using L4D2PlayStats.Hub.Core.Modules.Players.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Players;

public class NameRequest
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public string Name { get; set; } = null!;
    public NameRequestStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? AnsweredAtUtc { get; set; }
    public long? AnsweredBy { get; set; }
}
