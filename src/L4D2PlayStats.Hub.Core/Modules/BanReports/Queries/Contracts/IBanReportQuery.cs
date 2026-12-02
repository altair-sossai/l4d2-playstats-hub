using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;

/// <summary>
/// Reads the ban requests as an anonymous visitor sees them. Shared by the public API and, through the same rules, the page of a request.
/// </summary>
public interface IBanReportQuery
{
    /// <summary>A ban request made public, or null when it does not exist or only its author and the administrators can see it.</summary>
    Task<BanRequestResult?> PublicAsync(int reportId, CancellationToken cancellationToken = default);
}
