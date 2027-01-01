using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

/// <summary>
/// The time limits of the captains to veto and to choose the campaigns of a series, counted back from its date.
/// After a limit the site draws what is still missing.
/// </summary>
public static class ChampionshipPickDeadlines
{
    public static DateTime? Veto(Championship championship, ChampionshipStage stage, ChampionshipSeries series)
    {
        if (!stage.Veto)
            return null;

        return At(championship, series, Math.Max(championship.VetoHoursBefore, championship.PickHoursBefore));
    }

    public static DateTime? Pick(Championship championship, ChampionshipStage stage, ChampionshipSeries series)
    {
        if (stage.CampaignRule != ChampionshipCampaignRule.Picks)
            return null;

        return At(championship, series, championship.PickHoursBefore);
    }

    public static bool VetoClosed(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime nowUtc)
    {
        return Veto(championship, stage, series) is { } deadline && deadline <= nowUtc;
    }

    public static bool PickClosed(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime nowUtc)
    {
        return Pick(championship, stage, series) is { } deadline && deadline <= nowUtc;
    }

    public static bool VetoMissing(ChampionshipSeries series, bool teamA)
    {
        return (teamA ? series.TeamAVetoCampaignId : series.TeamBVetoCampaignId) == null;
    }

    public static bool Started(ChampionshipSeries series)
    {
        return series.Games.Any(game => game.IsPlayed || game.IsInProgress);
    }

    /// <summary>
    /// The games of the series whose campaign a team still has to choose.
    /// </summary>
    public static List<ChampionshipGame> PicksMissing(ChampionshipSeries series)
    {
        return series.Games
            .Where(game => game is { Status: ChampionshipGameStatus.Pending, CampaignId: null } && GamePlan.PickedByTeamA(game, series.BestOf) != null)
            .OrderBy(game => game.Number)
            .ToList();
    }

    /// <summary>
    /// Whether the site would draw something of this series now.
    /// </summary>
    public static bool Due(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime nowUtc)
    {
        if (!Applies(championship, series))
            return false;

        if (VetoDue(championship, stage, series, nowUtc))
            return true;

        return Pick(championship, stage, series) is { } pick && pick <= nowUtc && PicksMissing(series).Count > 0;
    }

    public static bool VetoDue(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime nowUtc)
    {
        return Applies(championship, series)
               && !Started(series)
               && Veto(championship, stage, series) is { } veto && veto <= nowUtc
               && (VetoMissing(series, true) || VetoMissing(series, false));
    }

    /// <summary>
    /// Whether the site would draw vetoes as soon as the series were scheduled for this date: the limit would
    /// already be past, so the captains would have no time to veto.
    /// </summary>
    public static bool VetoesDrawnAtOnce(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime scheduledAtUtc, DateTime nowUtc)
    {
        return Draws(championship)
               && stage.Veto
               && !Started(series)
               && (VetoMissing(series, true) || VetoMissing(series, false))
               && scheduledAtUtc.AddHours(-Math.Max(championship.VetoHoursBefore, championship.PickHoursBefore)) <= nowUtc;
    }

    /// <summary>
    /// The same for the campaigns the teams still have to choose.
    /// </summary>
    public static bool PicksDrawnAtOnce(Championship championship, ChampionshipStage stage, ChampionshipSeries series, DateTime scheduledAtUtc, DateTime nowUtc)
    {
        return Draws(championship)
               && stage.CampaignRule == ChampionshipCampaignRule.Picks
               && PicksMissing(series).Count > 0
               && scheduledAtUtc.AddHours(-championship.PickHoursBefore) <= nowUtc;
    }

    private static bool Applies(Championship championship, ChampionshipSeries series)
    {
        return Draws(championship)
               && series is { Finished: false, Walkover: false, Bye: false, ScheduledAtUtc: not null }
               && series.HasTeams;
    }

    private static bool Draws(Championship championship)
    {
        return championship is { PickDeadlines: true, Status: ChampionshipStatus.Running, CaptainsPaused: false };
    }

    private static DateTime? At(Championship championship, ChampionshipSeries series, int hoursBefore)
    {
        return championship.PickDeadlines && series.ScheduledAtUtc is { } scheduled ? scheduled.AddHours(-hoursBefore) : null;
    }
}
