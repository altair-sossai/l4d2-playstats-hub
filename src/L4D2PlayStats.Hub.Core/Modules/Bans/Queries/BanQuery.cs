using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Queries;

public class BanQuery(IBanService banService, IDisplayNameStore displayNames, ISettingsService settingsService) : IBanQuery
{
    public async Task<Page<BanResult>> ActiveAsync(string? search, int page, int size, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var requests = modules.IsEnabled(HubModule.BanRequests);
        var bans = await banService.PageAsync(BanLists.Public(search), page, size, cancellationToken);

        return ResultPages.Requested(bans, page, ban => new BanResult
        {
            Id = ban.Id,
            Player = PlayerResults.Reference(ban.CommunityId, ban.ShownName(displayNames)),
            Reason = ResultTexts.OrNull(ban.Reason),
            BannedAt = ResultDates.Utc(ban.CreatedAtUtc),
            EndsAt = ResultDates.Utc(ban.EndsAtUtc),
            IsPermanent = ban.EndsAtUtc == null,
            Origin = ban.Origin(),
            BanRequestId = requests ? ban.ReportId : null
        });
    }
}
