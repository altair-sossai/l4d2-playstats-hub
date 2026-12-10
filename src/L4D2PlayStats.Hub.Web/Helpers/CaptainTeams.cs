using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class CaptainTeams
{
    public static async Task<List<ChampionshipCaptainTeam>> OfAsync(HttpContext httpContext, IChampionshipCaptainService captains, long? communityId)
    {
        if (communityId == null)
            return [];

        if (httpContext.Items.TryGetValue(AppConsts.CaptainTeamsItemKey, out var cached) && cached is List<ChampionshipCaptainTeam> teams)
            return teams;

        teams = await captains.TeamsAsync(communityId.Value, httpContext.RequestAborted);
        httpContext.Items[AppConsts.CaptainTeamsItemKey] = teams;

        return teams;
    }
}
