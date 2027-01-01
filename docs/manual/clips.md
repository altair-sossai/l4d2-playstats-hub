# Clips

🌐 **English** | [Português](clips.pt.md) | [Español](clips.es.md)

A player writes `!clip` in the chat of the game, and the site keeps that moment of the match: a stretch of the live broadcast of the server on YouTube, with the campaign, the map, the score, the players, the chat and the events. The author adjusts the start and the end, writes a description and chooses who can watch it.

This page belongs to the **Clips** module, off by default. An administrator turns it on in **Administration > Modules**. It needs the [live server](live-server.md) module and a server whose matches are broadcast on YouTube.

## Contents

- [Making a clip](#making-a-clip)
- [The page of a clip](#the-page-of-a-clip)
- [Where the clips are shown](#where-the-clips-are-shown)
- [Asking for a ban with a clip](#asking-for-a-ban-with-a-clip)
- [For administrators](#for-administrators)
- [Good to know](#good-to-know)

## Making a clip

Write `!clip` in the chat right after what you want to keep. A clip starts 45 seconds before the command and ends 15 seconds after it, unless the administration chose other numbers.

- Write a description together if you want: `!clip double boom at the door`.
- `/clip` does the same without showing the command to the other players.
- The answer comes in the chat, only to you, with the address of the clip.

The command says why when it cannot keep the moment: the match is not live on YouTube, you must wait some seconds since your last clip, you reached the limit of clips in the match, or only players of the match can make clips on this server.

## The page of a clip

The broadcast is behind the match, so a new clip says that the video is still to come. The page opens it by itself, and you also get a [notification](notifications.md).

The video starts at the beginning of the clip and stops at its end. Press play again to go on watching the broadcast, or **Watch from the start** to see the clip again.

In **Your clip**, only the author changes:

- the description;
- how many seconds the clip has before and after the moment of the command, and the video starts again with the new numbers, so you can check before saving;
- **Who can watch**: only you, or everyone;
- **Delete the clip**, which cannot be undone. The broadcast stays on YouTube.

Below the video, **The moment** shows the match and the players of each team, and **On camera** whom the broadcast was watching, and for how long. **Chat and events** shows what was written and what happened in those seconds.

![Your clip, the moment and the chat on the page of a clip](../images/en/clip.webp)

## Where the clips are shown

- **More > Clips** (`/clips`): the clips shown to everyone, the newest first, with a search by player, SteamID, map and description.
- **The page of the player**: a **Clips** tab with the clips the player shows to everyone.
- **My clips** (`/clips/mine`), in the settings menu (the gear): all of yours, also the ones only you see.

![The public list of clips](../images/en/clips.webp)

A clip only its author can watch opens for nobody else besides the administrators, unless a [ban request](ban-requests.md) shows it.

## Asking for a ban with a clip

With the **Ban requests** module on, a signed-in player has the **Ask for a ban** button on the page of a clip. Choose who, among the players in the clip, and write the reason: whoever reads the request watches the clip there.

- The clip has to show the player, and to be yours or shown to everyone.
- Once the request goes to a vote, everyone watches the clip in it, even one that only you could see. It does not enter the public list of clips.
- While the request is open, the author does not change or delete the clip. When someone else asked with your clip, this starts when the vote opens.
- When the clip is deleted or removed, the request stays, without it.

## For administrators

**Administration > Clips** (`/admin/clips`) has two tabs.

**Clips** lists every clip, also the ones only their authors see. Open a row with the eye button to see the details, open the clip or remove it. The reason of a removal is optional, and the player sees it in the notification.

![The clips in the administration area](../images/en/admin-clips.webp)

**Settings**:

| Setting | Default | What it does |
|---|---|---|
| Seconds before the command | 45 | How much of what came before the command a new clip keeps. |
| Seconds after the command | 15 | How much of what came after it a new clip keeps. |
| Most seconds before, chosen by the author | 120 | How far back the author can take the start. |
| Most seconds after, chosen by the author | 60 | How far ahead the author can take the end. |
| Who can watch a new clip | Only the author | Whether a new clip waits for its author to show it to everyone. |
| Seconds between two clips of a player | 60 | `0` for no wait. |
| Clips of a player in a match | 10 | `0` for no limit. |
| Spectators can make clips | Yes | Whether the command also answers who only watches. |
| Extra wait for the video, in seconds | 30 | Added to the delay of the broadcast, for the time YouTube takes to make the video available. |

When the clips start too early or too late in the video, **Adjustment of the position, in seconds** corrects all of them at once. It is in **Settings > Broadcasts**, because it also serves the YouTube button of the matches. See [Broadcasts](administration.md#broadcasts).

The game servers need the `l4d2_clip` plugin. See [Connecting a game server](../game-server.md#step-5-load-the-plugins-in-your-match-modes).

## Good to know

- The site stores no video. A clip is a stretch of a broadcast that is on YouTube: when the broadcast is removed there, the page says so and keeps the rest of the moment.
- In the first moments of a broadcast, while YouTube does not play it yet, the command still answers that the match is not live.
- Only the author chooses to show a clip, so a clip never shows a player's name in the public list by itself, unless the administration chose to show new clips to everyone at once.
- Turning the module off hides the pages and the command answers that the clips are not available. It deletes nothing.
- The clips are part of the [backup](backups-and-updates.md).
