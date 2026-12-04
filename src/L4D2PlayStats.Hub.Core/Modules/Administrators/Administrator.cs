namespace L4D2PlayStats.Hub.Core.Modules.Administrators;

public class Administrator
{
    public long CommunityId { get; set; }
    public string? Name { get; set; }
    public DateTime AddedAtUtc { get; set; }
    public bool SiteAccess { get; set; }
    public string? ServerFlags { get; set; }
    public int ServerImmunity { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public long? UpdatedByCommunityId { get; set; }
    public string? UpdatedByName { get; set; }
}
