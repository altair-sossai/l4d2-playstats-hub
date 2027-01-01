# Questions and problems

🌐 **English** | [Português](faq.pt.md) | [Español](faq.es.md)

Common questions from players and administrators, and what to do when something does not work. Problems with the installation itself are also listed at the end of each installation guide: [Linux](../install-linux.md#if-something-goes-wrong), [Docker](../install-docker.md), and the game server in [Connecting a game server](../game-server.md).

[Back to the manual](README.md)

## Contents

- [For players](#for-players)
- [For administrators](#for-administrators)
- [Troubleshooting](#troubleshooting)

## For players

**I played a match and it is not in the ranking.**
Only ranked matches count. A match is ranked when its configuration and team size fit a game mode rule that counts, and it has enough maps: with the default rule, 4v4 and at least 2 maps of the same campaign in a row, each of 3 minutes or more. Single maps, 1v1 and other modes are listed as **Casual**. The match also appears only after its last map is uploaded, a few seconds after the map ends.

**My win counted as a rage quit.**
A player who was in the first map of the match and is not in the last map is counted as a rage quit, even if they came back later or lost connection. See [Ranking > Wins, losses, draws and rage quits](ranking.md#wins-losses-draws-and-rage-quits). When a substitute took the place, an administrator can [replace the player](matches.md#replacing-a-player).

**I joined in the middle of a match and got no win.**
Wins and losses go to the players who were in the first map. Players who joined later get only their MVP and tank wipe points.

**My experience did not change after a draw.**
A draw gives no win or loss, only the MVP and tank wipe points.

**Why did my experience reset?**
A new season started. The past season is in the period selector of the ranking and of **More > Players** while it is from the current year; for an earlier year, choose that year, or open the season from its address.

**My name is old or wrong.**
The site shows one name everywhere: the name an administrator forced, otherwise the name you used most often in all your matches, of every season, otherwise your Steam name. Your other names are under **Previous names** on your page. To use another name, ask for it in **My name**, in the settings menu: it changes when an administrator approves the request. See [Players > The player name](players.md#the-player-name).

**How do I show my Twitch, YouTube, Kick or TikTok channel?**
Open **My channels** in the settings menu and send the address of your channel. It appears on your page and on the live page while you play, after an administrator approves it. See [Streaming channels](streaming-channels.md).

**How do I get stars?**
One star for each SI MVP and each CI MVP award in a ranked match. See [Weapon skin shop > Stars](skin-shop.md#stars).

**My skins disappeared.**
If the site refunds skins at the end of a season, bought skins are taken back when a new season starts, and the stars return to you. Buy them again. Gifts are never taken back.

**I bought a skin and I do not see it in the game.**
It appears from the next map change. In the game, `!skin status` shows what you have.

**The site says I need more matches to vote.**
The community ranking asks for a minimum number of matches, counted over all seasons: 10 by default.

**The live server page is behind the game.**
It is about 15 seconds behind, on purpose. An administrator changes the delay in **Administration > Game servers > Live server page**.

**I do not see the bell of the notifications.**
The bell appears only after you sign in. See [Notifications](notifications.md).

**The number on the bell does not go away.**
It counts the notifications you did not open yet. Open them, or use **Mark all as read** at the bottom of the bell. Notifications older than 90 days are deleted.

**I was kicked from the server with a message that I am banned.**
The message tells the reason, when the ban ends and the address of its page on the site, which explains what happened and shows the moment when the match was being broadcast. It appears on the first attempt; you also find your ban in **More > Bans**. Bans cannot be contested on the site; talk to the administrators of the community. See [Bans](bans.md#for-players).

**I was kicked with "This server is reserved for the championship game".**
A championship game is being played on that server, and only the players of both teams and the staff of the championship may join it until the game ends. Try another server of the site. See [How the rules work](championships.md#how-the-rules-work).

**I cannot send a message from the site to the server during a championship game.**
The championship closes the site chat of the server of the game around the time of each series, and the live page says so. The chat of the game still shows on the page, and the site chat opens again when the series ends, or a few hours after its date. See [The page of a series](championships.md#the-page-of-a-series).

**How do I ask for the ban of a player?**
On the page of the player, **Ask for a ban**. You need to be signed in and to have played with or against them. See [Ban requests](ban-requests.md#asking-for-a-ban).

**The button to ask for a ban is disabled.**
Hold the mouse over it to read why: there is already an open request, you reached your limit of open requests, you never played together, or the player is already banned. See [Asking for a ban](ban-requests.md#asking-for-a-ban).

**I cannot vote, buy or ask for something, and the page says it is paused.**
The administration paused it for everyone. The warning says when it opens again, if there is a date.

## For administrators

**I want to stop the votes of the community ranking and keep the ranking on the site.**
Use a [pause](pauses.md) instead of turning off the module. The same goes for purchases, name requests, ban requests, the chat and the remote commands.

**Where did the chat bans and the blocked voters go?**
To **Administration > Bans**, with the other bans. Choose **Site chat** or **Community votes** in the list next to the search. See [What a ban blocks](bans.md#what-a-ban-blocks).

**How do I punish a player in a ranking that is already over?**
In [Moderation > Punishments](moderation.md#punishments), add the punishment with a **Punishment date** inside that season. It counts in that season, its year and all time, and everyone sees it on the player page. Revoke it to give the points back and keep it public, or hide it so only administrators see it.

**How do I add another administrator?**
In [Administration > Administrators](administration.md#administrators), with their SteamID64, a Steam ID such as `STEAM_1:0:123` or a link to their Steam profile, and the access: administrator of the site, of the game servers or both. If you cannot sign in any more, use `playstats-hub add-admin <SteamID64>` on Linux.

**How do I make someone an admin of the game servers only?**
In [Administration > Administrators](administration.md#game-server-administrators), tick **Administrator of the game servers**, choose the flags and leave **Administrator of the site** unticked. That player gets the flags on every game server and does not see the administration of the site. The module **Game server administrators** must be on and the servers need the `l4d2_admins` plugin.

**How do I run a championship?**
Turn on **Championships** in [Administration > Modules](administration.md#modules), then create it in **Administration > Championships**: choose the format, add the participants and the teams, and build the first stage. See [Championships > For administrators](championships.md#for-administrators).

**Can players sign up for a championship themselves?**
Yes, when you turn on **Players can ask to join** in the Format tab of the championship. While its status is Participants and there are places left, its page has a button for signed in players to ask for a place; each request waits on the Participants tab until you approve or refuse it. See [Asking to join](championships.md#asking-to-join).

**Where does a captain manage the team?**
In the captain area of the championship: sign in with Steam and click the tower icon next to your photo at the top, or **Open the captain area** on the page of the championship. There the captain and the vice-captain choose the players of a draft when it is their turn, send a new name, tag or flag for the approval of the administration, choose the vice-captain, propose and accept dates, veto and choose campaigns. See [The captain area](championships.md#the-captain-area).

**What happens when a captain does not veto or choose the campaign?**
With **Draw the vetoes and campaigns the captains did not choose in time** on, in the Deadlines of the captains panel of the Format tab (on by default), the site draws the missing vetoes 72 hours before the date of the series and the missing campaigns 24 hours before it; both times can be changed. The captain area shows each team until when it can choose. See [How the rules work](championships.md#how-the-rules-work).

**A championship game was played outside our server.**
On the Games tab of the championship, in **Administration > Championships**, click the button of the game and choose **Type the result**. The game counts in the standings and the bracket, but it has no statistics.

**How does a game without the finale end?**
When the statistics of the map before the finale arrive, such as the fourth map of Dark Carnival. Only a campaign of five maps or more loses its finale: a campaign of four maps or fewer, such as Dead Center or The Passing, is played whole. Turn off **The games are played with the finale** in the Games panel of the Format tab for the whole championship, or choose **With the finale** or **Without the finale** for one series in its window on the Games tab. See [Games and results](championships.md#games-and-results).

**An administrator was kicked from the server of a championship game.**
With **Only the participants can join the server** on, only the players of both teams and the staff on the Staff tab of the championship can join; being an administrator of the site is not enough. Add the person to the staff on the [Server](championships.md#server) tab.

**How do I add a second game server?**
In [Administration > Game servers](administration.md#game-servers). Each server gets its own token. Players' results add up across all servers.

**I lost the token of a game server.**
The site does not keep the key. Open the page of the server and click **Generate a new key**, then put the new token in the game server's configuration.

**I changed the game modes and old matches did not change.**
Rules apply to new files. Use **Reprocess all matches** in the [overview](administration.md#overview).

**I changed the points and every season changed.**
That is expected: rankings are calculated from the matches with the current points. Seasons have no frozen copy.

**Can I change the season length in the middle of a season?**
Yes. The current season keeps its dates; the new length applies from the next one.

**Is there a way to remove a match?**
Yes. On the page of the match, **Delete the match** deletes every map of it; on the page of a map, the **Delete** menu deletes only that map or the whole match. The ranking and the players are recalculated, and it cannot be undone. A match that is the result of a championship game must be taken out of the game first. See [Deleting a map or a match](matches.md#deleting-a-map-or-a-match). To fix a wrong result instead, [edit the score of the map](matches.md#editing-the-score-of-a-map).

**A substitute came in and the player who left got a rage quit. Can I fix it?**
Yes. On the page of each map the player who left played, use the pencil next to their name to put the substitute in their place. The match and the ranking are recalculated. See [Replacing a player](matches.md#replacing-a-player).

**How do I import the data of my old site?**
The data migration is a separate program, outside this repository, that uploads the old statistics files through the same path the plugins use. See [the roadmap](../roadmap.md#data-migration), and [Bring the data of the old site](../switch-from-old-site.md#bring-the-data-of-the-old-site) for the commands used on l4d2.com.br.

**Can I run two copies of the site behind a load balancer?**
No. The live match is kept in the memory of one process. Run one copy.

**Who sees the related accounts of a player?**
Everyone, by default, as on the old site. [Settings > Privacy](administration.md#privacy) can limit them to administrators. The game chat announcement is a separate setting of the plugin, `gameinfo_related_accounts_chat`.

**Visitors still see the old page for a moment.**
Pages for visitors who are not signed in (ranking, players, matches, community ranking and the in-game panel) are kept for up to 60 seconds, so many visitors and search engines cost little. New statistics files, settings, punishments and reprocessing refresh them at once; other changes, such as community votes, avatars or player names, show up within a minute. Signed-in players and administrators always see the current page.

**A ban given with sm_ban is not on the Bans page.**
The game server needs the `l4d2_bans` plugin and the Bans module must be on. Bans by IP address (`sm_banip`) are not kept. A ban sent while the site was down is sent again every minute while the server runs. See [Bans > Bans given in the game](bans.md#bans-given-in-the-game).

**An administrator chosen on the site has no rights on the game server.**
The game server needs the `l4d2_admins` plugin and the **Game server administrators** module must be on. A change reaches the servers at once with the live server module, or within five minutes without it. Run `sm_playstats_admins_sync` in the server console to read the list now, and `sm_who` to see the flags of the players on the server. See [Game server administrators](administration.md#game-server-administrators).

**I unbanned a player on the site and the server still refuses them.**
The unban reaches the game servers through the live server module. With it off, run `sm_playstats_ban_sync <SteamID64>` in the server console, or `removeid` with the Steam ID. Since version 1.0.1, `l4d2_bans` keeps the bans in memory and no longer writes `cfg/banned_user.cfg`, so `writeid` is not needed.

## Troubleshooting

| What you see | What to do |
|---|---|
| Every page leads to the setup page | The setup is not finished. Sign in with the administrator account and finish it. See [First-run setup](first-run.md). |
| The setup code is refused | Copy it again: `playstats-hub setup-code`, or `docker compose logs hub \| grep "setup code"`. It works only until the first administrator signs in. |
| The game server stays **Waiting for the first connection** | Check the two lines in `cfg/playstats.cfg` and the `exec playstats.cfg` line in `cfg/server.cfg` (or the two lines in `cfg/server.cfg`), that `l4d2_playstats_sync.smx` is in `addons/sourcemod/plugins/optional/` and loaded in `cfg/server.cfg` and `cfg/sharedplugins.cfg`, and that the game server can reach the address of the site. Run `sm_playstats_test` in the server console. |
| The game server shows **Invalid key** | The token in the game server's configuration is not the current one. Copy the full token again, or generate a new key. |
| Connected, but no statistics file arrives | Check **Statistics writing enabled** in the checklist (`sm_stats_writestats 1`), and that a map was played to the end. With `l4d2_server_id` set, the game server needs the `l4d2_playstats` of l4d2-zone-server, which writes to the folder of that server. |
| A red alert says the game server reports another identifier in `l4d2_server_id` | `l4d2_server_id` is not the identifier of the token of that game server. Fix its config file: two game servers that share one installation may have their files swapped, which mixes their statistics. See [Several game servers on one installation](../game-server.md#several-game-servers-on-one-installation). |
| Matches arrive but are all **Casual** | No game mode rule counts them. The overview warns about configurations with no rule. See [Game modes](game-modes-and-campaigns.md#game-modes). |
| A custom campaign makes one match per map | The campaign is not in the list, and unknown maps are joined only when they follow each other within 2 hours. [Add the campaign](game-modes-and-campaigns.md#campaigns), then reprocess. |
| The live server page is empty | The live server module must be on, `l4d2_gameinfo_sync` must be loaded, and a match must be in progress. After a restart of the site, wait for the next update from the game server. |
| `!ranking` opens an empty panel | The game cannot open the HTTPS address. Set `playstats_ingame_url` to a plain HTTP address of the site. See [The ranking inside the game](../game-server.md#the-ranking-inside-the-game). |
| Avatars do not load | They are downloaded in the background. Wait a few minutes, or set a Steam Web API key in [Settings](administration.md#site). |
| Players were signed out after moving the site | The `keys` folder was not copied. They only need to sign in again. |
| Skin pictures do not load | The thumbnails of the skins that come with the hub are served by the site. For the photos, and for the thumbnails of skins added later, check **Address of the assets** in the [shop settings](skin-shop.md#shop-settings); empty uses the address of the current server. |
| A page shows **Page not found** | The address is wrong, or its module is off. See [Modules](administration.md#modules). |
| A page shows **Something went wrong** | The site hit an unexpected error. The details are in the log: `playstats-hub logs`, or `docker compose logs hub`. |
| Behind a reverse proxy, the site sees `http` instead of `https`, or the address of the proxy instead of the visitor | The proxy is not on the same machine, so the site ignores its forwarded headers. Add its address or network to `Hub__TrustedProxies`. See [Installing with Docker > Configuration](../install-docker.md#configuration). |
| `docker compose ps` shows the container as `unhealthy` | The site does not answer `/api/ping` on its own port. Read `docker compose logs hub`, and check that `ASPNETCORE_URLS` still has an `http` address. |
