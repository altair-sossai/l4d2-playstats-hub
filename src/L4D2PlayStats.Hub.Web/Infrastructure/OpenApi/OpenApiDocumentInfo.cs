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

        text.Append("Read-only public API of an L4D2 PlayStats Hub site: the competitive ranking of a Left 4 Dead 2 community and everything around it, such as players, matches, championships, live game servers and bans. It returns the same data the pages of the site show to a visitor who is not signed in.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Base address").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append($"Every endpoint lives under `{AppConsts.PublicApiPath}` on the address of the site, such as `https://example.com{AppConsts.PublicApiPath}/ranking`. This document is at `{AppConsts.PublicApiDocumentPath}` and its interactive reference, where every endpoint can be tried, at `{AppConsts.PublicApiDocsPath}`.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## What it offers").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Ranking and periods**: the ranking of a season, a year or all time, and the periods it can be read for (`/ranking`, `/periods`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Players and comparison**: the ranked players sorted by any statistic, the details of a player and two players side by side (`/players`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Patents**: the 15 patents, the experience each one needs and how experience is earned (`/patents`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Matches and map statistics**: the matches of every game server, the totals of each match and the full statistics of each map (`/matches`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Community ranking and votes**: the ranking voted by the players and the latest votes (`/community`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Championships**: the championships with their teams, standings, brackets, games, series and statistics (`/championships`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Servers and live data**: the game servers, what each one is playing now and its feed of chat messages and plays (`/servers`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Bans and ban requests**: the active bans and the ban requests made public (`/bans`, `/ban-requests`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Skins catalog**: the weapon skins on sale in the shop and the season (`/skins`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Campaigns**: the campaigns the site knows, with their maps in order (`/campaigns`).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- **Commands**: the chat commands of the game servers (`/commands`).").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("Each site turns its features on or off. The endpoints of a feature that is turned off answer `404`.").Append(AppConsts.PublicApiLineBreak);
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
        text.Append("- Game servers are identified by their `publicId` and championships by their `slug`, both strings. Matches, maps, series and ban requests have numeric identifiers.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Dates are in UTC, in the ISO 8601 format with a `Z` at the end.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Enums travel as their names, such as `Season` or `Win`. Each enum lists its values with their meaning.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Properties without a value are left out of the response instead of being sent as `null`.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Rates and progress, such as `winRate`, are numbers from 0 to 1 with up to 4 decimal places.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Addresses of images and pages, such as `avatarUrl`, are relative to the site.").Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Lists come in pages: `{{ items, page, pageSize, total, totalPages }}`. `page` goes from 1 to {AppConsts.PublicApiMaxPage} (a page past the last one has no items) and `pageSize` goes from 1 to {AppConsts.PublicApiMaxPageSize} ({AppConsts.PublicApiDefaultPageSize} by default).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- Endpoints with texts, such as `/skins` and `/commands`, take `culture=en`, `pt-BR` or `es`. English is the default.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Errors").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("Errors follow RFC 9457 (Problem Details), with the `application/problem+json` content type.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("- `400`: a parameter is invalid. `errors` says what is wrong with each one.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- `404`: the item does not exist, or the feature it belongs to is turned off on this site. Each site chooses which features it uses.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- `429`: too many requests (see below).").Append(AppConsts.PublicApiLineBreak);
        text.Append("- `500`: something failed on the site; the problem only has the `traceId` to look up in the logs of the site.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Limits and caching").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Each client address can make up to {AppConsts.PublicApiRequestsPerMinute} requests per minute (the site may set another number); IPv6 addresses count by their `/64` network. Past that the answer is `429` with a `Retry-After` header with the seconds to wait.").Append(AppConsts.PublicApiLineBreak);
        text.Append($"- Responses are cached for about {AppConsts.PublicApiCacheInSeconds} seconds and refreshed as soon as new statistics arrive or an administrator changes the settings, the championships, the bans, the ban requests (and their votes) or the skins, so polling more often brings nothing new. A successful answer has `Cache-Control: public, max-age=` with those seconds; errors have `Cache-Control: no-store`.").Append(AppConsts.PublicApiLineBreak);
        text.Append($"- The live data of the game servers (`/servers`, `/servers/{{publicId}}` and `/servers/{{publicId}}/feed`) is cached for about {AppConsts.PublicApiLiveCacheInSeconds} seconds and follows the game a few seconds late, like the live page of the site.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- CORS is open to any origin for `GET` requests, so the API can be called from a browser.").Append(AppConsts.PublicApiLineBreak);
        text.Append("- There is no authentication: every endpoint is public and read-only.").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("## Privacy").Append(AppConsts.PublicApiLineBreak);
        text.Append(AppConsts.PublicApiLineBreak);
        text.Append("The API shows only what any visitor of the site sees without signing in, and follows the same choices the site makes, such as whether voters or related accounts are public. Nothing reserved to administrators, no secrets and nothing that depends on who calls it.").Append(AppConsts.PublicApiLineBreak);

        return text.ToString();
    }
}
