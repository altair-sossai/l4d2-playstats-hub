# Streaming channels

🌐 **English** | [Português](streaming-channels.pt.md) | [Español](streaming-channels.es.md)

Players who stream their matches add their channels to the site. After the administration approves a channel, the site shows it on the page of the player and, while the player is connected to a game server, on the [live page](live-server.md), so visitors can follow the player live.

This page belongs to the **Streaming channels** module, off by default. An administrator turns it on in **Administration > Modules**.

## Contents

- [The platforms](#the-platforms)
- [Adding a channel](#adding-a-channel)
- [Changing, hiding and removing a channel](#changing-hiding-and-removing-a-channel)
- [Where a channel is shown](#where-a-channel-is-shown)
- [Reviewing the requests](#reviewing-the-requests)
- [Blocking a player](#blocking-a-player)
- [Good to know](#good-to-know)

## The platforms

| Platform | Accepted addresses | The live link opens |
|---|---|---|
| YouTube | `youtube.com/@handle`, `youtube.com/channel/UC…`, `youtube.com/c/name`, `youtube.com/user/name`, or just `@handle` | `youtube.com/@handle/live`, the broadcast in progress |
| Twitch | `twitch.tv/name`, or just `name` | `twitch.tv/name` |
| Kick | `kick.com/name`, or just `name` | `kick.com/name` |
| TikTok | `tiktok.com/@name`, or just `@name` | `tiktok.com/@name/live` |

A player has at most one channel on each platform. The site keeps only the channel, never the address as typed, so a link to a video, to another site or with extra parts is refused or reduced to the channel.

## Adding a channel

1. Sign in with Steam and open **My channels** in the settings menu (the gear), or **Add your channels** on your own player page.
2. Click **Add** next to the platform, paste the address of your channel and click **Send for approval**.
3. The administration receives a notification and checks the channel. You get a notification with the answer.

While a request waits, that channel cannot be changed again: ask once and wait for the answer. The other platforms stay free, so you can send a Twitch and a Kick channel at the same time. **Remove** cancels a request that waits.

A channel already used by another player, approved or waiting, is refused.

## Changing, hiding and removing a channel

Once a channel is approved, **My channels** shows three buttons:

- **Change**: sends a new address. It is a request that the administration approves or refuses, and the current channel stays on the site until the new one is approved. When a request is refused, **My channels** shows what was refused and the reason, and the channel stays as it was.
- **Hide** and **Show**: take the channel off the site, or put it back, at once and without losing it. They need no approval and work at any time, even while a change waits.
- **Remove**: deletes the channel at once, together with any request about it. To show it again, send it for approval again.

## Where a channel is shown

- **The player page**: a **Channels** line in the General tab, with a link to each approved channel. It also appears on the page of a player without statistics.
- **The live page**: while the player is connected, as a survivor, an infected or a spectator, the icon and the @ of each channel appear next to the name, cut after 14 characters, and a **Follow live** panel to the right of the chat messages, below them on a phone, invites visitors to follow these players: one line for each, with the photo and the name, and on the right a large button with the icon of each channel.

A hidden channel, a channel waiting for its first approval and the channels of a blocked player are not shown.

## Reviewing the requests

**Administration > Streaming channels** (`/admin/channels`) has two tabs:

- **Requests**: what waits for an answer, the oldest first, with the count on the tab.
- **Channels**: every channel, waiting ones first.

Open a row with the eye button. The window shows the player, the approved channel, the request with the new address and its date, and the last refusal. Open the links to check that the channel belongs to the player and has nothing improper, then click **Approve** or **Refuse**. The reason of a refusal is optional and the player sees it.

**Remove the channel**, in the same window, takes an approved channel off the site at once, together with any request about it, without waiting for the player. Use it for a channel that turned improper. The player is told, with the reason you write.

Every new request sends a notification to the administrators, and every answer sends one to the player.

## Blocking a player

A player who keeps sending wrong channels can be blocked: give a [ban](bans.md) with **Show streaming channels** ticked. While the ban lasts:

- the channels of the player disappear from the player page and the live page;
- the player cannot send, change or show channels, and **My channels** shows the reason of the ban; hiding and removing still work;
- the administrators receive no more requests from the player.

The channels are not deleted: they come back when the ban ends or is lifted.

## Good to know

- The site does not check whether a channel is live at that moment: it shows the channel while the player is on the server.
- Turning the module off hides the pages and the channels, and deletes nothing.
- The channels are part of the [backup](backups-and-updates.md).
