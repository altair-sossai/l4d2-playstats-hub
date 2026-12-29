using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Queries;

public class MatchVideoQuery(HubDbContext dbContext, ISettingsService settingsService) : IMatchVideoQuery
{
    public async Task<IReadOnlyDictionary<int, MatchVideo>> FindAsync(IReadOnlyCollection<MatchResult> matches, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);
        var timed = matches.Where(match => match is { MatchStartIsUtc: true, MatchEnd: not null }).ToList();
        var videos = new Dictionary<int, MatchVideo>();

        if (!settings.MatchVideosShown || timed.Count == 0)
            return videos;

        var broadcasts = await BroadcastsAsync(timed, cancellationToken);

        var recorded = timed
            .Select(match => new { Match = match, Broadcast = Showing(match, broadcasts) })
            .Where(found => found.Broadcast != null)
            .ToList();

        var pauses = await PausesAsync([.. recorded.Select(found => found.Match.Id)], cancellationToken);

        foreach (var found in recorded)
        {
            // The plugin moves the start of a half forward by the time it was paused, and the video goes on during a pause.
            var start = found.Match.MatchStart - pauses.GetValueOrDefault(found.Match.Id);

            if (BroadcastTimeline.PositionInSeconds(found.Broadcast!, start) is not { } position)
                continue;

            var second = (int)Math.Floor(position + settings.PositionAdjustmentInSeconds - settings.MatchVideoLeadInSeconds);

            videos[found.Match.Id] = new MatchVideo(found.Broadcast!.VideoId, Math.Max(0, second));
        }

        return videos;
    }

    private async Task<List<Broadcast>> BroadcastsAsync(List<MatchResult> matches, CancellationToken cancellationToken)
    {
        var serverIds = matches.Select(match => match.GameServerId).Distinct().ToList();
        var from = matches.Min(match => match.MatchStart);
        var to = matches.Max(match => match.MatchEnd)!.Value;

        return await dbContext.Broadcasts
            .AsNoTracking()
            .Include(broadcast => broadcast.Marks)
            .Where(broadcast => broadcast.GameServerId != null && serverIds.Contains(broadcast.GameServerId.Value) && broadcast.RecordedUntilUtc > from && broadcast.Marks.Any(mark => mark.CapturedAtUtc < to))
            .ToListAsync(cancellationToken);
    }

    private static Broadcast? Showing(MatchResult match, List<Broadcast> broadcasts)
    {
        return broadcasts
            .Where(broadcast => broadcast.GameServerId == match.GameServerId && broadcast.RecordedUntilUtc > match.MatchStart && broadcast.Marks.Any(mark => mark.CapturedAtUtc < match.MatchEnd))
            .MinBy(broadcast => broadcast.Marks.Min(mark => mark.CapturedAtUtc));
    }

    private async Task<Dictionary<int, TimeSpan>> PausesAsync(List<int> matchIds, CancellationToken cancellationToken)
    {
        if (matchIds.Count == 0)
            return [];

        var files = await dbContext.StatisticsFiles
            .AsNoTracking()
            .Where(file => file.MatchId != null && matchIds.Contains(file.MatchId.Value) && file.FileDate == file.Match!.FirstFileDate)
            .Select(file => new { MatchId = file.MatchId!.Value, file.Content })
            .ToListAsync(cancellationToken);

        return files
            .GroupBy(file => file.MatchId)
            .ToDictionary(group => group.Key, group => FirstHalfPause(group.First().Content));
    }

    private static TimeSpan FirstHalfPause(string content)
    {
        if (!ParsedStatistics.TryParse(content, out var statistics))
            return TimeSpan.Zero;

        var firstHalf = statistics!.Halves
            .Select(half => half.RoundHalf)
            .Where(half => half?.StartTime != null)
            .MinBy(half => half!.StartTime);

        return firstHalf?.PauseElapsed ?? TimeSpan.Zero;
    }
}
