using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Pauses;

public class ActionPauseForm
{
    public SiteAction Action { get; set; }
    public bool Allowed { get; set; }
    public string? Message { get; set; }
    public string? ReopensAt { get; set; }
}
