using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Models.Streams;

public class StreamChannelsAdminModel
{
    public required Page<StreamChannelRow> Requests { get; init; }
    public required Page<StreamChannelRow> Channels { get; init; }
    public required int Waiting { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public string? Search { get; init; }
    public required string ReturnUrl { get; init; }
}
