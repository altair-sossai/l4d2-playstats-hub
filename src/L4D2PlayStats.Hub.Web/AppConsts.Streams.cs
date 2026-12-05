using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string StreamChannelsUrl = CoreConsts.StreamChannelsPath;
    public const string StreamChannelsAdminUrl = CoreConsts.StreamChannelsAdminPath;
    public const int StreamChannelsPageSize = 20;
    public const string StreamChannelsRequestsTab = "requests";
    public const string StreamChannelsListTab = "channels";
    public const string StreamChannelsRequestsPageParameter = "requestsPage";
    public const string StreamIconsPath = "/imgs/streams/";
    public const string StreamIconExtension = ".svg";
    public const int StreamHandleMaxLength = 14;
    public const string StreamHandleEllipsis = "…";
}
