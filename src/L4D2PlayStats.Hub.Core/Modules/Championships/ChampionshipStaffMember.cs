using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships;

public class ChampionshipStaffMember
{
    public int Id { get; set; }
    public int ChampionshipId { get; set; }
    public long CommunityId { get; set; }
    public ChampionshipStaffRole Role { get; set; }
    public DateTime AddedAtUtc { get; set; }
}
