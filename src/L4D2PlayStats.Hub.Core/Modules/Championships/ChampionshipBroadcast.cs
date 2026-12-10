namespace L4D2PlayStats.Hub.Core.Modules.Championships;

public class ChampionshipBroadcast
{
    public int Id { get; set; }
    public int ChampionshipId { get; set; }
    public string Title { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int Order { get; set; }
}
