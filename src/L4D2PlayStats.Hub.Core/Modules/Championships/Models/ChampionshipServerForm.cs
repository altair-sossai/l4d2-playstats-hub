namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public class ChampionshipServerForm
{
    public int? ServerId { get; set; }
    public int MinutesBefore { get; set; } = AppConsts.ChampionshipDefaultServerMinutesBefore;
    public int HoursAfter { get; set; } = AppConsts.ChampionshipDefaultServerHoursAfter;
    public bool AntiCheatRequired { get; set; }
    public bool CloseSiteChat { get; set; } = true;
    public bool RestrictAccess { get; set; }
}
