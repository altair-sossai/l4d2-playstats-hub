using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class PlayerClipsModel(long communityId, Page<Clip> clips, bool mine, TimeZoneInfo timeZone)
{
    public IReadOnlyCollection<Clip> Clips => clips.Items;
    public int Total => clips.Total;
    public bool HasMore => clips.HasMore;
    public bool Mine { get; } = mine;
    public bool Visible => Mine || Total > 0;
    public TimeZoneInfo TimeZone { get; } = timeZone;
    public string Url => Mine ? AppConsts.ClipsMineUrl : ClipUrls.Player(communityId);
}
