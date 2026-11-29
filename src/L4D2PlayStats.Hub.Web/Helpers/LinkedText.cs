using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static partial class LinkedText
{
    public static IHtmlContent Of(string? text)
    {
        var builder = new HtmlContentBuilder();
        var value = text ?? string.Empty;
        var position = 0;

        foreach (Match match in LinkRegex().Matches(value))
        {
            var url = match.Value.TrimEnd(AppConsts.LinkTrailing);
            var encoded = HtmlEncoder.Default.Encode(url);

            builder.Append(value[position..match.Index]);
            builder.AppendHtml($"""<a href="{encoded}" target="_blank" rel="nofollow ugc noopener noreferrer">{encoded}</a>""");
            position = match.Index + url.Length;
        }

        builder.Append(value[position..]);

        return builder;
    }

    [GeneratedRegex(AppConsts.LinkPattern, RegexOptions.IgnoreCase)]
    private static partial Regex LinkRegex();
}
