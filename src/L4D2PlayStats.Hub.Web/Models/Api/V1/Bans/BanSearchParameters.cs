using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Bans;

/// <summary>
/// Search in the list of bans.
/// </summary>
public class BanSearchParameters
{
    /// <summary>Part of the name, a SteamID64, a Steam ID (STEAM_1:X:Y or [U:1:Z]) or a part of the reason, as in the search box of the bans page. Without it every active ban is listed.</summary>
    /// <example>cheat</example>
    [FromQuery(Name = AppConsts.PublicApiSearchParameter)]
    [StringLength(AppConsts.PublicApiSearchMaxLength, ErrorMessage = AppConsts.PublicApiSearchMessage)]
    public string? Q { get; init; }
}
