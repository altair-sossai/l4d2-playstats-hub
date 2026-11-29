using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Bans;

public record BanScopeSummaryModel(BanScopes Scopes, int Shown);
