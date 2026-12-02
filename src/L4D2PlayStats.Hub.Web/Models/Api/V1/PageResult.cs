using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// A page of a list. Ask for the next page with <c>page</c> until <c>page</c> reaches <c>totalPages</c>.
/// </summary>
/// <typeparam name="T">Type of the items.</typeparam>
public class PageResult<T>
{
    /// <summary>The items of the page, in the order of the list. Empty when the page is past the last one.</summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>Number of the page, starting at 1.</summary>
    /// <example>1</example>
    public required int Page { get; init; }

    /// <summary>Maximum number of items in a page.</summary>
    /// <example>25</example>
    public required int PageSize { get; init; }

    /// <summary>Number of items in the whole list.</summary>
    /// <example>132</example>
    public required int Total { get; init; }

    /// <summary>Number of pages of the whole list, at least 1.</summary>
    /// <example>6</example>
    public required int TotalPages { get; init; }

    public static PageResult<T> From(Page<T> page)
    {
        return new PageResult<T> { Items = page.Items, Page = page.Number, PageSize = page.Size, Total = page.Total, TotalPages = page.TotalPages };
    }
}
