using L4D2PlayStats.Hub.Core.Modules.Matches.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Models;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

// The buttons of the administrators on the page of a match and of a map. Links keeps the videos of the match. With Delete
// the statistics files go away and the matches around them are rebuilt, so the ranking, the players and the stars of the
// skins follow.
[Route(AppConsts.MatchesAdminUrl)]
[RequireModule(HubModule.Ranking)]
public class MatchesAdminController(
    IStatisticsService statisticsService,
    IMatchRecordingLinkService recordingLinkService,
    ICurrentUser currentUser,
    ILogger<MatchesAdminController> logger) : AdminControllerBase
{
    [HttpPost("{id:int}/links")]
    public Task<IActionResult> SaveLinks(int id, RecordingLinkType[]? type, string?[]? url, string?[]? channel, CancellationToken cancellationToken)
    {
        var types = type ?? [];
        var urls = url ?? [];
        var channels = channel ?? [];
        var links = urls.Select((address, index) => new RecordingLink(index < types.Length ? types[index] : (RecordingLinkType)(-1), address ?? string.Empty, channels.ElementAtOrDefault(index))).ToList();

        return RunAsync<MatchRecordingLinkException>(() => SaveLinksAsync(id, links, cancellationToken), () => Redirect(MatchLinks.Page(id)));
    }

    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await statisticsService.DeleteMatchAsync(id, cancellationToken);

        if (!result.Deleted)
        {
            Error(Message(result.Error!.Value, AppConsts.MatchDeletionNotFoundMessage));

            return Redirect(result.Error == MatchDeletionError.NotFound ? AppConsts.MatchesUrl : MatchLinks.Page(id));
        }

        logger.LogInformation("The administrator {Administrator} deleted the match {Match}", currentUser.CommunityId, id);
        TempData[AppConsts.MatchDeletedTempData] = AppConsts.MatchDeletedMessage;

        return Redirect(AppConsts.MatchesUrl);
    }

    [HttpPost("{id:int}/maps/{fileId:int}/delete")]
    public async Task<IActionResult> DeleteMap(int id, int fileId, CancellationToken cancellationToken)
    {
        var result = await statisticsService.DeleteFileAsync(fileId, cancellationToken);

        if (!result.Deleted)
        {
            Error(Message(result.Error!.Value, AppConsts.MapDeletionNotFoundMessage));

            return Redirect(result.Error == MatchDeletionError.NotFound ? MatchLinks.Page(id) : MatchLinks.Map(id, fileId));
        }

        logger.LogInformation("The administrator {Administrator} deleted the map {File} of the match {Match}", currentUser.CommunityId, fileId, id);
        TempData[AppConsts.MatchDeletedTempData] = AppConsts.MapDeletedMessage;

        return Redirect(result.MatchId == null ? AppConsts.MatchesUrl : MatchLinks.Page(result.MatchId.Value));
    }

    private async Task SaveLinksAsync(int id, List<RecordingLink> links, CancellationToken cancellationToken)
    {
        await recordingLinkService.SaveAsync(id, links, cancellationToken);

        logger.LogInformation("The administrator {Administrator} changed the links of the match {Match}", currentUser.CommunityId, id);
    }

    private static string Message(MatchDeletionError error, string notFound)
    {
        return error switch
        {
            MatchDeletionError.NotFound => notFound,
            MatchDeletionError.ChampionshipGame => AppConsts.MatchDeletionChampionshipMessage,
            _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
        };
    }
}
