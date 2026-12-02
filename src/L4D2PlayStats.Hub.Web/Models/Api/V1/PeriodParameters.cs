using System.ComponentModel.DataAnnotations;
using L4D2PlayStats.Hub.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// The period to calculate the ranking for. Give at most one of the three; with none, the current season is used. <c>GET /api/v1/periods</c> lists the values.
/// </summary>
public class PeriodParameters : IValidatableObject
{
    /// <summary>Identifier of a season that has started (<c>seasonId</c> in <c>GET /api/v1/periods</c>).</summary>
    /// <example>12</example>
    [FromQuery(Name = AppConsts.PublicApiSeasonParameter)]
    public int? Season { get; init; }

    /// <summary>A calendar year with at least one season: every match played in that year.</summary>
    /// <example>2026</example>
    [FromQuery(Name = AppConsts.PublicApiYearParameter)]
    public int? Year { get; init; }

    /// <summary><c>all-time</c> for every match ever played. No other value is accepted.</summary>
    /// <example>all-time</example>
    [FromQuery(Name = AppConsts.PublicApiPeriodParameter)]
    [AllowedValues(AppConsts.AllTimeHistoryId, null, ErrorMessage = AppConsts.PublicApiPeriodValueMessage)]
    public string? Period { get; init; }

    public bool IsAllTime()
    {
        return PeriodIds.IsAllTime(Period);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var given = (Season == null ? 0 : 1) + (Year == null ? 0 : 1) + (Period == null ? 0 : 1);

        if (given > 1)
            yield return new ValidationResult(AppConsts.PublicApiPeriodConflictMessage, [AppConsts.PublicApiPeriodParameter]);
    }
}
