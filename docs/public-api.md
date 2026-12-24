# Public API

🌐 **English** | [Português](public-api.pt.md) | [Español](public-api.es.md)

Every L4D2 PlayStats Hub site has a public API with the same data its pages show: the ranking, the players, the matches, the championships, the game servers live, the bans and more. Use it to build a Discord bot, a widget for another site, an overlay for a stream or your own statistics.

The API is read-only, public and needs no key. It only answers `GET` requests and returns JSON.

## Contents

- [Where it is](#where-it-is)
- [Conventions](#conventions)
- [Errors](#errors)
- [Limits and caching](#limits-and-caching)
- [Privacy](#privacy)
- [Endpoints](#endpoints)
- [Examples](#examples)
- [The API of the game servers](#the-api-of-the-game-servers)

## Where it is

| What | Address |
|---|---|
| Base address | `https://<site>/api/v1` |
| Interactive reference | `https://<site>/api/docs` |
| OpenAPI document | `https://<site>/api/v1/openapi.json` |

`<site>` is the address of the site, such as `l4d2.com.br`. The interactive reference describes every endpoint, parameter and property, and lets you try each one in the browser. The OpenAPI document is the same description in JSON, ready to generate a client in any language.

## Conventions

- **JSON** with camelCase property names.
- **Players** are identified by their SteamID64 (`communityId`), always sent as a string because it does not fit in a JavaScript number, such as `"76561198000000001"`. `steamId` has the `STEAM_1:X:Y` form.
- **Game servers** are identified by their `publicId` and **championships** by their `slug`, both strings. Matches, maps, series and ban requests have numeric identifiers.
- **Dates** are in UTC, in the ISO 8601 format with a `Z` at the end, such as `2026-11-19T22:15:00Z`.
- **Enums** travel as their names, such as `Season` or `Win`. The reference lists the values of each enum with their meaning.
- **Nulls are left out.** A property without a value is not in the response, instead of coming as `null`.
- **Rates and progress**, such as `winRate`, are numbers from 0 to 1.
- **Addresses** of images and pages, such as `avatarUrl`, are relative to the site.
- **Texts** of `/skins` and `/commands` come in the language of `culture`: `en` (the default), `pt-BR` or `es`.
- **Lists** come in pages, always with the same envelope:

```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 25,
  "total": 312,
  "totalPages": 13
}
```

`page` goes from 1 to 100000; a page past the last one comes back with no items and the `page` you asked for. `pageSize` goes from 1 to 100 and is 25 when left out.

## Errors

Errors follow [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) (Problem Details), with the `application/problem+json` content type:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "The player is not ranked in the period.",
  "traceId": "00-..."
}
```

| Status | When |
|---|---|
| `400` | A parameter is invalid. `errors` says what is wrong with each one. |
| `404` | The item does not exist, or the feature it belongs to is turned off on this site. |
| `429` | Too many requests. See [Limits and caching](#limits-and-caching). |
| `500` | Something failed on the site. The problem has only the `traceId`, which the administrator can look up in the logs. |

Each site chooses which features it uses. When a module is turned off, such as the championships, its endpoints answer `404` as if they did not exist. The [endpoints table](#endpoints) says which module each one needs.

## Limits and caching

- **Rate limit.** Each client address can make up to 120 requests per minute. IPv6 addresses count by their `/64` network, so a client cannot dodge the limit by changing the end of its address. Past that the answer is `429`, with a `Retry-After` header that says how many seconds to wait. The administrator of a site can change the number with the `Hub__PublicApiRequestsPerMinute` setting. A site behind a reverse proxy must list the proxy in `Hub__TrustedProxies` ([Docker](install-docker.md), [Linux](install-linux.md)); otherwise every request seems to come from the proxy and all clients share one limit.
- **Caching.** Responses are cached for about 60 seconds, and refreshed as soon as a game server sends new statistics or an administrator changes the settings, the championships, the bans, the ban requests (and their votes) or the skins. Asking more often than that brings nothing new. A successful answer says so in its `Cache-Control` header (`public, max-age=60`); errors carry `Cache-Control: no-store`.
- **Live data.** The endpoints of the game servers (`/servers`, `/servers/{publicId}` and `/servers/{publicId}/feed`) are cached for about 5 seconds. Like the live page of the site, they show the game a few seconds late.
- **CORS** is open to any origin, so a page on another site can call the API straight from the browser.

## Privacy

The API shows only what any visitor of the site sees without signing in, and follows the same choices the site makes: the voters of the community ranking and of the ban requests, and the related accounts of a player, appear only when the site shows them. Nothing reserved to administrators, no secrets, no championships still being prepared and nothing that depends on who calls it. The stars and the skins of each player are not part of it.

## Endpoints

Every address below starts with `/api/v1`. Parameters in braces are part of the path; the others go in the query string.

### Ranking and periods

Module: [Ranking and statistics](modules.md#ranking-and-statistics).

| Endpoint | What it returns |
|---|---|
| `GET /periods` | The season in progress, the periods of the period selector (seasons, years, all time) and every season that has started. |
| `GET /ranking` | A page of the ranking of a period, position 1 first, with experience, patent and totals. Takes `season`, `year` or `period=all-time`; without them, the current season. |

### Players and comparison

Module: [Ranking and statistics](modules.md#ranking-and-statistics).

| Endpoint | What it returns |
|---|---|
| `GET /players` | A page of the ranked players of a period, sorted by any statistic with `orderBy` and `asc`. |
| `GET /players/{communityId}` | The details of a player in a period: position, patent, statistics, previous names, results by match and campaign, teammates and opponents, recent matches. |
| `GET /players/{communityId}/compare/{otherCommunityId}` | Two players side by side, with the matches they played together and against each other. |

### Patents

Module: [Ranking and statistics](modules.md#ranking-and-statistics).

| Endpoint | What it returns |
|---|---|
| `GET /patents` | The 15 patents with the experience each one needs, the points of each event of a match and the length of a season. |

### Matches and map statistics

Module: [Ranking and statistics](modules.md#ranking-and-statistics).

| Endpoint | What it returns |
|---|---|
| `GET /matches` | A page of the matches, the newest first. Filters: `season`, `year`, `server` (its `publicId`) and `player` (a SteamID64). |
| `GET /matches/{id}` | A match: server, campaign, score, both teams with the totals of each player, and every map. |
| `GET /matches/{id}/maps/{fileId}` | The full statistics of one map of a match, round half by round half, for every survivor and infected player. |

### Community ranking and votes

Module: [Community ranking](modules.md#community-ranking).

| Endpoint | What it returns |
|---|---|
| `GET /community/ranking` | A page of the ranking voted by the players, with each rating and its margin. |
| `GET /community/votes` | A page of the latest votes, the newest first. Filters: `player` and, when the site shows who voted, `voter`. |

### Championships

Module: [Championships](modules.md#championships).

| Endpoint | What it returns |
|---|---|
| `GET /championships` | The championships in progress and a page of the finished and cancelled ones. |
| `GET /championships/{slug}` | A championship: settings, rules, podium, stages, campaigns and participants. |
| `GET /championships/{slug}/teams` | The teams with their players, and the participants without a team. |
| `GET /championships/{slug}/standings` | The standings of each league stage, group by group. |
| `GET /championships/{slug}/bracket` | The brackets of each knockout stage, round by round. |
| `GET /championships/{slug}/games` | Every series with its date, deadline, result and games. |
| `GET /championships/{slug}/series/{seriesId}` | A series with its teams, result, date, vetoes and games. |
| `GET /championships/{slug}/statistics` | The wins and losses of each team and the totals of each player. |

### Servers and live data

Module: [Live server](modules.md#live-server). Cached for about 5 seconds.

| Endpoint | What it returns |
|---|---|
| `GET /servers` | The game servers with their address, connection state, map, score and number of players. |
| `GET /servers/{publicId}` | What a server is playing now: round, scoreboard, survivors, infected and spectators. When the administration set a delay for the broadcast of the matches of the server, `broadcast.delayInSeconds` has it, for the program that broadcasts them; without one, there is no `broadcast`. |
| `GET /servers/{publicId}/feed` | The chat messages and plays of a server, oldest first. Use `after` with the highest `sequence` received to get only the new ones. |

### Bans and ban requests

| Endpoint | Module | What it returns |
|---|---|---|
| `GET /bans` | [Bans](modules.md#bans) | A page of the active bans from the game servers, the newest first. Search with `q`: a name, a Steam ID or part of the reason. |
| `GET /ban-requests/{id}` | [Ban requests](modules.md#ban-requests) | A ban request once the administration opened a vote or closed it: the player, the reason, the vote and the answer. |

### Skins catalog

Module: [Weapon skin shop](modules.md#weapon-skin-shop).

| Endpoint | What it returns |
|---|---|
| `GET /skins` | The skins on sale with weapon, rarity, price in stars, pictures and author, and the current season. Takes `culture`. |

### Campaigns

Always available.

| Endpoint | What it returns |
|---|---|
| `GET /campaigns` | Every campaign the site knows, official or custom, with its maps in order and its picture. |

### Commands

Always available.

| Endpoint | What it returns |
|---|---|
| `GET /commands` | The chat commands of the game servers, in sections, without those of the features turned off. The administrator commands carry the SourceMod `flags` that allow them. Takes `culture`. |

## Examples

Replace `stats.example.com` with the address of the site.

The first page of the ranking of the current season, 10 players at a time:

```bash
curl "https://stats.example.com/api/v1/ranking?pageSize=10"
```

```json
{
  "items": [
    {
      "position": 1,
      "player": {
        "communityId": "76561198000000001",
        "steamId": "STEAM_1:1:19867136",
        "name": "Player",
        "avatarUrl": "/avatar/76561198000000001",
        "profileUrl": "https://steamcommunity.com/profiles/76561198000000001"
      },
      "experience": 1520,
      "patent": { "current": { ... }, "next": { ... }, "progress": 0.42, "maxLevel": false, "levelUp": false, "levelDrop": false },
      "statistics": { ... }
    }
  ],
  "page": 1,
  "pageSize": 10,
  "total": 87,
  "totalPages": 9
}
```

The details of a player in the year 2026:

```bash
curl "https://stats.example.com/api/v1/players/76561198000000001?year=2026"
```

The last 5 matches of one game server:

```bash
curl "https://stats.example.com/api/v1/matches?server=competitive-1&pageSize=5"
```

What that server is playing now:

```bash
curl "https://stats.example.com/api/v1/servers/competitive-1"
```

The `publicId` of each server, such as `competitive-1`, comes in `GET /api/v1/servers`.

## The API of the game servers

The site has other endpoints under `/api/...`, without `v1`, such as `/api/statistics` and `/api/servers`. They are made for the SourceMod plugins of the game servers and for the pages of the site, many of them need the key of a game server, and they are not part of the public API: the conventions, limits and reference above do not apply to them. They are separate and did not change, so the plugins keep working as before. The [game server guide](game-server.md) describes the ones a server owner needs.
