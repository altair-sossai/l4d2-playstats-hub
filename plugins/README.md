# Game server plugins

🌐 **English** | [Português](README.pt.md) | [Español](README.es.md)

The fourteen SourceMod plugins that connect a Left 4 Dead 2 server to L4D2 PlayStats Hub. To install them, copy everything inside the `left4dead2` folder of this directory (or of the release zip) into the `left4dead2` folder of your game server, then set two values in `cfg/playstats.cfg`. For a guided walk-through, from registering the server on the site to the first match, see [Connecting a game server](../docs/game-server.md).

## Contents

- [What is in this folder](#what-is-in-this-folder)
- [The plugins](#the-plugins)
- [Requirements](#requirements)
- [Installing](#installing)
- [Settings](#settings)
- [L4D2 Competitive Rework match modes](#l4d2-competitive-rework-match-modes)
- [Updating](#updating)
- [Weapon skin and patent files](#weapon-skin-and-patent-files)
- [Commands](#commands)
- [Checking the installation](#checking-the-installation)
- [Troubleshooting](#troubleshooting)
- [What the plugins call](#what-the-plugins-call)
- [Building](#building)
- [Tested on a game server](#tested-on-a-game-server)
- [License](#license)

## What is in this folder

The `left4dead2` folder has the same layout as the game folder of a server, so each file lands in its place when you copy it:

```text
plugins/
├── left4dead2/                      copy what is inside onto the server's left4dead2 folder
│   ├── addons/sourcemod/
│   │   ├── plugins/                 l4d2_gameinfo_sync, l4d2_weapon_skins, l4d2_bans and l4d2_admins (.smx)
│   │   │   └── optional/            the other nine (.smx), loaded by the match modes
│   │   ├── scripting/               their sources (.sp) and the include files to compile them
│   │   ├── translations/            chat texts: English, pt, es, chi and zho
│   │   └── configs/weapon_skins.cfg the weapons and skins the skins plugin knows
│   ├── materials/sprites/           the patent icons (patent_<level>_v02.vmt and .vtf)
│   └── cfg/playstats.cfg            your settings: the only file you edit
├── build.ps1, build.sh              compile the plugins into left4dead2/addons/sourcemod/plugins and its optional folder
├── README.md, LICENSE, NOTICE.md    this guide and the license (not copied to the server)
```

The game folder of the server is the one with `gameinfo.txt`, `addons/` and `cfg/` inside, for example `/home/steam/l4d2/left4dead2/` or `C:\l4d2\left4dead2\`.

The `.smx` files in the repository are always the result of compiling the sources next to them: every push checks it (see [Building](#building)).

## The plugins

| Plugin | What it does | Module of the site | Needs |
|---|---|---|---|
| `l4d2_playstats_sync` | Tells the site every 30 seconds that the server is alive and uploads the statistics files written by `l4d2_playstats`. It has the `sm_playstats_test` command. Every server needs it. | Always on | REST in Pawn |
| `l4d2_gameinfo_sync` | Sends the live match: configuration, round, scoreboard, players, events and chat. Brings the site chat into the game and runs the commands sent from the site. | Live server, Site chat, Remote commands | REST in Pawn, left4dhooks |
| `l4d2_ranking` | Opens the in-game ranking page with `!ranking` and the commands page with `!comandos` or `!commands`, and the ranking by itself for players who join before a match starts. | Ranking | REST in Pawn, left4dhooks |
| `l4d2_show_patent_icon` | Shows each player's patent icon above the head before a match starts. | Ranking | REST in Pawn, left4dhooks, the patent sprites |
| `l4d2_weapon_skins` | Applies the weapon skins players bought in the shop. | Weapon skin shop | REST in Pawn, the skin models and materials |
| `l4d2_bans` | Sends the bans given on the server (`sm_ban`, `sm_addban`, votes, other plugins) and `sm_unban` to the site, asks the site about each player who connects and kicks the banned ones. The bans it applies stay in the memory of the server: since 1.0.1 it no longer runs `writeid`, so it does not rewrite `cfg/banned_user.cfg`. On several game servers that share one installation, keep `cfg/banned_user.cfg` empty: the bans are checked on the site each time a player connects. | Bans | REST in Pawn |
| `l4d2_server_redirect` | When both teams are complete and enough players wait as spectators, tells the spectators in chat about another server of the site with free slots, with the `connect` command to reach it. | Live server | REST in Pawn |
| `l4d2_admins` | Reads the administrators of the game servers from the site when the map starts, every five minutes and on `sm_playstats_admins_sync`, and gives each one their SourceMod flags and immunity, added to those of `admins_simple.ini`. It keeps a copy in `addons/sourcemod/data/l4d2_admins_<port>.txt` and uses it while the site cannot be reached. | Game server administrators | REST in Pawn |
| `l4d2_shared_queue` | The queue of players of `l4d2_queue` (from [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server)), with one queue kept by the site for every game server: players join the end as they connect, the winners of a game go back to the front and the losers to the end, the teams are arranged from the queue at the start of a new game, and `!fila` and `!vaga` work as before. During a championship game it leaves the teams alone (since 1.1.0). Each server shows and uses only its own players, in the order of the shared queue. It replaces `l4d2_queue`: never load both. | Shared queue | REST in Pawn, left4dhooks, readyup |
| `l4d2_championship_access` | Keeps the server of a championship game for the players of both teams of the series and the staff of the championship, while the site says so: anyone else is kicked with "This server is reserved for the championship game.", also whoever was already on the server. Only for a championship with **Only the participants can join the server** on. When the site stops answering during the game, the server stays kept for up to 10 minutes (since 1.1.1). It also puts the server on the first map of the first game of the series (since 1.1.0). | Championships | REST in Pawn, left4dhooks |
| `l4d2_broadcast_accounts` | Reads from the site the broadcast account of this server, the Steam account that broadcasts its matches from inside the game as a spectator (**Broadcast account (optional)** on the page of the server in the administration), when the map starts, when the server leaves hibernation and every five minutes. It tells the other plugins which client is that account, so `l4d2_shared_queue` (1.2.0) and `l4d2_server_redirect` (1.3.0) leave it out. Since 1.1.0 it also protects the account: it gives it an entry among the SourceMod admins with no permission and immunity 101, above the highest the site gives an administrator (100), so `sm_kick`, `sm_ban`, `sm_votekick`, `sm_voteban` and every command that respects immunity refuse it as a target, and `sm_kickspecs` of the match modes leaves it on the server; and it blocks the kick vote of the game (`callvote Kick`) against it. A root admin and the server console can still remove it. Since 1.2.0 it keeps the account among the spectators, putting it back at once when a command or another plugin moves it to a team, and disconnects it after it has been the only player on the server for `l4d2_broadcast_alone_timeout` seconds, so the server is left empty. It keeps a copy in `addons/sourcemod/data/l4d2_broadcast_accounts_<port>.txt` and uses it while the site cannot be reached. Only for a server with a broadcast account. | None | REST in Pawn |
| `l4d2_clip` | `!clip` keeps the moment of the match as a clip of the player on the site: a stretch of the live broadcast of the server on YouTube. The text after the command is the description, and `/clip` keeps the command out of the chat. The site decides who can use it, how long the clip is and the limits, and the player reads the answer in the chat. With `l4d2_broadcast_accounts` loaded, it also tells the site whom the broadcast was watching. | [Clips](../docs/modules.md#clips) | REST in Pawn |
| `l4d2_abandon` | Watches who leaves a match in progress. Who does not come back in time is sent to the site, which takes the experience and bans. A connection loss has more time, and kicks, server failures, substitutes and matches already short or over do not count. `!sub` asks for a substitute, `!accept` takes the place and `!endmatch` votes to end the match. It leaves championship games out. | [Match abandons](../docs/modules.md#match-abandons) | REST in Pawn, left4dhooks, `readyup` |
| `l4d2_incidents` | Adds up the damage of each player on the own team in the round, also on who is down: it warns on the screen and, at the limit, their shots stop hurting the team. Sends to the site each of these cases and each death or fall with nobody behind it, with the hits, the last contacts with the infected, the path, the players and the chat around the moment. | [Incidents](../docs/modules.md#incidents) | REST in Pawn, left4dhooks, `readyup` |

Only `l4d2_playstats_sync` is required. Each of the others works without the rest; delete the `.smx` of a plugin you do not want before you copy the folder, or after.

## Requirements

| What | Needed by | Comes with L4D2 Competitive Rework | Where to get it |
|---|---|---|---|
| Left 4 Dead 2 dedicated server | All | No | SteamCMD, app 222860 |
| Metamod:Source and SourceMod 1.12 | All | Yes | <https://www.sourcemod.net/downloads.php?branch=stable> |
| REST in Pawn extension 1.3 (`rip.ext`) | All fourteen | **No, you add it** | <https://github.com/ErikMinekus/sm-ripext/releases> |
| Left 4 DHooks Direct (`left4dhooks`) | `l4d2_gameinfo_sync`, `l4d2_ranking`, `l4d2_show_patent_icon`, `l4d2_shared_queue`, `l4d2_championship_access`, `l4d2_abandon`, `l4d2_incidents` | Yes | <https://github.com/SilvDev/Left4DHooks/releases> |
| `l4d2_playstats` | The statistics files that `l4d2_playstats_sync` uploads | Yes, in `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `readyup`, `pause`, `l4d_boss_percent`, `l4d2_hybrid_scoremod` or `l4d2_hybrid_scoremod_zone`, `l4d2_skill_detect` | Optional: extra live data in `l4d2_gameinfo_sync` (ready-up, pauses, boss percents, bonus, skeets and other events) | Yes, in `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `l4d2_mix`, `l4d2_anti_cheat` | Optional: the "mix started" event and the anti-cheat status in `l4d2_gameinfo_sync`; `l4d2_mix` also stops `l4d2_shared_queue` from arranging the teams during a mix | No | [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) |
| `readyup` | `l4d2_shared_queue`, `l4d2_abandon`, `l4d2_incidents` | Yes, in `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `lerpmonitor` | Optional: `l4d2_shared_queue` leaves players with a lerp outside `sm_min_lerp` and `sm_max_lerp` out of the teams, and `l4d2_abandon` does not let them take a place with `!accept` and counts a move to the spectators for a refused lerp as the player's own | Yes, in `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| Skin models and materials, and a FastDL for them and for the patent sprites (the sprites come in this package) | `l4d2_show_patent_icon`, `l4d2_weapon_skins` | No | [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets), see [Weapon skin and patent files](#weapon-skin-and-patent-files) |
| A game server registered on the site | All | No | The site: **Administration → Game servers** |

The plugins are compiled with SourceMod 1.12.0.7260 and need SourceMod 1.12 or newer. The optional plugins are found by name while the server runs: when one of them is not loaded, `l4d2_gameinfo_sync` still works and only leaves out that part. The include files in `scripting/include` are needed only to compile; `l4d2util` and `colors` are compiled into the plugins and need nothing on the server.

To install REST in Pawn, download `sm-ripext-<version>-linux.zip` or `-windows.zip` and extract it into the `left4dead2` folder of the server. It adds `addons/sourcemod/extensions/rip.ext.so` (or `.dll`) and `addons/sourcemod/configs/ripext/ca-bundle.crt`, the list of certificate authorities it trusts for HTTPS. SourceMod loads it by itself when a plugin needs it.

## Installing

1. Install what the [requirements](#requirements) list. On a server with L4D2 Competitive Rework, that is only REST in Pawn.
2. Copy everything inside `left4dead2/` into the `left4dead2` folder of the server. Nothing in that folder replaces a file of SourceMod or of L4D2 Competitive Rework, except include files in `addons/sourcemod/scripting/include` (see [Updating](#updating)).
3. On the site, open **Administration → Game servers**, create the server and copy the two lines the site shows (`playstats_url` and `playstats_token`).
4. Open `cfg/playstats.cfg` on the server and paste the two lines where the file says.
5. Add this line at the end of `cfg/server.cfg`: `exec playstats.cfg`.
6. On a server with L4D2 Competitive Rework, add the plugins to `cfg/sharedplugins.cfg` (see [L4D2 Competitive Rework match modes](#l4d2-competitive-rework-match-modes)).
7. Restart the game server.
8. Run `sm_playstats_test` in the server console (see [Checking the installation](#checking-the-installation)).

Copy the folder as it is: `l4d2_gameinfo_sync`, `l4d2_weapon_skins`, `l4d2_bans` and `l4d2_admins` go in `addons/sourcemod/plugins/`, which SourceMod loads when the server starts, and the other nine in `addons/sourcemod/plugins/optional/`, which only a match mode loads (see [L4D2 Competitive Rework match modes](#l4d2-competitive-rework-match-modes)). That is where L4D2 Competitive Rework servers keep them, so a server that ran the earlier versions keeps loading them with the lines it already has. While no match mode is loaded, `l4d2_playstats_sync` does not run and the site shows the server as offline; to keep it connected, add `sm plugins load optional/l4d2_playstats_sync.smx` at the end of `cfg/server.cfg`.

## Settings

Every setting of the fourteen plugins is in `cfg/playstats.cfg`, with an explanation above each line. Only the first part of that file has to change; the rest is turned off with `//` and shows the default value. `l4d2_championship_access`, `l4d2_clip`, `l4d2_abandon` and `l4d2_incidents` have no setting of their own besides `playstats_url` and `playstats_token`.

You must set:

| Cvar | Plugin | Default | Values | What to do |
|---|---|---|---|---|
| `playstats_url` | All fourteen | empty | Address of the site with `https://` or `http://`, without a slash at the end | Paste the line the site shows |
| `playstats_token` | All fourteen | empty | `<identifier>:<key>`, as the site shows it | Paste the line the site shows. Keep it secret |
| `sm_stats_writestats` | `l4d2_playstats` (Competitive Rework) | `0` | `0` off, `1` write the statistics files, `2` also write readable tables | Keep the `1` that `cfg/playstats.cfg` sets, unless a match mode already sets it |

You may change (each line is off in the file, and the plugin uses the default):

| Cvar | Plugin | Default | Values | Meaning |
|---|---|---|---|---|
| `playstats_public_url` | `l4d2_ranking`, `l4d2_weapon_skins`, `l4d2_bans`, `l4d2_clip` | empty | An address, without a slash at the end | Address of the site that players read: the ranking hint, the skin shop link and the address of a clip in chat, and the page of the ban in the message a banned player gets. Empty means `playstats_url`. Set it when the plugins reach the site by an IP address but players know it by a name, for example `https://stats.example.com`. |
| `playstats_ingame_url` | `l4d2_ranking` | empty | An address, without a slash at the end | Address the in-game browser opens. Empty means `playstats_url`. Set a plain `http://` address when the panel stays blank (see below). |
| `l4d2_server_id` | `l4d2_playstats_sync` (2.0.3 or newer); also `l4d2_playstats` of l4d2-zone-server (1.1.5 or newer) | empty | The identifier of this game server on the site, the part of the token before `:`; only letters, digits, `-` and `_` | Only for several game servers that share one installation (the same `addons/sourcemod` folder), each with its own token. The statistics files are read from `addons/sourcemod/logs/<identifier>/` instead of `logs/`, and the site checks the value against the token. It needs the `l4d2_playstats` of [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server), which writes to that folder; the one of L4D2 Competitive Rework always writes to `logs/`, so leave it empty with that one. Since 2.0.4, a value with other characters is ignored, `logs/` is used, and the error log says so once. See [Several game servers on one installation](../docs/game-server.md#several-game-servers-on-one-installation). |
| `ranking_show_motd_panel` | `l4d2_ranking` | `1` | `0` or `1` | `0` stops the plugin from opening any page, even with `!ranking`, `!comandos` or `!commands`. |
| `ranking_motd_path` | `l4d2_ranking` | `/` | A path that starts with `/` | Page that `!ranking` opens, from the root of the site: `/` is the ranking of the home page. |
| `ranking_commands_path` | `l4d2_ranking` | `/commands` | A path that starts with `/` | Page that `!comandos` and `!commands` open, from the root of the site: `/commands` is the commands page of the site. |
| `patent_icon_enabled` | `l4d2_show_patent_icon` | `0` | `0` or `1` | Turns the patent icons on. With `0` the plugin does not ask the site for the patents and players do not download the sprites. Turn it on only after the sprites are on the FastDL. |
| `patent_icon_version` | `l4d2_show_patent_icon` | `2` | `1` or more | Version in the names of the sprite files, `patent_<level>_v<version>`, both with two digits. The files of the assets repository are version `2`. |
| `patent_icon_max_level` | `l4d2_show_patent_icon` | `15` | `1` or more | Highest patent level that has a sprite file. |
| `l4d2_redirect_enabled` | `l4d2_server_redirect` | `1` | `0` or `1` | `0` turns the plugin off: it never asks the site for the servers. |
| `l4d2_redirect_interval` | `l4d2_server_redirect` | `120` | `30` or more | Seconds between two checks of the teams and the spectators. |
| `l4d2_redirect_min_spectators` | `l4d2_server_redirect` | `4` | `1` or more | Human spectators needed, with both teams complete, to show another server. |
| `l4d2_shared_queue_disconnect_timeout` | `l4d2_shared_queue` | `300` | `0` to `3600` | Seconds a player who left keeps the place in the queue. Use the same value on every server. |
| `l4d2_shared_queue_endmap_delay` | `l4d2_shared_queue` | `8.0` | `0` or more | Seconds after the second round of a map ends before the queue is shown to everyone, so the MVP and statistics come first. |
| `l4d2_shared_queue_max_claims` | `l4d2_shared_queue` | `2` | `0` or more | Times a player can take the slot of the same player with `!vaga` before the game goes live. |
| `l4d2_shared_queue_sync_interval` | `l4d2_shared_queue` | `15` | `5` to `60` | Seconds between two updates of the queue from the site, which bring the changes made by the other servers. |
| `l4d2_shared_queue_fill_afk_slot` | `l4d2_shared_queue` | `1` | `0` or `1` | With `l4d2_afk_to_spec` of l4d2-zone-server (1.3.0 or newer), the next player of the queue takes the slot of who was moved to the spectators for being away in the ready-up of a new game. `0` leaves the slot open. |
| `l4d2_broadcast_alone_timeout` | `l4d2_broadcast_accounts` | `600` | `0` or more | Seconds the broadcast account stays on the server with no other player before it is disconnected. `0` never disconnects it. |
| `gameinfo_related_accounts_chat` | `l4d2_gameinfo_sync` | `1` | `0` or `1` | Says in chat when a player connects from the same IP address as another account seen before. `0` prints it only in the console. The site has its own setting for who sees these accounts on the player page ([Settings > Privacy](../docs/manual/administration.md#privacy)). |
| `gameinfo_boomer_vomit_min_survivors` | `l4d2_gameinfo_sync` | `3` | `1` or more | Fewest survivors a boomer must vomit on for the event to reach the site. |
| `weapon_skins_enabled` | `l4d2_weapon_skins` | `0` | `0` or `1` | Turns the skins on. With `0` players do not download the skin files and the plugin does not read the shop from the site; the limit of dropped weapons (`weapon_skins_pile_max`) still applies. Turn it on only after the skin files are on the server and on the FastDL. |
| `weapon_skins_kick_no_downloads` | `l4d2_weapon_skins` | `0` | `0` or `1` | Kicks players whose game refuses to download the server files (`cl_allowdownload 0`, or `cl_downloadfilter` other than `all` or `nosounds`). With `0` they play, and while one of them is on the server the skins are off in third person for everyone. |
| `weapon_skins_pile_radius` | `l4d2_weapon_skins` | `120.0` | `0` or more | Radius, in game units, used to find primary weapons dropped close to each other. |
| `weapon_skins_pile_max` | `l4d2_weapon_skins` | `3` | `0` or more | Most dropped primary weapons kept inside that radius; the oldest ones are removed. `0` turns it off. It applies with the skins off too. |
| `weapon_skins_preview_all` | `l4d2_weapon_skins` | `0` | `0` or `1` | Test mode: every skin is downloaded from the next map on, and admins with the config flag (`i`) or root can use any of them without buying it and outside the ready-up. Keep `0` on a public server. |

Where to set them:

- In `cfg/playstats.cfg`, run from `cfg/server.cfg` with `exec playstats.cfg`. The game runs `server.cfg` every time a map loads, so the values are applied again after a match mode reloads the plugins. This is the place for every setting that is the same in all match modes.
- With `confogl_addcvar` in the configuration of one match mode, for example `cfg/cfgogl/zonemod/zonemod.cfg`, only for a setting that must differ between match modes. Then delete that line from `cfg/playstats.cfg`: a setting in both places is changed back and forth on every map, and Confogl prints each change in the chat.
- Never put `playstats_url` or `playstats_token` in a match mode or under `confogl_addcvar`: Confogl prints the old and the new value of the settings it tracks in the chat, which would show the token to the players.

The token cvar is protected: the game never sends its value to players, and SourceMod's `sm_cvar` shows it only to admins with the password flag. The plugins never print it.

The page `l4d2_ranking` opens is `<address><ranking_motd_path>?steamid=<SteamID64 of the player>`: the home page by default. `!comandos` and `!commands` open `<address>/commands?steamid=...` (`ranking_commands_path`). The browser inside the game is Chromium 18, from 2012, and is not expected to open current HTTPS sites. If the panel stays blank, serve the site over plain HTTP on another address or port and put that address in `playstats_ingame_url`. See [docs/in-game-browser.md](../docs/in-game-browser.md).

`l4d2_gameinfo_sync` sends the IP address of each player who connects to the site, which uses it to find accounts that share an address. It also runs, as server commands, the commands that site administrators send from the **Remote commands** page: whoever controls an administrator account of the site can run any server command, like with RCON. It also runs the commands the site queues by itself, even with the remote commands module off, as long as the live server module is on: `sm_aac sync` after a change on the Anti-Cheat settings, `sm_playstats_ban_sync` after a ban is given, changed or lifted, and `sm_playstats_admins_sync` after a change in **Administration → Administrators**.

## L4D2 Competitive Rework match modes

When a match mode loads, Confogl's plugin manager unloads every plugin and loads only the ones listed in the files named by `confogl_match_execcfg_plugins`. In L4D2 Competitive Rework that cvar is set in `cfg/server.cfg` to `generalfixes.cfg;confogl_plugins.cfg;sharedplugins.cfg`, and `cfg/sharedplugins.cfg` is the file meant for your own plugins, loaded by every match mode.

Add these lines to `cfg/sharedplugins.cfg`, leaving out the plugins you do not use:

```text
sm plugins load optional/l4d2_playstats_sync.smx
sm plugins load l4d2_gameinfo_sync.smx
sm plugins load optional/l4d2_ranking.smx
sm plugins load optional/l4d2_show_patent_icon.smx
sm plugins load l4d2_weapon_skins.smx
sm plugins load l4d2_bans.smx
sm plugins load optional/l4d2_server_redirect.smx
sm plugins load l4d2_admins.smx
sm plugins load optional/l4d2_broadcast_accounts.smx
sm plugins load optional/l4d2_clip.smx
sm plugins load optional/l4d2_abandon.smx
sm plugins load optional/l4d2_incidents.smx
sm plugins load optional/l4d2_shared_queue.smx
sm plugins load optional/l4d2_championship_access.smx
```

Load `l4d2_shared_queue` only with the **Shared queue** module on, and in place of `l4d2_queue`: if a match mode of l4d2-zone-server already has `sm plugins load optional/l4d2_queue.smx`, replace that line, since both answer `!fila` and `!vaga` and both would move the players.

Load `l4d2_championship_access` only with the **Championships** module on, when a championship keeps the server of its games for its players (**Only the participants can join the server** on the Server tab of the championship, see [How the rules work](../docs/manual/championships.md#how-the-rules-work)). It is not in the lines the site suggests for a new server.

Load `l4d2_broadcast_accounts` only on a server with a broadcast account, in a community that broadcasts its matches from inside the game, and before `l4d2_shared_queue`. It is not in the suggested lines either.

Load `l4d2_clip` only with the **Clips** module on, on a server whose matches are broadcast on YouTube, after `l4d2_broadcast_accounts`. It is not in the suggested lines either.

Load `l4d2_abandon` only with the **Match abandons** module on, after `l4d2_broadcast_accounts`. It is not in the suggested lines either. `l4d2_afk_to_spec`, `l4d2_early_victory` and `l4d2_vote_kick` of l4d2-zone-server are optional for it.

Load `l4d2_incidents` only with the **Incidents** module on, after `l4d2_clip`, which tells the site whom the broadcast was watching in the clip of an incident. It is not in the suggested lines either.

Without those lines the nine plugins in `optional/` never load, and the four in `addons/sourcemod/plugins/` stop when a match mode loads.

The match modes of L4D2 Competitive Rework already load `optional/l4d2_playstats.smx` (in `confogl_plugins.cfg`) and the optional plugins `l4d2_gameinfo_sync` uses. The ZoneMod modes do not set `sm_stats_writestats`, which is why `cfg/playstats.cfg` sets it to `1`. If your server's modes set it with `confogl_addcvar`, delete that line from `cfg/playstats.cfg`.

On the site, **Administration → Game modes** decides which match modes count toward the ranking. Statistics are sent from every mode.

## Updating

Copy the new `left4dead2` folder over the old one again, except `cfg/playstats.cfg`, which holds your token. Then restart the server while it is empty, so every plugin loads in its new version.

| File | Safe to replace on an update |
|---|---|
| `addons/sourcemod/plugins/*.smx` and `addons/sourcemod/plugins/optional/*.smx` | Yes. |
| `addons/sourcemod/translations/**` | Yes, unless you edited the texts. |
| `addons/sourcemod/configs/weapon_skins.cfg` | Yes, unless you added weapons or skins of your own. |
| `addons/sourcemod/scripting/**` | Yes for the server: it is used only to compile. It replaces include files with the same name, such as `left4dhooks.inc` or `readyup.inc`; if you compile other plugins on the server, do not copy this folder. |
| `cfg/playstats.cfg` | **No.** It has your address and token. Skip it, or copy it again and paste your two lines back. |

On Windows, when the copy asks about files that already exist, replace them and skip `playstats.cfg`. On Linux:

```bash
rsync -a --exclude cfg/playstats.cfg left4dead2/ /path/to/server/left4dead2/
```

The skins plugin keeps two cache files in `addons/sourcemod/data/` (`weapon_skins_cache.json` and `weapon_skins_players_cache.json`), so it can apply the skins while the site is down. The update does not touch them.

## Weapon skin and patent files

`l4d2_show_patent_icon` and `l4d2_weapon_skins` show files that are not part of the game, so players must download them. They are in [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets):

| Files | On the game server | On the FastDL |
|---|---|---|
| `models/l4d2br/weapons/<weapon>/` (one combined model per weapon) | Yes, in the game folder | Yes |
| `materials/models/l4d2br/weapons/<weapon>_<id>/` (the textures of each skin) | Yes, in the game folder | Yes |
| `materials/sprites/patent_<level>_v02.vmt` and `.vtf` (patent icons), also included in this plugins package | Yes, in the game folder | Yes |

1. Copy `models/` and `materials/` of the assets repository into the `left4dead2` folder of the server. Every `view_model`, `world_model`, `models` and `materials` path in `addons/sourcemod/configs/weapon_skins.cfg` must exist there; when one does not, the plugin skips that weapon or skin and, with the skins on, logs `models were not found on the server` or `materials were not found on the server`.
2. Put `models/`, `materials/` and the contents of `fastdl/` on a web server that players can reach, in a folder laid out like the game folder. Files are served as they are, without `.bz2`.
3. Point the game at it in `cfg/server.cfg`:

   ```text
   sm_cvar sv_allowdownload 1
   sm_cvar sv_downloadurl "https://files.example.com/fastdl"
   ```

4. Turn the skins on with `weapon_skins_enabled 1` in `cfg/playstats.cfg`, and restart the server while it is empty, so players download the files when they connect and not during a map change.

Without `sv_downloadurl`, the game sends the files itself, very slowly; with large models, players may give up before they finish. The plugins add the files to the download list on every map: the patent sprites with `patent_icon_enabled 1`, and with `weapon_skins_enabled 1`, the models of every weapon and the materials of the skins someone has bought (all of them with `weapon_skins_preview_all 1`).

Players need `cl_allowdownload 1` and `cl_downloadfilter all` (or `nosounds`) in their game to download the files. `weapon_skins_kick_no_downloads 1` kicks those who refuse, with a message that tells them what to change.

The skins a player can choose come from the site: `weapon_skins.cfg` maps each skin name to its weapon, model family and materials folder, and the shop of the site sells the skins with the same names.

## Commands

| Command | Who | What it does |
|---|---|---|
| `sm_playstats_test` | Server console, or admins with the root flag | Calls the site right away and prints the result (see below). |
| `sm_playstats_admins_sync` | Server console; the site sends it after a change in **Administration → Administrators** | Reads the administrators of the game servers from the site right away. |
| `sm_playstats_ban_sync <SteamID64>` | Server console; the site sends it after a ban is given, changed or lifted | Asks the site about the ban of that player: kicks the player when banned, removes the ban of the server when not. |
| `sm_shared_queue_status` | Server console | Prints the queue of this server as the plugin sees it, who is connected and who leaves the queue in how many seconds, the starting teams of the game, the winning team and how many changes wait for the site. |
| `sm_championship_access_status` | Server console | Prints whether the server is kept for a championship game, with the name of the championship and how many players of the teams and the staff may join it, or that it is open to everyone. |
| `sm_abandon_status` | Server console | Prints whether the abandon rule is on and punishes or only records, whether a match is being followed, each player who has to stay in it or is out, with the seconds left to come back, and how many abandons wait for the site. |
| `sm_fila`, `sm_queue` (`!fila`, `!queue`) | Everyone | Shows the queue of the players connected to this server, in the order of the shared queue, without the players of the starting teams. |
| `sm_vaga`, `sm_slot` (`!vaga`, `!slot`) | Everyone | Before a new game goes live, a spectator ahead in the queue takes the slot of the last player of the queue who is playing; during the game, a player of the starting teams gets the slot back. |
| `sm_sub`, `sm_substituto` (`!sub`, `!substituto`) | Players of a match that `l4d2_abandon` follows | Asks for a substitute: everyone is told, and the spectators again every 3 minutes, until someone accepts. Each player can ask once every 30 seconds. |
| `sm_accept`, `sm_aceitar` (`!accept`, `!aceitar`) | Spectators | Takes the place of the player who asked for a substitute first: that player goes to the spectators without an abandon, and the match counts for the substitute from then on. Refused with a lerp outside `sm_min_lerp` and `sm_max_lerp`, and while that player controls the tank. |
| `sm_endmatch`, `sm_encerrar` (`!endmatch`, `!encerrar`) | Players on the teams | Votes to end the match. With the percentage of the players on the teams set on the site (60% by default), everyone who is on the server is free to leave; the map does not change. |
| `sm_clip [description]` (`!clip`) | Everyone; the site decides who can use it | Keeps this moment of the live broadcast of the server as a clip of the player on the site. The text after the command is the description. |
| `sm_ranking` (`!ranking`) | Everyone | Opens the in-game ranking page. |
| `sm_comandos`, `sm_commands` (`!comandos`, `!commands`) | Everyone | Opens the page with the server commands inside the game. |
| `sm_skin`, `sm_skins` (`!skin`) | Everyone | `!skin` shows the help; `!skin next`, `!skin prev`, `!skin <name>` and `!skin default` choose the skin of the weapon in hand, or of the weapon given after it; `!skin status` shows the coins and the skins owned. Survivors change skins during the ready-up. |
| `sm_skin on`, `sm_skin off`, `sm_skin test <skin\|default> [weapon]` | Admins with the config flag (`i`) or root; `on` and `off` also from the server console | `on` and `off` override `weapon_skins_enabled` until the plugin is loaded again (a restart, or a match mode that reloads the plugins). Turned on with the skins off since the map started, they show up from the next map on, when players download the files. `test` tries a skin on yourself until the map changes, without buying it. The access can be changed with the `sm_weaponskins_admin` override in `addons/sourcemod/configs/admin_overrides.cfg`. |

The live page of the site marks as an admin every player with the generic flag (`b`) or root. To change it, set the `sm_playstats_live_admin` override in `addons/sourcemod/configs/admin_overrides.cfg`.

## Checking the installation

1. In the server console, run `sm exts list`. One line must be `REST in Pawn`. If it is missing, REST in Pawn is not installed, or it is not the build for your system.
2. Run `sm plugins list`. It must show `L4D2 - Player Statistics Sync` and the other plugins you copied, none of them marked as failed. When a plugin cannot load, SourceMod lists it with the reason, for example a required extension or plugin that is not running.
3. Run `sm_playstats_test`. It first shows the result of the last automatic call, then calls the site and prints one of the lines below.
4. On the site, open **Administration → Game servers** and the server. Its status changes by itself to **Connected**, with a checklist: connection with this site, statistics upload plugin loaded, statistics writing enabled, first statistics file received (after the first complete map), live match data arriving, the skins plugin when the shop is on, and whether `l4d2_server_id` matches the token when it is set.

| Result of `sm_playstats_test` | Meaning |
|---|---|
| `Connected to the site "..." as the game server "..."` | Everything is right. The next lines list the modules turned on in the site, the plugins loaded, whether statistics writing is on, and how many statistics files are waiting and in which folder. |
| `URL not set` | `playstats_url` is empty. |
| `Token not set` | `playstats_token` is empty. |
| `Cannot reach ...` | The address did not answer. The text in parentheses is the error of the connection. |
| `Unknown identifier` | The site has no game server with the identifier in the token. |
| `Wrong key` | The identifier exists, but the key does not match. |
| `Token not accepted` | The token is not in the form `<identifier>:<key>`. |
| `This game server is disabled on the site` | An administrator turned the server off on the site. |
| `... answered HTTP ...` | Something answers at that address, but it is not L4D2 PlayStats Hub. |

Over RCON only the first lines come back, because the answer of the site arrives after the command has returned. Use the server console, or run the command in game as a root admin.

The plugins write a problem once to the SourceMod error log (`addons/sourcemod/logs/errors_<date>.log`) when it starts, and a line to the SourceMod log (`addons/sourcemod/logs/L<date>.log`) when it is solved, so a site that is down does not fill the logs. The statistics files of `l4d2_playstats` are in the same `addons/sourcemod/logs/` folder, or in `addons/sourcemod/logs/<l4d2_server_id>/` when that setting is set.

## Troubleshooting

| What you see | Cause and fix |
|---|---|
| `sm_playstats_test` is an unknown command | `l4d2_playstats_sync.smx` is not loaded. Check that it is in `addons/sourcemod/plugins/optional/`, and look at `sm plugins list` for its error. With L4D2 Competitive Rework, check `cfg/sharedplugins.cfg`. |
| `sm plugins list` says a plugin needs the extension REST in Pawn (`rip.ext`) | REST in Pawn is missing, or it is the build of another system. Install the right zip and restart the server. |
| `sm plugins list` says a plugin needs the plugin `left4dhooks` | `left4dhooks.smx` is not loaded. Install Left 4 DHooks Direct with its gamedata files. |
| `URL not set` or `Token not set` | The lines did not run. Check that `cfg/server.cfg` ends with `exec playstats.cfg`, that the two lines in `cfg/playstats.cfg` do not start with `//`, and restart the server. |
| `Unknown identifier`, `Wrong key` or `Token not accepted` | Paste the token again from the page of the server on the site. If the key was lost, click **Generate a new key** there and paste the new line. |
| `Cannot reach ...` with a timeout or "Couldn't resolve host" | The game server cannot open the site. From the game server machine, run `curl -I <playstats_url>`. Check the address, the DNS, the firewall, and that the site is running. |
| `Cannot reach ...` with "SSL certificate problem" | The certificate of the site is not trusted. Use a certificate from a public authority, such as Let's Encrypt; self-signed certificates do not work. If the certificate is fine, `addons/sourcemod/configs/ripext/ca-bundle.crt` may be old: replace it with the one of the latest REST in Pawn. |
| `... answered HTTP 301`, `302`, `404` or `405` | The address is not the site itself, or it redirects. Use the final address, usually with `https://`: a redirect can turn the plugin's POST into a GET. |
| Connected, but no statistics file arrives | Play a complete map in versus. Check that `l4d2_playstats` is loaded in that match mode and that `sm_playstats_test` says statistics writing is on. With `l4d2_server_id` set, `l4d2_playstats` must be the one of l4d2-zone-server. |
| Matches arrive but do not count for the ranking | On the site, open **Administration → Game modes** and see which rule the configuration falls into. |
| The plugins work outside matches but stop when a match mode loads | They are not in `cfg/sharedplugins.cfg` (see [L4D2 Competitive Rework match modes](#l4d2-competitive-rework-match-modes)). |
| Confogl prints "Tracked Server CVar ... changed" on every map | The same setting is in `cfg/playstats.cfg` and under `confogl_addcvar`. Keep it in one place. |
| `!ranking` opens an empty panel | Set `playstats_ingame_url` to a plain HTTP address of the site. |
| The chat shows the IP address of the site instead of its name | Set `playstats_public_url` to the address players know, for example `https://stats.example.com`. |
| Patent icons do not show | Check `patent_icon_enabled 1`. Then players may not have the sprites: check `sv_downloadurl` and that `patent_icon_version` matches the file names. |
| Players are kicked with "This server is reserved for the championship game." | A series of a championship with **Only the participants can join the server** is played on this server now, and only the players of both teams and the staff on the Server tab of the championship may join; `sm_championship_access_status` shows it. Add the person to the staff on the site, or, when the series is on the wrong server, choose the right one in the window of the series on the Games tab. |
| Skins never show | Check `weapon_skins_enabled 1`, that the module is on in **Administration → Modules**, that the files are on the server (look for `not found on the server` in the error log) and on the FastDL, and that the skin was bought on the site. |

## What the plugins call

Every request carries the header `Authorization: <playstats_token>`. SteamID64 values travel as strings.

| Plugin | Request |
|---|---|
| `l4d2_playstats_sync` | `POST /api/servers/heartbeat`, `POST /api/statistics` |
| `l4d2_gameinfo_sync` | `PUT /api/game-info/configuration`, `PUT /api/game-info/round`, `PUT /api/game-info/scoreboard`, `PUT /api/game-info/players`, `PUT /api/game-info/messages`, `POST /api/game-info/events`, `POST /api/game-info/player-connection-info`, `GET /api/game-info/server-command/dequeue`, `GET /api/external-chat` |
| `l4d2_ranking` | None. It opens `ranking_motd_path` (`/` by default) and `ranking_commands_path` (`/commands`), each with `?steamid=...`, in the player's game. |
| `l4d2_show_patent_icon` | `GET /api/players/patents` |
| `l4d2_weapon_skins` | `GET /api/skins`, `GET /api/players/skins`, `GET /api/players/{id}/wallet`, `POST /api/players/{id}/skins/equip` |
| `l4d2_bans` | `POST /api/bans/connections` when a player connects, `POST /api/bans` and `POST /api/bans/lift` when the server bans or unbans, `GET /api/bans/{id}` for `sm_playstats_ban_sync` |
| `l4d2_server_redirect` | `GET /api/servers`, only when both teams are complete and enough players wait as spectators |
| `l4d2_admins` | `GET /api/server-administrators` when the map starts, every five minutes and on `sm_playstats_admins_sync` |
| `l4d2_shared_queue` | `POST /api/queue/connections` and `POST /api/queue/disconnections` for each player, `PUT /api/queue/players` when it loads and every `l4d2_shared_queue_sync_interval` seconds, `PUT /api/queue/teams` when a new game goes live, `PUT /api/queue/winner` at the end of each map, `POST /api/queue/reorganize` at the start of a new game |
| `l4d2_championship_access` | `GET /api/championship-access` when the configuration files have run, every 30 seconds, and when a player who is not on its list connects while the server is kept |
| `l4d2_broadcast_accounts` | `GET /api/broadcast-accounts` when the configuration files have run, when the server leaves hibernation and every five minutes |
| `l4d2_clip` | `POST /api/clips` when a player writes the command, and `PUT /api/clips/{id}/camera` once, after the last second the clip can have |
| `l4d2_abandon` | `GET /api/abandons/settings` when a map starts, and `POST /api/abandons` when a player did not come back in time |
| `l4d2_incidents` | `GET /api/incidents/settings` when a map starts and when a round goes live, and `POST /api/incidents` 15 seconds after an incident |
| `l4d2-anti-cheat` (separate, 1.7.0 or newer, with `l4d2_web_url` and `playstats_token`; 1.8.0 or newer for the `enforce` of the championships) | `GET /api/anti-cheat-access/server`, `PUT /api/anti-cheat-access/server/mode`, `POST /api/anti-cheat-access/server/{list}`, `DELETE /api/anti-cheat-access/server/{list}?player=<steamid>` |

The heartbeat is sent when the configuration files have run, then every 30 seconds while the server is not hibernating, and right after `playstats_url` or `playstats_token` changes. Only one heartbeat is in flight at a time, with the default timeouts of REST in Pawn (10 seconds to connect, 30 in total). It carries the value of `l4d2_server_id` as `serverId`, which the site compares with the identifier of the token.

Statistics files are read from `addons/sourcemod/logs/`, or from `logs/<l4d2_server_id>/` when that setting is set, and sent one at a time, two seconds after each round end, when `l4d2_playstats` has already written the file, and ten seconds after each round start. When the site does not answer, the files stay on the server and are tried again when the next round starts or ends. A file the site answered "not ready" for is sent again only after it changes, or after 30 minutes. A file is deleted from the game server only when the site says so.

`l4d2_gameinfo_sync` sends the live data every 5 seconds, with a 3-second connect timeout and a 5-second total timeout. A configuration, round, scoreboard, players, site chat or command request is not sent while the previous one of the same kind is waiting, so a slow site does not pile them up. When a module is turned off on the site, its requests get `404` and the plugins ignore them; the skins plugin logs it once.

`l4d2_server_redirect` checks the teams every `l4d2_redirect_interval` seconds. It calls the site only when both teams are complete with human players (`survivor_limit` survivors and `z_max_player_zombies` infected) and at least `l4d2_redirect_min_spectators` human spectators wait, one request at a time, with a 3-second connect timeout and a 5-second total timeout. From the answer it takes the other servers of the site that have an address and free slots, online or offline (an empty game server hibernates and stops its heartbeat, so it shows as offline; a server that never connected is left out) (two teams of the `teamSize` the site reports, 4 when unknown, minus the players connected there) and shows the one with the most free slots, the first in the list of the site on a tie, to the spectators only: its name and how many players it has on one short line, then `connect <address>` alone on the next line, to type in the console. It does not open the connect dialog. Each player sees it once: the plugin keeps the Steam accounts that already got it until the plugin is loaded again or the server restarts, and it does not call the site while every waiting spectator has already seen it. The server is found by `l4d2_server_id`, or by the identifier of `playstats_token` when that setting is empty, so it never shows itself. When the site does not answer, or the live server module is off, it shows nothing. Since 1.3.0, with `l4d2_broadcast_accounts` loaded, the broadcast account of the server does not count among the spectators that wait and is not told about another server.

`l4d2_shared_queue` keeps the rules of `l4d2_queue` and moves the queue itself to the site. It sends every change in order, one request at a time, with a 3-second connect timeout and a 5-second total timeout; each answer brings the queue of this server, the players whose last server is this one in the order of the shared queue, with the seconds left to those who left. The plugin also applies each change at once on its own copy, so `!fila`, `!vaga` and the teams never wait for the site. When the site does not answer, the changes wait and are sent again every 10 seconds, up to 256; when the site answers an error, such as `404` with the module off, the change is dropped and the server keeps a queue of its own until the module is on again. At the start of a new game it puts the winners at the front and the losers, shuffled, at the end of its own copy, as `l4d2_queue` does, and sends that order to the site, so the winners go to the front of the shared queue and the losers to its end. When the site comes back after a failure, the plugin first sends the players of this server in the order of its copy, so a queue the site dropped comes back in the same order. A player who goes from one server to the other keeps the place: the site counts the player as connected to the last server that said so, and a disconnection from the previous server arriving later does not start the timeout. A player that no server mentions for two minutes, as when a server stops, counts as gone and leaves the queue after `l4d2_shared_queue_disconnect_timeout` more seconds. Players are identified by their SteamID64. The plugin keeps no file: without the site, the queue starts empty when the server restarts. With the site, the teams and the winner of the last game come back after a restart, for one hour.

Since 1.1.0 the queue is off while `l4d2_championship_access` keeps the server for a championship game (`l4d2_championship_game` is `1`), and until that game ends on the server: the plugin moves nobody, neither at the start of each game nor with `!vaga`, so each team chooses who plays and changes players from the team menu; `!fila` and `!vaga` only say so. The result of a championship game does not change the queue either. Players keep entering and leaving the queue as they connect and disconnect.

Since 1.2.0, with `l4d2_broadcast_accounts` loaded, the broadcast account of the server never enters the queue: `!fila` does not list it, the plugin does not move it to a team, and it does not count as a player for the hint of `!vaga`. Without that plugin the queue works as before.

`l4d2_championship_access` asks the site whether this server is kept for a championship game. The answer is `{"active":true,"championship":"<name>","series":12,"firstMap":"c1m1_hotel","players":["7656...", ...]}`, with the SteamID64 of the players of both teams of the series and of the staff of the championship, or `{"active":false,"championship":null,"players":[]}`. The site says `active` only while the rules of a series of a championship in progress apply to this server and the championship has **Only the participants can join the server** on; with the Championships module off it always says `false`. While it is active, the plugin kicks every human player who is not on the list, including the ones who were already on the server, with the `ReservedServer` text of its translations, and writes each kick and each change of state to the SourceMod log. Bots and SourceTV are left alone, and a player whose Steam account is not confirmed yet is checked once it is. When `playstats_url` is empty, the site does not answer or answers an error, such as `401` for a wrong token, the plugin leaves the server open to everyone: it never reserves the server without an answer of the site. While the server is already kept, since version 1.1.1, the last answer still counts for up to 10 minutes, so a short failure or an update of the site does not open the server in the middle of the game; it opens when the site says the game is over, or after those 10 minutes. Since 1.1.2 a request gives up after 3 seconds to connect or 5 in all, only one is on its way at a time, and an answer without `players` counts as no answer. The administrators of the site are not let in by themselves: only the staff of the championship is.

`firstMap` is the first map of the campaign of the first game, and only comes while no game of the series has started and that campaign is chosen. Since 1.1.0 the plugin changes to it once per series, 10 seconds after a message in the chat: a match of other people that the rules of the championship interrupted ends there, and the server waits for the game in the ready-up. It leaves the map alone when it is already the right one, and when only participants are playing a game that has started. The change comes at the earliest 15 seconds after a map loads, and needs the match mode that loads the plugin: on an empty server without a match mode, it happens after someone loads the mode. When the map is not on the server, the plugin writes it to the error log and changes nothing.

While the server is kept, the cvar `l4d2_championship_game` is `1`, for other plugins to read, such as `l4d2_shared_queue`, which then leaves the teams alone, and `l4d2_connect_announce` of l4d2-zone-server, which then stays quiet; and the game does not announce in the chat that a kicked player left.

`l4d2_broadcast_accounts` asks the site for the broadcast account of this server. The answer is `{"accounts":["7656..."]}`, with the SteamID64 of the account chosen in **Broadcast account (optional)** on the page of the server, or `{"accounts":[]}` when the server has none. It needs no module of the site. The plugin keeps the answer in `addons/sourcemod/data/l4d2_broadcast_accounts_<port>.txt` and uses that copy while the site cannot be reached. It does nothing to the players by itself: the other plugins ask it whether a client is the broadcast account with the native `L4D2Broadcast_IsBroadcastAccount(client)` of `scripting/include/l4d2_broadcast_accounts.inc`, which is true only after Steam confirms the account. They all use it optionally and work as before without it: `l4d2_shared_queue` 1.2.0 and `l4d2_server_redirect` 1.3.0 here, `l4d2_afk_to_spec` of l4d2-zone-server, which does not count the account as someone waiting for a place, and `l4d2_stream_camera` of L4D2 Match Stream, which directs the camera of that account. The site also adds the broadcast account of the server to the `players` of `GET /api/championship-access`, so `l4d2_championship_access` does not kick it from a kept server.

Since 1.2.0 the plugin also acts on the account itself. When the account changes team (`player_team`), it goes back to the spectators in the next frame, whoever moved it: the account itself, a command such as `sm_swapto` or another plugin. And every 5 seconds the plugin checks whether another human is connected: after `l4d2_broadcast_alone_timeout` seconds with none, it disconnects the account with the reason `The server has no players` and writes it in the SourceMod log. The program that broadcasts leaves by itself when the match ends, so this is for an account that stayed behind. Keep the value above the time that program waits to leave (5 minutes in L4D2 Match Stream), or the account comes back until the program gives up.

`l4d2_clip` sends `{"communityId":"7656...","name":"...","team":2,"description":"..."}`, one request at a time for each player; since 1.0.1 the next one of that player waits 3 seconds after an answer, or the `waitInSeconds` of a `Cooldown`, and until then the plugin answers by itself. The answer is `{"status":"Created","id":12,"secondsBefore":45,"secondsAfter":15,"cameraBefore":120,"cameraAfter":60}`, or another `status` with the reason: `NoBroadcast`, `Cooldown` (with `waitInSeconds`), `LimitReached` (with `maximum`) or `SpectatorsNotAllowed`; `404` means the module is off. With `l4d2_broadcast_accounts` loaded, the plugin checks every second whom the broadcast account watches and, after the clip, sends the stretches of `cameraBefore` and `cameraAfter` seconds around the command, in seconds from it: `{"stretches":[{"communityId":"7656...","from":-40,"to":12.5}]}`.

`l4d2_abandon` sends `{"communityId":"7656...","name":"...","map":"...","kind":"Quit","secondsAgo":300}`, where `kind` is `Quit`, `Spectators`, `Away` or `ConnectionLost`. The answer is `{"outcome":"Applied","step":1,"points":150,"banInHours":48}`; `outcome` can also be `Recorded` (the module only records), `Repeated` (the same abandon was already sent) or `Excused` (the player was already banned). While the site does not answer, it sends again every 30 seconds. `sm_abandon_status`, in the server console, shows who has to stay in the match and who is out. When the last player leaves, who still had to come back is kept in `addons/sourcemod/data/l4d2_abandon_<port>.txt`, for a server that restarts when it is empty.

Since 1.0.3 a place counts as taken after 3 seconds on a team. While every place of both teams is taken, a player who is out of the team and on the server has no place to go back to, whatever took that player out: the plugin stops waiting, does not ask the player to return, and the time does not come back if a place opens later. Whoever takes a place in a match in progress, with or without `!accept`, has to stay from then on, and who takes one again starts with the whole time. A move to the spectators for a setting of the player's own game counts like `!s`: a lerp that `lerpmonitor` refused, rates that `ratemonitor` refused (with `rm_countermeasure 2`), both known by the move coming in the same frame as the player's settings, and the third person that `l4d_thirdpersonshoulderblock` blocks, which the plugin asks the player's game about (`c_thirdpersonshoulder`). The three are optional and read where they are loaded; a move by an administrator or by a mix is still not an abandon.

`l4d2_incidents` sends `{"communityId":"7656...","name":"...","map":"...","kind":"TeamDamage","secondsAgo":15,"details":{...}}`, where `kind` is `TeamDamage`, `Death` or `Fall`. It counts the damage that reached the health, from the moment the round goes live, and keeps the count by SteamID64. The shots are blocked before they become damage, because `l4d2_godframes_control_merge` deals the damage of the shotguns in a way that no plugin can block. A death counts when no player and no infected did it: a fall, a `trigger_hurt`, a kill command or own damage; who was already down is left out. The answer is `{"outcome":"Recorded","id":1,"clipId":0,...}`. While the site does not answer, it sends again every 30 seconds, and what is left when the plugin is unloaded is kept in `addons/sourcemod/data/l4d2_incidents_<port>.json`.

The shared code is in `scripting/include/l4d2_playstats_hub.inc`: the shared cvars, the request with the token (`PlayStatsHub_CreateShortRequest` gives up after 3 seconds to connect or 5 in all), the address of the site as the chat shows it, and the heartbeat.

## Building

You only need this to change the plugins. The compiler is `spcomp`, from the SourceMod package (`addons/sourcemod/scripting/`). The committed plugins are built with **SourceMod 1.12.0.7260**; download that build from <https://github.com/alliedmodders/sourcemod/releases/tag/1.12.0.7260> and unpack it into `plugins/.sourcemod/` (ignored by Git), or point to it with `SPCOMP`.

Windows:

```powershell
./build.ps1
./build.ps1 -Spcomp "C:\sourcemod\addons\sourcemod\scripting\spcomp.exe"
```

Linux and macOS:

```bash
./build.sh
SPCOMP=~/sourcemod/addons/sourcemod/scripting/spcomp64 ./build.sh
```

Both compile every `.sp` file in `left4dead2/addons/sourcemod/scripting/` straight into `left4dead2/addons/sourcemod/plugins/`, and `l4d2_abandon`, `l4d2_broadcast_accounts`, `l4d2_championship_access`, `l4d2_clip`, `l4d2_incidents`, `l4d2_playstats_sync`, `l4d2_ranking`, `l4d2_server_redirect`, `l4d2_shared_queue` and `l4d2_show_patent_icon` into its `optional/` folder. Commit the `.smx` files together with the sources. The standard SourceMod include files are taken from the `include` folder next to the compiler; set `SOURCEMOD_INCLUDE` if they are somewhere else.

The build is reproducible: the same sources and the same compiler give the same bytes on Windows and Linux. To get there, the scripts compile in a temporary folder with relative include paths, fix the compile date and time that SourceMod embeds (`__DATE__` and `__TIME__`), write the plugins uncompressed (`-z0`, because zlib does not compress the same way on every system) and every plugin sets its stack size with `#pragma dynamic` (otherwise the compiler's estimate changes from one run to the next). Each plugin is also compiled once with `-E`, so any warning fails the build.

`./build.sh --check` (or `./build.ps1 -Check`) compiles into the temporary folder and fails if a committed `.smx` is missing, different from the result, has no source, or is not in its folder. The `Plugins` workflow runs it on every push and pull request that touches `plugins/`, with SourceMod 1.12.0.7260 checked against its SHA-256, and keeps the `left4dead2` folder as an artifact of the run. The release workflow runs the same check and packs the committed `left4dead2` folder, this guide, the license and the notice into `l4d2-playstats-hub-plugins.zip`.

Code rules: comments only for the why the code does not show, constants as `#define` at the top of the file, and third-party include files stay exactly as they came.

## Tested on a game server

The plugins run on the game servers of [l4d2.com.br](https://l4d2.com.br/), Linux servers based on L4D2 Competitive Rework. Some of them were also tried on a local Windows game server with ZoneMod, with bots in the place of most players. The build is checked on Windows and Linux, and the plugins compile without warnings. Not tried yet: a server without L4D2 Competitive Rework. The exact wording of SourceMod's own messages may change with its version, so this guide describes them instead of quoting them.

## License

The plugins are released under the [GNU General Public License, version 3](LICENSE), as SourceMod requires. [NOTICE.md](NOTICE.md) lists the third-party include files and where they come from.
