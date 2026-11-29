using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Services;

public class NameRequestService(HubDbContext dbContext, HubState hubState, IClock clock, IForcedNameService forcedNameService, IForcedNameStore forcedNameStore, IActionPauseService pauseService, IBanService banService, INotificationService notifications) : INameRequestService
{
    public Task<Page<NameRequest>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        var query =
            from request in dbContext.NameRequests.AsNoTracking()
            join profile in dbContext.PlayerProfiles.AsNoTracking() on request.CommunityId equals profile.CommunityId into profiles
            from profile in profiles.DefaultIfEmpty()
            select new { Request = request, request.CommunityId, request.Name, Current = profile == null ? null : profile.DisplayName };

        return Ordered(search.Apply(query, row => row.CommunityId, row => row.Name, row => row.Current).Select(row => row.Request)).ToPageAsync(page, size, cancellationToken);
    }

    public Task<Page<NameRequest>> PageAsync(long communityId, int page, int size, CancellationToken cancellationToken = default)
    {
        return Ordered(dbContext.NameRequests.AsNoTracking().Where(request => request.CommunityId == communityId)).ToPageAsync(page, size, cancellationToken);
    }

    public Task<int> PendingAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.NameRequests.CountAsync(request => request.Status == NameRequestStatus.Pending, cancellationToken);
    }

    public Task<bool> IsPendingAsync(long communityId, CancellationToken cancellationToken = default)
    {
        return dbContext.NameRequests.AnyAsync(request => request.CommunityId == communityId && request.Status == NameRequestStatus.Pending, cancellationToken);
    }

    public async Task AskAsync(long communityId, string? name, CancellationToken cancellationToken = default)
    {
        if (await pauseService.IsPausedAsync(SiteAction.NameRequests, cancellationToken))
            throw new NameRequestException(AppConsts.NameRequestsPausedMessage);

        if (await banService.IsBannedAsync(communityId, BanScopes.NameRequests, cancellationToken))
            throw new NameRequestException(AppConsts.NameRequestsBannedMessage);

        var clean = Text.Clip(name, AppConsts.ForcedNameMaxLength) ?? throw new NameRequestException("Write the name you want to use.");

        if (forcedNameStore.Find(communityId) == clean)
            throw new NameRequestException("You already use this name.");

        await using (await hubState.LockAsync(cancellationToken))
        {
            if (await IsPendingAsync(communityId, cancellationToken))
                throw new NameRequestException("You already have a request waiting for the administration.");

            dbContext.NameRequests.Add(new NameRequest { CommunityId = communityId, Name = clean, Status = NameRequestStatus.Pending, CreatedAtUtc = clock.UtcNow });
            notifications.SendAdministrators(new NotificationMessage(NotificationTopic.ForcedNames, "{0} asked to change the name to {1}.", AppConsts.NameRequestsAdminPath, communityId, clean));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task CancelAsync(int requestId, long communityId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var request = await dbContext.NameRequests.FirstOrDefaultAsync(item => item.Id == requestId && item.CommunityId == communityId, cancellationToken);

            if (request is not { Status: NameRequestStatus.Pending })
                throw new NameRequestException("There is no request to cancel.");

            dbContext.NameRequests.Remove(request);
            notifications.SendAdministrators(new NotificationMessage(NotificationTopic.ForcedNames, "{0} cancelled the request to change the name to {1}.", AppConsts.NameRequestsAdminPath, communityId, request.Name));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task ApproveAsync(int requestId, long? answeredBy, CancellationToken cancellationToken = default)
    {
        var request = await AnswerAsync(requestId, NameRequestStatus.Approved, answeredBy, cancellationToken);

        await forcedNameService.SaveAsync(request.CommunityId, request.Name, answeredBy, cancellationToken);
    }

    public async Task RefuseAsync(int requestId, long? answeredBy, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var request = await AnswerAsync(requestId, NameRequestStatus.Refused, answeredBy, cancellationToken);

            notifications.Send(request.CommunityId, new NotificationMessage(NotificationTopic.ForcedNames, "The administration refused your request to change the name to {0}.", AppConsts.NameRequestsPath, request.Name));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<NameRequest> AnswerAsync(int requestId, NameRequestStatus status, long? answeredBy, CancellationToken cancellationToken)
    {
        var request = await dbContext.NameRequests.FirstOrDefaultAsync(item => item.Id == requestId, cancellationToken) ?? throw new NameRequestException("The request was not found.");

        if (request.Status != NameRequestStatus.Pending)
            throw new NameRequestException("The request was already answered.");

        request.Status = status;
        request.AnsweredAtUtc = clock.UtcNow;
        request.AnsweredBy = answeredBy;

        return request;
    }

    private static IQueryable<NameRequest> Ordered(IQueryable<NameRequest> requests)
    {
        return requests
            .OrderBy(request => request.Status == NameRequestStatus.Pending ? 0 : 1)
            .ThenByDescending(request => request.CreatedAtUtc)
            .ThenByDescending(request => request.Id);
    }
}
