using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Branding;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Live;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Controllers;

public class SiteController(BrandingStore brandingStore, ILiveViewService liveViewService, ISettingsService settingsService) : Controller
{
    [HttpGet(AppConsts.LogoUrl)]
    [ResponseCache(Duration = AppConsts.LogoCacheInSeconds)]
    public IActionResult Logo()
    {
        var path = brandingStore.LogoPath;
        var contentType = brandingStore.LogoContentType;

        if (path == null || contentType == null)
            return NotFound();

        Response.Headers.XContentTypeOptions = AppConsts.NoSniff;

        return PhysicalFile(path, contentType);
    }

    [HttpGet("/theme/{theme}")]
    public IActionResult Theme(string theme, string? returnUrl = null)
    {
        var options = new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true };

        Response.Cookies.Append(AppConsts.ThemeCookie, theme == AppConsts.LightTheme ? AppConsts.LightTheme : AppConsts.DefaultTheme, options);

        return Redirect(!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
    }

    [HttpGet("/connect")]
    [RequireModule(HubModule.LiveServer)]
    public async Task<IActionResult> Connect(CancellationToken cancellationToken)
    {
        var server = await liveViewService.MainServerAsync(cancellationToken);

        return server?.ConnectUrl == null ? Redirect("/servers") : Redirect(server.ConnectUrl);
    }

    [HttpGet(AppConsts.YouTubeUrl)]
    [HttpGet(AppConsts.YouTubeShortUrl)]
    public async Task<IActionResult> YouTube(CancellationToken cancellationToken)
    {
        var broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);

        if (broadcast.YouTubeChannelUrl == null)
            return NotFound();

        // An address typed with an accent cannot go into the header of the answer as it is: the server refuses it and the visitor gets an error.
        var channel = new Uri(broadcast.YouTubeChannelUrl);

        return Redirect(channel.AbsoluteUri);
    }

    [HttpGet("/api/server")]
    [RequireModule(HubModule.LiveServer)]
    [OutputCache(PolicyName = AppConsts.ServerSummaryCachePolicy)]
    public async Task<IActionResult> Server(CancellationToken cancellationToken)
    {
        var list = await liveViewService.ListAsync(cancellationToken);
        var server = list.Main;
        if (server == null)
            return Ok(null);

        return Ok(new
        {
            publicId = server.Server.PublicId,
            name = server.Name,
            address = server.Server.Address,
            map = server.Map,
            players = server.Players,
            max_players = server.MaxPlayers,
            badge = list.PlayersBadge,
            servers = list.Servers.Select(other => new { publicId = other.Server.PublicId, badge = ServerListViewModel.PlayersOf(other) })
        });
    }
}
