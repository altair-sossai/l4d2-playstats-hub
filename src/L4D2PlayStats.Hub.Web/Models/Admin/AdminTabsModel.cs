namespace L4D2PlayStats.Hub.Web.Models.Admin;

public record AdminTabsModel(IReadOnlyList<AdminTab> Tabs, string Active, IReadOnlyList<AdminTabGroup>? Groups = null)
{
    public IReadOnlyList<AdminTab> In(AdminTabGroup group)
    {
        return Tabs.Where(tab => tab.Group == group.Key).ToList();
    }

    public string? ActiveGroup => Tabs.FirstOrDefault(tab => tab.Key == Active)?.Group;
}
