using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Matches.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Services;

public class MatchRecordingLinkService(HubDbContext dbContext, HubState hubState) : IMatchRecordingLinkService
{
    public async Task SaveAsync(int matchId, IReadOnlyList<RecordingLink> links, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Matches.AnyAsync(match => match.Id == matchId, cancellationToken))
            throw new MatchRecordingLinkException("The match was not found. Reload the page and try again.");

        var next = RecordingLinks.Filled(links);

        if (RecordingLinks.Error(next) is { } error)
            throw new MatchRecordingLinkException(error);

        var current = await dbContext.MatchRecordingLinks.Where(link => link.MatchId == matchId).ToListAsync(cancellationToken);

        dbContext.MatchRecordingLinks.RemoveRange(current);
        dbContext.MatchRecordingLinks.AddRange(next.Select((link, index) => new MatchRecordingLink { MatchId = matchId, Type = link.Type, Url = link.Url, Channel = link.Channel, Order = index + 1 }));

        await dbContext.SaveChangesAsync(cancellationToken);

        hubState.DataChanged();
    }
}
