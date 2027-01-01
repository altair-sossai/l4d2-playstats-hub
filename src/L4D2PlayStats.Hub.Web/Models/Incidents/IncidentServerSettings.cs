using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public class IncidentServerSettings(IncidentSettings settings)
{
    public int DamageToWarn { get; } = settings.DamageToWarn;
    public int DamageToStop { get; } = settings.DamageToStop;
    public bool Deaths { get; } = settings.Deaths;
}
