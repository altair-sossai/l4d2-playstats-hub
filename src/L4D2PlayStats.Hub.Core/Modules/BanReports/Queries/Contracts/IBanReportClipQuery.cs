namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;

/// <summary>
/// Answers what a ban request does to the clip that proves it.
/// </summary>
public interface IBanReportClipQuery
{
    /// <summary>The open request that keeps the author from changing the clip, or null when the author is free to change it.</summary>
    Task<int?> HoldingAsync(int clipId, long authorId, CancellationToken cancellationToken = default);

    /// <summary>Whether a request that everyone can read shows the clip.</summary>
    Task<bool> IsPublicAsync(int clipId, CancellationToken cancellationToken = default);
}
