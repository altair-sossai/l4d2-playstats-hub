using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Filters;

public class AntiCheatServiceAuthorizeFilter(ISettingsService settingsService) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var settings = await settingsService.GetAsync<AntiCheatSettings>(context.HttpContext.RequestAborted);
        var key = ServiceKey(context.HttpContext.Request.Headers[AppConsts.AuthorizationHeader].ToString());

        if (key != null && !string.IsNullOrEmpty(settings.ServiceKeyHash) && SecretGenerator.Matches(key, settings.ServiceKeyHash))
            return;

        context.Result = new ObjectResult(new { error = AppConsts.AntiCheatServiceKeyRefused }) { StatusCode = StatusCodes.Status401Unauthorized };
    }

    private static string? ServiceKey(string header)
    {
        if (!header.StartsWith(AppConsts.AntiCheatServiceKeyScheme, StringComparison.OrdinalIgnoreCase))
            return null;

        var key = header[AppConsts.AntiCheatServiceKeyScheme.Length..].Trim();

        return key.Length == 0 ? null : key;
    }
}
