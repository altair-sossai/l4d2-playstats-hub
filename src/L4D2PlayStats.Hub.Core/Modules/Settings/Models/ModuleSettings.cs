using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Settings.Models;

public class ModuleSettings
{
    public bool Ranking { get; set; } = true;
    public bool LiveServer { get; set; } = true;
    public bool SkinShop { get; set; }
    public bool CommunityRanking { get; set; }
    public bool SiteChat { get; set; }
    public bool RemoteCommands { get; set; }
    public bool AntiCheat { get; set; }
    public bool Championships { get; set; }
    public bool Bans { get; set; }
    public bool BanRequests { get; set; }
    public bool ServerAdministrators { get; set; }
    public bool StreamChannels { get; set; }
    public bool Queue { get; set; }
    public bool Clips { get; set; }
    public bool Abandons { get; set; }
    public bool Incidents { get; set; }
    public bool Rules { get; set; }

    public bool IsEnabled(HubModule module)
    {
        return module switch
        {
            HubModule.Ranking => Ranking,
            HubModule.LiveServer => LiveServer,
            HubModule.SkinShop => SkinShop && Ranking,
            HubModule.CommunityRanking => CommunityRanking,
            HubModule.SiteChat => SiteChat && LiveServer,
            HubModule.RemoteCommands => RemoteCommands && LiveServer,
            HubModule.AntiCheat => AntiCheat,
            HubModule.Championships => Championships,
            HubModule.Bans => Bans,
            HubModule.BanRequests => BanRequests && Bans,
            HubModule.ServerAdministrators => ServerAdministrators,
            HubModule.StreamChannels => StreamChannels,
            HubModule.Queue => Queue,
            HubModule.Clips => Clips && LiveServer,
            HubModule.Abandons => Abandons && Bans && Ranking,
            HubModule.Incidents => Incidents && Bans && Ranking,
            HubModule.Rules => Rules,
            _ => false
        };
    }
}
