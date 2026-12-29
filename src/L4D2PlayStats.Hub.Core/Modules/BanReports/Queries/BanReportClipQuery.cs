using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Queries;

public class BanReportClipQuery(HubDbContext dbContext) : IBanReportClipQuery
{
    // Until the administration publishes a request, only whoever made it may learn that it exists: the author of a clip used by someone else is not held.
    public Task<int?> HoldingAsync(int clipId, long authorId, CancellationToken cancellationToken = default)
    {
        return dbContext.Set<BanReport>()
            .Where(report => report.ClipId == clipId && report.OpenCommunityId != null && (report.PublishedAtUtc != null || report.RequestedBy == authorId))
            .OrderBy(report => report.Id)
            .Select(report => (int?)report.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsPublicAsync(int clipId, CancellationToken cancellationToken = default)
    {
        return dbContext.Set<BanReport>().AnyAsync(report => report.ClipId == clipId && report.PublishedAtUtc != null, cancellationToken);
    }
}
