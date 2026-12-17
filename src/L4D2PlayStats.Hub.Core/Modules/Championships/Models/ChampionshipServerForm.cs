namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public class ChampionshipServerForm
{
    public int? ServerId { get; set; }
    public int MinutesBefore { get; set; } = AppConsts.ChampionshipDefaultServerMinutesBefore;
    public int HoursAfter { get; set; } = AppConsts.ChampionshipDefaultServerHoursAfter;
    public bool CloseSiteChat { get; set; } = true;
    public bool RestrictAccess { get; set; }
    public bool TeamTagNames { get; set; }
    public int TeamTagMinutesBefore { get; set; } = AppConsts.ChampionshipDefaultTeamTagMinutesBefore;
    public int TeamTagHoursAfter { get; set; } = AppConsts.ChampionshipDefaultTeamTagHoursAfter;
}
