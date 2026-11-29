using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Bans;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route("admin/bans")]
public class BansAdminController(
    IBanService banService,
    IBanAlertService alertService,
    IBanReportService banReportService,
    ICommunityRankingService communityRankingService,
    IRelatedAccountsService relatedAccountsService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? tab, BanScopes blocks = BanScopes.None, int page = 1, int endedPage = 1, int alertsPage = 1, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var available = modules.AvailableBanScopes();
        var search = PlayerSearch.Of(q);
        var scope = blocks & available;
        var active = await banService.PageAsync(new BanListQuery(search, BanListFilter.Active, scope), page, AppConsts.BansPageSize, cancellationToken);
        var ended = await banService.PageAsync(new BanListQuery(search, BanListFilter.Ended, scope), endedPage, AppConsts.BansPageSize, cancellationToken);
        var alerts = await alertService.PageAsync(alertsPage, AppConsts.BansPageSize, cancellationToken);
        var term = q?.Trim();

        return View(new BansAdminModel
        {
            Active = new PagedListModel<Ban>(active),
            Ended = new PagedListModel<Ban>(ended),
            Alerts = new PagedListModel<BanAlertEntry>(alerts),
            ActiveCount = await banService.CountAsync(new BanListQuery(PlayerSearch.Of(null), BanListFilter.Active), cancellationToken),
            Available = available,
            Scope = scope,
            Tab = AdminTabs.Active(tab, AppConsts.BansActiveTab, AppConsts.BansEndedTab, AppConsts.BansAlertsTab),
            Search = term,
            ReturnUrl = BanUrls.Admin(term, AppConsts.BansActiveTab, active.Number, scope),
            AlertsReturnUrl = BanUrls.Admin(term, AppConsts.BansAlertsTab, alerts.Number, scope),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save(BanForm form, CancellationToken cancellationToken)
    {
        if (!await ValidAsync(form, cancellationToken))
            return Back(form.ReturnUrl, AppConsts.BansAdminUrl);

        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        if (!BanDurations.TryEndsAt(form.Duration, form.EndsAt, timeZone, clock.UtcNow, out var endsAt))
        {
            Error(AppConsts.BanInvalidEndMessage);
            return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
        }

        var communityId = SteamIdParser.Parse(form.CommunityId)!.Value;
        var scopes = form.Scopes.Join() & await AvailableAsync(cancellationToken);
        var result = await banService.AddAsync(new BanRequest(communityId, form.Name, endsAt, form.Reason, form.RelatedToBanId) { Scopes = scopes }, currentUser.BanActor(), cancellationToken);

        if (result != BanSaveResult.Saved)
        {
            Error(Message(result));
            return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
        }

        var main = await banService.ActiveAsync(communityId, scopes, cancellationToken);
        var accounts = new List<long> { communityId };

        foreach (var relatedId in await relatedAccountsService.ValidAsync(communityId, form.RelatedIds, cancellationToken))
            if (await banService.AddAsync(new BanRequest(relatedId, null, endsAt, form.Reason, main?.Id) { Scopes = scopes, OnlyMissingScopes = true }, currentUser.BanActor(), cancellationToken) == BanSaveResult.Saved)
                accounts.Add(relatedId);

        await ClearAsync(form, scopes, accounts, cancellationToken);

        if (accounts.Count > 1)
            TempData[AppConsts.RelatedLinkedTempData] = accounts.Count - 1;

        TempData[AppConsts.BanSavedTempData] = true;

        return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
    }

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(BanEditForm form, CancellationToken cancellationToken)
    {
        if (!await ValidAsync(form, cancellationToken))
            return Back(form.ReturnUrl, AppConsts.BansAdminUrl);

        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        if (!BanDurations.TryEndsAt(form.Duration, form.EndsAt, timeZone, clock.UtcNow, out var endsAt))
        {
            Error(AppConsts.BanInvalidEndMessage);
            return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
        }

        var available = await AvailableAsync(cancellationToken);
        var ban = await banService.FindAsync(form.Id, cancellationToken);
        var scopes = (form.Scopes.Join() & available) | ((ban?.Scopes ?? BanScopes.None) & ~available);
        var result = await banService.EditAsync(form.Id, scopes, endsAt, form.Reason, currentUser.BanActor(), cancellationToken);

        if (result == BanSaveResult.Saved)
            TempData[AppConsts.BanSavedTempData] = true;
        else
            Error(Message(result));

        return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
    }

    [HttpPost("lift")]
    public async Task<IActionResult> Lift(BanLiftForm form, CancellationToken cancellationToken)
    {
        if (await banService.LiftAsync(form.Id, form.Reason, currentUser.BanActor(), cancellationToken))
            TempData[AppConsts.BanLiftedTempData] = true;
        else
            Error(AppConsts.BanNotFoundMessage);

        return Back(form.ReturnUrl, AppConsts.BansAdminUrl);
    }

    [HttpPost("alerts/ignore")]
    [RequireModule(HubModule.Bans)]
    public async Task<IActionResult> Ignore(BanAlertForm form, CancellationToken cancellationToken)
    {
        if (await alertService.IgnoreAsync(form.Id, currentUser.CommunityId, cancellationToken))
            TempData[AppConsts.BanAlertIgnoredTempData] = true;
        else
            Error(AppConsts.BanAlertNotFoundMessage);

        return Back(form.ReturnUrl, AdminTabs.Url(AppConsts.BansAdminUrl, AppConsts.BansAlertsTab));
    }

    [HttpPost("import")]
    [RequireModule(HubModule.Bans)]
    public async Task<IActionResult> Import(string? text, CancellationToken cancellationToken)
    {
        var import = await banService.ImportAsync(text, currentUser.BanActor(), cancellationToken);

        TempData[AppConsts.BansImportedTempData] = new[] { import.Added, import.Unchanged, import.Invalid.Count };

        return Redirect(AppConsts.BansAdminUrl);
    }

    private async Task ClearAsync(BanForm form, BanScopes scopes, List<long> accounts, CancellationToken cancellationToken)
    {
        if (form.RemoveVotes && scopes.HasFlag(BanScopes.CommunityVotes))
        {
            var removed = 0;

            foreach (var account in accounts)
                removed += await communityRankingService.RemoveVoterAsync(account, cancellationToken);

            TempData[AppConsts.RemovedTempData] = removed;
        }

        if (form.RefuseRequests && scopes.HasFlag(BanScopes.BanRequests))
        {
            var refused = 0;

            foreach (var account in accounts)
                refused += await banReportService.RefusePendingOfAsync(account, AppConsts.BanBlockedRefusal, currentUser.BanActor(), cancellationToken);

            TempData[AppConsts.BanRequestsRefusedTempData] = refused;
        }
    }

    private async Task<BanScopes> AvailableAsync(CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        return modules.AvailableBanScopes();
    }

    private static string Message(BanSaveResult result)
    {
        return result switch
        {
            BanSaveResult.InvalidPlayer => AppConsts.InvalidSteamIdMessage,
            BanSaveResult.InvalidEnd => AppConsts.BanInvalidEndMessage,
            BanSaveResult.InvalidScopes => AppConsts.BanInvalidScopesMessage,
            BanSaveResult.AlreadyBanned => AppConsts.BanAlreadyActiveMessage,
            _ => AppConsts.BanNotFoundMessage
        };
    }
}
