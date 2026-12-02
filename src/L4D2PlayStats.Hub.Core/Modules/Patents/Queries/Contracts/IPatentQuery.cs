using L4D2PlayStats.Hub.Core.Modules.Patents.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Patents.Queries.Contracts;

/// <summary>
/// Reads the patents and how experience is earned. Shared by the patents page and the public API.
/// </summary>
public interface IPatentQuery
{
    /// <summary>The length of a season, the experience rules and every patent from the lowest level to the highest.</summary>
    Task<PatentScaleResult> ScaleAsync(CancellationToken cancellationToken = default);
}
