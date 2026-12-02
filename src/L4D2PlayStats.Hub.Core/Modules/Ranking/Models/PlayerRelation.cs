namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

public class PlayerRelation(long communityId)
{
    public long CommunityId { get; } = communityId;
    public int TogetherWins { get; set; }
    public int TogetherLosses { get; set; }
    public int TogetherGames => TogetherWins + TogetherLosses;
    public decimal TogetherWinRate => Rate(TogetherWins, TogetherGames);
    public decimal TogetherLossRate => Rate(TogetherLosses, TogetherGames);
    public int AgainstWins { get; set; }
    public int AgainstLosses { get; set; }
    public int AgainstGames => AgainstWins + AgainstLosses;
    public decimal AgainstWinRate => Rate(AgainstWins, AgainstGames);
    public decimal AgainstLossRate => Rate(AgainstLosses, AgainstGames);

    private static decimal Rate(int value, int games)
    {
        return games == 0 ? 0 : value / (decimal)games;
    }
}
