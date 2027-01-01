# Matches

🌐 **English** | [Português](matches.pt.md) | [Español](matches.es.md)

Every match played on your game servers has a page with the teams, the score of each map and the statistics of every player. This page explains the match list, the match details, the statistics of one map, and how the site builds matches from the files the game servers send.

[Back to the manual](README.md)

## Contents

- [The match list](#the-match-list)
- [Match details](#match-details)
- [Map statistics](#map-statistics)
- [Links of a match](#links-of-a-match)
- [Editing the score of a map](#editing-the-score-of-a-map)
- [Replacing a player](#replacing-a-player)
- [Deleting a map or a match](#deleting-a-map-or-a-match)
- [How files become matches](#how-files-become-matches)
- [Competitive and casual matches](#competitive-and-casual-matches)
- [Rebuilding the matches](#rebuilding-the-matches)

## The match list

**Games** in the menu opens **Last matches**, the list of the matches, newest first.

![The match list](../images/en/matches.webp)

Each card shows:

- the campaign, the configuration (such as `ZoneMod v2.9.2b`) and a **Competitive** or **Casual** label;
- the date and time of the match, in the time zone of the site, and how long it lasted;
- which team won and by how many points;
- the two teams with their final score, and each player with their MVP awards and tank wipes: a yellow star for each SI MVP, a blue star for each CI MVP and a Tank for each [tank wipe](ranking.md#tank-wipes). A player who was on the first map and not on the last one comes after the others, with a purple **Rage quit** label;
- a **Details** button;
- a **YouTube** button, when the match was [broadcast](administration.md#broadcasts), which opens the video at the moment the match starts. The page of the match and the matches of a player have it too. A match already going on when the broadcast started opens at the beginning of the video. While the broadcast is still on the air, YouTube opens it at the live moment; the start of the match opens once the broadcast ends;
- a button for each [link of the match](#links-of-a-match) added by the administration.

The filters at the top choose a season, a year or all seasons, and one game server or all of them. Seasons are named by their first and last month, as in the period selectors: **From 01/2026 to 02/2026**. With one game server registered, the server filter has only that server.

## Match details

![The top of the match details: teams, charts and map results](../images/en/match.webp)

The details page has:

- the teams and the result, as in the list;
- **Scoreboard**: a chart of the score of each team after each map;
- **Points earned per map**: a bar chart of the points each team made in each map. A Tank above a bar marks a map where that team got a [tank wipe](ranking.md#tank-wipes); hover the bar to see who did it;
- **Map results**: one row per map with the start, the end, the time it took and the score. Click a map to open its statistics;
- one table per team and side: team A and team B as survivors, then as infected.

![The map results](../images/en/match-map-results.webp)

![Statistics of one team playing as survivors](../images/en/match-team-statistics.webp)

The survivor tables show, for each player, the value and the share of the team (Team %): SI and CI MVP awards, FF LVP awards, deaths, times incapacitated, damage taken from special infected, commons killed, special infected killed, damage dealt to special infected, to the Tank and to the Witch, Tank rocks taken, skeets, melee skeets, levels, crowns and friendly fire. The infected tables show the tank wipes, the damage done to survivors, the damage done as Tank, the spitter damage and the pounce damage. The ⓘ icons explain the less obvious columns.

## Map statistics

![The statistics of one map](../images/en/match-map-statistics.webp)

The page of one map shows the score, the start and end time, and one tab per round half. Each half lists the survivors and the infected with their numbers, the MVP and LVP of the half, a Tank next to the infected player who ended the half with a tank wipe, the times of the round, of pauses and of each Tank, and the players who were connected.

## Links of a match

A match can also have been broadcast or recorded on the channel of someone else, or on a channel the site does not know about. An administrator adds it with the **Links** button at the top of the page of the match, which opens a window with up to 5 links. Each one has:

- the **type**: YouTube, Twitch, Kick or Demo;
- the **address** of the video. A YouTube link must be from youtube.com or youtu.be, a Twitch one from twitch.tv and a Kick one from kick.com; a demo takes any address that starts with http:// or https://. To open the video where the match starts, copy the link with the time: `&t=600s` on YouTube, `?t=0h10m0s` on Twitch;
- the **name of the channel**, optional. It is the text of the button; without it the button says YouTube, Twitch, Kick or Demo.

**Add a link** creates a line, the trash can removes it, and everything is saved at once after a confirmation. The buttons show to everyone under the picture of the campaign, in the list of matches, on the page of the match and in the matches of a player.

The matches broadcast by the site itself get their YouTube button without any link here. A link to that same video takes the place of the button, which serves to correct the second where it opens. The links stay when the match is built again and go away when it is deleted.

## Editing the score of a map

Sometimes a map ends with a wrong score, for example after a crash. An administrator sees an **Edit** link next to each score in **Map results**. It asks for the new score of that team.

After the change, the site rebuilds the matches around that map, so the winner, the experience and the stars follow the new score. The original file is kept with the corrected score.

## Replacing a player

When a substitute comes in for a player, the files have the player who left in the first maps, or in the first half of a map, and the substitute in the rest. The result of a match only counts for who played both the first and the last map, so the player who left gets a rage quit and the substitute gets neither the win nor the loss.

An administrator fixes this on the page of the map. Each survivor and each infected of each round half has a pencil next to the name: click it, choose the new player in the player search window and confirm. That line, with its numbers, goes to the new player, and the site rebuilds the match, so the winner, the rage quits, the experience and the ranking follow the change. The statistics file of the map is saved with the change; to undo it, use the pencil again and choose the previous player.

A replacement is refused when the new player is already in that round half on the same side, or played the map for the other team.

For example, if A was a survivor in the first half of the first map and B played the rest of the match, the pencil next to A in the first half of that map, choosing B, gives B the result of the match and takes the rage quit away from A. B also takes the numbers A made in that half.

## Deleting a map or a match

An administrator can delete what should not count, such as a test match or a map played with bots. The red button at the top of the page does it:

- on the page of a match, **Delete the match** deletes every map of the match;
- on the page of a map, the **Delete** menu has **This map**, which deletes only that map, and **The whole match**.

A window says what is deleted and asks for confirmation. The statistics files of those maps are deleted and the site rebuilds the matches around them, so the ranking, the pages of the players, the experience and the stars no longer count them. When no map of a match is left, the match leaves the list. Deleting a map in the middle of a campaign splits the match in two, because the maps left are no longer in order (see [How files become matches](#how-files-become-matches)).

A match that is the result of a [championship](championships.md) game cannot be deleted: the button is disabled and says which game it is. In the administration of the championship, set that game to **Not played yet** or type its result, then delete the match.

A deletion is all or nothing: one that fails or is cut in the middle deletes nothing. Once done it cannot be undone; only a [backup](backups-and-updates.md#restoring) taken before it brings the files back. A punishment given for a deleted match stays, without the link to the match. Skins already bought stay with the player; their stars go down and never below zero.

## How files become matches

The game server sends one statistics file per map. The site joins them into matches with these rules:

1. Files are kept apart by game server, by season, and by configuration and team size. A match never mixes two servers, two seasons or two configurations. Files of a game server more than 6 hours apart (the setting **Hours without files that split two matches**, in [Settings](administration.md#ranking-points)) also start a new match.
2. Maps of the same campaign played in order make one match. `c2m1_highway` followed by `c2m2_fairgrounds` is one match. If the next file is a map of another campaign, or the same campaign out of order, a new match starts.
3. Which maps belong to which campaign, and in which order, comes from the [campaign list](game-modes-and-campaigns.md#campaigns). Custom campaigns can be added there.
4. A map that ended 0 to 0 is ignored. A map that appears twice in a row is counted once.
5. Maps that are in no campaign of the list are **unknown maps**. By default they are kept: consecutive unknown maps are joined into one match when the round number goes up by one and less than 2 hours passed between them. An administrator can turn this off in [Settings](administration.md#ranking-points); unknown maps are then ignored.

Every file is stored as it arrived, so the matches can be rebuilt at any time with new rules.

## Competitive and casual matches

A match is **Competitive** (ranked) when the first [game mode rule](game-modes-and-campaigns.md#game-modes) that fits its configuration and team size says it counts for the ranking, and the match has at least the minimum number of maps of that rule, not counting the maps shorter than its minimum minutes. Otherwise it is **Casual**.

The default rule counts 4v4 matches of any configuration with at least 2 maps of 3 minutes or more. A single map is never ranked with the default rule.

Casual matches are listed and have their statistics, but they give no experience, no wins or losses and no stars.

## Rebuilding the matches

Changes to the game modes, the campaign list or the option about unknown maps apply to new files. To apply them to the matches already built, use **Reprocess all matches** in [Administration > Overview](administration.md#overview). It rebuilds every match from the stored files.
