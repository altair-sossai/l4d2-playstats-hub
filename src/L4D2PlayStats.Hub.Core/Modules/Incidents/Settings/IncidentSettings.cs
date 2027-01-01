using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Settings;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;

public class IncidentSettings : PenaltySettings
{
    public PenaltyMode TeamDamageMode { get; set; }
    public int DamageToWarn { get; set; } = AppConsts.DefaultIncidentDamageToWarn;
    public int DamageToStop { get; set; } = AppConsts.DefaultIncidentDamageToStop;
    public bool Deaths { get; set; } = true;
    public bool Clips { get; set; } = true;

    public override void Normalize()
    {
        base.Normalize();

        DamageToStop = Math.Clamp(DamageToStop, 1, AppConsts.IncidentLargestDamage);
        DamageToWarn = Math.Clamp(DamageToWarn, 0, DamageToStop);
    }
}
