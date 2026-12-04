using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Administrators;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Enums;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Admin;
using L4D2PlayStats.Hub.Web.Models.Administrators;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route("admin/administrators")]
public class AdministratorsAdminController(
    IAdministratorService administratorService,
    IRemoteCommandService remoteCommandService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    ICurrentUser currentUser) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(AdministratorListFilter access = AdministratorListFilter.All, int page = 1, CancellationToken cancellationToken = default)
    {
        var administrators = await administratorService.PageAsync(access, page, AppConsts.AdministratorsPageSize, cancellationToken);
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        return View(new AdministratorsAdminModel
        {
            Administrators = new PagedListModel<Administrator>(administrators),
            Access = access,
            Current = currentUser.CommunityId,
            ServersEnabled = modules.IsEnabled(HubModule.ServerAdministrators),
            ReturnUrl = AdministratorUrls.Admin(access, administrators.Number),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [HttpPost("")]
    public async Task<IActionResult> Save(AdministratorForm form, CancellationToken cancellationToken)
    {
        if (!await ValidAsync(form, cancellationToken))
            return Back(form.ReturnUrl, AppConsts.AdminAdministratorsUrl);

        var communityId = SteamIdParser.Parse(form.CommunityId)!.Value;

        if (communityId == currentUser.CommunityId && !form.SiteAccess)
        {
            Error(AppConsts.AdministratorOwnSiteAccessMessage);
            return Back(form.ReturnUrl, AppConsts.AdminAdministratorsUrl);
        }

        var flags = form.ServerAccess ? string.Concat(form.Flags ?? []) : null;
        var result = await administratorService.SaveAsync(new AdministratorChange(communityId, form.Name, form.SiteAccess, flags, form.Immunity), Actor(), cancellationToken);

        if (result == AdministratorSaveResult.Saved)
        {
            Saved();
            await SyncAsync(cancellationToken);
        }
        else
            Error(Message(result));

        return Back(form.ReturnUrl, AppConsts.AdminAdministratorsUrl);
    }

    [HttpPost("{communityId:long}/delete")]
    public async Task<IActionResult> Remove(long communityId, string? returnUrl, CancellationToken cancellationToken)
    {
        if (communityId == currentUser.CommunityId || !await administratorService.RemoveAsync(communityId, cancellationToken))
            Error(AppConsts.LastAdministratorMessage);
        else
            await SyncAsync(cancellationToken);

        return Back(returnUrl, AppConsts.AdminAdministratorsUrl);
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import(string? text, CancellationToken cancellationToken)
    {
        var import = await administratorService.ImportAsync(text, Actor(), cancellationToken);

        if (import.Added + import.Updated > 0)
            await SyncAsync(cancellationToken);

        TempData[AppConsts.AdministratorsImportedTempData] = new[] { import.Added, import.Updated, import.Unchanged, import.Invalid.Count };
        TempData[AppConsts.AdministratorsInvalidTempData] = import.Invalid.Take(AppConsts.AdministratorsInvalidShown).Select(line => Text.Clip(line, AppConsts.AdministratorsInvalidLineMaxLength)!).ToArray();

        return Redirect(AdministratorUrls.Admin(AdministratorListFilter.Servers, 1));
    }

    private async Task SyncAsync(CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        if (modules.IsEnabled(HubModule.ServerAdministrators) && currentUser.CommunityId is { } administrator)
            await remoteCommandService.QueueInternalAsync(administrator, currentUser.Name, Core.AppConsts.AdministratorSyncCommand, cancellationToken);
    }

    private AdministratorActor Actor()
    {
        return new AdministratorActor(currentUser.CommunityId, currentUser.Name);
    }

    private static string Message(AdministratorSaveResult result)
    {
        return result switch
        {
            AdministratorSaveResult.InvalidPlayer => AppConsts.InvalidSteamIdMessage,
            AdministratorSaveResult.NoAccess => AppConsts.AdministratorNoAccessMessage,
            AdministratorSaveResult.InvalidFlags => AppConsts.AdministratorInvalidFlagsMessage,
            _ => AppConsts.LastAdministratorMessage
        };
    }
}
