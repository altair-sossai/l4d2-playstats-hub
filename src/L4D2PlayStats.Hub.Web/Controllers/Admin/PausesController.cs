using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Models.Pauses;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

public class PausesController(IActionPauseService pauseService, IBanReportService banReportService, ISiteClock siteClock, IClock clock) : AdminControllerBase
{
    [HttpPost(AppConsts.PausesAdminUrl)]
    public async Task<IActionResult> Save(PausesForm form, CancellationToken cancellationToken)
    {
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var pauses = new Dictionary<SiteAction, ActionPause>();

        foreach (var item in form.Pauses)
        {
            var reopensAt = item.Allowed ? null : ChampionshipDates.ToUtc(item.ReopensAt, timeZone);
            var invalid = !item.Allowed && !string.IsNullOrWhiteSpace(item.ReopensAt) && (reopensAt == null || reopensAt <= clock.UtcNow);

            if (!ModelState.IsValid || !Enum.IsDefined(item.Action) || invalid)
            {
                Error(AppConsts.PauseInvalidDateMessage);

                return Back(form.ReturnUrl, AppConsts.AdminUrl);
            }

            pauses[item.Action] = new ActionPause { Paused = !item.Allowed, Message = item.Message, ReopensAtUtc = reopensAt };
        }

        await pauseService.SaveAsync(pauses, cancellationToken);
        await banReportService.RefreshAsync(cancellationToken);
        Saved();

        return Back(form.ReturnUrl, AppConsts.AdminUrl);
    }
}
