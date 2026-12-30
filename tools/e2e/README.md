# Browser tests

Checks the main pages of the site in a headless Chrome or Edge, to find a layout or JavaScript regression. They take too long to run on every push, so for now [Browser tests](../../.github/workflows/browser-tests.yml) runs only when started by hand from the Actions tab: run them there or on your machine before a release that changes the pages. They need Node 22 or later, with no dependencies. They drive the browser with [cdp.js](../screenshots/cdp.js) from the screenshot tool.

## What it does

[run.js](run.js) starts the published site on a new, empty data folder, in the Development environment with the development sign-in (`/dev/sign-in/<SteamID64>`), and fills it the way a real community would:

- completes the setup wizard with the code from `setup-code.txt`, turns on every module and creates a game server;
- uploads 14 statistics files, five matches of 16 fictional players, made from the sample in [tests/L4D2PlayStats.Hub.Tests/Samples](../../tests/L4D2PlayStats.Hub.Tests/Samples) with the token of the server ([statistics.js](statistics.js), players in [fixtures.js](fixtures.js));
- sets the community ranking to 4 votes a day, posts a live match and casts community votes with six players.

Then it runs the checks in [checks.js](checks.js): the home ranking (also at 390 px, with no sideways scroll), the player page and its tabs, the page of an unknown SteamID, the matches, the players list (the overview, ordering it by a column, one statistic and the old history address), every public page at 390 px, the commands page (search, section links and the folded administrator commands), the community ranking (invitation, "how it works", player details and columns windows), voting with the arrow keys and a click on a photo up to the daily limit, the latest votes filters and player search window, every administration page and its help icons, the player search window, the remote command builder, the chat limits and live settings forms, the related accounts window when banning from the chat, replacing a player of a round half with the pencil on the map page and the player search window (and back), the live page receiving new data, Portuguese and Spanish, the light theme, and the championships ([championships.js](championships.js)): six sample championships created through the administration (a league with matches of the server linked to its games, a knockout formed by a snake draft where the captains pick players while a banner invites the visitors and the public draft page shows each pick by itself, veto, choose the campaigns and agree on a date in the captain area, a final where the captains pick their players, send a name and a flag that the administration approves or refuses, choose the vice-captain and agree on the date, and whose match is linked by itself when its statistics arrive and ends after the last map, groups formed by a roulette followed by a knockout, a league formed by pots followed by a knockout with byes, a cancelled one and a draft), with a banner, a logo and gallery images drawn in the browser and uploaded in the settings, their public pages on a computer and a phone, the landing of each one section by section (hero, where to watch, the next game with its countdown, teams, participants, format, podium and gallery) at 1280 and 390 px, in the three languages and in the light theme, and the bans ([bans.js](bans.js)): a ban added, edited and lifted in the administration, a ban with the related account chosen in the window, a ban sent by the game server whose related accounts raise alerts (one banned from the alert, one ignored, and the bell of the administrators), a banned_user.cfg imported, and the public list, its search and the warning on the player page on a computer and a phone, in the three languages and in the light theme. Then the ban requests and the pauses ([ban-requests.js](ban-requests.js)): a request written from the page of a player and from the list, who sees it, the limit, the refusal, the vote opened, changed, annulled, paused and ended, the ban applied, the block of a requester, a ban that blocks several things, and every pause with its warning. Last, the punishments ([punishments.js](punishments.js)): a punishment given from the **Punish** link of the player page with the player chosen from a match, edited to a preset reason and revoked in the administration, the reason of the revocation in the Removed tab, and the public Punishments tab of the player page, on a phone. Then the streaming channels ([streams.js](streams.js)): a Twitch and a Kick channel sent by a player at the same time, the Twitch one approved and the Kick one refused with a reason in the administration, the approved channel on the player page, the icon and the **Follow live** panel to the right of the chat on a computer and below it on a phone, with buttons large enough for a finger, and hiding the channel, which takes it off both pages at once. Then the clips ([clips.js](clips.js)): `!clip` without a broadcast, with one and twice in a row, the page that waits for the video and opens it by itself without losing what the author writes, a video that is no longer on YouTube, showing the clip to everyone, the lists on a computer and a phone, and the clip removed in the administration; and the YouTube button of the matches that were broadcast. Last, the rules and the match abandons ([abandons.js](abandons.js)): the text of the rules written in the administration, the values of the settings on the Rules page, an abandon sent by the game server and punished once even when sent again, its ban and its punishment on the public pages on a computer and a phone, and both gone after the abandon is undone. A JavaScript error or a server error on any page also fails the check.

Everything runs against that throwaway site; the data folder is deleted at the end. Never point it at a real data folder.

## Running it

```bash
dotnet publish src/L4D2PlayStats.Hub.Web -c Release -o ./e2e-site
node tools/e2e/run.js --site ./e2e-site
```

It takes about six minutes, four of them for the championships. A failed check prints why and saves a screenshot, the page and the site log in `e2e-output/`, which the workflow uploads as the `browser-test-failures` artifact.

| Option | Meaning |
|---|---|
| `--site` | Folder of the published site. |
| `--port` | Port of the site. Default: `5199`. |
| `--only` | Comma-separated names of the checks to run, such as `community-vote,languages`. The data is always created. |
| `--browser` | Path to Chrome or Edge, if it is not found by itself. |
| `--out` | Folder for the failures. Default: `e2e-output`. |
| `--data` | An empty folder to use as the data folder, kept at the end. |
| `--keep` | Keep the temporary data folder. |
| `--serve` | Create the data, then keep the site running for a look in the browser, until Ctrl+C. |
| `--shots` | A folder for screenshots of the championship pages, to look at them after the run. |
