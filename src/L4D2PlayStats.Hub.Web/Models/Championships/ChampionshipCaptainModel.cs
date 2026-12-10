using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

public class ChampionshipCaptainModel
{
    public required ChampionshipPageModel Page { get; init; }
    public required ChampionshipTeam Team { get; init; }
    public required bool Captain { get; init; }
    public required List<ChampionshipChecklistGroup> Checklist { get; init; }
    public required ChampionshipDraftBoardModel Board { get; init; }

    public List<ChampionshipCaptainTask> Tasks => Checklist.SelectMany(group => group.Items).Where(item => item.Task != null).Select(item => item.Task!).ToList();

    public Championship Championship => Page.Championship;

    public List<long> Leaders(int? teamId)
    {
        var team = Page.Team(teamId);

        return team == null ? [] : new[] { team.CaptainCommunityId, team.ViceCaptainCommunityId }.OfType<long>().Distinct().ToList();
    }

    public string Url => ChampionshipUrls.Captain(Championship.Slug);

    public List<ChampionshipSeries> Series => Page.AllSeries.Where(series => series is { Bye: false } && series.HasTeams && series.Has(Team.Id)).OrderBy(series => series.Finished).ThenBy(series => series.ScheduledAtUtc ?? DateTime.MaxValue).ThenBy(series => series.Round).ToList();

    public List<ChampionshipCaptainTask> TasksOf(ChampionshipSeries series)
    {
        return Tasks.Where(task => task.SeriesId == series.Id).ToList();
    }
}
