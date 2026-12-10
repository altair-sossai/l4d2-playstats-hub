using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class CaptainTasks
{
    public static List<ChampionshipCaptainTask> Of(Championship championship, ChampionshipTeam team, DateTime now)
    {
        return CaptainChecklist.Of(championship, team, now).SelectMany(group => group.Items).Where(item => item.Task != null).Select(item => item.Task!).ToList();
    }
}
