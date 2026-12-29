using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Queries;

public class MatchRecordingLinkQuery(HubDbContext dbContext) : IMatchRecordingLinkQuery
{
    public async Task<IReadOnlyDictionary<int, List<RecordingLink>>> FindAsync(IReadOnlyCollection<int> matchIds, CancellationToken cancellationToken = default)
    {
        var links = await dbContext.MatchRecordingLinks
            .AsNoTracking()
            .Where(link => matchIds.Contains(link.MatchId))
            .OrderBy(link => link.Order)
            .ToListAsync(cancellationToken);

        return links
            .GroupBy(link => link.MatchId)
            .ToDictionary(group => group.Key, group => group.Select(link => new RecordingLink(link.Type, link.Url, link.Channel)).ToList());
    }
}
