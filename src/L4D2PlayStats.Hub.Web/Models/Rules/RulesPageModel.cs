using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Rules;

public class RulesPageModel
{
    public string? Text { get; init; }
    public AbandonSettings? Abandons { get; init; }
    public IncidentSettings? Incidents { get; init; }
    public int RageQuitPoints { get; init; }
}
