using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// Paging of a list.
/// </summary>
public class PageParameters
{
    /// <summary>Number of the page, from 1 to 100000. A page past the last one comes back with no items.</summary>
    /// <example>1</example>
    [FromQuery(Name = AppConsts.PublicApiPageParameter)]
    [Range(1, AppConsts.PublicApiMaxPage, ErrorMessage = AppConsts.PublicApiPageMessage)]
    public int Page { get; init; } = 1;

    /// <summary>Number of items in a page, from 1 to 100.</summary>
    /// <example>25</example>
    [FromQuery(Name = AppConsts.PublicApiPageSizeParameter)]
    [Range(1, AppConsts.PublicApiMaxPageSize, ErrorMessage = AppConsts.PublicApiPageSizeMessage)]
    public int PageSize { get; init; } = AppConsts.PublicApiDefaultPageSize;
}
