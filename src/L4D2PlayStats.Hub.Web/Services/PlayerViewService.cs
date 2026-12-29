using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Settings;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Infrastructure.Skins;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Matches;
using L4D2PlayStats.Hub.Web.Models.Players;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Models.Ranking;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Services;

public class PlayerViewService(
    ISettingsService settingsService,
    ISiteClock siteClock,
    IRankingQuery rankingQuery,
    IPlayerQuery playerQuery,
    IMatchViewService matchViewService,
    IPlayerConnectionService playerConnectionService,
    IPlayerNameService playerNameService,
    IPlayerSteamService playerSteamService,
    IClock clock,
    ISkinService skinService,
    ISkinShopService skinShopService,
    ICurrentUser currentUser,
    IPunishmentViewService punishmentViewService,
    IStringLocalizer<SharedResource> localizer,
    SkinThumbnailStore skinThumbnailStore) : IPlayerViewService
{
    public async Task<PlayerPeriodModel?> PeriodAsync(int? seasonId, int? year, bool allTime, CancellationToken cancellationToken = default)
    {
        var selection = await rankingQuery.PeriodAsync(seasonId, year, allTime, cancellationToken);

        return selection == null ? null : new PlayerPeriodModel(selection);
    }

    public Task<PlayersModel> ListAsync(PlayerPeriodModel period, PlayerResultProperty orderBy, bool asc, int page, CancellationToken cancellationToken = default)
    {
        return PlayersAsync(period, orderBy, null, asc, page, cancellationToken);
    }

    public Task<PlayersModel> SummaryAsync(PlayerPeriodModel period, PlayerResultProperty? sort, bool asc, int page, CancellationToken cancellationToken = default)
    {
        return PlayersAsync(period, null, sort, asc, page, cancellationToken);
    }

    public async Task<PlayerDetailsModel?> DetailsAsync(PlayerPeriodModel period, long communityId, long? compareWith, CancellationToken cancellationToken = default)
    {
        var administrator = await currentUser.IsAdministratorAsync();
        var details = await playerQuery.FindAsync(period.Selection, communityId, compareWith, administrator, cancellationToken);

        if (details == null)
            return null;

        var firstPlayer = details.Player;
        var secondPlayer = details.Other;
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var skinShop = modules.IsEnabled(HubModule.SkinShop);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        long[] communityIds = secondPlayer == null ? [firstPlayer.CommunityId] : [firstPlayer.CommunityId, secondPlayer.CommunityId];

        var matches = await MatchesAsync(details.RecentMatchIds, period, cancellationToken);
        var steam = await playerSteamService.DetailsAsync(communityIds, cancellationToken);

        IReadOnlyCollection<Skin> skins = skinShop ? await skinService.ListAsync(cancellationToken) : [];
        var assetsUrl = skinShop ? (await settingsService.GetAsync<SkinShopSettings>(cancellationToken)).AssetsUrl : null;

        return new PlayerDetailsModel(details, new RankingModel(localizer, firstPlayer), secondPlayer == null ? null : new RankingModel(localizer, secondPlayer), matches, period)
        {
            SkinShop = skinShop,
            FirstPlayerSkins = skinShop ? await PlayerSkinsAsync(skins, firstPlayer.CommunityId, assetsUrl, cancellationToken) : null,
            SecondPlayerSkins = skinShop && secondPlayer != null ? await PlayerSkinsAsync(skins, secondPlayer.CommunityId, assetsUrl, cancellationToken) : null,
            FirstPlayerSteam = new PlayerSteamModel(steam.GetValueOrDefault(firstPlayer.CommunityId), timeZone, clock.UtcNow),
            SecondPlayerSteam = secondPlayer == null ? null : new PlayerSteamModel(steam.GetValueOrDefault(secondPlayer.CommunityId), timeZone, clock.UtcNow),
            Administrator = administrator,
            FirstPlayerPunishments = await punishmentViewService.PlayerAsync(firstPlayer.CommunityId, administrator, cancellationToken),
            SecondPlayerPunishments = secondPlayer == null ? PlayerPunishmentsModel.None : await punishmentViewService.PlayerAsync(secondPlayer.CommunityId, administrator, cancellationToken),
            TimeZone = timeZone
        };
    }

    public async Task<PlayerNotFoundModel> NotFoundAsync(PlayerPeriodModel? period, long communityId, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        var connectionInfo = modules.IsEnabled(HubModule.LiveServer)
            ? await playerConnectionService.DetailsAsync(communityId, cancellationToken)
            : new PlayerConnectionDetails(null, []);
        var relatedPlayers = await playerQuery.RelatedAccountsAsync(communityId, await currentUser.IsAdministratorAsync(), cancellationToken) ?? [];
        var knownName = await playerNameService.KnownNameAsync(communityId, cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var steam = await playerSteamService.DetailsAsync([communityId], cancellationToken);

        return new PlayerNotFoundModel(communityId, connectionInfo.Player, relatedPlayers, knownName)
        {
            Period = period,
            TimeZone = timeZone,
            Steam = new PlayerSteamModel(steam.GetValueOrDefault(communityId), timeZone, clock.UtcNow)
        };
    }

    private async Task<PlayersModel> PlayersAsync(PlayerPeriodModel period, PlayerResultProperty? orderBy, PlayerResultProperty? sort, bool asc, int page, CancellationToken cancellationToken)
    {
        var property = orderBy ?? sort;
        var sorted = await rankingQuery.SortedAsync(period.Selection, property, asc, cancellationToken);
        var rows = sorted.Select(player => new PlayerListRow(player, property ?? PlayerResultProperty.Experience)).ToList();

        return new PlayersModel(Page<PlayerListRow>.Of(rows, page, AppConsts.PlayersPageSize), orderBy, sort, asc, period);
    }

    private async Task<IReadOnlyList<MatchCardModel>> MatchesAsync(IReadOnlyList<int> ids, PlayerPeriodModel period, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
            return [];

        return await matchViewService.CardsAsync(new MatchFilter { Ids = ids, PageSize = ids.Count }, period.Query, cancellationToken);
    }

    private async Task<PlayerSkinsModel> PlayerSkinsAsync(IReadOnlyCollection<Skin> skins, long communityId, string? assetsUrl, CancellationToken cancellationToken)
    {
        var playerSkins = await skinShopService.GetPlayerSkinsAsync(communityId, cancellationToken);
        var wallet = await skinShopService.GetWalletAsync(communityId, cancellationToken);

        return new PlayerSkinsModel(skins, playerSkins, wallet, assetsUrl, skinThumbnailStore);
    }
}
