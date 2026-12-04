namespace L4D2PlayStats.Hub.Web.Models.Admin;

public class AdministratorForm
{
    public string? CommunityId { get; set; }
    public string? Name { get; set; }
    public bool SiteAccess { get; set; }
    public bool ServerAccess { get; set; }
    public List<string>? Flags { get; set; }
    public int Immunity { get; set; }
    public string? ReturnUrl { get; set; }
}
