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
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Services;

public class StreamChannelService(HubDbContext dbContext, HubState hubState, IClock clock, IMemoryCache memoryCache, IBanService banService, INotificationService notifications) : IStreamChannelService
{
    private const string CacheKey = "stream_channels";

    public Task<List<StreamChannel>> MineAsync(long communityId, CancellationToken cancellationToken = default)
    {
        return dbContext.StreamChannels.AsNoTracking().Where(channel => channel.CommunityId == communityId).OrderBy(channel => channel.Platform).ToListAsync(cancellationToken);
    }

    public async Task<Page<StreamChannelRow>> PageAsync(StreamChannelsQuery query, int page, int size, CancellationToken cancellationToken = default)
    {
        var rows =
            from channel in dbContext.StreamChannels.AsNoTracking()
            join profile in dbContext.PlayerProfiles.AsNoTracking() on channel.CommunityId equals profile.CommunityId into profiles
            from profile in profiles.DefaultIfEmpty()
            select new { Row = channel, channel.CommunityId, Name = profile == null ? null : profile.DisplayName, Approved = channel.Channel, Requested = channel.RequestedChannel };

        if (query.WaitingOnly)
            rows = rows.Where(row => row.Row.Request != null);

        var found = await query.Search
            .Apply(rows, row => row.CommunityId, row => row.Name, row => row.Approved, row => row.Requested)
            .OrderBy(row => row.Row.Request == null ? 1 : 0)
            .ThenBy(row => row.Row.RequestedAtUtc)
            .ThenByDescending(row => row.Row.Id)
            .ToPageAsync(page, size, cancellationToken);

        return found.Map(row => new StreamChannelRow(row.Row, row.Name));
    }

