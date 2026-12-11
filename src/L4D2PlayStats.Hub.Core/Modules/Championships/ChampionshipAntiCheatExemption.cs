namespace L4D2PlayStats.Hub.Core.Modules.Championships;

public class ChampionshipAntiCheatExemption
{
    public int Id { get; set; }
    public int ChampionshipId { get; set; }
    public long CommunityId { get; set; }
    public DateTime AddedAtUtc { get; set; }
}
