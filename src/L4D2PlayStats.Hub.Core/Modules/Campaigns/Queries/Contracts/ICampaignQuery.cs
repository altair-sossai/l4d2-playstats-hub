using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries.Contracts;

/// <summary>
/// Reads the campaigns the site knows. Used by the public API.
/// </summary>
public interface ICampaignQuery
{
    /// <summary>Every campaign with its maps in order and its picture.</summary>
    Task<IReadOnlyList<CampaignResult>> ListAsync(CancellationToken cancellationToken = default);
}
