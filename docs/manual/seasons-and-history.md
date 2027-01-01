# Seasons and history

🌐 **English** | [Português](seasons-and-history.pt.md) | [Español](seasons-and-history.es.md)

The ranking is played in seasons. At the start of each season everybody starts again from zero experience. Past seasons are not lost: their ranking, matches and players can still be browsed, as can whole years and all time.

[Back to the manual](README.md)

## Contents

- [How seasons work](#how-seasons-work)
- [The period selector](#the-period-selector)
- [History](#history)
- [The result of a season](#the-result-of-a-season)
- [Years and all time](#years-and-all-time)
- [Changing the season length](#changing-the-season-length)
- [What happens at the end of a season](#what-happens-at-the-end-of-a-season)

## How seasons work

The administrator chooses the length of a season, in months, from 1 to 24. The default is 2 months.

- The first season starts at the beginning of a year and its blocks follow from there. With 2 months, seasons start in January, March, May, July, September and November. With 3 months, in January, April, July and October.
- Each next season starts exactly where the previous one ended.
- The dates use the time zone of the site, set in [Settings](administration.md#site). A season that ends on 31 December ends at midnight in that time zone.
- Everywhere on the site a season is named by its first and last month, such as **From 01/2026 to 02/2026**, and the period selectors add **(Current season)** to the current one.
- Each statistics file belongs to the season of the date the game server wrote in it. A file from before the first season creates the earlier seasons it needs, so imported old data finds its place.
- A match never crosses two seasons. Maps played across midnight at the turn of a season make two matches.

The ranking page says how many days are left: **Next reset in N day(s)**.

## The period selector

![The period selector, open on the ranking](../images/en/ranking-period.webp)

The ranking, the players list and the player page have this selector. It lists:

- the seasons of the current year, newest first, with the current one marked (an older season still opens from its address, such as a shared link);
- each calendar year;
- all time.

Choosing a period changes every number on the page: positions, wins, MVPs and the matches listed. The choice is carried in the address, so a link to a past season can be shared. The match list has its own filters for the season, the year and the game server; see [Matches](matches.md#the-match-list).

## History

The final ranking of a past season, of a year or of all time is in the [players list](players.md#the-players-list): choose the period (a season of the current year, any year or all time; an older season opens from its address) and keep the **Overview**, which shows the wins, losses, games, MVP awards, tank wipes, win rate and rage quits of each player in the order of the ranking. The players list replaced the old History page; its addresses, such as `/history/all-time` or `/history/2025`, open the players list of the same period.

## The result of a season

Every finished season with ranked matches has a page with its result, at an address that does not change and can be shared: `/seasons/` followed by the year and the month in which it started, such as `/seasons/2026-11`. The ranking page links to it, and shows the same result until the first ranked match of a new season. It has:

- the champion, with the numbers of the season; a number among the three best of the season says so, such as **No. 2 of the season**;
- the second and the third places;
- the highlights: the three best players in SI MVP, CI MVP, damage to the Tank, tank wipes, skeets, damage to SI, damage as infected (Tank damage is not included) and longest win streak. The damages are averages per game, so that whoever played the most does not lead all of them, and only count players with 20 games or more; the administrator changes this number in [Settings > Ranking points](administration.md#ranking-points). A highlight nobody qualifies for is not shown;
- the players from No. 4 to No. 10, and a button to the full ranking.

## Years and all time

The ranking of a year uses every ranked match whose last map was played in that calendar year. All time uses every ranked match ever recorded.

The experience in these rankings is calculated the same way as in a season, over the longer period, and the punishments dated in it are subtracted too. Patents and level changes are not shown.

## Changing the season length

The length is changed in [Settings > Seasons](administration.md#seasons). The change applies from the next season. Seasons that already exist keep their dates.

## What happens at the end of a season

Nothing has to be done by hand. When the clock of the site passes the end of the season:

- the ranking of the new season starts empty, and the first page shows the [result](#the-result-of-a-season) of the season that just ended until the first ranked match is played;
- the punishments of the old season keep counting in its ranking, its year and all time, and the new season starts without them;
- if the [skin shop](skin-shop.md#refunds-at-the-end-of-a-season) refunds skins at the end of a season, every skin bought before the new season is refunded and the stars return to their owners.

Stars, community ratings and gifts are not reset.
