# Moderation

🌐 **English** | [Português](moderation.pt.md) | [Español](moderation.es.md)

The tools an administrator has to deal with players: punishments in the ranking, bans from the site chat, commands sent to a game server, and the accounts that share an address.

[Back to the manual](README.md)

## Contents

- [Punishments](#punishments)
- [Site chat](#site-chat)
- [Remote commands](#remote-commands)
- [Player connections](#player-connections)
- [Forced names](#forced-names)

## Punishments

A punishment takes experience points from a player. It has a date and counts in every ranking that holds that date: the season, the year and all time.

Open **Administration > Punishments** (`/admin/punishments`). The page shows how many punishments are in force and how much experience they take, a search by name, Steam ID or reason, and two tabs: **In force** and **Removed**.

To punish a player:

1. Click **Add**, or click **Punish** next to **Punishment** on the player page, which opens the same form with the player filled in.
2. Choose the player by Steam ID, profile link or the search button. The list button next to it opens the newest matches: choose one, then the player among those who played it, and the **Match** and the **Punishment date** are filled in too.
3. Type the **Experience lost**, from 1 to 10000. The default comes from [Settings > Ranking points](administration.md#ranking-points).
4. Choose the **Punishment date**: when it happened, which cannot be in the future. The punishment counts only in the rankings that hold that date, so a past date punishes in a ranking that is already over.
5. Choose the **Reason**: **Rage quit (RQ): left the match**, **Toxic behaviour**, or **Other** to write your own, up to 300 characters. Everyone reads it on the player page, in the language of the administrator who saved it.
6. Optionally type the number of the **Match** where it happened.

The rankings are calculated again and the player gets a notification.

- Several punishments add up. The experience of a player never goes below zero.
- **Details** shows who applied the punishment and when, who changed it last and the match.
- **Edit** changes the points, the date, the reason or the match of a punishment in force. A new date moves the punishment to the rankings that hold that date.

A punishment can leave the rankings in three ways. All of them give the points back:

| Action | What happens |
| --- | --- |
| **Revoke** | It stays on the player page, marked **Revoked**, with the reason and who revoked it. |
| **Hide** | Only administrators see it, in the **Removed** tab and on the player page. |
| **Delete** | It is erased for good. This cannot be undone. |

A revoked punishment can still be hidden or deleted, and a hidden one deleted.

Punishments need the ranking module.

## Site chat

With the site chat module on, signed-in players can write in the chat of a game server from the [live server page](live-server.md#writing-in-the-chat-from-the-site). **Administration > Site chat** has two tabs:

- **Recent chat senders** lists who wrote in the site chat in the last hour, with the last message. **Ban** opens the [ban window](bans.md#what-a-ban-blocks) with the player and **Write in the site chat** chosen.
- **Limits** sets the seconds between any two messages on a game server (15 by default), the seconds between two messages of the same player (30) and the maximum characters per message (200, which is also the most the game chat takes). 0 turns a limit off, and administrators are not held by them. The same tab [pauses](pauses.md) the messages.

The players banned from the chat are on the [bans page](bans.md#for-administrators), with the other bans. The banned player sees the reason and the end in place of the chat box. A ban applies to the site chat of every game server and does not mute the player inside the game; that is done with the tools of the game server.

A championship can also close the site chat of the server of its game around the date of each series, for everyone but the administrators, with **Close the site chat of the server** on its [Server](championships.md#server) tab. That closes only that server, while the [pause](pauses.md) of the messages closes all of them.

## Remote commands

With the remote commands module on, administrators can send SourceMod commands from the site to a game server, without RCON.

![Remote commands and the audit log](../images/en/admin-remote-commands.webp)

1. Click **Send a command** and choose the server.
2. Type the command: `sm_command`, `!command` or `/command`, with its arguments. `!forcestart` and `/forcestart` are sent as `sm_forcestart`. A command cannot contain `;` and has at most 256 characters.
   Or click the terminal button next to the box: it lists the commands of the live page terminal with what each one does, and asks for each argument step by step (match mode, campaign, team, duration, reason; the player name is typed, since this page does not list who is connected). The built command fills the box, and you can still edit it before sending.
3. Click **Send**.

The command is queued. The game server asks the site for queued commands on its next check and runs the command. If no game server picks it up within the minutes set on the **Live server page** tab of [Administration > Game servers](administration.md#game-servers) (5 by default), it is dropped.

Every command is recorded in the **Audit log**: the command, the administrator, the server, when it was sent, and whether it was delivered to the game server and when. The log shows 50 commands per page, the most recent first, and the counters show how many commands were sent and how many were delivered in total. The log also lists the commands the site sends to every game server by itself: `sm_aac sync` after a change on the [Anti-Cheat settings](anti-cheat.md#for-administrators), `sm_playstats_ban_sync` after a [ban](bans.md) of the game servers is given, changed or lifted, and `sm_playstats_admins_sync` after a change on the [Administrators](administration.md#administrators) page. These are sent even when this module is off, as long as the [live server](live-server.md) module is on.

Administrators can also send a command from the chat box of the live server page, and the **Terminal** button there helps to build one.

## Player connections

With the live server module on, the game servers report the address each player connects from. **Administration > Player connections** finds the accounts that connected from the same address as a player, which often means a second account.

![The accounts that share an address with a player](../images/en/admin-player-connections.webp)

Type the Steam ID or the profile link of the player and click **Search**, or click the player button next to the field and choose in the [player search](administration.md#the-player-search); the search runs as soon as you choose. The page shows:

- how many connections the player has and how many other accounts used the same address;
- each account, with its Steam ID (the SteamID64 shows when you point at it), when it was first and last seen, and how many connections it has.

The address itself is never shown. Connections older than three months are deleted.

The same accounts are shown on the player page as [Related accounts](players.md#related-accounts), to every visitor or only to administrators depending on [Settings > Privacy](administration.md#privacy).

### Including the related accounts

When you add a player to a list of the site, the site checks whether the account has related accounts: other Steam accounts that connected from the same address, usually alternate accounts of the same person. If any of them is not on that list yet, a **Related accounts** window opens before saving. It shows each account with its photo, name, Steam ID, when it was last seen and how many connections it has, and asks whether to include them too:

- **Yes, include them** saves the player and the checked accounts at once. Every account starts checked; uncheck one to leave it out.
- **No, only this account** saves only the player you chose.
- Closing the window goes back to the previous window without saving anything.

The accounts that are already on the list are shown greyed out, with a label such as **Already banned**, and are not changed. Without related accounts, or with all of them already on the list, nothing is asked. The window appears when:

- banning a player, whatever the [ban blocks](bans.md#what-a-ban-blocks): the related accounts get the same choices, end and reason;
- adding a [forced name](#forced-names): they get the same name (editing a name already on the list does not ask);
- blocking a voter of the [community ranking](community-ranking.md#for-administrators), from any **Block** button: with **Block and delete the votes**, their votes are deleted too;
- adding a player to an [Anti-Cheat list](anti-cheat.md#for-administrators).

After a block or a forced name, the message on the page says how many related accounts were included. The site only includes accounts that really share an address with the player. The list of administrators does not ask on purpose: sharing an address does not prove that two accounts belong to the same person, and an administrator is always chosen one by one.

## Forced names

**Administration > Forced names** keeps a list of players who must always use a fixed name.

- On the site, the forced name replaces the name of the player everywhere: the rankings, the player page, the matches and their statistics, the live server, the chat, the community ranking and the administration. The player search also finds the player by the forced name. The names the player used before still appear in the list of previous names.
- On the game servers, the `l4d2_forced_names` plugin renames the player when they join and every time they change their name. With `l4d2_forced_names_hub 1`, the plugin reads this list at the start of each round and joins it to its `configs/forced_names.cfg` file; when both have the same player, the name from the site wins.
- During a championship, the list read by the game servers can carry the tag of the team in front of the name, such as `TAG | Name`, around the date of each series. It is turned on in the [settings of the championship](championships.md#settings) and only changes the names on the game servers.

![The forced names](../images/en/admin-forced-names.webp)

The list has 20 players per page and a search by name or Steam ID. **Add** opens a window with the player (in any Steam ID format, or chosen with the player search) and the name; **Edit** changes the name of a player already on the list, and **Remove** takes them off after a confirmation. When adding, if the player has [related accounts](#including-the-related-accounts), the site asks whether to give them the same name. **Import** takes the contents of a `forced_names.cfg` file: each line with a Steam ID and a name between quotes is added, or updates the name already on the list, and a message says how many were added, updated and left out.

![Adding a forced name](../images/en/admin-forced-names-add.webp)

![Importing a forced_names.cfg file](../images/en/admin-forced-names-import.webp)

The forced names are part of the player registry of the site: each one is kept on the profile of the player, with who set it and when, and adding, editing or removing one changes the [name of the player](players.md#the-player-name) on every page at once. The page, the import and the list read by the game servers work as before.

The game servers read the list from `GET <site>/api/forced-names` with their token, as described in [Connecting a game server](../game-server.md).

### Name requests

A signed in player asks for a new name in **My name**, in the settings menu at the top, or with **Change name** next to the name on their own page. The page lists the requests of the player with their status; **Ask for a new name** opens a window with the name, and **Cancel the request** takes a waiting request back. A player has one waiting request at a time, and can ask again after it is answered.

The administrators are [notified](notifications.md) and answer on the **Name requests** tab of **Forced names**, with 20 requests per page, the waiting ones first and the same search. **Approve** puts the player on the list of forced names with the requested name, and **Refuse** keeps the current name. Both ask for a confirmation, and the player is notified. The name only changes after the approval.

