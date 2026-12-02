using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// Filters of a list of matches. Every filter is optional and they can be combined; without any of them every match is listed.
/// </summary>
public class MatchListParameters : IValidatableObject
{
    /// <summary>Only the matches of this season (<c>seasonId</c> in <c>GET /api/v1/periods</c>). A season with no matches gives an empty list.</summary>
    /// <example>12</example>
    [FromQuery(Name = AppConsts.PublicApiSeasonParameter)]
    public int? Season { get; init; }

    /// <summary>Only the matches whose last map was played in this calendar year, in the time zone of the site. Cannot be used together with <c>season</c>: the answer is 400 (the matches page of the site keeps the season and ignores the year instead).</summary>
    /// <example>2026</example>
    [FromQuery(Name = AppConsts.PublicApiYearParameter)]
    [Range(AppConsts.PublicApiMinimumYear, AppConsts.PublicApiMaximumYear, ErrorMessage = AppConsts.PublicApiMatchYearMessage)]
    public int? Year { get; init; }

    /// <summary>Only the matches of this game server: its <c>publicId</c>, as in the <c>server</c> of each match. An unknown server gives an empty list.</summary>
    /// <example>competitive-1</example>
    [FromQuery(Name = AppConsts.PublicApiServerParameter)]
    [StringLength(AppConsts.PublicApiServerMaxLength, ErrorMessage = AppConsts.PublicApiServerMessage)]
    public string? Server { get; init; }

    /// <summary>Only the matches this player took part in, by the SteamID64 of the player: in a team, or as a player who left before the end.</summary>
    /// <example>76561198000000001</example>
    [FromQuery(Name = AppConsts.PublicApiPlayerParameter)]
    public string? Player { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Season != null && Year != null)
            yield return new ValidationResult(AppConsts.PublicApiMatchPeriodConflictMessage, [AppConsts.PublicApiYearParameter]);
    }
}
