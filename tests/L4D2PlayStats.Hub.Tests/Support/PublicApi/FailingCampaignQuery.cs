using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Queries.Contracts;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public class FailingCampaignQuery : ICampaignQuery
{
    public const string Secret = "connection string of the secret database";

    public Task<IReadOnlyList<CampaignResult>> ListAsync(CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(Secret);
    }
}
