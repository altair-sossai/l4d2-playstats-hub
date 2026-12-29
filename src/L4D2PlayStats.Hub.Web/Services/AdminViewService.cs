using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Branding;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Services;

public class AdminViewService(HubDbContext dbContext, IGameServerPresence presence, ISettingsService settingsService, BrandingStore brandingStore) : IAdminViewService
{
    public async Task<ServerStatusViewModel> StatusAsync(GameServer server, CancellationToken cancellationToken = default)
    {
        return new ServerStatusViewModel
        {
            Server = server,
            Status = presence.GetStatus(server),
            Modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken),
            Files = await dbContext.StatisticsFiles.CountAsync(f => f.GameServerId == server.Id, cancellationToken)
        };
    }

    public async Task<SettingsViewModel> SettingsAsync(CancellationToken cancellationToken = default)
    {
        return new SettingsViewModel
        {
            Site = await settingsService.GetAsync<SiteSettings>(cancellationToken),
            Season = await settingsService.GetAsync<SeasonSettings>(cancellationToken),
            Ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken),
            Privacy = await settingsService.GetAsync<PrivacySettings>(cancellationToken),
            Broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken),
            TimeZones = [.. TimeZoneInfo.GetSystemTimeZones().Select(zone => zone.Id).OrderBy(id => id)]
        };
    }

    public async Task<IReadOnlyList<string>> SaveAsync(SettingsViewModel model, CancellationToken cancellationToken = default)
    {
        var problems = new List<string>();
        var site = await settingsService.GetAsync<SiteSettings>(cancellationToken);

        site.Name = string.IsNullOrWhiteSpace(model.Site.Name) ? site.Name : model.Site.Name.Trim();
        site.PublicUrl = string.IsNullOrWhiteSpace(model.Site.PublicUrl) ? null : model.Site.PublicUrl.Trim().TrimEnd('/');
        if (model.RemoveSteamApiKey)
            site.SteamApiKey = null;
        else if (!string.IsNullOrWhiteSpace(model.Site.SteamApiKey))
            site.SteamApiKey = model.Site.SteamApiKey.Trim();
        site.FooterLinks = FooterLinks.Normalize(model.Site.FooterLinks);
        site.MetaKeywords = MetaKeywords(model.Site.MetaKeywords);

        if (FooterLinks.HasInvalidLines(model.Site.FooterLinks))
            problems.Add(AppConsts.FooterLinksIgnoredMessage);

        var analyticsId = model.Site.GoogleAnalyticsId?.Trim();

        if (string.IsNullOrEmpty(analyticsId))
            site.GoogleAnalyticsId = null;
        else if (Regex.IsMatch(analyticsId, AppConsts.GoogleAnalyticsIdPattern))
            site.GoogleAnalyticsId = analyticsId;
        else
            problems.Add(AppConsts.GoogleAnalyticsIdInvalidMessage);

        if (!string.IsNullOrWhiteSpace(model.Site.TimeZone) && TimeZoneInfo.TryFindSystemTimeZoneById(model.Site.TimeZone.Trim(), out _))
            site.TimeZone = model.Site.TimeZone.Trim();

        if (AppConsts.SupportedCultures.Contains(model.Site.DefaultCulture))
            site.DefaultCulture = model.Site.DefaultCulture;

        var season = new SeasonSettings { LengthInMonths = SeasonCalendar.NormalizeLength(model.Season.LengthInMonths) };

        await settingsService.SaveAsync(site, cancellationToken);
        await settingsService.SaveAsync(season, cancellationToken);
        await settingsService.SaveAsync(model.Ranking, cancellationToken);
        await settingsService.SaveAsync(Privacy(model.Privacy), cancellationToken);
        await settingsService.SaveAsync(await BroadcastAsync(model, cancellationToken), cancellationToken);

        if (!string.IsNullOrWhiteSpace(model.Broadcast.YouTubeChannelUrl) && SafeUrl.Https(model.Broadcast.YouTubeChannelUrl) == null)
            problems.Add(AppConsts.YouTubeChannelUrlInvalidMessage);

        var logoProblem = await SaveLogoAsync(model, cancellationToken);

        if (logoProblem != null)
            problems.Add(logoProblem);

        return problems;
    }

    private async Task<BroadcastSettings> BroadcastAsync(SettingsViewModel model, CancellationToken cancellationToken)
    {
        var broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);
        var channelUrl = string.IsNullOrWhiteSpace(model.Broadcast.YouTubeChannelUrl) ? null : SafeUrl.Https(model.Broadcast.YouTubeChannelUrl) ?? broadcast.YouTubeChannelUrl;

        broadcast.YouTubeChannelUrl = channelUrl;
        broadcast.MatchVideosShown = model.Broadcast.MatchVideosShown;
        broadcast.MatchVideoLeadInSeconds = model.Broadcast.MatchVideoLeadInSeconds;
        broadcast.PositionAdjustmentInSeconds = model.Broadcast.PositionAdjustmentInSeconds;

        if (model.RemoveYouTubeKeys)
        {
            broadcast.YouTubeClientId = null;
            broadcast.YouTubeClientSecret = null;
            broadcast.YouTubeRefreshToken = null;

            return broadcast;
        }

        if (!string.IsNullOrWhiteSpace(model.Broadcast.YouTubeClientId))
            broadcast.YouTubeClientId = model.Broadcast.YouTubeClientId.Trim();

        if (!string.IsNullOrWhiteSpace(model.Broadcast.YouTubeClientSecret))
            broadcast.YouTubeClientSecret = model.Broadcast.YouTubeClientSecret.Trim();

        if (!string.IsNullOrWhiteSpace(model.Broadcast.YouTubeRefreshToken))
            broadcast.YouTubeRefreshToken = model.Broadcast.YouTubeRefreshToken.Trim();

        return broadcast;
    }

    private async Task<string?> SaveLogoAsync(SettingsViewModel model, CancellationToken cancellationToken)
    {
        var logo = model.Logo;

        if (logo == null || logo.Length == 0)
        {
            if (model.RemoveLogo)
                brandingStore.RemoveLogo();

            return null;
        }

        var error = await ImageUploads.CheckAsync(logo, AppConsts.LogoMaxBytes, cancellationToken);

        if (error != null)
            return error == ImageUploadError.TooLarge ? AppConsts.LogoTooLargeMessage : AppConsts.LogoUnsupportedMessage;

        await using var content = logo.OpenReadStream();

        await brandingStore.SaveLogoAsync(content, logo.FileName, cancellationToken);

        return null;
    }

    private static PrivacySettings Privacy(PrivacySettings privacy)
    {
        return new PrivacySettings
        {
            RelatedAccounts = Enum.IsDefined(privacy.RelatedAccounts) ? privacy.RelatedAccounts : RelatedAccountsVisibility.Everyone,
            ConnectionRetentionInMonths = Math.Clamp(privacy.ConnectionRetentionInMonths, CoreConsts.PlayerConnectionMinRetentionInMonths, CoreConsts.PlayerConnectionMaxRetentionInMonths)
        };
    }

    private static string? MetaKeywords(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var keywords = string.Join(", ", text.Split([',', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        return Text.Clip(keywords, AppConsts.MetaKeywordsMaxLength);
    }
}
