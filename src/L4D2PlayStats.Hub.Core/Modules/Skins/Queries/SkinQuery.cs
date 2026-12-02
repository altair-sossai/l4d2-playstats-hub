using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Skins.Models;
using L4D2PlayStats.Hub.Core.Modules.Skins.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Settings;

namespace L4D2PlayStats.Hub.Core.Modules.Skins.Queries;

public class SkinQuery(ISkinService skinService, ISeasonService seasonService, ISettingsService settingsService, ISiteClock siteClock, ISkinThumbnails thumbnails) : ISkinQuery
{
    public async Task<SkinCatalogResult> CatalogAsync(CultureInfo culture, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<SkinShopSettings>(cancellationToken);
        var skins = await skinService.ListAsync(cancellationToken);

        return new SkinCatalogResult
        {
            Season = await SeasonAsync(cancellationToken),
            Skins = [.. SkinShopOrder.Sort(SkinLists.Available(skins)).Select(skin => Skin(skin, culture, settings.AssetsUrl))]
        };
    }

    public async Task<SkinSeasonResult> SeasonAsync(CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<SkinShopSettings>(cancellationToken);
        var season = await seasonService.GetCurrentAsync(cancellationToken);
        var now = await seasonService.SiteNowAsync(cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        return new SkinSeasonResult
        {
            EndsAt = SiteTime.ToUtc(season.EndsAt, timeZone),
            LastDay = DateOnly.FromDateTime(season.EndsAt.AddDays(-1)),
            DaysLeft = Math.Max(0, (int)Math.Floor((season.EndsAt - now).TotalDays)),
            LengthInMonths = (season.EndsAt.Year - season.StartsAt.Year) * AppConsts.MonthsInYear + season.EndsAt.Month - season.StartsAt.Month,
            RefundsAtSeasonEnd = settings.RefundAtSeasonEnd
        };
    }

    private SkinResult Skin(Skin skin, CultureInfo culture, string? assetsUrl)
    {
        var shots = SkinLinks.Shots(assetsUrl, skin);

        return new SkinResult
        {
            Id = skin.Id,
            Title = skin.Title(culture),
            Description = skin.Description(culture),
            OriginalTitle = ResultTexts.OrNull(skin.OriginalTitle),
            OriginalDescription = ResultTexts.OrNull(skin.OriginalDescription),
            Weapon = skin.Weapon,
            WeaponName = SkinWeapons.Name(skin.Weapon),
            Rarity = skin.Rarity,
            Price = skin.Price,
            ImageUrl = thumbnails.Url(assetsUrl, skin.Id),
            Screenshots = shots == null ? [] : [.. Enumerable.Range(1, AppConsts.SkinShotCount).Select(number => SkinLinks.Shot(shots, number, skin.Shots))],
            WorkshopUrl = SkinLinks.Workshop(skin),
            AuthorName = string.IsNullOrEmpty(skin.AuthorName) ? null : skin.AuthorName,
            AuthorProfileUrl = SkinLinks.Author(skin)
        };
    }
}
