# Live server

🌐 **English** | [Português](live-server.pt.md) | [Español](live-server.es.md)

The **Server** page shows the match in progress on each of your game servers: the scoreboard, the players with their health and progress, and the events and chat of the match. It is fed by the `l4d2_gameinfo_sync` plugin.

[Back to the manual](README.md)

## Contents

- [Choosing a server](#choosing-a-server)
- [The live page](#the-live-page)
- [Events and chat](#events-and-chat)
- [Writing in the chat from the site](#writing-in-the-chat-from-the-site)
- [Connecting to the server](#connecting-to-the-server)
- [On a phone](#on-a-phone)
- [Good to know](#good-to-know)

## Choosing a server

**Server** always opens the live page of a server. With two or more game servers, it opens the one with the most people connected, playing or spectating; when two have the same number, the first of them in the order of the server tabs, and when nobody is connected, the first server. The tabs at the top of the live page switch to the others.

While a server is online, the menu bar shows a small green badge with the number of players next to the site name. With players on two or more servers, the same badge shows the players and slots of each server, in the order of the server tabs, such as `● 7/30 · 13/30`. It links to the server page. It comes already filled in with the page, so visitors see at once that people are playing (pages kept in the short page cache can show a count up to a minute old). After the first mouse move, scroll, tap or key on the page it is refreshed every few seconds, and not while the tab is in the background.

A server that stops sending data shows offline after the seconds set by the administrator (90 by default), and from then on it shows no players: the tab, the badge and the live page count zero, even when the game server crashed or lost its connection without saying that the players left. The map, the configuration and the round stay on the page.

Only enabled servers appear. A server is enabled or disabled on its page in [Administration > Game servers](administration.md#game-servers).

## The live page

![The live page of a server during a match](../images/en/server-live.webp)

From top to bottom:

- **Server tabs**, to switch between servers when there are several. Each tab with players shows how many are connected and the slots, such as `7/30`, refreshed together with the badge of the menu bar. On a phone the tabs stay on one line, and a name that does not fit ends in "…".
- **Live broadcast**, only while a match of the server is broadcast to YouTube and the video is on the air: the video of the broadcast across the page, above everything else. **Hide video** leaves only the bar of the panel and **Show video** brings the video back; the browser remembers the choice, when it can keep it. The video starts when the visitor presses play. On a phone held upright, fullscreen turns the video to landscape by itself where the browser allows it (Chrome on Android); on an iPhone the visitor turns the phone. Under it, an invitation to subscribe with **Subscribe to the channel**, which opens the channel on YouTube asking to confirm the subscription, when the administrator saved the address of the channel in [Broadcasts](administration.md#broadcasts). When YouTube does not let the video play on the site, or its player does not load (an ad blocker, for example), the panel shows a picture of the broadcast with **Watch on YouTube** instead, and tries the video again by itself, three times at most, a minute apart. A **Private** broadcast does not appear on the page. The panel appears when the broadcast goes on the air and leaves when it ends, without reloading the page.
- **The header**: the name of the server, the configuration and the team size, and an **Anti-Cheat on** badge when the server reports that the Anti-Cheat is active. Under them, the description of the server, if the administrator wrote one.
- **Server IP**, with a copy button. The ⓘ icon opens the address and, if set, the alternative address (such as a DNS name).
- **Players**: players connected and slots.
- **Map**: the campaign, the map and the round, with **Started** or **Paused**.
- **Scoreboard**: the score of the survivors and of the infected and the difference.
- **Progress points**, **Bonus** and **Progress**: how far the survivors went in this map and the bonus left.
- **Tank** and **Witch**: where in the map they spawn, and whether the Tank is alive or dead.
- **The score bar**: both teams side by side.
- **Survivors**: the character, the player, the health (with temporary health in a lighter colour), the weapons, the progress and the connection quality. Incapacitated, black and white and dead players are marked.
- **Infected**: the class, the player, the health and the damage done in this round. Players still spawning are marked.
- **Spectators**.
- **Chat messages**: the events and the chat of the match.
- **A `connect` button** at the bottom, which copies the command to join the server.

The page updates by itself. The site tells it as soon as something changes, and it asks again on its own when that link cannot be opened.

### Follow live

With the [Streaming channels](streaming-channels.md) module, a player connected to the server who has an approved channel gets the icon and the @ of each channel next to the name. A **Follow live** panel to the right of the chat messages, below them on a phone, lists these players, one line each with the photo and the name, and on the right a large button with the icon of each channel.

## Events and chat

The **Chat messages** panel lists, newest at the bottom:

- events of the match, such as the round going live or ending, pauses, the Tank spawning and dying, skeets, levels, crowns, high pounces, death charges, tongue cuts, rocks and car alarms;
- what the players write in the game chat;
- messages written on the site.

The **All / Events / Messages** button filters the list. Short bind messages used in the game, such as `gogogo` or `tank tank`, are left out. The list keeps the last hour.

## Writing in the chat from the site

With the site chat module on, a signed-in player can write in the box under the chat. The message appears in the game chat of that server, and in the panel.

- A message has at most 200 characters.
- After a message, the same player waits 30 seconds before sending another. After any message, everybody waits 15 seconds.
- These are the defaults; an administrator changes the three limits on [the site chat page](moderation.md#site-chat).
- A player [banned from the chat](moderation.md#site-chat) sees the reason and cannot write.
- Around the date of a championship series, the championship can close the site chat of the server where the series is played: the box gives way to **Championship game in progress: the site chat is closed on this server.**, with a link to the championship. Administrators still write. See [How the rules work](championships.md#how-the-rules-work).
- Administrators have no waiting time. With the remote commands module on, an administrator who writes a SourceMod command such as `!forcestart` or `sm_kick name` sends it to the game server as a [remote command](moderation.md#remote-commands), and the **Terminal** button next to the box helps to build one.

## Connecting to the server

When the administrator filled the address players connect to, the page shows it with a copy button, and the `connect` button copies `connect <address>`. Paste it in the game console to join. The ⓘ icon explains when to prefer the IP address and when the alternative address.

During a championship game, the server of the game may let in only the players of both teams and the staff of the championship; anyone else is kicked with "This server is reserved for the championship game." See [How the rules work](championships.md#how-the-rules-work).

## On a phone

![The live page on a phone](../images/en/phone-server-live.webp)

On a narrow screen the teams stack one under the other.

## Good to know

- The video of a broadcast is behind the game by the delay of the broadcast (60 seconds by default, see [The page of a server](administration.md#the-page-of-a-server)), more than the rest of the live page: the score and the players under the video can show what the video has not shown yet.
- The live page is about 15 seconds behind the game, on purpose, as on the site this project replaces. The delay is set in **Administration > Game servers > Live server page**, from 0 to 600 seconds, and applies at once; messages sent from the site are not delayed.
- The site tells each open live page when the match changed, never before the delay and at most once per refresh interval of **Live server page**. This uses a WebSocket at `/hubs/live`; when it cannot be opened, as behind a proxy without WebSocket support, it falls back to Server-Sent Events or long polling, and if that fails too the page asks every refresh interval, as before. While the link is open the page still checks every 30 seconds.
- The match in progress is kept in memory only. If the site restarts, the page is empty until the game server sends the next update.
- Each game server has its own live state, chat and command queue.
- The live server module can be turned off in [Modules](administration.md#modules). The **Server** menu item disappears, and so do the site chat and remote commands, which need it.
