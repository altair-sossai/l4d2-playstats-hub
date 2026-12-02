using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Core.Infrastructure.Helpers;

public static class ResultPages
{
    public static Page<TResult> Requested<TSource, TResult>(Page<TSource> page, int requested, Func<TSource, TResult> selector)
    {
        return requested > page.Number ? new Page<TResult>([], requested, page.Size, page.Total) : page.Map(selector);
    }

    public static Page<TResult> Requested<TSource, TResult>(IReadOnlyList<TSource> items, int requested, int size, Func<TSource, TResult> selector)
    {
        var number = Paging.Clamp(requested, items.Count, size);
        var page = new Page<TSource>([.. items.Skip(Paging.Skip(number, size)).Take(size)], number, size, items.Count);

        return Requested(page, requested, selector);
    }
}
