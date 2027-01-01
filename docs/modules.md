# Modules

🌐 **English** | [Português](modules.pt.md) | [Español](modules.es.md)

What each module of L4D2 PlayStats Hub is for, what it does, who uses it and what it needs. A module is a feature the administrator turns on or off; a few parts are always on. This page is the summary: each section links to the page of the [user manual](manual/README.md) with every detail and every setting.

## Contents

- [The modules at a glance](#the-modules-at-a-glance)
- [Turning a module on or off](#turning-a-module-on-or-off)
- [Ranking and statistics](#ranking-and-statistics)
- [Live server](#live-server)
- [Site chat](#site-chat)
- [Remote commands](#remote-commands)
- [Weapon skin shop](#weapon-skin-shop)
- [Community ranking](#community-ranking)
- [Championships](#championships)
- [Bans](#bans)
- [Ban requests](#ban-requests)
- [Game server administrators](#game-server-administrators)
- [Clips](#clips)
- [Match abandons](#match-abandons)
- [Incidents](#incidents)
- [Rules](#rules)
- [Streaming channels](#streaming-channels)
- [Shared queue](#shared-queue)
- [Anti-Cheat](#anti-cheat)
- [Always on](#always-on)
  - [Game servers and statistics upload](#game-servers-and-statistics-upload)
  - [Notifications](#notifications)
  - [Commands page](#commands-page)
  - [Forced names](#forced-names)
  - [Administration](#administration)
  - [Public API](#public-api)
  - [Backups](#backups)
  - [Languages, themes and phones](#languages-themes-and-phones)

## The modules at a glance

| Module | What it is for | Default | Needs | Plugin of the game server |
|---|---|---|---|---|
| [Ranking and statistics](#ranking-and-statistics) | The ranking, the matches, the players and the seasons. | On | | `l4d2_ranking` and `l4d2_show_patent_icon` (optional) |
| [Live server](#live-server) | The match in progress on each game server. | On | | `l4d2_gameinfo_sync`; `l4d2_server_redirect` (optional) |
| [Site chat](#site-chat) | Writing in the game chat from the site. | Off | Live server | `l4d2_gameinfo_sync` |
| [Remote commands](#remote-commands) | Sending commands from the site to a game server. | Off | Live server | `l4d2_gameinfo_sync` |
| [Weapon skin shop](#weapon-skin-shop) | Spending the stars of the MVPs on weapon skins. | Off | Ranking and statistics | `l4d2_weapon_skins` |
| [Community ranking](#community-ranking) | A second ranking, voted by the players. | Off | | None |
| [Championships](#championships) | Championships with teams, draft, stages and results. | Off | | None besides the statistics; `l4d2_championship_access` to keep the server of a game for its players |
| [Bans](#bans) | The players banned from the game servers. | Off | | `l4d2_bans` |
| [Ban requests](#ban-requests) | Players ask for a ban, and the community votes. | Off | Bans | |
| [Game server administrators](#game-server-administrators) | The administrators of the game servers, with their SourceMod flags and immunity. | Off | | `l4d2_admins` |
| [Clips](#clips) | Moments of the live broadcasts, marked by the players with `!clip`. | Off | Live server | `l4d2_clip` |
| [Match abandons](#match-abandons) | Punishes, by rule, who leaves a match and does not come back. | Off | Ranking, Bans | `l4d2_abandon` |
| [Incidents](#incidents) | Stops and records who hurts the own team, and records who dies alone. | Off | Ranking, Bans | `l4d2_incidents` |
| [Rules](#rules) | A public page with the rules of the servers. | Off | | |
| [Streaming channels](#streaming-channels) | The channels where the players stream, shown while they play. | Off | | None |
| [Shared queue](#shared-queue) | One queue of players for every game server. | Off | | `l4d2_shared_queue`, instead of `l4d2_queue` |
| [Anti-Cheat](#anti-cheat) | The Anti-Cheat page and who must use it. | Off | | The anti-cheat plugin, a separate project |

Every game server also needs `l4d2_playstats_sync`, which sends the statistics files. The fourteen plugins of this repository are described in [the plugins guide](../plugins/README.md).

## Turning a module on or off

An administrator chooses the modules in the third step of the [first-run setup](manual/first-run.md#step-3-the-modules), and later in **Administration > Modules** (`/admin/modules`): tick the module and click **Save**. The **?** next to each name explains what changes.

![The modules in the administration area](images/en/admin-modules.webp)

- A module that is off disappears from the menus, and its pages and its API answer as not found.
- Turning a module off deletes nothing. Its data comes back when it is turned on again.
- A module whose requirement is off behaves as off, even when its own box is ticked.

See [Administration > Modules](manual/administration.md#modules).

## Ranking and statistics

| | |
|---|---|
| What it is for | Turns every match played on your servers into a ranking, a history and a page for each player. |
| Default | On |
| Needs | `l4d2_playstats_sync` on the game servers. Optional: `l4d2_ranking` for `!ranking` inside the game, and `l4d2_show_patent_icon` for the patent icons. |
| Manual | [Ranking](manual/ranking.md), [Seasons and history](manual/seasons-and-history.md), [Patents](manual/patents.md), [Matches](manual/matches.md), [Players](manual/players.md), [Game modes and campaigns](manual/game-modes-and-campaigns.md), [Moderation > Punishments](manual/moderation.md#punishments) |

The ranking of the current season opens the site: position, patent, experience, wins and losses, MVPs, tank wipes, win rate and rage quits. A selector opens the other seasons, a whole year or all time.

![The ranking of the current season](images/en/ranking.webp)

- **Visitors and players**
  - **Matches**: every match, with the score of each map, the players and the statistics of each team and map.
  - **Players**: the list of players, the page of each one (results, campaigns, skins, who they play with and against) and the comparison of two players.
  - **Patents**: 15 levels, from the experience of the season.
  - **Inside the game**: `!ranking` opens the ranking in the game's own browser.
- **Administrators**
  - Decide which game modes count, which maps form a campaign, how many points each result gives and how long a season lasts.
  - Punish a player with a date that counts in the season, the year and all time, edit the score of a map, replace a player in a match, delete a map or a whole match and rebuild every match from the stored files.

![A match, with the teams and the result of each map](images/en/match.webp)

![The page of a player](images/en/player.webp)

With the module off, the first page shows a short welcome text and the matches are still built, out of sight.

## Live server

| | |
|---|---|
| What it is for | Follows the match in progress on each game server, from the browser. |
| Default | On |
| Needs | `l4d2_gameinfo_sync` on the game servers. Optional: `l4d2_server_redirect`, which tells the spectators of a full server about another server with free slots. |
| Manual | [Live server](manual/live-server.md), [Moderation > Player connections](manual/moderation.md#player-connections) |

**Server** in the menu opens the list of game servers, or the live page when there is only one.

![The live page of a server during a match](images/en/server-live.webp)

- **Visitors and players**
  - The scoreboard, the bonus, where the Tank and the Witch spawn, the survivors with health and weapons, the infected with class and damage, the spectators.
  - The events of the match (skeets, crowns, Tank, pauses) and the chat of the game.
  - The address of the server with a copy button, and the number of players online next to the site name on every page.
- **Administrators**
  - Set the delay of the live page (15 seconds by default) and how often it refreshes.
  - **Player connections**: the accounts that connected from the same address as a player. The address itself is never shown.

## Site chat

| | |
|---|---|
| What it is for | Lets signed-in players write in the chat of a game server from the live page. |
| Default | Off |
| Needs | The [Live server](#live-server) module and `l4d2_gameinfo_sync`. |
| Manual | [Live server > Writing in the chat from the site](manual/live-server.md#writing-in-the-chat-from-the-site), [Moderation > Site chat](manual/moderation.md#site-chat) |

- **Players** signed in with Steam write in the box under the chat of the live page. The message appears in the game.
- **Administrators** ban a player from the site chat and set the pauses between messages and their size. A chat ban does not mute the player inside the game, and is not a ban from the game server: that is the [Bans](#bans) module.

## Remote commands

| | |
|---|---|
| What it is for | Sends SourceMod commands from the site to a game server, without RCON. |
| Default | Off |
| Needs | The [Live server](#live-server) module and `l4d2_gameinfo_sync`. |
| Manual | [Moderation > Remote commands](manual/moderation.md#remote-commands) |

Only **administrators** use it:

- Type a command, such as `sm_forcestart`, or build it step by step with the terminal button. The game server picks it up on its next check.
- Send a command from the chat box of the live page.
- Read the audit log: every command, who sent it, when, and whether it was delivered.

![The remote commands and the audit log](images/en/admin-remote-commands.webp)

## Weapon skin shop

| | |
|---|---|
| What it is for | Rewards the players: each MVP of a ranked match gives a star, and the stars buy weapon skins. |
| Default | Off |
| Needs | The [Ranking and statistics](#ranking-and-statistics) module, `l4d2_weapon_skins`, and the skin models and materials on a FastDL (see [Connecting a game server](game-server.md#optional-weapon-skins-and-patent-icons)). |
| Manual | [Weapon skin shop](manual/skin-shop.md) |

![The weapon skin shop](images/en/skins.webp)

- **Visitors** see the catalog, by weapon and rarity, with photos of each skin.
- **Players** buy skins with their stars, equip them on the site or with `!skin` in the game, and see their balance in the menu bar. Skins bought in a season are refunded when it ends.
- **Administrators** give skins as gifts, refund purchases, change prices, import the catalog and turn the refund of the season off. The catalog comes with the site and is imported the first time the module is turned on.

![The skins a player owns](images/en/skins-mine.webp)

## Community ranking

| | |
|---|---|
| What it is for | A second ranking, built from what the players think of each other. |
| Default | Off |
| Needs | Nothing else. The votes use the players who played on your servers. |
| Manual | [Community ranking](manual/community-ranking.md) |

![The community ranking](images/en/community.webp)

- **Visitors** see the ranking and the latest votes.
- **Players** with enough matches choose the better of two players: left, right, same level or "I don't know". There is a limit of votes per day, and each pair is asked only once.
- **Administrators** set the limits and the minimums, block a voter and delete votes.
- **Game servers** can ask for two balanced teams made from this ranking, for a mix (see [Connecting a game server](game-server.md#the-community-ranking-mix)).

![Voting on a pair of players](images/en/community-vote.webp)

## Championships

| | |
|---|---|
| What it is for | Organizes championships on your game servers, from the registration to the final. |
| Default | Off |
| Needs | Nothing else. The results come from the statistics files, so the game servers need only `l4d2_playstats_sync`. The [Anti-Cheat](#anti-cheat) and the [Ranking](#ranking-and-statistics) are optional. `l4d2_championship_access` is needed only to keep the server of a game for the players of both teams and the staff. |
| Manual | [Championships](manual/championships.md) |

**Championships** in the menu lists every championship: the ones in progress at the top, and the finished ones with their champion.

![The championships page](images/en/championships.webp)

Each championship has its own pages, with its banner and logo: an overview with the next game, the teams and the format, and the tabs Rules, Teams, Draft, Standings, Bracket, Games and Statistics.

![The page of a championship](images/en/championship.webp)

- **Visitors** follow everything: the standings, the bracket, the dates (with a calendar link) and the results.
- **Players** ask to join, when the administration allows it, with a message. The administration approves or refuses each request.
- **Captains and vice-captains** have the **captain area**: they pick players in the draft, propose a name, tag and flag for the team, propose and accept dates, veto campaigns and choose the campaigns of their games.
- **Administrators** create the championship from a format, choose the participants and how the teams are formed, build the stages and decide everything the captains can do too. They also choose which campaigns can be played, whether the Anti-Cheat is mandatory, and a suggested day and time for the games.
- **The server of each game** follows the rules the administration chooses around the date of the series: everyone must use the Anti-Cheat except the players the administration exempts, the site chat of that server is closed, and only the players of both teams and the staff of the championship may join it. The series can be played with or without the finale.

| Part | Options |
|---|---|
| Formats | Round robin, knockout, round robin followed by knockout, groups followed by knockout. Every stage can be changed until it is built. |
| Team formation | By hand, roulette, pots, snake draft or linear draft. |
| Campaigns | Drawn for each round, chosen by the teams, or chosen by the administration, with vetoes and a list of allowed campaigns; a veto or a campaign a team does not choose in time is drawn by the site (by default 72 h and 24 h before the series). |
| Results | Linked by themselves to the match of the server, linked by hand, typed, or walkover, with penalties. |

![The bracket of the knockout stage](images/en/championship-bracket.webp)

![The captain area, with what the team has to do](images/en/championship-captain.webp)

![The games of a championship in the administration area](images/en/admin-championship-games.webp)

The games are normal matches of the server: they count for the ranking like any other.

## Bans

| | |
|---|---|
| What it is for | Keeps the bans of every game server in one list, public, with the reason and the end of each one. |
| Default | Off |
| Needs | `l4d2_bans` on the game servers. With the [Live server](#live-server) module, a ban made on the site reaches the servers at once; without it, the next time the player connects. |
| Manual | [Bans](manual/bans.md) |

![The public list of bans](images/en/bans.webp)

- **Visitors** see in **More > Bans** who is banned now, why, until when and by whom. The page of a banned player starts with a warning. IP addresses and related accounts are never public.
- **Players** who are banned cannot join any of the game servers, and are told in the bell.
- **Administrators** ban with a duration and a reason, edit, unban, import a `banned_user.cfg` file and read the history of the bans that ended. Bans given in the game with `sm_ban`, `sm_addban`, a vote or another plugin arrive by themselves, and `sm_unban` lifts them.
- **Alerts** warn the administrators when an account connects from the same IP address as a banned account.

![The warning on the page of a banned player](images/en/player-ban.webp)

![The bans in the administration area](images/en/admin-bans.webp)

![The alerts of related accounts](images/en/admin-bans-alerts.webp)

## Ban requests

| | |
|---|---|
| What it is for | Lets players ask for the ban of someone they played with or against, and the community vote on it. |
| Default | Off |
| Needs | The [Bans](#bans) module. |
| Manual | [Ban requests](manual/ban-requests.md) |

- **Players** signed in with Steam write a request with a reason, follow it, and vote yes or no when the administration opens a vote.
- **Administrators** read each request first: they refuse it, ban at once or open a vote, see the related accounts among the voters, annul votes, and block who abuses.

## Game server administrators

| | |
|---|---|
| What it is for | Keeps the administrators of the game servers on the site, with their SourceMod flags and immunity, instead of the `admins_simple.ini` of each server. |
| Default | Off |
| Needs | `l4d2_admins` on the game servers. With the [Live server](#live-server) module, a change reaches the servers at once; without it, when a map starts or within five minutes. |
| Manual | [Administration > Game server administrators](manual/administration.md#game-server-administrators) |

![The administrators](images/en/admin-administrators.webp)

- **Administrators** of the site choose in **Administration > Administrators** who is an administrator of the site, of the game servers or both, and can import an `admins_simple.ini`.
- **Administrators of the game servers** get the chosen flags and immunity on every game server. They have no access to the administration area of the site.
- **The game servers** read the list from `GET /api/server-administrators` with their token, and keep a copy for when the site cannot be reached.

## Clips

| | |
|---|---|
| What it is for | Lets a player keep a moment of the match with `!clip`: a stretch of the live broadcast of the server on YouTube, with the match, the chat and the events. |
| Default | Off |
| Needs | The [Live server](#live-server) module, the `l4d2_clip` plugin and [l4d2-match-stream](https://github.com/altair-sossai/l4d2-match-stream), the program that broadcasts the matches of the server. |
| Manual | [Clips](manual/clips.md) |

![The public list of clips](images/en/clips.webp)

- **Players** write `!clip` in the game. In **My clips** they adjust the start and the end, write a description and choose whether everyone can watch.
- **Visitors** see the clips shown to everyone in **More > Clips** and on the page of each player.
- **Administrators** see every clip, remove the improper ones and choose the length, the limits and who can use the command in **Administration > Clips**.
- **The site** stores no video: a broadcast removed from YouTube takes the video of its clips with it.

## Match abandons

| | |
|---|---|
| What it is for | Takes experience and bans, by rule and without anyone deciding, who leaves a match in progress and does not come back in time. |
| Default | Off, and it starts by only recording |
| Needs | The [Ranking](#ranking-and-statistics) and [Bans](#bans) modules and the `l4d2_abandon` plugin. |
| Manual | [Rules, match abandons and incidents](manual/rules.md) |

- **Players** have some minutes to come back, ask for a substitute with `!sub` and vote to end the match with `!endmatch`.
- **Administrators** choose the times and the punishments, see each abandon and undo a wrong one in **Administration > Match abandons**.

![The match abandons in the administration area](images/en/admin-abandons.webp)

## Incidents

| | |
|---|---|
| What it is for | Stops who keeps hurting the own team in a round, and records the friendly fire and the deaths with nobody behind them, with everything the game saw around the moment. |
| Default | Off, and it starts by only recording |
| Needs | The [Ranking](#ranking-and-statistics) and [Bans](#bans) modules and the `l4d2_incidents` plugin. |
| Manual | [Rules, match abandons and incidents](manual/rules.md#friendly-fire-and-incidents) |

- **Players** see a warning on the screen before the limit. Above it, their shots no longer hurt the team until the round ends.
- **Administrators** choose the limits and the punishments, open each incident with its clip and decide in **Administration > Incidents**. A death is never punished by itself.

![An incident in the administration area](images/en/admin-incident.webp)

## Rules

| | |
|---|---|
| What it is for | A public page, linked in the menu, with the rules of the servers. |
| Default | Off |
| Needs | Nothing. |
| Manual | [Rules, match abandons and incidents](manual/rules.md) |

![The Rules page](images/en/rules.webp)

- **Administrators** write the text in each language in **Administration > Rules**.
- **Visitors** read it in their language. With the match abandons or the incidents on, the page also explains them, with the values in force.

## Streaming channels

| | |
|---|---|
| What it is for | Lets players show the YouTube, Twitch, Kick and TikTok channels where they stream, after the administration approves each one. |
| Default | Off |
| Needs | Nothing. With the [Live server](#live-server) module, the channels also appear on the live page while the player is connected. |
| Manual | [Streaming channels](manual/streaming-channels.md) |

- **Players** add one channel for each platform in **My channels**, and ask to change it. A new channel or a change waits for the administration, one request at a time for each channel; hiding, showing and removing happen at once.
- **Administrators** approve or refuse the requests in **Administration > Streaming channels**, and can remove a channel at once. A ban that blocks streaming channels hides the channels of a player and stops the requests.
- **Visitors** see the channels on the player page and, while the player is connected, a **Follow live** panel on the live page.

## Shared queue

| | |
|---|---|
| What it is for | Keeps one queue of players for every game server, so a player who loses a game and moves to another server does not get ahead of the players waiting there. |
| Default | Off |
| Needs | `l4d2_shared_queue` on the game servers, loaded instead of the `l4d2_queue` of Competitive Rework. |
| Manual | None: the queue has no page on the site. Its settings are in the [plugins guide](../plugins/README.md). |

- **Players** use the same commands as before: `!fila` shows the queue of the server they are on, numbered from 1, and `!vaga` asks for a slot.
- **The rules** are those of `l4d2_queue`: players join the end of the queue as they arrive, at the start of a new game the winners go to the front and the losers, shuffled, to the end, and a player who leaves keeps the place for `l4d2_shared_queue_disconnect_timeout` seconds (300 by default). The queue is one for every server: each server sees only its own players, in the order of the shared queue, and a player who changes server keeps the place. During a championship game on a server kept for its participants, the queue is off on that server: nobody is moved and the result does not count for the queue.
- **Administrators** only turn the module on. With it off, the site does not answer the plugin, and each server keeps a queue of its own, as `l4d2_queue` does.

## Anti-Cheat

| | |
|---|---|
| What it is for | Offers the Anti-Cheat program to the players and decides who must use it on the game servers. |
| Default | Off |
| Needs | The Anti-Cheat program and the anti-cheat plugin of the game server, which are separate projects and not part of this repository (see [Connecting a game server](game-server.md#optional-the-anti-cheat-plugin)). |
| Manual | [Anti-Cheat](manual/anti-cheat.md) |

![The Anti-Cheat page](images/en/anti-cheat.webp)

- **Visitors** find the download, how to check the file, how to use it and the answers to common problems.
- **Players** signed in read whether their account must have the Anti-Cheat running.
- **Administrators** choose the mode (everyone except a whitelist, or only a list of players) and keep both lists.

![The Anti-Cheat settings](images/en/admin-anti-cheat.webp)

## Always on

These parts have no switch: they work whatever modules are on.

### Game servers and statistics upload

Each game server is registered in **Administration > Game servers** and receives a token. The plugins send the statistics files with it, and the site shows whether each server is connected and what is missing. Several servers feed the same site, and the results of a player add up across all of them.

![The list of game servers](images/en/admin-servers.webp)

Manual: [Administration > Game servers](manual/administration.md#game-servers), [Connecting a game server](game-server.md).

### Notifications

A bell in the top bar tells each signed-in player what concerns them: a championship they can join, a request that was answered, their turn in the draft, a series that was scheduled, a punishment, a ban, a gift. The administrators are told what waits for them, such as a request to join, a new team flag or a ban alert. The unread ones are counted on the bell, and `/notifications` lists them all. They are kept for 90 days. Which ones arrive depends on the modules that are on.

![The bell, with the latest notifications](images/en/notifications-bell.webp)

![The notifications page](images/en/notifications.webp)

Manual: [Notifications](manual/notifications.md).

### Commands page

**More > Commands** teaches every command of the game servers, with a search and examples. A command that needs a module that is off is hidden.

![The commands page](images/en/commands.webp)

Manual: [Game server commands](manual/commands.md).

### Forced names

Administrators give a player a fixed name, used on every page of the site and, with the `l4d2_forced_names` plugin, in the game. Players ask for a new name on the site, and the administrators approve or refuse it.

![The forced names](images/en/admin-forced-names.webp)

Manual: [Moderation > Forced names](manual/moderation.md#forced-names).

### Administration

**Admin** in the menu opens the administration area: the overview, the settings, the modules, the administrators and one page for each feature. Sign-in is with Steam, and every change asks for confirmation.

![The overview of the administration area](images/en/admin-overview.webp)

Manual: [Administration](manual/administration.md), [First-run setup](manual/first-run.md).

### Public API

Every site has a public API with the same data its pages show: the ranking, the players, the matches, the championships, the live servers, the bans and more. It is read-only, returns JSON and needs no key, and `/api/docs` is its interactive reference. The endpoints of a module that is off answer as not found.

Guide: [Public API](public-api.md).

### Backups

The site uploads a zip of its data to an Azure Storage container every few hours, checks that it restores and tells the administrators when a backup fails. It is off until a destination is set.

![The backup page](images/en/admin-backup.webp)

Manual: [Backups and updates](manual/backups-and-updates.md).

### Languages, themes and phones

Every page is in English, Portuguese and Spanish, in a dark and a light theme, and fits a phone.

![The ranking on a phone](images/en/phone-ranking.webp)

Manual: [Languages, themes and phones](manual/languages-and-themes.md).
