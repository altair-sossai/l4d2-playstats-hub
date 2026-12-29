# Ban requests

🌐 **English** | [Português](ban-requests.pt.md) | [Español](ban-requests.es.md)

Players signed in with Steam ask for the ban of a player. The administration reads each request first and refuses it, bans at once or opens a vote of yes or no for everyone.

[Back to the manual](README.md)

## Contents

- [Turning it on](#turning-it-on)
- [Asking for a ban](#asking-for-a-ban)
- [Who sees a request](#who-sees-a-request)
- [Voting](#voting)
- [For administrators](#for-administrators)
- [Settings](#settings)

## Turning it on

Turn on **Ban requests** in **Administration → Modules**. It needs the [Bans](bans.md) module and is off on a new site.

## Asking for a ban

Open the page of the player and choose **Ask for a ban**, or open **More → Bans** and use the same button at the top of the page. A visitor signs in with Steam first and then finds the window open. Choose the player and write the reason: it is mandatory, up to 2000 characters, and the links become clickable.

With the [Clips](clips.md) module on, the window also offers the clips that show the player: yours, and the ones shown to everyone. Choose one, and its video plays on the page of the request. The clip is optional, and you can also start from it: **Ask for a ban**, on the page of a clip, lists who is in it and opens the window with the player and the clip already chosen.

You can ask for a ban when:

- you are signed in and played at least one match with or against that player, in any season;
- there is no open request about that player: only one exists at a time;
- you have fewer open requests than the limit, 2 by default;
- the player is not banned from the game servers;
- no request about that player was refused or rejected in the last days, 30 by default;
- the administration did not block you from asking.

**My requests** lists yours. While a request waits for the administration you can cancel it.

## Who sees a request

| Situation | Who sees it |
|---|---|
| Waiting for review, or cancelled | Only who asked and the administrators. |
| Refused on review | Only who asked and the administrators, with the reason of the refusal. |
| Open for votes, waiting for a decision, banned, or not approved by the vote | Everyone, with the player, who asked, the whole reason, the matches of the two, who decided, the totals, the votes and the answer of the administration. |

## Voting

When a vote opens, everyone gets a notification. The page of the request shows the proposed ban (what it blocks and for how long), and each player answers **Yes, ban** or **No, do not ban**, with no text. The same page faces the votes in favor and against, with the photo and the name of who voted on each side under the totals, and your own photo with a yellow frame. When the request has a clip, its video is on the page, above the votes, and **Open the clip** shows the players, the chat and the events of the moment. The lists have a link to it too. There is one vote per player, and it can be changed until the vote ends.

The player of the request does not vote. A player banned from the game servers, banned from voting on bans, or with fewer matches than the minimum does not vote either.

The vote approves the ban when it has the minimum of votes and the percentage in favor, both written on the page. Your own vote is filled in on the lists, and the button of a vote you have not given yet is green. The lists show, for each vote in progress, the votes in favor and against, how many votes are missing, and **Being approved** or **Being refused**: what would happen if the vote ended now, with the time left and a bar with a mark on the percentage it needs. An approved vote does not ban by itself: the administration applies the ban or refuses it.

## For administrators

**Administration → Ban requests** lists the requests, the ones that wait for you first. Open one and use the **Decide** button:

| Choice | What it does |
|---|---|
| **Open a vote** | Asks how many hours, what the ban blocks, for how long and its reason, and publishes the request. |
| **Ban now** / **Apply the ban** | Bans with what you choose, publishes the request and tells everyone. The ban leads to the request. |
| **Refuse** | Asks why. Who asked reads it. |
| **End the vote now** | Counts the votes given until now. |
| **Open the vote again** | For a vote that ended before its deadline: keeps the votes and goes on until the deadline, even when the votes end with the minimum votes. |
| **Block … from asking for bans** | Opens the ban window with the player and **Ask for the ban of a player** chosen. You can also refuse the pending requests of that player. |

An administrator opens a vote by its photo, and reads its date and the **Related accounts**: voters, the player and who asked that share an IP address. **Annul**, in the same window, takes a vote out of the count and moves it to **Annulled votes**, and **Count again** puts it back.

An administrator does not decide a request about themselves. A request that waits for the administration closes by itself when the player is banned in another way. A vote in progress does not: it goes on until its deadline, whatever the votes, unless an administrator ends it or the votes end with the minimum votes (see [Settings](#settings)).

## Settings

The **Settings** tab of **Administration → Ban requests**:

| Setting | Default |
|---|---|
| Open requests per player | 2 |
| Minimum matches to ask for a ban | 0 (one match with or against the player is always needed) |
| Days before asking again about the same player | 30 |
| Hours of a vote | 72 |
| When a vote ends: at the deadline, or with the minimum votes (checked once a minute), so that only the first votes decide | At the deadline |
| Minimum votes | 10 |
| Votes in favor to approve | 60% |
| Minimum matches to vote | 1 |
| Show who voted and how | On |

A new way to end, minimum of votes or percentage applies to the next votes. Tick **Also change the votes in progress** before saving to apply it to them as well, except to a vote about yourself.

The **Pause** tab [pauses](pauses.md) the requests or the votes. While the votes are paused, the time left of each vote stops.
