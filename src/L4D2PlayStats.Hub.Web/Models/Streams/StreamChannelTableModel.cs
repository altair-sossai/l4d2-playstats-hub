using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Models.Streams;

public record StreamChannelTableModel(string Key, PagedListModel<StreamChannelRow> Rows, TimeZoneInfo TimeZone, string ReturnUrl);
