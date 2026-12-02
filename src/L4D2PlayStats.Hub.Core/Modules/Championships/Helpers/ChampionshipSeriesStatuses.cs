using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipSeriesStatuses
{
    public static ChampionshipSeriesStatus Of(ChampionshipSeries series)
    {
        if (series.Bye)
            return ChampionshipSeriesStatus.Bye;

        if (!series.HasTeams)
            return ChampionshipSeriesStatus.Waiting;

        if (series.Finished)
            return ChampionshipSeriesStatus.Finished;

        return series.Games.Any(game => game.IsPlayed || game.IsInProgress) ? ChampionshipSeriesStatus.InProgress : ChampionshipSeriesStatus.Pending;
    }
}
