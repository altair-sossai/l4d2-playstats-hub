# Moderation

🌐 **English** | [Português](moderation.pt.md) | [Español](moderation.es.md)

The tools an administrator has to deal with players: punishments in the ranking, bans from the site chat, commands sent to a game server, and the accounts that share an address.

[Back to the manual](README.md)

## Contents

- [Punishments](#punishments)
- [Chat bans](#chat-bans)
- [Remote commands](#remote-commands)
- [Player connections](#player-connections)
- [Forced names](#forced-names)

## Punishments

A punishment takes experience away from a player in one season.

1. Open the player page, with the season selected in the period selector.
2. Next to **Punishment**, click **Edit**.
3. Type how many experience points the player should lose. 150 is suggested.

- A number above zero adds a punishment. Several punishments in the same season add up.
- `0` removes every punishment of that player in that season.
- The punishment is subtracted from the player's experience in that season, which never goes below zero. It is shown on the player page.
- It does not carry over to the next season and does not apply to the rankings of a year or of all time.

Punishments need the ranking module.

## Chat bans

With the site chat module on, signed-in players can write in the chat of a game server from the [live server page](live-server.md#writing-in-the-chat-from-the-site). **Administration > Chat bans** stops a player from doing that. Its panel **Limits of the messages sent from the site** sets the seconds between any two messages on a game server (15 by default), the seconds between two messages of the same player (30) and the maximum characters per message (200, which is also the most the game chat takes). 0 turns a pause off, and administrators are not held by the pauses.

![The chat bans](../images/en/admin-chat-bans.webp)

![The limits of the messages sent from the site](../images/en/admin-chat-bans-limits.webp)

The page lists every ban, with the player, the date, the reason and who banned. Search by name, Steam ID or reason. Click a ban to see its details, change the reason and **Save** it, or remove it.

**Add**, on the right of the search, opens a window that asks for the player and a reason:

![Adding a chat ban](../images/en/admin-chat-bans-add.webp)

- Type a Steam ID in any format or a profile link, or choose from the list. **Recent chat senders** lists who wrote in the site chat in the last hour, so the player who just misbehaved is one click away. When you type an ID instead, the name and the photo of the player show under the field after a moment.
- The reason is optional, up to 300 characters. The banned player sees it in place of the chat box.
- If the player has [related accounts](#including-the-related-accounts) that are not banned yet, **Save** first asks whether to ban them too, with the same reason.

A ban applies to the site chat of every game server. It does not mute the player inside the game; that is done with the tools of the game server.

## Remote commands

With the remote commands module on, administrators can send SourceMod commands from the site to a game server, without RCON.

![Remote commands and the audit log](../images/en/admin-remote-commands.webp)

1. Choose the server.
2. Type the command: `sm_command`, `!command` or `/command`, with its arguments. `!forcestart` and `/forcestart` are sent as `sm_forcestart`. A command cannot contain `;` and has at most 256 characters.
   Or click the terminal button next to the box: it lists the commands of the live page terminal with what each one does, and asks for each argument step by step (match mode, campaign, team, duration, reason; the player name is typed, since this page does not list who is connected). The built command fills the box, and you can still edit it before sending.
3. Click **Send**.

The command is queued. The game server asks the site for queued commands on its next check and runs the command. If no game server picks it up within 5 minutes, it is dropped.

Every command is recorded in the **Audit log**: the command, the administrator, the server, when it was sent, and whether it was delivered to the game server and when. The log shows 50 commands per page, the most recent first, and the counters show how many commands were sent and how many were delivered in total. The log also lists the `sm_aac sync` the site sends to every game server after a change on the [Anti-Cheat settings](anti-cheat.md#for-administrators); that one is sent even when this module is off.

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

- banning a player from the [site chat](#chat-bans): the related accounts get the same reason;
- adding a [forced name](#forced-names): they get the same name (editing a name already on the list does not ask);
- blocking a voter of the [community ranking](community-ranking.md#for-administrators), from any **Block** button or from the **Block a player** window: with **Block and delete the votes** or **Also delete the votes they already gave**, their votes are deleted too;
- adding a player to an [Anti-Cheat list](anti-cheat.md#for-administrators).

After a block or a forced name, the message on the page says how many related accounts were included. The site only includes accounts that really share an address with the player. The list of administrators does not ask on purpose: sharing an address does not prove that two accounts belong to the same person, and an administrator is always chosen one by one.

## Forced names

**Administration > Forced names** keeps a list of players who must always use a fixed name.

- On the site, the forced name replaces the name of the player everywhere: the rankings, the player page, the matches and their statistics, the live server, the chat, the community ranking, the in-game pages and the administration. The player search also finds the player by the forced name. The names the player used before still appear in the list of previous names.
- On the game servers, the `l4d2_forced_names` plugin renames the player when they join and every time they change their name. With `l4d2_forced_names_hub 1`, the plugin reads this list at the start of each round and joins it to its `configs/forced_names.cfg` file; when both have the same player, the name from the site wins.

![The forced names](../images/en/admin-forced-names.webp)

The list has 20 players per page and a search by name or Steam ID. **Add** opens a window with the player (in any Steam ID format, or chosen with the player search) and the name; **Edit** changes the name of a player already on the list, and **Remove** takes them off after a confirmation. When adding, if the player has [related accounts](#including-the-related-accounts), the site asks whether to give them the same name. **Import** takes the contents of a `forced_names.cfg` file: each line with a Steam ID and a name between quotes is added, or updates the name already on the list, and a message says how many were added, updated and left out.

![Adding a forced name](../images/en/admin-forced-names-add.webp)

![Importing a forced_names.cfg file](../images/en/admin-forced-names-import.webp)

The forced names are part of the player registry of the site: each one is kept on the profile of the player, with who set it and when, and adding, editing or removing one changes the [name of the player](players.md#the-player-name) on every page at once. The page, the import and the list read by the game servers work as before.

The game servers read the list from `GET <site>/api/forced-names` with their token, as described in [Connecting a game server](../game-server.md).

### Name requests

A signed in player asks for a new name in **My name**, in the settings menu at the top, or with **Change name** next to the name on their own page. The page lists the requests of the player with their status; **Ask for a new name** opens a window with the name, and **Cancel the request** takes a waiting request back. A player has one waiting request at a time, and can ask again after it is answered.

The administrators are [notified](notifications.md) and answer on the **Name requests** tab of **Forced names**, with 20 requests per page, the waiting ones first and the same search. **Approve** puts the player on the list of forced names with the requested name, and **Refuse** keeps the current name. Both ask for a confirmation, and the player is notified. The name only changes after the approval.

