using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Extensions;

public static class StreamChannelExtensions
{
    public static StreamChannelStatus Status(this StreamChannel channel)
    {
        if (channel.Request != null)
            return StreamChannelStatus.Waiting;

        if (channel.Channel == null)
            return StreamChannelStatus.Refused;

        return channel.Hidden ? StreamChannelStatus.Hidden : StreamChannelStatus.Approved;
    }

    public static StreamChannelLink? Approved(this StreamChannel channel)
    {
        return Link(channel.Platform, channel.Channel);
    }

    public static StreamChannelLink? Requested(this StreamChannel channel)
    {
        return Link(channel.Platform, channel.RequestedChannel);
    }

    public static StreamChannelLink? Refused(this StreamChannel channel)
    {
        return Link(channel.Platform, channel.RefusedChannel);
    }

    public static StreamChannelLink? Subject(this StreamChannel channel)
    {
        return channel.Requested() ?? channel.Approved() ?? channel.Refused();
    }

    private static StreamChannelLink? Link(StreamPlatform platform, string? channel)
    {
        return channel == null ? null : new StreamChannelLink(platform, channel);
    }
}
