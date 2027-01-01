# Administration

🌐 **English** | [Português](administration.pt.md) | [Español](administration.es.md)

The administration area is where the site is configured. It is open only to administrators: **Admin** in the menu at the top, or `/admin`. Every page of the area has the [administration menu](#the-administration-menu) on the left.

This page covers the overview, the game servers, the modules, the settings, the administrators and the backup. Other administration pages are explained with their feature:

| Menu item | Explained in |
|---|---|
| Patents | [Patents](patents.md) |
| Game modes, Campaigns | [Game modes and campaigns](game-modes-and-campaigns.md) |
| Purchases, Prices, Catalog, Shop settings | [Weapon skin shop > For administrators](skin-shop.md#for-administrators) |
| Community ranking | [Community ranking > For administrators](community-ranking.md#for-administrators) |
| Site chat, Remote commands, Player connections, Forced names | [Moderation](moderation.md) |
| Anti-Cheat settings | [Anti-Cheat > For administrators](anti-cheat.md#for-administrators) |
| Championships | [Championships > For administrators](championships.md#for-administrators) |
| Bans | [Bans > For administrators](bans.md#for-administrators) |
| Ban requests | [Ban requests > For administrators](ban-requests.md#for-administrators) |
| Punishments | [Moderation > Punishments](moderation.md#punishments) |
| Match abandons | [Rules, match abandons and incidents > For administrators](rules.md#for-administrators) |
| Incidents | [Rules, match abandons and incidents > Friendly fire and incidents](rules.md#friendly-fire-and-incidents) |
| Rules | [Rules, match abandons and incidents > The Rules page](rules.md#the-rules-page) |
| Clips | [Clips > For administrators](clips.md#for-administrators) |
| Streaming channels | [Streaming channels > Reviewing the requests](streaming-channels.md#reviewing-the-requests) |

An item whose module is off is not in the menu.

[Back to the manual](README.md)

## Contents

- [The administration menu](#the-administration-menu)
- [Overview](#overview)
- [Game servers](#game-servers)
- [Modules](#modules)
- [Settings](#settings)
- [Administrators](#administrators)
- [Backup](#backup)

## The administration menu

Every administration page has the same menu on the left, with the page you are on highlighted. The page of one game server highlights **Game servers**. The menu groups the pages:

| Group | Pages |
|---|---|
| Site | Overview, Settings, Modules, Administrators, Backup, Rules |
| Game servers | Game servers, Remote commands, Player connections |
| Moderation | Bans, Ban requests, Punishments, Match abandons, Incidents, Site chat, Forced names, Clips, Streaming channels |
| Ranking | Game modes, Campaigns, Patents, Community ranking |
| Championships | Championships |
| Skin shop | Purchases, Prices, Catalog, Shop settings |
| Anti-Cheat | Anti-Cheat settings |

A page whose module is off is not in the menu, and a group with no pages left disappears. On a long page the menu stays in view while you scroll. The menu at the top of the site stays as it is, with **Admin** to come back here from any page.

On a phone the menu is folded into a bar above the page that names the page you are on. Tap it to open the full list:

![The administration menu open on a phone](../images/en/admin-phone-menu.webp)

## Overview

![The overview of the administration area](../images/en/admin-overview.webp)

- **The counters**: game servers, statistics files received, matches, ranked matches, players and seasons.
- **A warning** when game configurations seen on your servers match no [game mode rule](game-modes-and-campaigns.md#game-modes). Their matches do not count for the ranking until a rule covers them. **Review the game modes** opens the page.
- **Game servers**: each server with its state and the number of files it sent.
- **Maintenance > Reprocess all matches**: rebuilds every match from the stored statistics files, with the current game modes, campaigns and the option about unknown maps. Use it after changing those rules if old matches should follow them. It asks for confirmation and says how many matches were rebuilt. With a lot of data it takes a while.

## Game servers

![The list of game servers](../images/en/admin-servers.webp)

The **Game servers** tab lists the servers, 20 per page, with the identifier, the state and the number of statistics files. **Edit** on a row opens the [page of the server](#the-page-of-a-server), and **Delete** removes it after a confirmation; a server that already sent statistics files can only be disabled. The **Add** button, above the list on the right, opens the window **Add a game server**, which asks for:

| Field | What it is for |
|---|---|
| Server name | The name shown on the site. |
| Address players connect to (optional) | Shown on the live server page with a copy button, and used by the `connect` button. For example `play.example.com:27015` or an IP and port. |
| Alternative address, such as a DNS name (optional) | Shown next to the address, as a second way to connect. Each of the two addresses is a DNS name or an IP, with or without a port; any other text is refused. |
| Description (optional) | A short plain text, up to 300 characters, shown under the name on the live server page to help players choose, such as "for those who want to play seriously" and "for those who want to play relaxed". It does not change how the server counts for the ranking. |

![Adding a game server](../images/en/admin-servers-add.webp)

The **Live server page** tab sets for every server, with **Save** at the bottom: the delay of the live page (15 seconds), how often an open live page refreshes (2600 ms), the seconds without a signal before a server shows offline (90) and the minutes a remote command waits for the server (5).

![The Live server page tab](../images/en/admin-servers-live.webp)

After **Save**, the page of the new server shows the token once, with the instructions. Copy it then: see [First-run setup > Step 4](first-run.md#step-4-the-game-server).

### The page of a server

![The page of one game server](../images/en/admin-server.webp)

| Tab | What it has |
|---|---|
| Connection | **How to connect this server**: the download of the plugins, the two lines for `cfg/playstats.cfg` (with `exec playstats.cfg` in `cfg/server.cfg`), the `sm plugins load` lines for `cfg/sharedplugins.cfg`, and what to do next. After the first time, the key part of the token is shown as `YOUR-KEY`, because the site does not keep it. Under it, **Status**: the [connection status](first-run.md#the-connection-status) and the checklist, updated every 3 seconds, and the last hostname, map, configuration and SourceMod version the server reported. |
| Details | The name, the two addresses, the description, **Enabled**, and the identifier, with **Save** under the panel. A disabled server is not shown on the live server page, and the site refuses what it sends. |
| Broadcast | The broadcast account of the server and what the program that broadcasts its matches does, with their own **Save**. See below. |
| Broadcast key | **Generate a broadcast key** creates the token of the program that broadcasts the matches of this server and shows it once, on this tab. See below. |
| Key | **Generate a new key** creates a new token and shows it once, on the Connection tab. The game server is disconnected until its configuration has the new token. |
| Delete | **Delete** removes a server that never sent a statistics file; a server with files can only be disabled. |

The identifier is made from the name when the server is created and never changes. Renaming a server does not change its token.

On the Broadcast tab, **Broadcast account (optional)** takes the SteamID or the profile link of the Steam account that broadcasts the matches of this server from inside the game: a spectator account used only for that, for example with the separate project L4D2 Match Stream. Empty means the server has no broadcast account. On this server the site and the plugins treat the account as if it were not a player: it stays a spectator, it is left out of the queue, it is not shown among the spectators on the live server page nor in the answer of the [public API](../public-api.md) for the server, it does not count among the spectators that wait for a place, and during a championship game that keeps the server for its participants it may enter, as the staff does. What happens inside the game (the queue and the spectators that wait) needs the `l4d2_broadcast_accounts` plugin on the game server (see [the plugins guide](../../plugins/README.md#the-plugins)).

The rest of the tab is for the program that broadcasts the matches of this server, such as L4D2 Match Stream. The site keeps these values and the program reads them every minute, so none of them is set on the machine that broadcasts:

| Field | Empty uses | What it does |
|---|---|---|
| Broadcast the matches of this server | Off | While it is on, the program joins the server and goes on air when a match starts. Turning it off during a broadcast ends it, as when the match ends. |
| Title of the broadcast (optional) | `{campaign} {score} \| {server}` | The title on YouTube: `{campaign}` becomes the name of the campaign, `{score}` the score, `{server}` the name of the server and `{date}` the day and time the broadcast started. Up to 100 characters. |
| Who can watch the broadcast | Public | **Public** lists the broadcast on the channel, **Unlisted** leaves it to who has the link, and **Private** to the owner of the channel; the video of a private broadcast does not appear on the [page of the server](live-server.md). |
| Minimum players | 4 | How many players, survivors and infected together, the server needs for a broadcast to start. From 1 to 30. |
| Starts after (s) | 30 | How long the server must have those players before the program joins it. From 0 to 600. |
| Ends after (s) | 300 | How long the server must be without those players before the broadcast ends, so that a pause or a change of map does not end it. From 30 to 3600. |
| Delay (s) | 60 | How far behind the game the broadcast shows it, so that nobody watching it can tell a team where the other team is. From 60 to 900. It is not the delay of the live page, which the **Live server page** tab of the game servers sets for every server. |
| Video quality | 1080p | The size of the video of the broadcast: **720p** (1280x720) or **1080p** (1920x1080). |
| Frames per second | 60 | How many frames the video of the broadcast has each second: **30** or **60**. |
| Bitrate (kbps) | Automatic | How much data the video of the broadcast uses each second. From 2000 to 20000. Empty uses the bitrate of the quality and the frames per second chosen: 4000 for 720p at 30, 6000 for 720p at 60, 8000 for 1080p at 30 and 12000 for 1080p at 60. Measured on the machine of the project, 1080p only looks better than 720p from about 9000 kbps; below that, choose 720p. |
| Max. per match | 3 | How many broadcasts a match can have: the first one and the ones opened after YouTube ended one in the middle of the match. After the last one, the rest of the match is not broadcast. From 1 to 10. |

**Save** saves the account and these values together: a text that is not a Steam account, or a value outside its range, is refused and nothing is saved. None of these values is in the [public API](../public-api.md).

The program signs in to the site with the **broadcast key** of the server, generated on the Broadcast key tab. The token is shown once and goes in the settings of the program (`Stream__Hub__Key` in L4D2 Match Stream). It is not the key of the game server: it only reads the values above (`GET /api/broadcast/settings`) asks the site for access to the YouTube channel (`POST /api/broadcast/youtube-token`, see [Broadcasts](#broadcasts)) and tells the site which video is on the air (`PUT /api/broadcast/on-air` every few seconds while YouTube plays the broadcast, `DELETE` when it ends), and the key of the game server does none of them. The site keeps the video in memory and shows it on the [live page](live-server.md#the-live-page) of the server; a video the program stopped telling about leaves the page after 90 seconds. A new broadcast key stops the program until its settings have the new token. **Remove the broadcast key**, on the same tab, leaves the server with no broadcast key: the program is refused until a new key is generated. The tab also shows when the program last made a request with the key; the site keeps that time in memory, so it starts empty each time the site restarts.

## Modules

![The modules](../images/en/admin-modules.webp)

The core is always on: game server registration, statistics upload, Steam sign-in and the administration area. Everything else is a module. A module that is off disappears from the menu, and its pages and its API answer as not found. Turning a module off deletes nothing; its data comes back when it is turned on again. The [modules guide](../modules.md) shows what each module does, with screenshots.

| Module | What it contains | Needs | Default | When it is off |
|---|---|---|---|---|
| Ranking and statistics | Ranking, matches, players, patents and punishments. | | On | The first page shows a short welcome text. Matches are still built from the files, out of sight. The player links still open the [basic player page](players.md#a-player-without-statistics), with the Steam profile, but without statistics. |
| Live server | The match in progress on each server. | | On | No **Server** menu item. The plugins' live data is refused. The related accounts and player connections are not shown, whatever [Privacy](#privacy) says. |
| Site chat | Writing in the game chat from the live page, its limits and the chat bans. | Live server | Off | No chat box on the live page and no **Site chat** page. |
| Remote commands | Commands sent by administrators from the site to a game server. | Live server | Off | No **Remote commands** page and no terminal on the live page. |
| Weapon skin shop | Stars, purchases, gifts and equipped skins. | Ranking | Off | No **Skins** menu item, no stars in the menu bar, no Skins tab on the player page. The game server gets no skins. |
| Community ranking | Pairwise voting and its ranking. | | Off | No **Community** menu item. |
| Streaming channels | The [channels](streaming-channels.md) where the players stream, approved by the administration and shown while they play. | | Off | No **My channels** page and no **Streaming channels** page in the administration. The channels are not shown on the player pages or on the live page. |
| Shared queue | One queue of players for every game server, kept by the site for the `l4d2_shared_queue` plugin. | | Off | The site does not answer the plugin, and each game server keeps a queue of its own. |
| Clips | [Clips](clips.md) of the live broadcasts, made by the players with `!clip`. | Live server | Off | No **Clips** and **My clips** menu items, no Clips tab on the player page, and the command answers that the clips are not available. |
| Match abandons | Takes experience and bans [who leaves a match](rules.md) and does not come back. | Ranking, Bans | Off | The game servers stop watching who leaves. The punishments already given stay. |
| Incidents | Stops and records who hurts the own team, and records who dies alone. [See how](rules.md#friendly-fire-and-incidents). | Ranking, Bans | Off | Nobody is stopped and nothing is recorded from the next round on. What was recorded, its clips and the punishments stay. |
| Rules | The [Rules](rules.md) page, linked in the menu. | | Off | No **Rules** menu item. The text is kept. |
| Anti-Cheat | The page with the Anti-Cheat download and instructions, and who must use the Anti-Cheat on the game servers. | | Off | No **Anti-Cheat** menu item and no **Anti-Cheat settings** page. The anti-cheat plugin gets no mode or lists from the site. |
| Championships | Championships with participants, teams, draft, stages, brackets, dates and results. | | Off | No **Championships** menu item and no **Championships** page in the administration. The game servers follow no rules of a championship, and `l4d2_championship_access` kicks nobody. |
| Bans | The players banned from the game servers, the bans given in the game, and the alerts of related accounts. | | Off | No **Bans** item in the **More** menu, no warning on the player pages, no import and no alerts. The **Bans** page of the administration stays for what the other modules block. The game servers let everyone in. |
| Ban requests | Players [ask for a ban](ban-requests.md), and the community votes on it. | Bans | Off | No **Ban requests** page and no button on the player pages. The time of the votes stops. |
| Game server administrators | The administrators of the game servers, with their SourceMod flags and immunity. | | Off | The site does not give the list to the game servers, which keep the last list they read. |

A module whose requirement is off behaves as off, even when its own box is ticked.

To stop one action and keep the module visible, use a [pause](pauses.md). **Read-only mode**, under the modules, pauses every action of the players.

## Settings

![The settings page](../images/en/admin-settings.webp)

### Site

| Setting | What it does |
|---|---|
| Site name | Shown in the menu when there is no logo and in the title of every page. |
| Public address of the site | The address written in the instructions for the game servers (`playstats_url`). Leave it empty to use the address you are using now. Fill it when you open the administration through a different address than the game servers use, for example `https://stats.example.com`. |
| Default language | The language of visitors who did not choose one. |
| Time zone | The clock of the site: dates on the pages, the day for the vote limits, and the start and end of each season. Use a name such as `America/Sao_Paulo` or `Europe/Lisbon`. |
| Steam Web API key (optional) | Avatars and names load without it; with a key they load faster. The key also lets the site read the [Steam data](players.md#steam-data) of the players: hours in Left 4 Dead 2, Steam level, creation date of the account and bans, and the Steam name used in the [name of the player](players.md#the-player-name). |

### Appearance

| Setting | What it does |
|---|---|
| Site logo | PNG, JPG, WEBP or GIF up to 1 MB, shown in the menu in place of the site name. **Remove the logo and show the site name** goes back to the name. |
| Footer links | A list with a description and an address per link. **Add a link** adds a line, the arrows change the order and the trash button removes it. The address must start with http:// or https://. With no links, the footer shows only the link to the project. |
| Keywords for search engines (optional) | Separated by commas. They go in the keywords tag of every page. |
| Google Analytics ID (optional) | With an ID such as `G-XXXXXXXXXX`, every page loads the Google Analytics script. Empty loads nothing. |

![The Appearance tab, with the footer links](../images/en/admin-settings-appearance.webp)

### Seasons

| Setting | What it does |
|---|---|
| Season length, in months | From 1 to 24. A change applies from the next season; seasons that already exist keep their dates. See [Seasons and history](seasons-and-history.md). |

### Ranking points

| Setting | Default | What it does |
|---|---|---|
| Win | 85 | Experience for a won match. |
| Loss | −80 | Experience for a lost match. |
| Rage quit | −150 | Experience for leaving a match before the end. It replaces everything else from that match. |
| SI MVP | 8 | Experience for each SI MVP award. |
| CI MVP | 6 | Experience for each CI MVP award. |
| Tank wipe | 50 | Experience for each [tank wipe](ranking.md#tank-wipes). 0 gives none. |
| Minimum matches | 0 | Games (wins plus losses) a player needs to be listed. |
| Players listed | 100 | How many players the ranking of the home page and of previous seasons lists at most, up to 500. |
| Visible at first | 50 | How many of them appear before **Show more**. |
| Games for averages | 20 | Games a player needs in the season to appear in the highlights measured per game of the [result of a season](seasons-and-history.md#the-result-of-a-season), from 1 to 500. 1 includes everyone. |
| Matches per page | 50 | From 10 to 200. |
| Matches of the player | 50 | From 10 to 200. |
| Default punishment | 150 | The value already filled in when punishing a player in [Moderation > Punishments](moderation.md#punishments). |
| Hours between matches | 6 | Files of a game server further apart than this belong to different matches. Applies to new matches, or to all of them after **Reprocess all matches**. |
| Keep matches played on maps that are not in the campaign list | On | See [Matches > How files become matches](matches.md#how-files-become-matches). |

![The Ranking points tab](../images/en/admin-settings-ranking.webp)

The points apply to every season right away, past seasons included, because the rankings are calculated from the matches. The option about unknown maps applies to new matches, or to all of them after **Reprocess all matches**.

[Ranking](ranking.md#how-experience-is-calculated) explains how these values are used.

### Privacy

| Setting | Default | What it does |
|---|---|---|
| Who can see related accounts | Everyone | **Everyone** shows the [Related accounts](players.md#related-accounts) panel to every visitor, as the old site did. **Administrators only** hides it from visitors and players who are not administrators, on the player page and on the page of a player who is not ranked. |
| Months of connections | 3 | Connections not seen for longer than this, with the IP addresses, are deleted every day. From 1 to 60. |

This setting covers the site only. The `l4d2_gameinfo_sync` plugin still announces related accounts in the game chat while `gameinfo_related_accounts_chat` is `1`; set it to `0` in `cfg/playstats.cfg` to keep them out of the chat too. Administrators always see the connections in [Moderation > Player connections](moderation.md#player-connections).

### Broadcasts

The keys of the YouTube channel the matches are broadcast to, for the program that broadcasts them (see [The page of a server](#the-page-of-a-server)). They come from a Google Cloud project; the [guide of L4D2 Match Stream](https://github.com/altair-sossai/l4d2-match-stream#3-youtube) shows how to create them. One channel serves every game server.

| Setting | What it does |
|---|---|
| Address of the channel | The address of the YouTube channel, starting with `https://`. With it, `/youtube` and `/yt` on the site take the visitor to the channel, so the channel has a short address to share, and the live page of a server on the air invites the visitor to subscribe to it; empty, those two addresses answer that the page was not found and the invitation is not shown. Removing the keys keeps it. |
| Client ID | The client ID of the OAuth client of the Google Cloud project. An empty field keeps the saved one. |
| Client secret | The client secret of that client. It is never written back to the page: an empty field keeps the saved one. |
| Refresh token | The refresh token of the channel. It is never written back to the page: an empty field keeps the saved one. |
| Remove the saved YouTube keys | Clears the three values. |
| Show a YouTube button on the matches that were broadcast | On by default. The button opens the video where the match starts, in [Last matches](matches.md#the-match-list), on the page of the match and on the page of a player. Only broadcasts made since the site keeps the position of the video have it, and a video removed from YouTube leaves the button without a video. |
| Seconds before | How much of the video comes before the start of the match when the button opens it. From 0 to 300, 5 by default. |
| Adjustment (s) | Moves the start of every match and of every [clip](clips.md) in the video, also the ones already made: a positive number when they start too early, a negative one when they start too late. From -60 to 60, 0 by default. |

The client secret and the refresh token are saved encrypted, with the [secrets key](backups-and-updates.md#the-secrets-key). They never leave the site: when the program has to create, rename or end a broadcast, it asks the site, the site asks Google for an access that lasts about one hour, and only that access goes to the program. The site keeps that access in memory and gives the same one until five minutes before it expires, so Google is asked about once an hour; an access is only given with the keys it was asked with, so after the keys change the site asks Google again. Each access given is written to the log of the site with the server and the address that asked, never with the access itself. The programs at the same address can make 60 requests a minute together, whatever the server; past that the site answers `429` with the seconds to wait in `Retry-After`.

## Administrators

![The administrators](../images/en/admin-administrators.webp)

Access to the site and access to the game servers are separate. An **administrator of the site** has access to the whole administration area. An **administrator of the game servers** gets SourceMod flags on every game server. A player can be one, the other or both. The list shows every administrator, 20 per page, with a check under **Site** and the flags under **Game servers** (**Root** in red when the flag is `z`); the filter above the list shows everyone, only the site or only the game servers. **Details**, on each row, shows the Steam ID, the access, the immunity, since when and the last change. The **Add** button, above the list on the right, opens a window that asks for the account, as a SteamID64, a Steam ID such as `STEAM_1:0:123` or `[U:1:123]`, or a profile link, an optional name, and the access: **Administrator of the site**, **Administrator of the game servers**, or both. The search button next to the field opens the [player search](#the-player-search); the chosen player also fills in the name when it is empty. **Edit**, on each row, opens the same window. **Remove** takes every access away after a confirmation. You cannot remove yourself or take your own access to the site away, and the last administrator of the site cannot be removed. The player gets a [notification](notifications.md) when they get or lose the game servers.

![Adding an administrator](../images/en/admin-administrators-add.webp)

If you lose access to every administrator account, add one from the machine that runs the site:

- Linux: `playstats-hub add-admin <SteamID64>`
- Docker: `docker compose exec -u app hub dotnet L4D2PlayStats.Hub.Web.dll admin add <SteamID64>`

The SteamID64 is the long number in the address of a Steam profile, such as `76561198000000000`.

### Game server administrators

The game servers read their administrators from the site through the `l4d2_admins` plugin, instead of `addons/sourcemod/configs/admins_simple.ini`. The [module](#modules) **Game server administrators** must be on.

Under **Administrator of the game servers**, tick the SourceMod flags of the player. Each flag shows what it allows and the commands of the site that need it, and the **Details** window of an administrator lists every command they can use. The most used are:

| Flag | Name | What it allows on the servers of L4D2 Competitive Rework |
|---|---|---|
| `b` | Generic admin | The admin menu (`!admin`), `sm_who` and what plugins give to any admin; the live page shows the player as an admin |
| `c` | Kick | Kicking players, moving them between teams (`!swap`, `!swapto`, `!swapteams`) and `!slots` |
| `d` | Ban | Banning, forcing a start or a pause, placing the Tank and the Witch and registering casters |
| `f` | Slay | Slaying players, choosing the Tank (`!givetank`, `!tankshuffle`) and `!fix` without a vote |
| `g` | Change map | Changing the map (`!map`), the mix commands, the next campaigns and the campaign list (`!listcampaigns`, `!refreshcampaigns`) |
| `i` | Configs | Running config files, forcing or unloading a match mode (`!forcematch`, `!resetmatch`) and turning the weapon skins on or off (`!skin`) |
| `j` | Chat | Admin messages, mutes and gags |
| `k` | Votes | Starting votes |
| `z` | Root | Everything, including the flags that plugins ask for; `!aac` and `!crash` need it |

The other flags are `a` (reserved slot), `e` (unban), `h` (server variables), `l` (password), `m` (RCON), `n` (cheats) and `o` to `t` (custom flags, free for plugins that ask for them). **Root** ticks only `z`, which already gives everything; **Full admin** ticks every standard flag from `a` to `n`; **Clear** unticks them all. The **Immunity**, from 0 to 100, keeps an admin from kicking, banning or slaying an admin with a higher immunity; equal values follow `sm_immunity_mode` of the server. SourceMod groups are not used: each administrator has their own flags.

A change reaches the servers at once through the [live server](live-server.md) module, and the plugin also reads the list when a map starts and every five minutes. Each server keeps a copy of the list in `addons/sourcemod/data`, used when the site cannot be reached.

**Import** reads the text of an `admins_simple.ini`: each line with a Steam ID, such as `"STEAM_0:1:12345678" "99:z"`, becomes an administrator of the game servers with those flags and that immunity, named by the comment right above the line; a comment made only of slashes, or that is an admin line turned off with `//`, gives no name. Lines with a group (`@name`), an IP address, a name or a password, or that cannot be read, are left out: the message after the import counts them and lists the first 20. The access to the site does not change, and a player already on the list keeps their name. After the import, keep in the file only the accounts you want as an emergency, since the server adds the flags of the file to the ones of the site.

### The player search

Every field of the administration that takes a player has a button next to it that opens the same search window: administrators, community ranking voters, player connections, chat bans, the Anti-Cheat lists and skin gifts. It lists the players who played a match or connected to a game server, the most recent first, with their photo, name, Steam ID, when they were last seen and their position in the current ranking. Type part of a name or a Steam ID in any format to filter, and **Load more** shows the next players. Clicking a player fills in the field. A Steam ID that never played here can still be chosen.

## Backup

![The backup page](../images/en/admin-backup.webp)

The site uploads a zip of its data to an Azure Storage container every few hours. [Backups and updates > Automatic backup to Azure Storage](backups-and-updates.md#automatic-backup-to-azure-storage) explains what the zip contains, how to create the container and how to restore a zip.

| Field | What it does |
|---|---|
| Back up automatically | Turns the schedule on. **Back up now** works with it off too. |
| Destination | **Container address with a SAS token**, the recommended one, or **Connection string of the storage account and a container**. |
| Container address with a SAS token | `https://<account>.blob.core.windows.net/<container>?sv=...&sig=...`: a SAS of that container with the Read, Add, Create, Write, Delete and List permissions. |
| Connection string | The connection string of the storage account, from **Access keys** in the Azure portal. |
| Container | Only with a connection string. The container is created when it does not exist. |
| Every, in hours | From 1 to 168. 8 by default. |
| Backups to keep | From 1 to 1000. 30 by default. After each backup the oldest files beyond this number are deleted. |
| File prefix | The start of the file names, `hub-backup` by default. Only files with this prefix are counted and deleted. |

![The Azure Storage tab](../images/en/admin-backup-storage.webp)

The address and the connection string are secrets. After they are saved the page shows them only masked, such as `https://<account>.blob.core.windows.net/<container>?••••••••`; leave the field empty to keep the saved one, or type a new one to replace it. They are never written to the log either.

- **Status** shows whether the schedule is on, the last backup that worked, when the next one runs and the result of the last verification.
- **Back up now** makes a backup at once. **Test connection** uploads a small test file, checks that the container lists it and deletes it, without making a backup. **Verify now** downloads the newest zip of the container and checks that it restores: the zip and its manifest, the SQLite integrity check of `hub.db` and the number of matches, statistics files, players and settings. The same check runs after every backup. It needs SQLite; on other databases the button is off.
- **Recent backups** lists the last 20 runs, scheduled or manual, with the file, its size, how long it took and, for a backup that failed, the error. A failed backup is tried again 30 minutes later. The **Verified** column shows the check of each zip: **Verified** (hover the help icon for the counts), **Verification failed** with the reason, or **Not available** without SQLite. [Checking that each backup restores](backups-and-updates.md#checking-that-each-backup-restores) explains it.
- On a site that does not use SQLite, the page warns that the database is not in the zip.
- The page says where the [secrets key](backups-and-updates.md#the-secrets-key) is, the key that encrypts these secrets, the Steam API key and the keys of the YouTube channel in the database, and warns that it is not in the zip: keep a copy of it apart. When the key cannot be loaded, the page says so in red, and the log says why.
