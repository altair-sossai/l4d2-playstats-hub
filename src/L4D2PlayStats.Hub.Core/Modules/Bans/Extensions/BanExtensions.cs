using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;

public static class BanExtensions
{
    public static BanStatus Status(this Ban ban, DateTime now)
    {
        if (ban.LiftedAtUtc != null)
            return BanStatus.Lifted;

        return ban.EndsAtUtc == null || ban.EndsAtUtc > now ? BanStatus.Active : BanStatus.Expired;
    }

    public static int MinutesLeft(this Ban ban, DateTime now)
    {
        if (ban.EndsAtUtc == null)
            return 0;

        return Math.Max(1, (int)Math.Ceiling((ban.EndsAtUtc.Value - now).TotalMinutes));
    }

    public static BanOrigin Origin(this Ban ban)
    {
        if (ban.Source == BanSource.Import)
            return BanOrigin.Import;

        if (ban.AbandonId != null)
            return BanOrigin.AutomaticRule;

        if (!string.IsNullOrWhiteSpace(ban.CreatedByName))
            return BanOrigin.Administrator;

        if (ban.IncidentId != null)
            return BanOrigin.AutomaticRule;

        if (ban.Command == AppConsts.BanVoteCommand)
            return BanOrigin.Vote;

        return ban.Source == BanSource.Game ? BanOrigin.GameServer : BanOrigin.Site;
    }

    public static string ShownName(this Ban ban, IDisplayNameStore displayNames)
    {
        return displayNames.NameOrId(ban.CommunityId, ban.Name);
    }
}
