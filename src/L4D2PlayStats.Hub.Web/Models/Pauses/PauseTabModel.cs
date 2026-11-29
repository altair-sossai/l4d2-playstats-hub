using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Pauses;

public record PauseTabModel(string ReturnUrl, params SiteAction[] Actions);
