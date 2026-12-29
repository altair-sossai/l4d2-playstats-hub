using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support;

public static class ClipSamples
{
    public static async Task<int> AddClipAsync(this IServiceProvider services, DateTime moment, long authorId, bool published, params long[] players)
    {
        var dbContext = services.GetRequiredService<HubDbContext>();
        var clip = new Clip
        {
            Broadcast = new Broadcast
            {
                ServerName = "Server",
                VideoId = BroadcastSamples.Video,
                CreatedAtUtc = moment.AddMinutes(-5),
                RecordedUntilUtc = moment.AddMinutes(5),
                Marks =
                [
                    new BroadcastMark
                    {
                        CapturedAtUtc = moment.AddMinutes(-5),
                        PositionInSeconds = 0
                    }
                ]
            },
            CommunityId = authorId,
            Name = "Author",
            MomentAtUtc = moment,
            SecondsBefore = 45,
            SecondsAfter = 15,
            Description = $"Moment {moment:HH:mm}",
            PublishedAtUtc = published ? moment : null,
            ReadyAtUtc = moment,
            Prepared = true,
            Campaign = BroadcastSamples.Campaign,
            Players =
            [
                .. players.Select(player => new ClipPlayer
                {
                    CommunityId = player,
                    Name = $"Player {player % 100}",
                    Team = LiveTeam.Survivor
                })
            ]
        };

        dbContext.Clips.Add(clip);

        await dbContext.SaveChangesAsync();

        return clip.Id;
    }
}
