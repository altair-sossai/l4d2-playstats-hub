using L4D2PlayStats.Hub.Core.Modules.Live.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Live;

public class SiteChatAdminModel
{
    public required IReadOnlyList<RecentChatSenderResult> Senders { get; init; }
    public required int Banned { get; init; }
    public required SiteChatSettings Limits { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
}
