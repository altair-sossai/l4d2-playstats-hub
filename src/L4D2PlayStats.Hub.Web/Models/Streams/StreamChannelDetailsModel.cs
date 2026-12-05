using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Models.Streams;

public record StreamChannelDetailsModel(StreamChannelRow Row, string Name, TimeZoneInfo TimeZone, string ReturnUrl);
