using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipFinales
{
    public const int MinimumMapsWithoutFinale = 4;

    public static bool Plays(Championship championship, ChampionshipSeries series)
    {
        return series.PlayFinale ?? championship.PlayFinale;
    }

    public static int Maps(int campaignMaps, bool finale)
    {
        return finale || campaignMaps <= MinimumMapsWithoutFinale ? campaignMaps : campaignMaps - 1;
    }

    public static ChampionshipFinale Of(bool? playFinale)
    {
        return playFinale switch
        {
            true => ChampionshipFinale.With,
            false => ChampionshipFinale.Without,
            _ => ChampionshipFinale.Championship
        };
    }

    public static bool? Value(ChampionshipFinale finale)
    {
        return finale switch
        {
            ChampionshipFinale.With => true,
            ChampionshipFinale.Without => false,
            _ => null
        };
    }
}