    public Task<int> WaitingAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.StreamChannels.CountAsync(channel => channel.Request != null, cancellationToken);
    }

    public async Task<Dictionary<long, List<StreamChannelLink>>> VisibleAsync(IReadOnlyCollection<long> communityIds, CancellationToken cancellationToken = default)
    {
        var all = await ApprovedAsync(cancellationToken);
        var found = communityIds.Distinct().Where(all.ContainsKey).ToList();

        if (found.Count == 0)
            return [];

        var banned = await banService.BannedAsync(found, BanScopes.StreamChannels, cancellationToken);

        return found.Where(id => !banned.Contains(id)).ToDictionary(id => id, id => all[id]);
    }

    public async Task AskAsync(long communityId, StreamPlatform platform, string? link, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(platform) || !StreamLinks.TryParse(platform, link, out var parsed))
            throw new StreamChannelException(AppConsts.StreamChannelInvalidMessage);

        await NotBannedAsync(communityId, cancellationToken);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await FindAsync(communityId, platform, cancellationToken);

            if (channel?.Request != null)
                throw new StreamChannelException(AppConsts.StreamChannelWaitingMessage);

            if (channel?.Channel == parsed)
                throw new StreamChannelException(AppConsts.StreamChannelSameMessage);

            if (await TakenAsync(communityId, platform, parsed, cancellationToken))
                throw new StreamChannelException(AppConsts.StreamChannelTakenMessage);

            if (channel == null)
            {
                channel = new StreamChannel { CommunityId = communityId, Platform = platform };
                dbContext.StreamChannels.Add(channel);
            }

            var request = channel.Channel == null ? StreamChannelRequest.Add : StreamChannelRequest.Replace;

            Ask(channel, request, parsed);
            notifications.SendAdministrators(new NotificationMessage(NotificationTopic.StreamChannels, StreamChannelTexts.Asked(request), AppConsts.StreamChannelsAdminPath, communityId, platform, StreamLinks.Text(platform, parsed)));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public Task HideAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default)
    {
        return ChangeApprovedAsync(communityId, platform, true, cancellationToken);
    }

    public async Task ShowAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default)
    {
        await NotBannedAsync(communityId, cancellationToken);
        await ChangeApprovedAsync(communityId, platform, false, cancellationToken);
    }

    public async Task RemoveAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await FindAsync(communityId, platform, cancellationToken) ?? throw new StreamChannelException(AppConsts.StreamChannelNotFoundMessage);

            dbContext.StreamChannels.Remove(channel);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        Changed();
    }

    public async Task ApproveAsync(int channelId, long? answeredBy, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await WaitingAsync(channelId, cancellationToken);
            var request = channel.Request!.Value;
            var subject = channel.Subject()!;

            if (await TakenAsync(channel.CommunityId, channel.Platform, channel.RequestedChannel!, cancellationToken, true))
                throw new StreamChannelException(AppConsts.StreamChannelTakenMessage);

            channel.Channel = channel.RequestedChannel;
            channel.ApprovedAtUtc = clock.UtcNow;
            channel.ApprovedBy = answeredBy;
            ClearRequest(channel);
            ClearRefusal(channel);
            notifications.Send(channel.CommunityId, new NotificationMessage(NotificationTopic.StreamChannels, StreamChannelTexts.Approved(request), AppConsts.StreamChannelsPath, channel.Platform, subject.Text));

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        Changed();
    }

    public async Task RefuseAsync(int channelId, string? reason, long? answeredBy, CancellationToken cancellationToken = default)
    {
        var clean = Text.Clip(reason, AppConsts.StreamChannelReasonMaxLength);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await WaitingAsync(channelId, cancellationToken);
            var subject = channel.Subject()!;

            channel.RefusedRequest = channel.Request;
            channel.RefusedChannel = subject.Channel;
            channel.RefusalReason = clean;
            channel.RefusedAtUtc = clock.UtcNow;
            channel.RefusedBy = answeredBy;
            ClearRequest(channel);
            notifications.Send(channel.CommunityId, Refusal(channel.Platform, subject.Text, clean));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RevokeAsync(int channelId, string? reason, CancellationToken cancellationToken = default)
    {
        var clean = Text.Clip(reason, AppConsts.StreamChannelReasonMaxLength);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await dbContext.StreamChannels.FirstOrDefaultAsync(item => item.Id == channelId, cancellationToken) ?? throw new StreamChannelException(AppConsts.StreamChannelNotFoundMessage);
            var subject = channel.Subject()!;

            dbContext.StreamChannels.Remove(channel);
            notifications.Send(channel.CommunityId, clean == null
                ? new NotificationMessage(NotificationTopic.StreamChannels, "The administration removed your {0} channel {1}.", AppConsts.StreamChannelsPath, channel.Platform, subject.Text)
                : new NotificationMessage(NotificationTopic.StreamChannels, "The administration removed your {0} channel {1}: {2}", AppConsts.StreamChannelsPath, channel.Platform, subject.Text, clean));

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        Changed();
    }

    private async Task ChangeApprovedAsync(long communityId, StreamPlatform platform, bool hidden, CancellationToken cancellationToken)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var channel = await FindAsync(communityId, platform, cancellationToken);

            if (channel?.Channel == null)
                throw new StreamChannelException(AppConsts.StreamChannelNothingApprovedMessage);

            if (channel.Hidden == hidden)
                throw new StreamChannelException(hidden ? AppConsts.StreamChannelAlreadyHiddenMessage : AppConsts.StreamChannelNotHiddenMessage);

            channel.Hidden = hidden;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        Changed();
    }

    private async Task NotBannedAsync(long communityId, CancellationToken cancellationToken)
    {
        if (await banService.IsBannedAsync(communityId, BanScopes.StreamChannels, cancellationToken))
            throw new StreamChannelException(AppConsts.StreamChannelsBannedMessage);
    }

    private Task<StreamChannel?> FindAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken)
    {
        return dbContext.StreamChannels.FirstOrDefaultAsync(channel => channel.CommunityId == communityId && channel.Platform == platform, cancellationToken);
    }

    private async Task<StreamChannel> WaitingAsync(int channelId, CancellationToken cancellationToken)
    {
        var channel = await dbContext.StreamChannels.FirstOrDefaultAsync(item => item.Id == channelId, cancellationToken) ?? throw new StreamChannelException(AppConsts.StreamChannelNotFoundMessage);

        if (channel.Request == null)
            throw new StreamChannelException(AppConsts.StreamChannelNothingWaitingMessage);

        return channel;
    }

    private Task<bool> TakenAsync(long communityId, StreamPlatform platform, string channel, CancellationToken cancellationToken, bool approvedOnly = false)
    {
        return dbContext.StreamChannels.AnyAsync(item => item.CommunityId != communityId && item.Platform == platform && (item.Channel == channel || (!approvedOnly && item.RequestedChannel == channel)), cancellationToken);
    }

    private void Ask(StreamChannel channel, StreamChannelRequest request, string? requested)
    {
        channel.Request = request;
        channel.RequestedChannel = requested;
        channel.RequestedAtUtc = clock.UtcNow;
        ClearRefusal(channel);
    }

    private static void ClearRequest(StreamChannel channel)
    {
        channel.Request = null;
        channel.RequestedChannel = null;
        channel.RequestedAtUtc = null;
    }

    private static void ClearRefusal(StreamChannel channel)
    {
        channel.RefusedRequest = null;
        channel.RefusedChannel = null;
        channel.RefusalReason = null;
        channel.RefusedAtUtc = null;
        channel.RefusedBy = null;
    }

    private static NotificationMessage Refusal(StreamPlatform platform, string channel, string? reason)
    {
        return reason == null
            ? new NotificationMessage(NotificationTopic.StreamChannels, "The administration refused your request about the {0} channel {1}.", AppConsts.StreamChannelsPath, platform, channel)
            : new NotificationMessage(NotificationTopic.StreamChannels, "The administration refused your request about the {0} channel {1}: {2}", AppConsts.StreamChannelsPath, platform, channel, reason);
    }

    private async Task<Dictionary<long, List<StreamChannelLink>>> ApprovedAsync(CancellationToken cancellationToken)
    {
        var approved = await memoryCache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(AppConsts.SettingsCacheInMinutes);

            var rows = await dbContext.StreamChannels.AsNoTracking()
                .Where(channel => channel.Channel != null && !channel.Hidden)
                .OrderBy(channel => channel.Platform)
                .Select(channel => new { channel.CommunityId, channel.Platform, channel.Channel })
                .ToListAsync(cancellationToken);

            return rows.GroupBy(row => row.CommunityId).ToDictionary(group => group.Key, group => group.Select(row => new StreamChannelLink(row.Platform, row.Channel!)).ToList());
        });

        return approved!;
    }

    private void Changed()
    {
        memoryCache.Remove(CacheKey);
        hubState.ContentChanged();
    }
}
