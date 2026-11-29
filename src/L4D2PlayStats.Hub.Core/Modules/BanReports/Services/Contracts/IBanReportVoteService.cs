using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;

public interface IBanReportVoteService
{
    Task<BanReportTally> TallyAsync(int reportId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, BanReportTally>> TalliesAsync(IReadOnlyCollection<int> reportIds, CancellationToken cancellationToken = default);
    Task<Page<BanReportVote>> PageAsync(int reportId, int page, int size, CancellationToken cancellationToken = default);
    Task<BanReportVote?> OfVoterAsync(int reportId, long voterId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, bool>> AllOfVoterAsync(IReadOnlyCollection<int> reportIds, long voterId, CancellationToken cancellationToken = default);
    Task<Dictionary<long, HashSet<long>>> RelatedAsync(int reportId, CancellationToken cancellationToken = default);
    Task<string?> ObstacleAsync(BanReport report, long voterId, CancellationToken cancellationToken = default);
    Task VoteAsync(int reportId, long voterId, bool inFavor, CancellationToken cancellationToken = default);
    Task AnnulAsync(int reportId, int voteId, bool annulled, long? administratorId, CancellationToken cancellationToken = default);
}
