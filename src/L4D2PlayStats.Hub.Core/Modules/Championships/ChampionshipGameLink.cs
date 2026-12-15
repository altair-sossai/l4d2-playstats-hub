using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships;

public class ChampionshipGameLink
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public ChampionshipGameLinkType Type { get; set; }
    public string Url { get; set; } = null!;
    public int Order { get; set; }
}
