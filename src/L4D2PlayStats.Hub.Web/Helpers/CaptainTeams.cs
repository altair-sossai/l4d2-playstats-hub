using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Helpers;

/// <summary>
/// The teams the signed-in player leads, loaded once per request for the menu and the banner at the top of the page.
/// </summary>
public static class CaptainTeams
{
    private const string Key = "captain-teams";

    public static async Task<List<ChampionshipCaptainTeam>> OfAsync(HttpContext httpContext, IChampionshipCaptainService captains, long? communityId)
    {
        if (communityId == null)
            return [];

        if (httpContext.Items.TryGetValue(Key, out var cached) && cached is List<ChampionshipCaptainTeam> teams)
            return teams;

        teams = await captains.TeamsAsync(communityId.Value, httpContext.RequestAborted);
        httpContext.Items[Key] = teams;

        return teams;
    }
}
