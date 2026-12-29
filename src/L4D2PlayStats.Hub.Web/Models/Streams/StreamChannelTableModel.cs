using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Models.Streams;

public record StreamChannelTableModel(string Key, Page<StreamChannelRow> Rows, TimeZoneInfo TimeZone, string ReturnUrl);
