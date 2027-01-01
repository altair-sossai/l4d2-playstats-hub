# Connecting a game server

🌐 **English** | [Português](game-server.pt.md) | [Español](game-server.es.md)

How to make a Left 4 Dead 2 server send its matches to your site, step by step. You repeat these steps for each game server; one site can receive any number of them. Every setting, command and file is described in detail in [the plugins guide](../plugins/README.md).

## Contents

- [What the game server needs](#what-the-game-server-needs)
- [Step 1: register the server on the site](#step-1-register-the-server-on-the-site)
- [Step 2: install REST in Pawn](#step-2-install-rest-in-pawn)
- [Step 3: copy the plugins](#step-3-copy-the-plugins)
- [Step 4: set the address and the token](#step-4-set-the-address-and-the-token)
- [Step 5: load the plugins in your match modes](#step-5-load-the-plugins-in-your-match-modes)
- [Step 6: check the connection](#step-6-check-the-connection)
- [Several game servers on one installation](#several-game-servers-on-one-installation)
- [Optional: weapon skins and patent icons](#optional-weapon-skins-and-patent-icons)
- [Optional: the Anti-Cheat plugin](#optional-the-anti-cheat-plugin)
- [The ranking inside the game](#the-ranking-inside-the-game)
- [The community ranking mix](#the-community-ranking-mix)
- [What each status means](#what-each-status-means)
- [Updating the plugins](#updating-the-plugins)
- [Coming from the old setup](#coming-from-the-old-setup)
- [If something goes wrong](#if-something-goes-wrong)

## What the game server needs

The plugins are made for servers based on [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework), such as ZoneMod servers. Competitive Rework already brings almost everything they need:

| Requirement | Why | Comes with Competitive Rework |
|---|---|---|
| SourceMod 1.12 or newer | Runs the plugins. | Yes |
| [REST in Pawn](https://github.com/ErikMinekus/sm-ripext/releases) extension | Lets the plugins call the site. | **No: step 2** |
| [Left 4 DHooks Direct](https://github.com/SilvDev/Left4DHooks/releases) (`left4dhooks`) | Used by the live match, ranking and patent plugins. | Yes |
| `l4d2_playstats` plugin | Writes the statistics file of each map. | Yes |
| `readyup`, `pause`, `l4d_boss_percent`, `l4d2_hybrid_scoremod`, `l4d2_skill_detect` | Optional: more details in the live match. | Yes |

On a server without Competitive Rework, install SourceMod 1.12 and Left 4 DHooks Direct first; the statistics need `l4d2_playstats`, which comes only with Competitive Rework. The full list, with links, is in [the requirements of the plugins guide](../plugins/README.md#requirements).

## Step 1: register the server on the site

1. Sign in to the site as an administrator.
2. Open **Administration → Game servers**.
3. Click **Add**, type a name and click **Save**.

The site shows two lines with the address of the site and the token of this server:

```text
playstats_url "https://stats.example.com"
playstats_token "my-server:3f9c…"
```

Copy them now. The key inside the token is shown only once. If you lose it, click **Generate a new key** on the same page; the old key stops working at once.

## Step 2: install REST in Pawn

1. Download the latest `sm-ripext-<version>-linux.zip` (Linux server) or `sm-ripext-<version>-windows.zip` (Windows server) from the [REST in Pawn releases](https://github.com/ErikMinekus/sm-ripext/releases).
2. Extract it into the `left4dead2` folder of the server, the one with `gameinfo.txt`. It adds `addons/sourcemod/extensions/rip.ext.so` (or `.dll`) and `addons/sourcemod/configs/ripext/ca-bundle.crt`.

Skip this step if `sm exts list`, in the server console, already shows `REST in Pawn`.

## Step 3: copy the plugins

Get the plugins in one of two ways:

- download `l4d2-playstats-hub-plugins.zip` from the [releases page](https://github.com/altair-sossai/l4d2-playstats-hub/releases) and extract it, or
- download or clone [this repository](https://github.com/altair-sossai/l4d2-playstats-hub) and open its `plugins` folder.

Both have a folder named `left4dead2` laid out like the game folder of the server. **Copy everything inside that `left4dead2` folder into the `left4dead2` folder of the server.** Every file lands in its place:

| File | What it is |
|---|---|
| `addons/sourcemod/plugins/*.smx` | `l4d2_gameinfo_sync`, `l4d2_weapon_skins`, `l4d2_bans` and `l4d2_admins`. |
| `addons/sourcemod/plugins/optional/*.smx` | `l4d2_playstats_sync`, `l4d2_ranking`, `l4d2_show_patent_icon`, `l4d2_server_redirect`, `l4d2_shared_queue`, `l4d2_championship_access`, `l4d2_broadcast_accounts`, `l4d2_clip`, `l4d2_abandon` and `l4d2_incidents`, which the match modes load. |
| `addons/sourcemod/scripting/` | Their sources, only for compiling. |
| `addons/sourcemod/translations/` | The chat texts. |
| `addons/sourcemod/configs/weapon_skins.cfg` | The weapons and skins of the skins plugin. |
| `cfg/playstats.cfg` | Your settings. You edit it in the next step. |

The plugins in `optional/` load only with a match mode (step 5), where Competitive Rework servers already keep them. So that the site sees the server while no match is being played, step 4 also loads `l4d2_playstats_sync` from `cfg/server.cfg`.

`l4d2_playstats_sync.smx` is the only one every server needs. Delete the `.smx` of the plugins you do not want:

| Plugin | What it does | Module of the site |
|---|---|---|
| `l4d2_playstats_sync` | Sends the statistics files and tells the site the server is alive. | Always needed |
| `l4d2_gameinfo_sync` | Sends the live match: scoreboard, players, events and chat. | Live server |
| `l4d2_ranking` | Opens the ranking inside the game with `!ranking`, and the commands of the server with `!comandos` or `!commands`. | Ranking |
| `l4d2_show_patent_icon` | Shows each player's patent icon in game. | Ranking |
| `l4d2_weapon_skins` | Applies the weapon skins players own. | Weapon skin shop |
| `l4d2_bans` | Sends the bans of the server to the site and keeps the banned players out. | Bans |
| `l4d2_server_redirect` | When both teams are full and players wait as spectators, tells the spectators in chat about another server of the site with free slots. The players of the other servers come from their `l4d2_gameinfo_sync`. | Live server |
| `l4d2_shared_queue` | Keeps one queue of players for every game server of the site, with the rules of `l4d2_queue`: the winners stay at the front and the losers go to the end, also when they change server. Load it instead of `l4d2_queue`, never both. | Shared queue |
| `l4d2_admins` | Gives the administrators chosen on the site their SourceMod flags on the server, instead of `admins_simple.ini`. | Game server administrators |
| `l4d2_championship_access` | During a championship game, kicks from the server of the game whoever is not a player of the two teams nor in the staff of the championship. | Championships |
| `l4d2_broadcast_accounts` | Tells the other plugins which Steam account broadcasts the matches of the server from inside the game, the one chosen on the page of the server on the site, so the queue and the count of the spectators that wait leave it out. It keeps that account among the spectators and disconnects it when no player is left on the server. Only for a server with a broadcast account. | None |
| `l4d2_clip` | Keeps a moment of the live broadcast of the match as a clip of the player on the site, with `!clip`. Only for a server whose matches are broadcast on YouTube. | Clips |
| `l4d2_abandon` | Tells the site who left a match in progress and did not come back in time, and gives the players `!sub`, `!accept` and `!endmatch`. The site takes the experience and bans. | Match abandons |
| `l4d2_incidents` | Adds up what each player does to the own team in the round, warns and, at the limit, stops their shots from hurting it. Tells the site each case, and each death with nobody behind it. | Incidents |

## Step 4: set the address and the token

1. Open `cfg/playstats.cfg` on the server.
2. Paste the two lines from step 1 where the file says `Paste the two lines here`.
3. Open `cfg/server.cfg` and add these lines at the end:

   ```text
   exec playstats.cfg
   sm plugins load optional/l4d2_playstats_sync.smx
   ```

That is all you must change. The rest of `cfg/playstats.cfg` lists every other setting of the fourteen plugins, turned off with `//` and with its default value; each one has an explanation above it.

`cfg/playstats.cfg` also turns on `sm_stats_writestats 1`, which makes `l4d2_playstats` write the statistics files. Its default is `0`, and the ZoneMod match modes of Competitive Rework do not change it. If your match modes already set it with `confogl_addcvar`, delete that line from `cfg/playstats.cfg`.

Each setting belongs in one place: `cfg/playstats.cfg` for the ones that are the same in every match mode, or `confogl_addcvar` in a match mode for one that must differ. Never set `playstats_url` or `playstats_token` with `confogl_addcvar`: Confogl prints the old and the new value of the settings it tracks in the chat, and the players would see the token.

## Step 5: load the plugins in your match modes

When a match mode of Competitive Rework loads, it unloads every plugin and loads only the ones in its lists. The list shared by every mode is `cfg/sharedplugins.cfg`. Add these lines to it, leaving out the plugins you deleted:

```text
sm plugins load optional/l4d2_playstats_sync.smx
sm plugins load l4d2_gameinfo_sync.smx
sm plugins load optional/l4d2_ranking.smx
sm plugins load optional/l4d2_show_patent_icon.smx
sm plugins load l4d2_weapon_skins.smx
sm plugins load l4d2_bans.smx
sm plugins load optional/l4d2_server_redirect.smx
sm plugins load l4d2_admins.smx
```

With the Shared queue module, also replace `sm plugins load optional/l4d2_queue.smx` in the `shared_plugins.cfg` of your match modes with `sm plugins load optional/l4d2_shared_queue.smx`, and its `l4d2_queue_*` settings with the `l4d2_shared_queue_*` ones of the same value. The two queue plugins must never be loaded together, and every server must use the same `l4d2_shared_queue_disconnect_timeout`.

With the Championships module, when a championship should keep the server of its games for the players of both teams and its staff (**Only the participants can join the server** on its Server tab), also add `sm plugins load optional/l4d2_championship_access.smx` to `cfg/sharedplugins.cfg`. It has no setting of its own. See [How the rules work](manual/championships.md#how-the-rules-work).

When the server has a broadcast account (**Broadcast account (optional)** on the page of the server, see [The page of a server](manual/administration.md#the-page-of-a-server)), also add `sm plugins load optional/l4d2_broadcast_accounts.smx`, before the line of `l4d2_shared_queue`. It reads the account from the site and tells the other plugins which player it is: `l4d2_shared_queue` leaves it out of the queue and of the teams, and `l4d2_server_redirect` does not count it as a spectator that waits. Its only setting is `l4d2_broadcast_alone_timeout`, in `cfg/playstats.cfg`: the seconds the account stays alone on the server before it is disconnected (600 by default, 0 never).

With the Clips module, on a server whose matches are broadcast on YouTube, also add `sm plugins load optional/l4d2_clip.smx`, after the line of `l4d2_broadcast_accounts`, which tells it whom the broadcast was watching. It has no setting of its own: the length of the clips and the limits are in **Administration > Clips**. See [Clips](manual/clips.md).

With the Match abandons module, also add `sm plugins load optional/l4d2_abandon.smx`, after the line of `l4d2_broadcast_accounts`. It has no setting of its own: the times, the punishments and whether it already punishes are in **Administration > Match abandons**. With `l4d2_afk_to_spec`, `l4d2_early_victory` and `l4d2_vote_kick` of [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) loaded, it also knows who was moved for being away, when a match was decided early and who was kicked by vote. See [Rules, match abandons and incidents](manual/rules.md).

With the Incidents module, also add `sm plugins load optional/l4d2_incidents.smx`, after the line of `l4d2_clip`. It needs `readyup`, and has no setting of its own: the limits, the punishments and what is recorded are in **Administration > Incidents**.

Then restart the game server.

Statistics are sent from every mode. On the site, **Administration → Game modes** decides which modes count toward the ranking.

## Step 6: check the connection

On the site, the page of the game server updates by itself. In a few seconds it should say **Connected**, with a list of what was found:

- Connection with this site
- Statistics upload plugin loaded
- Statistics writing enabled (it turns on when a match mode loads `l4d2_playstats`)
- First statistics file received (after the first complete map)
- Live match data arriving (when the live server module is on)
- Weapon skins plugin loaded (when the skin shop module is on)
- Server ID in l4d2_server_id matches this server (only when `l4d2_server_id` is set; see [Several game servers on one installation](#several-game-servers-on-one-installation))

You can also check from the game server. Type these in its console:

```text
sm exts list
sm plugins list
sm_playstats_test
```

`sm exts list` must show `REST in Pawn`, and `sm plugins list` must show the plugins you copied, none of them marked as failed. `sm_playstats_test` answers with the name of the server and of the site, the modules turned on and the plugins loaded, or says exactly what is wrong. [The plugins guide](../plugins/README.md#checking-the-installation) explains each answer.

## Several game servers on one installation

Some machines run several game servers from one copy of the game, with the same `addons/sourcemod` folder, each started with its own config file (for example with `+servercfgfile server-1.cfg`). Register each one on the site and give each its own token (step 1).

They also share `addons/sourcemod/logs/`, where `l4d2_playstats` writes the statistics files. Without anything else, each `l4d2_playstats_sync` uploads the files of the other servers too, and their matches are credited to the wrong server. The `l4d2_server_id` setting gives each server its own folder:

1. In the config file of each server, set its token and, in `l4d2_server_id`, the identifier of that server on the site: the part of the token before `:`, exactly as it is.

   ```text
   // cfg/server-1.cfg
   playstats_token "server-1:3f9c…"
   l4d2_server_id "server-1"
   ```

   ```text
   // cfg/server-2.cfg
   playstats_token "server-2:8a1d…"
   l4d2_server_id "server-2"
   ```

   Keep what is the same for every server, such as `playstats_url`, in `cfg/playstats.cfg`, and take `playstats_token` out of it.

2. Use the `l4d2_playstats` of [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) (version 1.1.5 or newer). With `l4d2_server_id` set, it writes the files to `addons/sourcemod/logs/<identifier>/`, and `l4d2_playstats_sync` (2.0.3 or newer) reads and uploads only that folder:

   ```text
   addons/sourcemod/logs/server-1/   files of server-1
   addons/sourcemod/logs/server-2/   files of server-2
   ```

3. Restart the servers while they are empty.

The `l4d2_playstats` of L4D2 Competitive Rework always writes to `logs/`: with it, do not set `l4d2_server_id`, or the files are never sent. Without `l4d2_server_id`, both plugins use `logs/` as before, which is right for a single server.

`sm_playstats_test` shows the folder it reads. On the site, the page of each server shows the check **Server ID in l4d2_server_id matches this server**, and a red alert when the value is not the identifier of the token: two servers may have their files swapped, which mixes their statistics.

`l4d2_bans` (1.0.1 or newer) keeps the bans it applies in the memory of the server and does not rewrite `cfg/banned_user.cfg`, which the servers would overwrite in each other. The bans stay on the site, which is asked each time a player connects.

## Optional: weapon skins and patent icons

The patent icons and the weapon skins are files that are not part of the game, so players download them from your server. They are in [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets).

1. Copy its `models/` and `materials/` folders into the `left4dead2` folder of the server.
2. Put `models/`, `materials/` and the contents of `fastdl/` on a web server players can reach (a FastDL), laid out like the game folder.
3. In `cfg/server.cfg`, set `sm_cvar sv_allowdownload 1` and `sm_cvar sv_downloadurl "<address of that folder>"`.
4. In `cfg/playstats.cfg`, turn the skins on: delete the `//` in front of `weapon_skins_enabled` and set it to `"1"`.
5. To show the patent icons too, do the same with `patent_icon_enabled`.
6. Restart the server while it is empty.

The details, and how to check that the files are found, are in [Weapon skin and patent files](../plugins/README.md#weapon-skin-and-patent-files).

## Optional: the Anti-Cheat plugin

The anti-cheat plugin (`l4d2-anti-cheat.smx`, version 1.7.0 or newer) is not part of this package: it comes with the Anti-Cheat program and its own service. Connected to the site, it reads from the site who must use the Anti-Cheat, and the changes made in the game with `!aac config` are saved on the site. See [Who must use the Anti-Cheat](manual/anti-cheat.md#who-must-use-the-anti-cheat). It authenticates with `playstats_token`, both on this site and on its own service.

1. On the site, turn on the **Anti-Cheat** module in **Administration → Modules**.
2. Add this line to `cfg/playstats.cfg`, with the same address as `playstats_url`:

   ```text
   l4d2_web_url "https://stats.example.com"
   ```

3. Choose the mode the game server uses until one is saved on the site, with `anti_cheat_mode` in the `shared_cvars.cfg` of your match modes, for example `confogl_addcvar anti_cheat_mode 1`.
4. Restart the server while it is empty.

| Setting | What it means |
|---|---|
| `l4d2_web_url` | The address of this site. The plugin calls `<address>/api/anti-cheat-access/server`. |
| `anti_cheat_mode` | `0`: everyone must use the Anti-Cheat, except the players on the whitelist. `1`: only the players on the required list must use it (the default of the plugin). The mode saved on **Administration → Anti-Cheat settings** wins; this value counts only until a mode is saved there. |

With `anti_cheat_enabled 0` in the match modes, version 1.6.0 of the plugin lets the players turn the Anti-Cheat on for the match with `!aac vote`; see [Turned on by the players](manual/anti-cheat.md#turned-on-by-the-players).

During a championship game whose settings make the Anti-Cheat mandatory for everyone, the server of the game gets the rules of the championship instead of the ones of the site, with `"enforce": true`: version 1.8.0 or newer of the plugin then turns its enforcement on even with `anti_cheat_enabled 0` and no vote, until the rules end or an administrator types `!aac off`. See [How the rules work](manual/championships.md#how-the-rules-work).

Versions before 1.7.0 read the token from `l4d2_web_secret`. That setting no longer exists: delete it from your files.

After a change on the site, `l4d2_gameinfo_sync` runs `sm_aac sync` on the game server within seconds. Without the live server module, the plugin reads the site by itself every minute. To check the connection, type `sm_aac sync` and then `sm_aac list` in the console of the game server, or ask the site from that machine:

```text
curl -H "Authorization: my-server:3f9c…" https://stats.example.com/api/anti-cheat-access/server
```

The answer has the mode (`null` until one is saved) and the two lists. While the rules of a championship apply to that server, it has `"mode": "everyone"`, the players exempt by the championship in `whitelist` and `"enforce": true`; the other servers get no `enforce`. `401` means the token is wrong, and `404` that the Anti-Cheat module is off.

### The Anti-Cheat service key

The Anti-Cheat service asks this site whether the token of a game server is valid, and which game servers to show in the server picker of the Anti-Cheat program. It needs a key for that:

1. On the site, open **Administration → Anti-Cheat settings**, tab **Anti-Cheat page**, and click **Generate key** in the **Anti-Cheat service key** panel.
2. Copy the key. It is shown only once and the site keeps only a hash of it; generating a new one stops the old one at once.
3. In the settings of the Anti-Cheat service, put the key in `Hub:ServiceKey` and the address of this site in `Hub:Url`, for example `http://127.0.0.1:5000` when both run on the same machine.

The service sends the key in the header `Authorization: Bearer <key>` and calls:

| Request | Answer |
|---|---|
| `POST /api/anti-cheat/servers/validate` with `{"token":"<identifier>:<key>"}` | `200` with `publicId`, `name`, `address` and `enabled` (always `true`) only for a valid token of an enabled game server; `404` for an unknown identifier, a wrong key or a disabled game server, so only a `200` accepts the server. It does not change the status of the game server on the site. |
| `GET /api/anti-cheat/servers` | The enabled game servers, with `publicId`, `name` (the hostname), `address`, `description` (the text the administrator wrote for players), `online`, `map`, `maxPlayers`, `inReadyUp`, and `survivors`, `infected` and `spectators` as `[{"name"}]`, without bots. Fields with no value are left out. The players come from the live server data, so the lists need the live server module. |

Both answer `401` when the key is missing or wrong, or when none was generated, and `404` when the Anti-Cheat module is off. Their answers carry `Cache-Control: no-store`.

## The ranking inside the game

`!ranking` opens the ranking of the home page of the site in the game's own browser, and `!comandos` and `!commands` open the Commands page of the site, `/commands` (`ranking_commands_path`). Pages opened from the game do not show the invitation to vote in the community ranking. That browser is from 2012 and is not expected to open current HTTPS sites, so give it a plain HTTP address of your site in `cfg/playstats.cfg`:

```text
playstats_ingame_url "http://203.0.113.10:5080"
```

When `playstats_ingame_url` is empty, the plugin uses `playstats_url`. Do not use an HTTPS address or one that redirects to HTTPS: the panel stays empty. [Installing on a Linux VPS](install-linux.md#the-address-used-inside-the-game) explains which address to use.

The address players read in chat (the ranking hint, the skin shop link and the address of a clip) and in the message a banned player gets is `playstats_public_url`; when it is empty, the plugins show `playstats_url`. Set it when the plugins reach the site by an IP address but players know it by a name:

```text
playstats_public_url "https://stats.example.com"
```

## The community ranking mix

With the community ranking module on, a game server can ask the site to split the players into two balanced teams from their community rating. The `!rmix` command of the mix plugin uses it.

```text
POST <playstats_url>/api/community/mix
Authorization: <the server token>
{ "players": ["76561198000000001", "76561198000000002", ...] }
```

| Answer | When |
|---|---|
| `200` with `survivors`, `infected` and `survivorsChance` | Every player is in the community ranking. |
| `409` with `error: "unranked"` and `players` | Some players are not in the community ranking: they have fewer comparisons than **Minimum comparisons**. The mix does not start. |
| `400` | The list is empty, odd, larger than 16, repeats a player or has an invalid SteamID64. |
| `404` | The community ranking module is off. |

The site tries every split, keeps those whose teams are closest in average rating, best player, spread and uncertainty, and picks one of them at random, so the same players do not always get the same teams. Which team starts as survivors is also random.

## What each status means

| Status | Meaning | What to do |
|---|---|---|
| Waiting for the first connection | The server never reached the site. | Check `cfg/playstats.cfg` and the `exec playstats.cfg` line, and that `l4d2_playstats_sync.smx` is loaded. Run `sm_playstats_test`. |
| Connected | A heartbeat arrived in the last seconds. | Nothing. |
| Offline | The server was seen before but not now. | Normal while the game server is off, or empty and hibernating. |
| Invalid key | The identifier arrived with the wrong key. | Paste the token again, or generate a new key on the site. |

## Updating the plugins

Copy the new `left4dead2` folder over the old one, **except `cfg/playstats.cfg`**, which has your address and token. Every other file can be replaced; see [Updating](../plugins/README.md#updating) for the exceptions and a command that skips that file. Then restart the server while it is empty.

## Coming from the old setup

If the game server used the earlier plugins, remove their settings, or they keep pointing to the old addresses:

| Old setting | Now |
|---|---|
| `playstats_url` pointing to the old API | The address of this site |
| `playstats_access_token` | `playstats_token` |
| `l4d2_web_url`, `l4d2_web_secret` | The PlayStats plugins no longer read them: they use `playstats_url` and `playstats_token`. Only the anti-cheat plugin still reads `l4d2_web_url`; since its version 1.7.0 it uses `playstats_token` and `l4d2_web_secret` can go. See [Optional: the Anti-Cheat plugin](#optional-the-anti-cheat-plugin). |
| `ranking_url` | `playstats_ingame_url`, only if the game needs a different address |
| The site name in the ranking hint and the address in the skin shop link (`l4d2_web_url`) | `playstats_public_url`, only if players know the site by another address |

Look for them in `cfg/server.cfg`, in your secrets file, and in the `shared_cvars.cfg` of each match mode. Old settings set with `confogl_addcvar playstats_url` must go too, so that `cfg/playstats.cfg` is the only place for the address and the token. Copy the new `.smx` files over the old ones: the three in `addons/sourcemod/plugins/optional/` replace the earlier ones there, so the match modes keep loading them with the lines they already have. If an old copy of one of them is in `addons/sourcemod/plugins/` itself, delete it, so there is only one copy of each plugin.

For the whole move from the earlier site to this one, with the order of the steps and how to go back, see [Switching from the old site](switch-from-old-site.md).

## If something goes wrong

| What you see | What to do |
|---|---|
| `sm_playstats_test` is an unknown command | `l4d2_playstats_sync.smx` is not loaded. Check the folder and run `sm plugins list` to see its error. |
| A plugin needs REST in Pawn | Do step 2 again with the zip of the system of the server. |
| "URL not set" or "Token not set" | The lines did not run. Check that `cfg/server.cfg` ends with `exec playstats.cfg` and that your two lines in `cfg/playstats.cfg` do not start with `//`. |
| "Unknown identifier", "Wrong key" or "Token not accepted" | Paste the token again, or generate a new key on the site. |
| "Cannot reach ..." | The game server cannot open the site. Test the address from that machine with `curl -I`, check the firewall, and see [Troubleshooting](../plugins/README.md#troubleshooting) for HTTPS errors. |
| Works outside matches, stops when a match mode loads | Do step 5. |
| Connected, but no statistics file arrives | Play a complete map in versus. Check that `sm_playstats_test` says statistics writing is on during the match. With `l4d2_server_id` set, `l4d2_playstats` must be the one of l4d2-zone-server; see [Several game servers on one installation](#several-game-servers-on-one-installation). |
| A red alert says the game server reports another identifier in `l4d2_server_id` | `l4d2_server_id` is not the identifier of the token of that server. Fix the config file of the server; when two servers have each other's values, their files were swapped and their matches went to the wrong server. |
| Matches arrive but do not count for the ranking | On the site, open **Administration → Game modes** and see which rule the configuration falls into. |
| `!ranking` opens an empty panel | Set `playstats_ingame_url` to a plain HTTP address of the site. |
