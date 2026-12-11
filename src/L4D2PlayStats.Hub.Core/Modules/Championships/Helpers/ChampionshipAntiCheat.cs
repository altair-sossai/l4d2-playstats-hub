using L4D2PlayStats.Hub.Core.Modules.AntiCheat;
using L4D2PlayStats.Hub.Core.Modules.AntiCheat.Enums;
using L4D2PlayStats.Hub.Core.Modules.AntiCheat.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipAntiCheat
{
    public static bool Applies(ChampionshipServerSession? session)
    {
        return session is { AntiCheatRequired: true };
    }

    public static AntiCheatAccessSnapshot Snapshot(AntiCheatAccessSnapshot access, ChampionshipServerSession session)
    {
        return new AntiCheatAccessSnapshot
        {
            Mode = AntiCheatAccessMode.Everyone,
            ModeSaved = true,
            UpdatedByName = access.UpdatedByName,
            UpdatedFrom = access.UpdatedFrom,
            UpdatedAtUtc = access.UpdatedAtUtc,
            Whitelist = [.. session.AntiCheatExemptions.Select(exemption => new AntiCheatWhitelistPlayer { CommunityId = exemption.Key, Name = exemption.Value })],
            Required = access.Required
        };
    }
}
