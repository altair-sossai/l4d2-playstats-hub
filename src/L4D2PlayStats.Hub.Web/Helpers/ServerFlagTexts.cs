using L4D2PlayStats.Hub.Core.Modules.Commands.Models;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ServerFlagTexts
{
    public static string Name(IStringLocalizer localizer, ServerFlag flag)
    {
        return (flag.Number == null ? localizer[flag.Name] : localizer[flag.Name, flag.Number]).Value;
    }
}
