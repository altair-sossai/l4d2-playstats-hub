using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Models;

public record StreamChannelLink(StreamPlatform Platform, string Channel)
{
    public string Url => StreamLinks.Url(Platform, Channel);
    public string LiveUrl => StreamLinks.LiveUrl(Platform, Channel);
    public string Text => StreamLinks.Text(Platform, Channel);
    public string Handle => StreamLinks.Handle(Channel);
}
