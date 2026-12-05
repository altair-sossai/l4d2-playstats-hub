using L4D2PlayStats.Hub.Core.Modules.Streams;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Streams;

public record StreamChannelsModel(long CommunityId, IReadOnlyList<StreamChannel> Channels, TimeZoneInfo TimeZone)
{
    public StreamChannel? Of(StreamPlatform platform)
    {
        return Channels.FirstOrDefault(channel => channel.Platform == platform);
    }
}
