# Championships

🌐 **English** | [Português](championships.pt.md) | [Español](championships.es.md)

The Championships module organizes championships played on the game servers of the community: the participants, the teams and how they are formed, the stages (round robin, with groups, and knockout), the campaigns of each game, the dates, the results and the statistics. It is off by default; turn it on in [Administration > Modules](administration.md#modules).

[Back to the manual](README.md)

## Contents

- [For players](#for-players)
  - [The championships page](#the-championships-page)
  - [The page of a championship](#the-page-of-a-championship)
  - [Asking to join](#asking-to-join)
  - [The page of a series](#the-page-of-a-series)
  - [The captain area](#the-captain-area)
- [For administrators](#for-administrators)
  - [Creating a championship](#creating-a-championship)
  - [Settings](#settings)
  - [Rules](#rules)
  - [Broadcasts](#broadcasts)
  - [Server](#server)
  - [Participants](#participants)
  - [Teams](#teams)
  - [Draft](#draft)
  - [Stages](#stages)
  - [Games and results](#games-and-results)
  - [History](#history)
- [How the rules work](#how-the-rules-work)

## For players

### The championships page

![The championships page](../images/en/championships.webp)

**Championships** in the menu shows each championship as a card with its banner, its logo, its status, its teams, its players and its start date: the ones in progress at the top, in larger cards, and the history of the finished and cancelled ones below, with the champion of each. A championship in progress also shows its current stage with how many series were played and its next game with the flags and the date. A championship without a banner gets a short colored strip instead of a tall picture. A championship without a banner gets a colored background, and one without a logo shows its initials. A championship in draft is not listed: only the administrators see it.

When only one championship is in progress (open for participants, forming its teams or being played), **Championships** in the menu opens that championship at once, and **All championships** at the top of its pages, on the right, comes back to this list. With two or more in progress it opens a list of them with **All championships** below, and with none it opens this page.

### The page of a championship

![The page of a championship](../images/en/championship.webp)

Each championship has its own address, such as `/championships/cup-2027`. Every page of the championship starts with its banner, its logo, its name, its status and its dates, followed by its tabs. On a phone the inner tabs show a shorter header, without the path, and the tabs stay in one line that scrolls sideways and sticks to the top of the screen. The banner of the next game is not shown on any page of its own championship.

The first tab, **Overview**, is the page of the championship itself. It opens with the **next game**, made to be seen first on a phone: the teams with their flags, the stage, the round and the best of, the date with a countdown (or **Being played now** and the score while it is played), and one card per game with the picture of its campaign, who chose it (**Pick of Team A**, **Drawn by the site**, the decider **Drawn after both picks** and then **Drawn by the site, played only if needed**, or **To be defined**), the game being played or up next, the winner of each game played, and the campaigns vetoed. **Teams and players** opens the window of the series, **Series page** and **Add to calendar** are next to it, and under them **Broadcast** has one button for each channel where the games are streamed, when the administration added any. From a few minutes before the game until it ends (see [Broadcasts](#broadcasts)), the channels move up into a strip with **Starts soon**, or **Live now** once the game starts, and **Watch it on:** with a red button for each channel. Then come the other scheduled games and the latest results (**All games** opens the Games tab), and the rest of the page, read from top to bottom:

1. **About**: the description and a short list of facts that the header does not show: the dates (when set), the places (when there is a limit), the size of each game, such as 4 vs 4, the team formation, the game mode, the suggested time and the Anti-Cheat.
2. **Registration**, when the championship takes requests to join: see [Asking to join](#asking-to-join).
3. **Where to watch**: one button for each broadcast, with its title, the icon of YouTube, Twitch, Kick or TikTok (a camera for any other site) and the address, in the order chosen by the administration, and a button to the videos when there is a link.
4. **Teams**: each team as a card with its flag beside its players, two per row on a computer. The captain has a filled star and the vice-captain an outlined one, with their names when the mouse is over them and a legend under the teams. An eliminated team goes to the end, with its flag in gray and an **Eliminated** tag next to its name. **Rosters** opens the Teams tab.
5. **Highlights**: once a game is linked to a match of the server, a card for each category with the leader of the championship (photo, name, team and number) and the second and third places under it: MVP SI, MVP CI, SI damage, SI killed, commons, skeets, levels, crowns, tank damage, damage as infected, damage as Tank, Hunter pounce damage and tank wipes. A category nobody scored in is left out, and **See all the statistics** opens the Statistics tab.
6. **Participants**: the photo and the name of each player of the championship, each one linked to the page of the player, while some player has no team yet.
7. **Format**: each stage in order, with its groups, best of and campaign rule, whether it is finished, in progress, up next or later, and a timeline of its rounds: green when finished, orange while being played and gray later, each with how many series were played and its deadline.
8. **Podium**: the champion, the runner-up and the third place, when the championship is finished.
9. **Gallery**: the photos and art of the championship; a click opens each one in full size.

Once a knockout stage is built, the **Bracket** comes right after the games, before About: each round side by side (one under the other on a phone), each series with its teams, the score once it starts and its date, **Date to be agreed** with the deadline, **Bye** or **Waiting for the teams**, and a slot not known yet tells where its team comes from, such as **Winner of Team C vs Team B**. A click on a series opens a window with the round and the date, both flags with the score of the series, the same cards of the games and, below, the players of both teams side by side, with **Series page** and **Add to calendar**. Below come Where to watch and Teams, and About moves down, after the teams.

#### The banner of the next game

A few days before a scheduled series (3 by default, see [Settings](#settings)), every page of the site shows a banner at the top, to everyone signed in or not: **Team A vs Team B** with their flags, **Today**, **Tomorrow** or **In 2 days**, the date and the championship. Only the nearest game of all the championships appears, never more than one, and it stays until 3 hours after the time of the game. **See the game** opens the page of the championship with the window of that series already open; the same happens with any link to the page that ends in `?series=<number>`. The banner does not appear on the page of that championship, and each visitor can close it with the ×: it comes back 12 hours later.

When the championship has [broadcasts](#broadcasts), the banner stands out from a few minutes before the game (30 by default) until it ends: it turns orange with **Starts soon** and then red with **Live now**, and shows **Watch it on:** with a button for each channel, so anyone on any page of the site can open the stream with one click. A visitor who closed the banner before sees it again when it starts to stand out.

A section without anything to show is left out. The other tabs go deeper:

| Tab | What it shows |
|---|---|
| Rules | **How it works**, written by the site from the settings: the size of each game, the team formation, the Anti-Cheat, whether the games are played with the finale (**Every map of the campaign is played, the finale included.** or **The games are played without the finale: a campaign of five maps or more ends on the map before the finale, such as the fourth map of Dark Carnival, and a campaign of four maps or fewer, such as Dead Center, is played whole.**) and, for each stage, its type, best of, groups, vetoes, campaign rule, third place series and points. Below come the rules written by the administration, in the language of the page when there is a translation. |
| Teams | Each team with its flag, captain and vice-captain (the stars) and players, with the hours of Left 4 Dead 2 of each one; **—** means the hours are private on Steam. The cards of a row keep the same height, even with a long team name. An eliminated team comes last, with its flag in gray and the **Eliminated** tag. |
| Draft | The order of the captains and every pick, when the teams were formed by a draft, a roulette or pots. During a snake or linear draft it is live: a red **Happening live** mark, the team choosing now and the next one with their captains, the next picks, each team with its players and open places, the players still free and the picks so far, all updated by themselves as each captain chooses, with no need to reload. |
| Standings | The table of each round robin stage and group, with the teams that move on to the next stage marked in green. |
| Bracket | The bracket of each knockout stage, round by round, with the third place series when there is one, in the same cards as the overview (one under the other on a phone). The winner of a finished series is in bold and the loser is faded; a team knocked out there also has its name struck through, while the loser of a semifinal that still plays for the third place is only faded. A click on a series opens its window with the teams, the players, the date and the campaigns. |
| Games | Every series by stage and round, with its date, its deadline and its result, in the same cards; a click opens the window of the series. |
| Statistics | For each team the series won (W), drawn (D, only when there are draws) and lost (L), the games won and lost and the balance of points, all visible on a phone, plus the points scored and conceded on a computer, and the numbers of each player in the games linked to matches of the server. **As survivors** shows MVPs, SI damage, SI killed, commons, skeets, levels, crowns, tank damage and deaths; **As infected** shows damage as infected, damage as Tank, Hunter pounce damage and tank wipes. **Total** or **Per game** (the total divided by the games played), and a click on a column sorts by it (a second click reverses the order); on a phone the sorted column stays visible and **Details** lists every number. **Statistic** picks any other number of the [Players](players.md) page, such as wins, win rate, rage quits, incaps, rock hits taken, melee skeets or friendly fire, as a ranking of the championship with the total and the average per game. |

A tab only appears when it has something to show.

![The teams of a championship](../images/en/championship-teams.webp)

![The standings of a round robin stage](../images/en/championship-standings.webp)

![The bracket of a knockout stage](../images/en/championship-bracket.webp)

### Asking to join

![A championship that takes requests to join](../images/en/championship-join.webp)

When the administration lets the players ask to join, the page of the championship has a **Registration** section, and the top of the page a button **Ask to join**, while the status is Participants and there are places left. Sign in with Steam, write a message to the administration if you want (such as your experience or when you can play) and press **Ask to join**. The section then says that your request is waiting; **Cancel the request** withdraws it, and you can ask again later.

The administration approves or refuses each request. Once it is approved you are a participant and the section says so; a refused request is shown as refused, and you cannot ask again in that championship. The section also shows how many places are left, and when there are none it says so.

### The page of a series

![The page of a series, with its date and its games](../images/en/championship-series.webp)

A series is the meeting of two teams: one game (best of 1) or more (best of 3, best of 5). Its page shows the score in games, the status, the date with the buttons **Add to Google Calendar** and **Download .ics**, the deadline, the vetoes and each game with its campaign, who chose it, the score and the link to the match of the server. When the administration added videos or demos of a game, its card gets a button for each one, with the icon of YouTube, Twitch or Kick, or **Demo** to download the demo; they open in a new tab and also show in the window of the series opened from the Games tab. From a few minutes before the game until it ends, a strip at the top shows **Starts soon** or **Live now** with a button for each [broadcast](#broadcasts) of the championship, and the event added to a calendar lists the broadcasts.

A game decided by a penalty shows the points taken off. In a knockout, a game that is not needed any more, such as the third game after a 2–0, appears as **Not needed**. A game being played on the server appears as **In progress**, with the score of the maps played so far. Next to the best of, the page says whether the series is played **With the finale** or **Without the finale**: without it, a campaign of five maps or more ends on the map before the finale, such as the fourth map of Dark Carnival, and a campaign of four maps or fewer, such as Dead Center, is played whole.

Around the date of the series, the game server where it is played follows the rules of the championship (see [How the rules work](#how-the-rules-work)). The live page of that server says **Championship game in progress: the site chat is closed on this server.**, with a link to the championship, when the championship closes the site chat, and only the players of both teams and the staff of the championship may join the server when the championship keeps it for them.

### The captain area

![The captain area, with what the team has to do](../images/en/championship-captain.webp)

The pages of a championship only show information. What a captain or a vice-captain does for the team is in a separate page, the **captain area**, at `/championships/<address>/captain`. Sign in with Steam: when you lead a team of a championship that is not a draft nor over, a tower icon appears next to your photo at the top of every page, with a red number when your team has something to do, and the pages of the championship show **Open the captain area**.

The first tab, **Tasks**, is the task list of your team, with a number when something is waiting for you. It starts by saying whether your team has something to do, then shows one block for the team and one block for each series still open, each with a progress bar and how many steps are done. Every step, in the order it happens (choosing the players in a draft, the name, tag and flag, the vice-captain, the date of the series, the veto of each team, the campaign of each game, the decider and playing the series), shows one of these marks:

- **Done**, with a green check and what was decided, such as the vetoed campaign or the confirmed date.
- **Your turn**, in orange, with what to do and a button on the step itself, such as **Click here to veto a campaign** or **Click here to answer**, which opens the same window as the other tabs.
- **Their turn**: **Now the one who needs to do this is the team X**, with the photo and the name of its captain and its vice-captain (**player A or player B**), and a reminder to ask them to do their part, so the turn comes back to your team.
- **With the administration**, when the step waits for the administrators, such as a name sent for approval; **Later**, when it depends on an earlier step, such as choosing a campaign before both vetoes; **Optional**, such as the flag or the vice-captain; and **Coming up**, for what nobody needs to do yet.

While your team has something to do, the other pages of the site show a banner at the top with the number of tasks and the next one, and **See the task list** opens this tab. Each captain or vice-captain can close it with the ×, and it comes back when something new is waiting. The other tabs are:

| Tab | What you do there |
|---|---|
| Team | **Change name, tag or flag** sends a new name, tag or flag (a square image, ideally 1024 × 1024 pixels, PNG, JPG, WEBP or GIF up to 2 MB) for approval. Until the administration approves it, the page says it is waiting and the other players keep seeing the current ones; **Withdraw the change** takes it back. When the administration refuses it, the reason appears here. **Remove the flag** takes the flag off at once. The table lists the players of the team, and the captain makes one of them the vice-captain or removes the vice-captain. |
| Draft | In a snake or linear draft, the order of the captains, the picks made and the players without a team. When it is the turn of your team, **Choose** puts the player in your team and the next team chooses. There is no time limit: each captain chooses when they can, on the same day or the next. The tab updates by itself when another captain chooses, so it can stay open; when the turn of your team comes while the tab is in the background, its title blinks **Your turn!**. |
| Series | Each series of your team, with its date and status. **Dates** lists the proposals of both teams: propose a date (your proposal is already accepted by your team), and accept or refuse the ones of the other team. When both teams accept the same date, the series is scheduled. A confirmed date cannot be deleted by the teams. Each team can have at most 5 dates waiting for an answer, and a date that has passed can only be refused. **Veto** (when the stage has vetoes) vetoes one campaign before the first game: it is not chosen nor drawn in the series, and cannot be changed. **Campaigns** (when the teams choose them) chooses the campaign of the games of your turn: the best seed the first game, the other team the second, and so on; the site draws the decider as soon as both teams choose theirs, and it is played only if the series needs it. When the championship has [deadlines for the captains](#how-the-rules-work), the Tasks tab, the Series tab and the windows of the veto and of the campaigns say until when your team can veto and choose; after that the site draws what is missing and the campaigns can no longer be changed. |

![The Team tab of the captain area](../images/en/championship-captain-team.webp)

The vice-captain can do everything the captain does, except choosing the vice-captain. Times are in the time zone of the site, shown on the Series tab. The results always come from the matches of the server: the captains do not type nor change scores.

## For administrators

**Administration > Championships** lists every championship, including the drafts, in a table with its status, teams, participants and champion. **Add** opens a window to create one; **Edit** opens the page of the championship and **Delete** deletes it with its teams, stages, games and history (the matches of the server are not touched).

![The championships in the administration area](../images/en/admin-championships.webp)

The page of a championship shows its numbers at the top (participants, teams, stages built and series finished) and its tabs in five groups. A group with more than one tab shows them in a second row, under the groups:

| Group | Tabs |
|---|---|
| **General** | Championship, Format and Images (the [settings](#settings)), and [Rules](#rules) |
| **Registration** | [Participants](#participants), [Teams](#teams) and [Draft](#draft) (when the team formation is not manual) |
| **Competition** | [Stages](#stages) and [Games](#games-and-results) |
| **Game day** | [Server, Anti-Cheat and Staff](#server), and [Broadcasts](#broadcasts) |
| **History** | The [history](#history) of the changes |

Each tab starts with what it is for and the buttons of its actions; every change is made in a window, and the address keeps the tab, so a page reloaded after saving opens on the same tab. The tabs never break into a second line: when a row does not fit, such as on a phone, the last ones go to a **More** menu at its end, which shows the name of the open tab when it is one of them. The other pages of the administration with tabs do the same.

### Creating a championship

In the **Add** window, type the name and choose the format. The format only creates the first stages; everything can be changed on the Stages tab until each stage is built.

| Format | Stages |
|---|---|
| Round robin | A league where every team plays every other team once, in best of 1, with one campaign drawn for each round. |
| Round robin + knockout | A league, and the four best play a knockout in best of 3, the teams choosing the campaigns. |
| Knockout | Only a knockout in best of 3, with the bracket drawn. |
| Groups + knockout | Two groups, and the two best of each group play a knockout in best of 3. |

A new championship is a draft, seen only by the administrators, and its page opens on the Championship tab of the General group.

### Settings

![The settings of a championship](../images/en/admin-championship-settings.webp)

The settings are split in three tabs of the General group, all in one form: the **Save** button at the bottom of any of them saves the three and comes back to the same tab.

On the **Championship** tab:

- **Championship**: name, address, short description, start and end dates, game mode (such as ZoneMod v2.9.1b) and the link of the videos. The live channels are on the [Broadcasts](#broadcasts) tab.
- **Status**: Draft, Participants, Team formation, In progress, Finished or Cancelled, with the reason of the cancellation. Building the first stage puts the championship in progress. Mark it as finished after the final: the history then shows the champion.

On the **Format** tab:

- **Teams and players**: players per game, players per team (the most players a team can have, counting the substitutes), places (the most participants), the team formation (manual, roulette, pots, snake draft or linear draft) whether the teams can have substitutes and whether **players can ask to join** (see [Requests to join](#participants)).
- **Games**: the **suggested day** and the **suggested time**, only a suggestion, shown on the page of the championship and filled in when a captain proposes a date (the captains can choose another day and time), and **The games are played with the finale**, on by default. Without the finale, a game of a campaign of five maps or more ends when the statistics of the map before the finale arrive, such as four maps of Dark Carnival, and a campaign of four maps or fewer, such as Dead Center, is played whole, the finale included. Each series follows this setting unless another choice is made in its window on the Games tab, such as a final played with the finale.
- **Banner of the next game (days before)**: how many days before a scheduled series the [banner of the next game](#the-banner-of-the-next-game) appears at the top of every page, 3 by default, at most 30. Only the nearest game of all the championships appears. 0 turns it off for this championship.
- **Highlight the broadcasts (minutes before)**: how many minutes before the date of a series its [broadcasts](#broadcasts) stand out on the banner of the site, the next game and the page of the series, 30 by default, at most 720. They stay highlighted while a game of the series is in progress, or until 3 hours after the date. 0 highlights them only from the time of the game.
- **Deadlines of the captains**: on by default. The captains have until **Vetoes until (hours before)**, 72 by default, and **Campaigns until (hours before)**, 24 by default, before the date of each series to veto and to choose their campaigns, at most 336 hours; the vetoes never close after the campaigns, so the teams still have time to choose after a drawn veto. After each limit the site draws what is still missing. The limits only start once the date of the series is set. A date set closer than a limit leaves no time: the site draws what is still missing within a minute. The window of the dates in the captain area says so and warns again before a captain accepts such a date, and the date of the series in the administration carries the same note: the captains can veto and choose before agreeing on a date. See [How the rules work](#how-the-rules-work).
- **Campaigns**: the campaigns that can be chosen, vetoed or drawn in this championship, by the captains or by the administration. **Only the original ones** selects the campaigns that come with the game. Select none to allow all of them. The minimum of maps of each stage still applies, and a campaign already chosen for a game stays.
- **Results**: whether the matches of the server are linked to the games by themselves, the **hours of tolerance** (how many hours before or after the date of the series the match can start, 6 by default) and **End after (minutes)** (how long a game in progress waits for new statistics before it ends, 60 by default). See [Games and results](#games-and-results).

On the **Images** tab:

- **Images**: the **banner**, a wide image such as 1920 × 600 shown at the top of every page of the championship and on its card; the **logo**, a square image such as 512 × 512; and the **gallery**, up to 12 photos and art shown at the end of the page. Each one is a PNG, JPG, WEBP or GIF file of up to 2 MB. Choose a file only to change it: saving without a file keeps the current image. **Remove the banner**, **Remove the logo** and **Remove** under each image of the gallery delete it when you save. A file that is not one of these images, a file over the limit or more than 12 images in the gallery is refused, and then nothing of the form is saved. The files are kept in the data folder of the hub, in `branding/championships`, so they go with the backups, and each change is written in the history.

### Rules

The rules in English, Portuguese and Spanish, one under the other, saved with the **Save** button at the bottom of the tab. They are written in Markdown: `#` titles, `-` lists, `**bold**`, `*italic*` and `[links](https://...)`. The page shows the text of the language of the visitor, or the English one.

### Broadcasts

The channels where the games are streamed live, such as the official channel on Twitch and a commentary in Portuguese on YouTube, up to 10. **Add** opens a window with the **Title**, the name shown on the button, and the **Link**, the address of the channel (it must start with http:// or https://). Links of YouTube, Twitch, Kick and TikTok show the icon of the platform; any other site shows a camera. On each row, the arrows change the order, **Edit** changes the title or the link and **Delete** removes the broadcast, each after a confirmation; every change shows on the pages at once and is written in the history.

The broadcasts are listed under **Where to watch** on the page of the championship and under the next game, in this order. A championship with only one broadcast also shows it in the header of the inner tabs; with more, the header shows how many there are and leads to Where to watch. From the minutes set in **Highlight the broadcasts** on the Format tab before each game until it ends, they stand out on the [banner of the next game](#the-banner-of-the-next-game), on the next game of the page and on the page of the series. The public API gives them in `broadcasts`, and `streamUrl` keeps the first one for older clients.

### Server

Around the date of each series, the game server of that series follows the rules of the championship (see [How the rules work](#how-the-rules-work)); the other servers keep their usual rules. The Game day group has a tab for each part: Server, Anti-Cheat, Staff and [Broadcasts](#broadcasts).

The **Server** tab is one form, saved with the **Save** button at the bottom:

- **Server of the games**:
  - **Server**: the game server where the series are played. Each series can have another one, chosen in its window on the Games tab. With **Find it by itself**, the site finds it: the first server where at least half of the players of each team are connected during the period (see [Games and results](#games-and-results)).
  - **Starts (minutes before)** the date of the series (30 by default, at most 720) and **Ends (hours after)** it (3 by default, at most 24), or when the series ends. A game still in progress keeps the rules until it ends.
- **During the games**:
  - **Close the site chat of the server**, on by default: the visitors of the live page of the server of the game cannot send messages to the game. The administrators of the site still can.
  - **Only the participants can join the server**, off by default: whoever is not a player of the two teams of the series nor in the staff, on the Staff tab, is kicked from the server. It needs the `l4d2_championship_access` plugin on the game server (see [the plugins guide](../../plugins/README.md#the-plugins)).
- **Names on the servers**: with **Put the tag of the team in front of the forced names**, the players of both teams of a series who are on the list of [forced names](moderation.md#forced-names) play on the game servers as `TAG | Name`, with the approved tag of the team. It starts **Starts (minutes before)** the date of the series (30 by default, at most 720) and ends **Ends (hours after)** it (3 by default, at most 24); a game still in progress keeps the tag until it ends. The servers read the names at the start of each round, so the name changes on the next round. The site keeps showing the forced name without the tag, and a player without a forced name keeps their own name: add a forced name for a player who should show the tag.

The **Anti-Cheat** tab has **The Anti-Cheat is mandatory for everyone**, saved with its own **Save** button: on the server of the game, everyone must use the Anti-Cheat, except the players exempt below, whatever the [Anti-Cheat settings](anti-cheat.md#who-must-use-the-anti-cheat) of the site say. It is also shown on the page of the championship, on the page of each series and to the captains. Under it, the **Players exempt from the Anti-Cheat**: the players who may play the games of the championship without the Anti-Cheat while it is mandatory; while it is off, the list is not used. **Add** opens a window with the **Player** (a Steam ID, a profile link or the player search window). The list, 20 per page, shows each player with the date they were added, and **Remove** takes the player out after a confirmation: the player must use the Anti-Cheat in the next games. The list has at most 100 players.

The **Staff** tab lists who are not players and may stay on the server of the game during the games: the administration, whoever streams the game, the referees. With **Only the participants can join the server** on, only the players of both teams and these people can join it. The administrators of the site are not let in by themselves: add them here too. **Add** opens a window with the **Person** (a Steam ID, a profile link or the player search window) and the **Role**: Administration, Broadcast, Referee or Other. The list, 20 per page, shows each person with the role; **Edit** changes the role and **Remove** takes the person out, each after a confirmation. The staff has at most 50 people.

Every change of these tabs is written in the history.

### Participants

![The participants, with the requests to join](../images/en/admin-championship-requests.webp)

The administration adds the participants, or approves the requests of the players. With **Players can ask to join** on in the Format tab, the panel **Requests to join** at the top of the Participants tab lists each request waiting for an answer, with the player, the message, the date and a badge with how many are waiting. **Approve** makes the player a participant, unless the championship is full, and **Refuse** answers no; a refused request stays in the list, so it can still be approved later. Each request, approval and refusal is written in the history.

**Add** opens a window where you paste Steam IDs, one per line, or **Choose from the list** in the player search window. The table, 20 players per page, shows the hours of Left 4 Dead 2 of each player, the team and the pot; **Edit** changes the pot, used by the pots draw, and **Remove** takes the player out of the championship and of the team.

### Teams

![The teams of a championship](../images/en/admin-championship-teams.webp)

**Add** creates one team, and **Add several** creates Team A, Team B, Team C and so on. The table shows the seed (1 is the best; it orders the teams when a stage is built by seeds), the captain, the vice-captain and the players of each team. On each row:

- **Edit**: name, tag, seed, captain, vice-captain and flag. A captain or vice-captain without a team joins this team, which is how the captains of a draft are chosen. A name, tag or flag changed here is shown at once. **Eliminated** shows the team as out of the championship on its page (the tag also appears in this table). In a knockout the site marks it by itself: when a series ends, its loser is marked unless the series leads it to another one (the third place series), and the final and the third place series mark nobody, since the podium tells their places. Changing the result of the series marks it again, and resetting the stage clears it; anything else, such as a team disqualified in a round robin stage, is marked here.
- **Review**, when the captain sent a new name, tag or flag: the window shows what the team has now next to what was proposed. **Approve** puts it on every page; **Refuse**, with an optional reason, discards it and shows the reason to the captain. Approve only names and images that are not offensive nor sensitive: nothing sent by a captain appears before it is approved, and the image waiting for approval is seen only by the administrators and the leaders of the team.
- **Players**: the players of the team, with **Remove**, and **Add a player** with a Steam ID or the player search window.
- **Delete**, while the team is in no stage.

The tab warns when teams are waiting for approval. A player can only be in one team, and a team cannot have more players than the limit.

### Draft

![The draft, with the team on the clock](../images/en/admin-championship-draft.webp)

The buttons at the top follow the method chosen in the settings, and **Undo the last pick** and **Reset the draft** take the picks back. Every pick appears on the public Draft page at once. From the draw of the order until the last place is filled, every page of the site shows a banner, to everyone signed in or not, saying the teams are being formed and inviting to **Follow live** on the Draft page; each visitor can close it with the ×.

| Method | How it works |
|---|---|
| Manual | No Draft tab: the administration puts each player in a team on the Teams tab. |
| Roulette | **Spin the roulette** draws a team among the ones with fewest players and a player without a team. |
| Pots | Set the pot of each participant on the Participants tab. **Draw the pots** gives each team one player of each pot; the player of the first pot becomes the captain of a team without one. |
| Snake draft | Give each team a captain on the Teams tab and **Draw the order of the captains**. Each captain then chooses in the [captain area](#the-captain-area) when it is the turn of the team, with no time limit. The team on the clock is highlighted here, and **Pick** chooses for it, for example when a captain asks in the chat. The order goes A, B, C, D and then D, C, B, A. |
| Linear draft | The same, always in the order A, B, C, D. |

### Stages

![The stages of a championship](../images/en/admin-championship-stages.webp)

The stages are played in order. **Add** adds one at the end, with a name and a type. The table shows the format, the campaign rule and whether each stage is built, and its rows have:

- **Edit**: the window with every field of the stage, below.
- **Build**: a window with the teams that enter, in their order, and the button that creates the groups and rounds, or the bracket. The first stage takes every team; the next ones take the teams that move on from the previous stage, which must be built and finished.
- **Penalties** (built round robin stages): points taken off the standings, with a reason.
- **Reset** (built stages): deletes the series and results of the stage to start again, as long as the next stage was not built.
- **Delete** (stages not built).

| Field | Meaning |
|---|---|
| Type | Round robin or knockout. A knockout stage must be the last one. |
| Order of the teams | By the seeds of the teams, by draw, or by the standings of the previous stage. |
| Best of | The number of games of each series. A knockout has its own **Final best of**. |
| Groups and Legs | Round robin: how many groups, and whether every team plays every other once or twice. |
| Move on per group | How many teams of each group enter the next stage. 0 for all. Only when there is a next stage. |
| Win, Draw, Loss | The points of a series in the standings. |
| Tiebreakers | Up to three, in order: point difference, points scored, head-to-head, wins. |
| Third place series | Knockout: the losers of the semifinals play for the third place. |
| Campaigns | One campaign drawn for each round, each team chooses one with the decider drawn as soon as both teams choose, or the administration chooses. |
| Minimum maps | Only campaigns with at least this many maps can be chosen or drawn. |
| Vetoes and once per team | Each team vetoes one campaign per series, and a team chooses each campaign only once in the championship. |

In a knockout with a number of teams that is not a power of two, the best seeds get a bye to the next round. With six teams, for example, the first and the second wait in the semifinals, the third plays the sixth and the fourth plays the fifth. After a stage is built, its type, games, groups and campaign rule cannot change; the points, tiebreakers, minimum maps, vetoes and the once-per-team rule still can.

### Games and results

![The games of a championship](../images/en/admin-championship-games.webp)

The Games tab lists every series of the built stages, 20 per page, and can be filtered by stage. At the top:

- **Deadlines**: the date by which every series of a round should be played, shown on the pages of the games. Leave it empty to remove it.
- **Campaigns**: draw again, or clear, the campaigns of the games not played yet of a stage.

Each series shows its round, the teams, the result, the date and one numbered button per game: green when played, faded when not needed. A game button opens the game window:

- **Campaign**, chosen by the administration at any time among the campaigns of the championship. In a stage where the teams choose, a choice of the administration counts as the choice of the team of that turn.
- **Result**: not played yet; **Match of the server**, among the matches of the last 60 days with players of both teams, the newest first, which gives the score and finds which side each team played on (a match can only be linked to one game, and the statistics of the championship come from the linked matches); or **Type the result**, for a game that has no match on the server.
- **Penalties** of each team and notes: points taken off the score of a team in the game. They can change the winner.

**Edit** on a series opens its window: the date, the deadline, the notes, the vetoes of each team (when the stage has vetoes), the walkover (the team that wins without playing; the games not played are cancelled) and the date proposals of the teams, which can be deleted. The same window has:

- **Server**: **Follow the championship**, which uses the server chosen on the [Server](#server) tab, shown in parentheses (or finds it by itself when there is none), or a game server for this series only.
- **Finale**: **Follow the championship**, **With the finale** or **Without the finale**, such as a final played with the finale while the other series are played without it. A change ends at once a game in progress that already has enough maps.

**See** opens the public page of the series.

**Links** opens the **Links of the games** window of the series, with the videos and the demos of each game: up to 5 per game, each with its **Type** (YouTube, Twitch, Kick or Demo) and its address. **Add a link** adds a line to the game and the bin removes it; everything is saved at once, after a confirmation, and written to the history. A YouTube link must be on youtube.com or youtu.be, a Twitch link on twitch.tv and a Kick link on kick.com; a demo takes any address that starts with http:// or https://, such as a file on Google Drive. A line without an address is left out. The button shows how many links the series has, and the links appear on the card of each game on the public pages and in `links` in the public API.

**The server found by itself.** When neither the championship nor the series has a server, the site looks, while the rules of a series apply, for the first server where at least half of the players of each team in a game are connected, such as 2 of each team in a 4 vs 4. It knows who is connected from the live data of `l4d2_gameinfo_sync`. The site then saves that server on the series, where the window shows **Found by itself:** with its name, writes it in the history and tells the administrators that the series is being played on that server, which is now reserved for it. Choosing a server in the window replaces it.

**Matches linked by themselves.** The games are played on the servers of the community, so the statistics files arrive by themselves. When the option is on in the settings, each match that arrives is linked to the game that has:

- the same campaign as the match;
- at least half of the players of each team in the match, on opposite sides;
- a series with a date, and the match started within the hours of tolerance before or after it (a game can start late or early).

While the match is played the game is **In progress**: its button is yellow, the public pages show the score of the maps played, and the standings and the bracket do not change, so no team moves on before the game ends. The game ends, and the winner moves on, when:

- every map of the campaign is played, or, when the series is played without the finale, every map before the finale of a campaign of five maps or more (a campaign of four maps or fewer is played whole);
- no statistics of the match arrive for the minutes set in the settings, for a game that ends early, such as on the third map;
- or an administrator clicks **End the game** in the window of the game.

A statistics file of the match that arrives later still updates the score. To undo a wrong link, choose **Not played yet** in the window of the game: that match is not linked to that game again. The administration can always link a match by hand or type a result.

The winner of a knockout series moves on to the next series by itself. A result that would change a winner who already started the next series is refused: clear the results of the next series first.

### History

Every change of the championship, with who made it and when, 20 per page.

## How the rules work

- **A series** ends when a team wins most of its games, such as two of three. In a round robin it also ends after all its games, and an equal number of wins is a draw.
- **A game** is won by the team with more points after its penalty. In a round robin a tie is a draw. In a knockout a tied game counts for nobody, and a new game is added to the series with a drawn campaign.
- **The standings** give the points of a win, a draw and a loss, minus the penalty points. The point difference is the points scored minus the points conceded minus the penalties of the games. When the points are equal, the tiebreakers are used in order, and then the seed.
- **The draws of campaigns** avoid the campaigns already chosen in the series and the vetoes, and only use the campaigns of the championship with the minimum number of maps.
- **The deadlines of the captains**, when on, close the vetoes and the choice of the campaigns the hours set on the Format tab before the date of the series. Within a minute after each limit, the site draws what is still missing among the campaigns the team could still veto or choose, so a drawn veto is never the veto of the other team and a drawn campaign is never one already in the series. A drawn veto shows **drawn by the site**, a drawn campaign **Drawn by the site: Team A did not choose in time**, the captains of both teams get a notification and the history keeps each draw. After the time of the campaigns, the teams can no longer change them. The deciding game is drawn as soon as both campaigns are set, as before. A series without a date, or a championship whose captains are paused, gets nothing drawn; the administration can still change any veto or campaign in the window of the series.
- **The games of a championship** are normal matches of the server: they count for the ranking like any other. The page of the match shows the championship and links to its series.
- **A game in progress** counts for nobody until it ends: the standings, the bracket and the next series wait for it.
- **A game without the finale** ends when the statistics of the map before the finale arrive, such as the fourth map of Dark Carnival. Only a campaign of five maps or more loses its finale: a campaign of four maps or fewer, such as Dead Center or The Passing, is played whole.
- **The server of the game** follows the rules of the championship from the minutes set on the [Server](#server) tab before the date of each series until the series ends, or until the hours set there after its date; a game still in progress keeps them until it ends. Only a championship in progress counts, and the other servers keep their usual rules. While the rules apply:
  - with **The Anti-Cheat is mandatory for everyone**, the server asks everyone to use the Anti-Cheat, except the players exempt from it on the [Server](#server) tab, and turns its enforcement on even with `anti_cheat_enabled 0` and no vote; `!aac off` by an administrator of the server still turns it off. The server picks up the change within a minute. This needs the Anti-Cheat module and version 1.8.0 or newer of the anti-cheat plugin (see [Connecting a game server](../game-server.md#optional-the-anti-cheat-plugin));
  - with **Close the site chat of the server**, only the administrators of the site can send messages from the live page of that server. The messages already sent and the chat of the game stay on the page. It is not the [pause](pauses.md) of the site chat, which stops every server;
  - with **Only the participants can join the server**, the `l4d2_championship_access` plugin kicks whoever is not a player of the two teams nor in the staff on the [Server](#server) tab, including whoever was already on the server when the rules started, with the message "This server is reserved for the championship game." Bots and SourceTV are left alone, and the [broadcast account](administration.md#the-page-of-a-server) of the server may join too. When the site stops answering during the game, the server stays reserved for up to 10 minutes (version 1.1.1 of the plugin). When the first game of the series has its campaign chosen and no game has started, the plugin also changes the server to the first map of that campaign, once per series, so it waits ready for the teams (version 1.1.0 or newer). A match of other people in progress is ended by that. Meanwhile the `l4d2_shared_queue` plugin (version 1.1.0 or newer) does not arrange the teams, so each team chooses who plays.
