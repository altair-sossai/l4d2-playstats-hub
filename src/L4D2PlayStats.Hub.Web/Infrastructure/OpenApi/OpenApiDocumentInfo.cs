using System.Text;
using Microsoft.OpenApi;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public static class OpenApiDocumentInfo
{
    public static OpenApiInfo Create()
    {
        return new OpenApiInfo
        {
            Title = AppConsts.PublicApiTitle,
            Version = AppConsts.PublicApiDocumentName,
            Description = Description(),
            Contact = new OpenApiContact { Name = AppConsts.ProjectName, Url = new Uri(AppConsts.ProjectUrl) }
        };
    }

    private static string Description()
    {
        var text = new StringBuilder();

        text.Append("Read-only public API of an L4D2 PlayStats Hub site: the competitive ranking of a Left 4 Dead 2 community, its players, statistics and patents. It returns the same data the pages of the site show.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Base address").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append($"Every endpoint lives under `{AppConsts.PublicApiPath}` on the address of the site, such as `https://example.com{AppConsts.PublicApiPath}/ranking`. This document is at `{AppConsts.PublicApiDocumentPath}` and its interactive reference at `{AppConsts.PublicApiDocsPath}`.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Ranking concepts").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Season**: a block of a few months (see `seasonLengthInMonths` in `GET /api/v1/patents`). The ranking of a season starts from zero, so the current season is the main ranking.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Period**: the ranking can be read for a season (`season={id}`), a calendar year (`year={yyyy}`) or all time (`period=all-time`). Without any of them the current season is used. `GET /api/v1/periods` lists them.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Experience (XP)**: points earned in the matches of the period. A win adds points, a loss removes points, MVP awards and tank wipes add points, a rage quit removes points and administrators may subtract punishments. It never goes below 0. The amounts are in `GET /api/v1/patents`.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Position**: the rank of the player, ordered by experience. Only matches that count for the ranking are used.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Patent and level**: 15 rank insignias (levels 1 to 15, from Bronze #1 to Global) reached with experience.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **MVP**: the SI MVP award goes to the survivor who dealt the most damage to special infected in a map, the CI MVP award to the one who killed the most common infected. The LVP award goes to the one who dealt the most friendly fire.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Conventions").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("- JSON with camelCase property names.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Players are identified by their SteamID64 (`communityId`), always a string because it does not fit in a JavaScript number. `steamId` has the STEAM_1:X:Y form.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Dates are in UTC, in the ISO 8601 format with a `Z` at the end.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Enums travel as their names, such as `Season` or `Win`. Each enum lists its values with their meaning.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Properties without a value are left out of the response instead of being sent as `null`.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Rates and progress, such as `winRate`, are numbers from 0 to 1 with up to 4 decimal places.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Addresses of images and pages, such as `avatarUrl`, are relative to the site.").Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Lists come in pages: `{{ items, page, pageSize, total, totalPages }}`. `page` starts at 1 and `pageSize` goes from 1 to {AppConsts.PublicApiMaxPageSize} ({AppConsts.PublicApiDefaultPageSize} by default).").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Errors").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("Errors follow RFC 9457 (Problem Details), with the `application/problem+json` content type.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("- `400`: a parameter is invalid. `errors` says what is wrong with each one.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- `404`: the item does not exist, or the feature it belongs to is turned off on this site. Each site chooses which features it uses.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- `429`: too many requests (see below).").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Limits and caching").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Each client address can make up to {AppConsts.PublicApiRequestsPerMinute} requests per minute (the site may set another number). Past that the answer is `429` with a `Retry-After` header with the seconds to wait.").Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Responses are cached for about {AppConsts.PublicApiCacheInSeconds} seconds and refreshed as soon as new statistics arrive, so polling more often brings nothing new.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- CORS is open to any origin for `GET` requests, so the API can be called from a browser.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- There is no authentication: every endpoint is public and read-only.").Append(AppConsts.PublicApiLineBreak);

        return text.ToString();
    }
}
