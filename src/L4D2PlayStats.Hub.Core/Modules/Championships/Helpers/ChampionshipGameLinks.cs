namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipGameLinks
{
    public static List<ChampionshipGameLink> Ordered(ChampionshipGame game)
    {
        return game.Links.OrderBy(link => link.Order).ThenBy(link => link.Id).ToList();
    }
}
