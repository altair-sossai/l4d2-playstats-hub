# Rules, match abandons and incidents

🌐 **English** | [Português](rules.pt.md) | [Español](rules.es.md)

The **Rules** page (`/rules`), linked in the menu, tells the players what is expected of them on the game servers. The **match abandons** are the first rule the site applies by itself: who leaves a match and does not come back loses experience and is banned for a while, with nobody deciding case by case.

These are three modules, off by default: **Rules**, **Match abandons** and [**Incidents**](#friendly-fire-and-incidents). An administrator turns them on in **Administration > Modules**. The abandons need the ranking and the [bans](bans.md) modules, and the `l4d2_abandon` plugin on the game servers.

## Contents

- [The Rules page](#the-rules-page)
- [What an abandon is](#what-an-abandon-is)
- [Leaving without an abandon](#leaving-without-an-abandon)
- [What an abandon costs](#what-an-abandon-costs)
- [For administrators](#for-administrators)
- [Friendly fire and incidents](#friendly-fire-and-incidents)
- [Good to know](#good-to-know)

## The Rules page

The administration writes the text in **Administration > Rules** (`/admin/rules`), in Markdown, one for each language of the site. A visitor reads the one of their language, or the English one when it is empty.

With the match abandons on, the page starts with that rule, written by the site with the values in force, so it never disagrees with the settings.

![The Rules page](../images/en/rules.webp)

## What an abandon is

The rule starts when the first map goes live with both teams complete, and goes on until the end of the match.

| What happened | Result |
|---|---|
| Left the server, went to the spectators or was moved there for being away or for the lerp, the rates or the third person of the player's own game, and came back within 5 minutes | Nothing |
| Did not come back in 5 minutes | Abandon |
| Lost the connection: the game, the internet or the power | Abandon only after 10 minutes |
| Someone took the place while the player was out, with or without `!sub`, and both teams are complete | No abandon |
| Took a place in a match in progress, with or without `!accept` | Has to stay from then on, like who started the match |
| Left a match that was already missing someone who did not come back | No abandon |
| Was kicked, or moved to the spectators by an administrator or by a mix | No abandon |
| The server was full most of the time, or went down | No abandon |
| Most of the players left at once, or three or more lost the connection at once | No abandon |
| The match was played to the end, given up by a team or ended by vote | Everyone is free to leave |
| The map before the finale ended, in a campaign with five maps or more, and the finale has not started | Everyone is free to leave, until it goes live |
| Had already left when the match was given up or ended by vote | Still has to come back to the server in time |

Coming back to a team that is already complete also counts as coming back: the player has no place left, and is free. A player who reconnects has at least 2 minutes to join a team.

Championship games are left out.

## Leaving without an abandon

| Command | What it does |
|---|---|
| `!sub` | Asks for a substitute. The spectators are told, every 3 minutes, until someone accepts. |
| `!accept` | A spectator takes the place of who asked first. From then on the match counts for them. |
| `!endmatch` | Votes to end the match. With 60% of the players on the teams, everyone is free to leave. The map does not change. |

`!substituto`, `!aceitar` and `!encerrar` do the same.

## What an abandon costs

| Abandon | Experience | Ban from the servers |
|---|---|---|
| 1st | -150 | 2 days |
| 2nd | -300 | 3 days |
| 3rd and the next ones | -500 | 1 week |

- The abandons of every game server count together.
- After 30 days without an abandon, the next one is the first again.
- The experience already includes the [rage quit](ranking.md): when the match shows one for the same player, it is not taken twice.
- The ban appears in the public list of bans, and the experience on the page of the player, both as given by the automatic rule.

## For administrators

**Administration > Match abandons** (`/admin/abandons`) has two tabs.

**Match abandons** lists each abandon. Open a row with the eye button to see the details or to undo it: the player gets the experience back, the ban is lifted and the abandon stops counting.

![The match abandons in the administration area](../images/en/admin-abandons.webp)

**Settings**:

![The settings of the match abandons](../images/en/admin-abandons-settings.webp)

| Setting | Default | What it does |
|---|---|---|
| What to do with an abandon | Only record it | While it only records, nobody is punished: use it to check the list first. The abandons recorded this way never count later. |
| Minutes to come back | 5 | For who left, went to the spectators or was away. |
| Connection loss (min) | 10 | Never less than the time above. |
| Days to start over | 30 | When the count goes back to the first. |
| Votes to end (%) | 60 | Of the players on the teams. From 51 to 100. |
| Experience lost and ban, in hours | 150 and 48, 300 and 72, 500 and 168 | For the 1st, the 2nd and the 3rd abandon on. `0` skips that part. |

The game servers read the times when a map starts. The punishment uses the values of the moment when the abandon reaches the site.

The game servers need the `l4d2_abandon` plugin. See [Connecting a game server](../game-server.md#step-5-load-the-plugins-in-your-match-modes).

## Friendly fire and incidents

With the **Incidents** module on, and the `l4d2_incidents` plugin on the game servers, two things are watched from the moment a round goes live until it ends.

**Friendly fire.** The damage of each player on teammates adds up during the whole round, also on who is already down or has little health, and leaving and coming back does not clear it. Fire does not count, nor shots on who is held by an infected.

| Damage in the round | What happens |
|---|---|
| 20 | A warning on the screen of the player, and nobody else sees it |
| 30 | The shots of the player no longer hurt the team until the round ends, and the case goes to the site |

**Deaths and falls.** A survivor who dies with nobody doing it is recorded: a fall, a deadly place of the map, the kill command or own damage. So is a fall that only downs. Nothing of this is punished by itself, since most of them are accidents.

**Administration > Incidents** (`/admin/incidents`) has three tabs: **Friendly fire**, **Deaths and falls** and **Settings**.

![The incidents in the administration area](../images/en/admin-incidents.webp)

The button of a row opens the incident, with:

- the clip of the moment, when the server was being broadcast and the **Clips** module is on. Only the administration sees it. When the player is banned, the [page of the ban](bans.md#the-page-of-a-ban) shows the moment to everyone;
- who was hit, with what and how; or, in a death, the signs of an accident or of something done on purpose: an infected pushing or holding the player, a jump, the health, how many teammates were standing;
- the place, the path of the last 10 seconds, who was playing, and the hits and the chat second by second;
- the decision: **It was on purpose: punish** takes the experience and bans by the steps of the settings, and **It was an accident: discard** gives back what was taken.

![An incident](../images/en/admin-incident.webp)

**Settings**:

![The settings of the incidents](../images/en/admin-incidents-settings.webp)

| Setting | Default | What it does |
|---|---|---|
| What to do above the limit | Only record it | Applies to the friendly fire. In both cases the shots stop hurting the team; what is only recorded never counts later. |
| Damage to warn | 20 | `0` for no warning. |
| Damage to stop | 30 | From here on the shots no longer hurt the team in the round. |
| Days to start over | 30 | When the count goes back to the first. |
| Deaths and falls with nobody doing it | On | Turned off, only the friendly fire is recorded. |
| A clip of each incident | On | Needs the **Clips** module and a broadcast. |
| Experience lost and ban, in hours | 150 and 48, 300 and 72, 500 and 168 | For the 1st, the 2nd and the 3rd time on. Each kind of incident has its own count. |

The game servers read the settings when a map starts and when a round goes live.

## Good to know

- The game server only tells what happened; the site decides. When the site does not answer, the abandon waits on the server and is sent again.
- A player who was already banned could not come back, so the abandon is not counted.
- When the server restarts because everyone left, who left first still has to come back in time.
- Turning the module off stops the rule at the next map. The punishments already given stay.
