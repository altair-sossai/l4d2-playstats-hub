using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Enums;
using L4D2PlayStats.Hub.Core.Modules.Clips.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Services;

public class ClipService(
    HubDbContext dbContext,
    HubState hubState,
    IClock clock,
    ISettingsService settingsService,
    ICampaignService campaignService,
    IGameServerPresence presence,
    ILiveServerStore liveServerStore,
    ILiveSettings liveSettings,
    IBanReportClipQuery banReportClipQuery,
    INotificationService notifications) : IClipService
{
    public async Task<ClipRequestResult> RequestAsync(GameServer server, ClipCommand command, CancellationToken cancellationToken = default)
    {
        // The moment is when the command arrives, not when the site has the time to write it.
        var moment = clock.UtcNow;
        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);

        if (command.Team == LiveTeam.Spectator && !settings.SpectatorsAllowed)
            return new ClipRequestResult
            {
                Status = ClipRequestStatus.SpectatorsNotAllowed
            };

        var scene = await SceneAsync(server, cancellationToken);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var broadcast = await BroadcastAsync(server, scene, cancellationToken);

            if (broadcast == null)
                return new ClipRequestResult
                {
                    Status = ClipRequestStatus.NoBroadcast
                };

            var own = dbContext.Clips.Where(item => item.CommunityId == command.CommunityId && !item.Automatic);
            var last = await own.MaxAsync(item => (DateTime?)item.MomentAtUtc, cancellationToken);
            var wait = last?.AddSeconds(settings.CooldownInSeconds) - moment;

            if (wait > TimeSpan.Zero)
            {
                return new ClipRequestResult
                {
                    Status = ClipRequestStatus.Cooldown,
                    WaitInSeconds = (int)Math.Ceiling(wait.Value.TotalSeconds)
                };
            }

            // The matches of a night share one broadcast, and the campaign tells one from the next.
            if (settings.MaximumPerMatch > 0 && await own.CountAsync(item => item.BroadcastId == broadcast.Id && item.Campaign == scene.Campaign, cancellationToken) >= settings.MaximumPerMatch)
            {
                return new ClipRequestResult
                {
                    Status = ClipRequestStatus.LimitReached,
                    Maximum = settings.MaximumPerMatch
                };
            }

            var clip = Build(server, broadcast, scene, command, settings, moment);

            clip.PublishedAtUtc = settings.PublishedAtOnce ? moment : null;
            dbContext.Clips.Add(clip);

            await dbContext.SaveChangesAsync(cancellationToken);

            return new ClipRequestResult
            {
                Status = ClipRequestStatus.Created,
                Clip = clip
            };
        }
    }

    public async Task<Clip?> RecordAsync(GameServer server, ClipCommand command, DateTime moment, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        var scene = await SceneAsync(server, cancellationToken);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var broadcast = await BroadcastAsync(server, scene, cancellationToken);

            if (broadcast == null)
                return null;

            var clip = Build(server, broadcast, scene, command, settings, moment);

            clip.Automatic = true;
            dbContext.Clips.Add(clip);

            await dbContext.SaveChangesAsync(cancellationToken);

            return clip;
        }
    }

    public async Task<IReadOnlyDictionary<GameMoment, Clip>> CutsAsync(IReadOnlyCollection<GameMoment> moments, CancellationToken cancellationToken = default)
    {
        var cuts = new Dictionary<GameMoment, Clip>();

        if (moments.Count == 0)
            return cuts;

        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        var serverIds = moments.Select(moment => moment.GameServerId).Distinct().ToList();
        var from = moments.Min(moment => moment.HappenedAtUtc).AddSeconds(-AppConsts.GameServerBroadcastMaxDelayInSeconds - settings.AvailabilityMarginInSeconds);
        var to = moments.Max(moment => moment.HappenedAtUtc);

        var broadcasts = await dbContext.Broadcasts
            .AsNoTracking()
            .Include(broadcast => broadcast.GameServer)
            .Include(broadcast => broadcast.Marks)
            .Where(broadcast => broadcast.GameServerId != null && serverIds.Contains(broadcast.GameServerId.Value) && broadcast.RecordedUntilUtc >= from && broadcast.Marks.Any(mark => mark.CapturedAtUtc <= to))
            .ToListAsync(cancellationToken);

        foreach (var moment in moments)
        {
            var broadcast = broadcasts
                .Where(item => item.GameServerId == moment.GameServerId && Shows(item, settings, moment.HappenedAtUtc))
                .MaxBy(item => item.CreatedAtUtc);

            if (broadcast == null)
                continue;

            cuts[moment] = new Clip
            {
                Broadcast = broadcast,
                MomentAtUtc = moment.HappenedAtUtc,
                SecondsBefore = settings.SecondsBefore,
                SecondsAfter = settings.SecondsAfter,
                ReadyAtUtc = ReadyAt(broadcast.GameServer!, settings, moment.HappenedAtUtc)
            };
        }

        return cuts;
    }

    public async Task<bool> SetCameraAsync(GameServer server, int clipId, IReadOnlyCollection<CameraStretch> stretches, CancellationToken cancellationToken = default)
    {
        var valid = stretches
            .Where(stretch => SteamIds.IsValid(stretch.CommunityId) && stretch.To > stretch.From)
            .Take(AppConsts.ClipCameraMaxStretches)
            .ToList();

        await using (await hubState.LockAsync(cancellationToken))
        {
            var clip = await dbContext.Clips.FirstOrDefaultAsync(item => item.Id == clipId && item.Broadcast.GameServerId == server.Id, cancellationToken);

            if (clip == null)
                return false;

            clip.Camera = valid.Count == 0 ? null : JsonSerializer.Serialize(valid);

            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    public async Task<int> PrepareAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;

        if (!await dbContext.Clips.AnyAsync(clip => !clip.Prepared && clip.ReadyAtUtc <= now, cancellationToken))
            return 0;

        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        List<Clip> clips;

        await using (await hubState.LockAsync(cancellationToken))
        {
            clips = await dbContext.Clips
                .Include(clip => clip.Broadcast)
                .Where(clip => !clip.Prepared && clip.ReadyAtUtc <= now)
                .ToListAsync(cancellationToken);

            foreach (var clip in clips)
            {
                clip.Prepared = true;
                clip.Feed = ClipTimeline.Write(Feed(clip, settings));

                // The player does not learn of a clip made by the site: it is for the administration to judge what happened.
                if (clip.Automatic)
                    continue;

                notifications.Send(clip.CommunityId, new NotificationMessage(NotificationTopic.Clips, "Your clip of {0} is ready: watch it, describe it and choose who can see it.", $"{AppConsts.ClipsPath}/{clip.Id}", clip.Place));
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (clips.Any(clip => clip.Published))
            hubState.ContentChanged();

        return clips.Count;
    }

    public Task<Clip?> FindAsync(int clipId, CancellationToken cancellationToken = default)
    {
        return Complete().FirstOrDefaultAsync(clip => clip.Id == clipId, cancellationToken);
    }

    public Task<Page<Clip>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(Matching(Listed(), search), page, size, cancellationToken);
    }

    public Task<Page<Clip>> PublishedPageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(Matching(Published(Listed()), search), page, size, cancellationToken);
    }

    public Task<Page<Clip>> OfPlayerAsync(long communityId, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(Listed().Where(clip => clip.CommunityId == communityId && !clip.Automatic), page, size, cancellationToken);
    }

    public Task<Page<Clip>> PublishedOfPlayerAsync(long communityId, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(Published(Listed()).Where(clip => clip.CommunityId == communityId), page, size, cancellationToken);
    }

    public Task<Page<Clip>> OfAccusedAsync(long requesterId, long accusedId, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(OfAccused(requesterId, accusedId), page, size, cancellationToken);
    }

    public Task<Clip?> FindOfAccusedAsync(int clipId, long requesterId, long accusedId, CancellationToken cancellationToken = default)
    {
        return OfAccused(requesterId, accusedId).FirstOrDefaultAsync(clip => clip.Id == clipId, cancellationToken);
    }

    public async Task UpdateAsync(int clipId, long communityId, ClipEdit edit, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        bool visible;

        await using (await hubState.LockAsync(cancellationToken))
        {
            var clip = await ChangeableAsync(clipId, communityId, cancellationToken);

            // A clip keeps the seconds it was made with even after the administration lowers the limit.
            var before = Math.Clamp(edit.SecondsBefore, 0, Math.Max(settings.MaximumSecondsBefore, clip.SecondsBefore));
            var after = Math.Clamp(edit.SecondsAfter, 0, Math.Max(settings.MaximumSecondsAfter, clip.SecondsAfter));

            if (before + after < AppConsts.ClipMinimumLengthInSeconds)
                throw new ClipException(AppConsts.ClipTooShortMessage);

            visible = clip.Published || edit.Published;

            clip.Description = Text.Clip(edit.Description, AppConsts.ClipDescriptionMaxLength);
            clip.SecondsBefore = before;
            clip.SecondsAfter = after;
            clip.PublishedAtUtc = edit.Published ? clip.PublishedAtUtc ?? clock.UtcNow : null;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (visible)
            hubState.ContentChanged();
    }

    public async Task DeleteAsync(int clipId, long communityId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var clip = await ChangeableAsync(clipId, communityId, cancellationToken);

            dbContext.Clips.Remove(clip);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        hubState.ContentChanged();
    }

    public async Task RemoveAsync(int clipId, string? reason, CancellationToken cancellationToken = default)
    {
        var clean = Text.Clip(reason, AppConsts.ClipRemovalReasonMaxLength);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var clip = await dbContext.Clips.Include(item => item.Broadcast).FirstOrDefaultAsync(item => item.Id == clipId, cancellationToken) ?? throw new ClipException(AppConsts.ClipNotFoundMessage);

            dbContext.Clips.Remove(clip);

            if (!clip.Automatic)
                notifications.Send(clip.CommunityId, clean == null
                    ? new NotificationMessage(NotificationTopic.Clips, "The administration removed your clip of {0}.", AppConsts.ClipsMinePath, clip.Place)
                    : new NotificationMessage(NotificationTopic.Clips, "The administration removed your clip of {0}: {1}", AppConsts.ClipsMinePath, clip.Place, clean));

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        hubState.ContentChanged();
    }

    private async Task<Clip> ChangeableAsync(int clipId, long communityId, CancellationToken cancellationToken)
    {
        var clip = await dbContext.Clips.FirstOrDefaultAsync(item => item.Id == clipId && item.CommunityId == communityId && !item.Automatic, cancellationToken) ?? throw new ClipException(AppConsts.ClipNotFoundMessage);

        if (await banReportClipQuery.HoldingAsync(clipId, communityId, cancellationToken) != null)
            throw new ClipException(AppConsts.ClipInBanRequestMessage);

        return clip;
    }

    private IQueryable<Clip> OfAccused(long requesterId, long accusedId)
    {
        return Listed().Where(clip => clip.Prepared && (clip.PublishedAtUtc != null || (clip.CommunityId == requesterId && !clip.Automatic)) && clip.Players.Any(player => player.CommunityId == accusedId));
    }

    private IQueryable<Clip> Complete()
    {
        return dbContext.Clips
            .AsNoTracking()
            .AsSplitQuery()
            .Include(clip => clip.Broadcast)
            .ThenInclude(broadcast => broadcast.Marks)
            .Include(clip => clip.Players);
    }

    // A list shows neither the cut of the video nor who was playing, so it leaves the marks and the players in the database.
    private IQueryable<Clip> Listed()
    {
        return dbContext.Clips
            .AsNoTracking()
            .Include(clip => clip.Broadcast);
    }

    // A clip made during a match would tell the visitors what the site still holds back, so it waits until it is prepared.
    private static IQueryable<Clip> Published(IQueryable<Clip> clips)
    {
        return clips.Where(clip => clip.PublishedAtUtc != null && clip.Prepared);
    }

    private static IQueryable<Clip> Matching(IQueryable<Clip> clips, PlayerSearch search)
    {
        return search.Apply(clips, clip => clip.CommunityId, clip => clip.Name, clip => clip.Description, clip => clip.Map, clip => clip.Campaign, clip => clip.Broadcast.ServerName);
    }

    private static Task<Page<Clip>> NewestAsync(IQueryable<Clip> clips, int page, int size, CancellationToken cancellationToken)
    {
        return clips
            .OrderByDescending(clip => clip.MomentAtUtc)
            .ThenByDescending(clip => clip.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    private async Task<ClipScene> SceneAsync(GameServer server, CancellationToken cancellationToken)
    {
        var status = presence.GetStatus(server);
        var state = liveServerStore.For(server.Id);
        var snapshot = state.Undelayed();
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var map = Text.Clip(status.Signal?.Map, AppConsts.MapNameMaxLength);

        return new ClipScene
        {
            Snapshot = snapshot,
            VideoId = status.BroadcastVideoId,
            Map = map,
            Campaign = Text.Clip(LiveServerFacts.Campaign(catalog, map), AppConsts.CampaignNameMaxLength),
            ConfigurationName = Text.Clip(LiveServerFacts.Configuration(status, snapshot), AppConsts.ConfigurationNameMaxLength)
        };
    }

    private async Task<Broadcast?> BroadcastAsync(GameServer server, ClipScene scene, CancellationToken cancellationToken)
    {
        if (scene.VideoId == null)
            return null;

        return await dbContext.Broadcasts.FirstOrDefaultAsync(item => item.GameServerId == server.Id && item.VideoId == scene.VideoId && item.Marks.Any(), cancellationToken);
    }

    private Clip Build(GameServer server, Broadcast broadcast, ClipScene scene, ClipCommand command, ClipSettings settings, DateTime moment)
    {
        var snapshot = scene.Snapshot;

        return new Clip
        {
            Broadcast = broadcast,
            CommunityId = command.CommunityId,
            Name = Text.Clip(command.Name, AppConsts.LivePlayerNameMaxLength),
            MomentAtUtc = moment,
            SecondsBefore = settings.SecondsBefore,
            SecondsAfter = settings.SecondsAfter,
            Description = Text.Clip(command.Description, AppConsts.ClipDescriptionMaxLength),
            ReadyAtUtc = ReadyAt(server, settings, moment),
            Map = scene.Map,
            Campaign = scene.Campaign,
            ConfigurationName = scene.ConfigurationName,
            SecondHalf = snapshot.Round?.InSecondHalfOfRound,
            SurvivorScore = snapshot.Scoreboard?.SurvivorScore,
            InfectedScore = snapshot.Scoreboard?.InfectedScore,
            Players =
            [
                .. Players(snapshot.Survivors, LiveTeam.Survivor),
                .. Players(snapshot.Infecteds, LiveTeam.Infected),
                .. Players(snapshot.Spectators, LiveTeam.Spectator)
            ]
        };
    }

    // While the match is on, the video is behind it: what just happened is not in the broadcast yet, and will be.
    private static bool Shows(Broadcast broadcast, ClipSettings settings, DateTime moment)
    {
        var until = broadcast.RecordedUntilUtc.AddSeconds(broadcast.GameServer!.EffectiveBroadcastDelayInSeconds + settings.AvailabilityMarginInSeconds);

        return until >= moment && broadcast.Marks.Any(mark => mark.CapturedAtUtc <= moment);
    }

    private DateTime ReadyAt(GameServer server, ClipSettings settings, DateTime moment)
    {
        var video = settings.SecondsAfter + server.EffectiveBroadcastDelayInSeconds;
        var feed = settings.MaximumSecondsAfter + liveSettings.Current.DelayInSeconds;

        return moment.AddSeconds(Math.Max(video, feed) + settings.AvailabilityMarginInSeconds);
    }

    private IReadOnlyList<FeedItem> Feed(Clip clip, ClipSettings settings)
    {
        if (clip.Broadcast.GameServerId is not { } serverId)
            return [];

        var from = clip.MomentAtUtc.AddSeconds(-Math.Max(settings.MaximumSecondsBefore, clip.SecondsBefore));
        var to = clip.MomentAtUtc.AddSeconds(Math.Max(settings.MaximumSecondsAfter, clip.SecondsAfter));
        var state = liveServerStore.For(serverId);

        return [.. state.Feed.Where(item => item.When >= from && item.When <= to)];
    }

    private static IEnumerable<ClipPlayer> Players(IEnumerable<LivePlayer> players, LiveTeam team)
    {
        return players
            .Where(player => player is { IsBot: false, Id: not null })
            .Select(player => new ClipPlayer
            {
                CommunityId = player.Id!.Value,
                Name = Text.Clip(player.Name, AppConsts.LivePlayerNameMaxLength),
                Team = team
            });
    }
}
