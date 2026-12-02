using System.ComponentModel.DataAnnotations;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// Order of a list of players.
/// </summary>
public class PlayerSortParameters
{
    /// <summary>Statistic to sort by. Without it the players come in ranking order (by position). Ties are broken by the SteamID64.</summary>
    /// <example>Wins</example>
    [FromQuery(Name = AppConsts.PublicApiOrderByParameter)]
    [EnumDataType(typeof(PlayerResultProperty), ErrorMessage = AppConsts.PublicApiOrderByMessage)]
    public PlayerResultProperty? OrderBy { get; init; }

    /// <summary>True for ascending order (lowest first, or the last position first when there is no <c>orderBy</c>); false, the default, for descending order.</summary>
    /// <example>false</example>
    [FromQuery(Name = AppConsts.PublicApiAscendingParameter)]
    public bool Asc { get; init; }
}
