using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipStages
{
    public static List<ChampionshipStage> Ordered(Championship championship)
    {
        return championship.Stages.OrderBy(stage => stage.Order).ToList();
    }

    public static List<ChampionshipStage> WithStandings(Championship championship)
    {
        return [.. Ordered(championship).Where(stage => !stage.IsKnockout && stage.Generated)];
    }

    public static List<ChampionshipStage> WithBracket(Championship championship)
    {
        return [.. Ordered(championship).Where(stage => stage.IsKnockout && stage.Generated)];
    }

    public static List<ChampionshipStage> WithGames(Championship championship)
    {
        return [.. Ordered(championship).Where(stage => stage.Generated)];
    }

    public static List<ChampionshipGroup> Groups(ChampionshipStage stage)
    {
        return [.. stage.Groups.OrderBy(group => group.Order)];
    }

    public static List<ChampionshipSeries> BracketRound(ChampionshipStage stage, int round)
    {
        return [.. stage.Series.Where(series => series.Round == round && !series.ThirdPlace).OrderBy(series => series.Position)];
    }

    public static ChampionshipSeries? ThirdPlace(ChampionshipStage stage)
    {
        return stage.Series.FirstOrDefault(series => series.ThirdPlace);
    }

    public static bool IsFinished(ChampionshipStage stage)
    {
        return stage.Series.Where(series => !series.Bye).All(series => series.Finished);
    }

    public static int Rounds(ChampionshipStage stage)
    {
        return stage.Series.Count == 0 ? 0 : stage.Series.Max(series => series.Round);
    }

    public static ChampionshipStage Of(Championship championship, ChampionshipSeries series)
    {
        return championship.Stages.First(stage => stage.Id == series.StageId);
    }

    public static string? GroupName(ChampionshipStage stage, ChampionshipSeries series)
    {
        return series.GroupId == null ? null : stage.Groups.FirstOrDefault(group => group.Id == series.GroupId)?.Name;
    }

    public static List<ChampionshipStanding> Standings(ChampionshipStage stage, ChampionshipGroup group)
    {
        return StandingsCalculator.Calculate(stage, group.Teams.ToDictionary(team => team.TeamId, team => team.Seed), stage.Series.Where(series => series.GroupId == group.Id), stage.Penalties);
    }

    public static int Qualifiers(Championship championship, ChampionshipStage stage)
    {
        return ChampionshipStageService.Next(championship, stage) == null ? 0 : stage.Qualifiers;
    }

    public static List<ChampionshipSeries> Schedule(ChampionshipStage stage)
    {
        return stage.Series.Where(series => !series.Bye).OrderBy(series => series.Round).ThenBy(series => series.ThirdPlace).ThenBy(series => series.GroupId).ThenBy(series => series.Position).ToList();
    }
}
