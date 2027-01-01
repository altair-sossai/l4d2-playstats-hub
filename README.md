# L4D2 PlayStats Hub

🌐 **English** | [Português](README.pt.md) | [Español](README.es.md)

One self-hosted web application for competitive Left 4 Dead 2 servers: ranking, match statistics, live server view, championships, bans, weapon skin shop and a community ranking, together with the SourceMod plugins that feed it.

> **Status: first version published, migration finished.** The application, the plugins, the Linux installer and the Docker image are available in the [releases](https://github.com/altair-sossai/l4d2-playstats-hub/releases). The production site ([l4d2.com.br](https://l4d2.com.br/)) has run on this application, and its game server on these plugins, since 19 November 2026, and the [repositories it replaced](#repositories-this-one-replaced) were archived on 22 November 2026.

## Contents

- [Why this project exists](#why-this-project-exists)
- [What it does](#what-it-does)
- [Modules](#modules)
- [A short tour](#a-short-tour)
- [Installing](#installing)
- [How it fits together](#how-it-fits-together)
- [What stays outside this repository](#what-stays-outside-this-repository)
- [Repositories this one replaced](#repositories-this-one-replaced)
- [Documentation](#documentation)
- [License](#license)

## Why this project exists

The system started small and grew into several repositories: a statistics parser, an API, a website with a skin shop, and a set of game server plugins. Running it took Azure resources, storage rows created by hand and secrets spread over three projects.

This repository brings the logic together so that any server owner can run the same ranking and statistics system with one application, one database file and one install command.

## What it does

- **Ranking and statistics.** Every match played on your servers becomes a ranking, with patents, match details, and a page for each player showing results, averages, and who they play with and against.
- **Seasons you configure.** You choose how many months a season lasts. The ranking starts again at each season, and past seasons stay browsable: ranking, matches and players.
- **Several game servers, one site.** Each server has its own key. A player's results add up across all of them.
- **Game modes you configure.** You choose which modes count toward the ranking and how many maps make a ranked match.
- **Live server.** Scoreboard, players, events and chat of the match in progress, for each server. Signed-in players can write in the game chat from the site, and administrators can send commands to the server.
- **Weapon skin shop.** Players earn stars from MVPs and spend them on skins.
- **Community ranking.** Players vote on pairs of players, and the votes build a second ranking.
- **Championships.** Participants who ask to join, teams formed by a draft, a roulette or pots, round robin and knockout stages, a captain area for dates, vetoes and campaigns, and results linked to the matches of the server.
- **Bans.** The bans of every game server in one public list, with the ones given in the game arriving by themselves and alerts of related accounts.
- **Anti-Cheat.** The page that offers the Anti-Cheat, and who must use it on the game servers.
- **Broadcasts and clips.** While [l4d2-match-stream](https://github.com/altair-sossai/l4d2-match-stream) broadcasts a match on YouTube, the page of the server shows the video, and `!clip` in the game keeps a moment of it with the match, the chat and the events.
- **Rules and match abandons.** A public page with the rules of the servers, and a rule that takes experience and bans who leaves a match and does not come back.
- **Incidents.** Who keeps hurting the own team in a round stops hurting it, and the friendly fire and the deaths with nobody behind them go to the administration, with everything the game saw and a clip.
- **Streaming channels.** Players show the channels where they stream, after the administration approves each one.
- **Notifications.** A bell tells each player what concerns them: championships, series, punishments, bans, gifts.
- **Inside the game.** `!ranking` opens the ranking in the game's own browser, and `!comandos` / `!commands` open the commands of the server.
- **Modules.** The administrator turns the ranking, the live server, the site chat, the remote commands, the skin shop, the community ranking, the championships, the bans, the ban requests, the game server administrators, the clips, the match abandons, the incidents, the rules, the streaming channels, the shared queue and the Anti-Cheat on or off. See [Modules](#modules).
- **Guided setup.** A first-run wizard, and a status page that shows whether each game server is connected and what is missing.
- **Public API.** The ranking, the players, the matches, the championships, the live servers and more in JSON, read-only and with no key, with an interactive reference at `/api/docs`. See the [public API guide](docs/public-api.md).
- **Three languages.** English, Portuguese and Spanish.
- **Your choice of database.** SQLite by default, with no server to install. SQL Server, PostgreSQL and MySQL are supported.

## Modules

Each feature below is a module the administrator turns on or off. The [modules guide](docs/modules.md) explains each one with screenshots: what it is for, who uses it and what it needs.

| Module | What it is for | Default |
|---|---|---|
| [Ranking and statistics](docs/modules.md#ranking-and-statistics) | The ranking, the matches, the players and the seasons. | On |
| [Live server](docs/modules.md#live-server) | The match in progress on each game server. | On |
| [Site chat](docs/modules.md#site-chat) | Writing in the game chat from the site. | Off |
| [Remote commands](docs/modules.md#remote-commands) | Sending commands from the site to a game server. | Off |
| [Weapon skin shop](docs/modules.md#weapon-skin-shop) | Spending the stars of the MVPs on weapon skins. | Off |
| [Community ranking](docs/modules.md#community-ranking) | A second ranking, voted by the players. | Off |
| [Championships](docs/modules.md#championships) | Championships with teams, draft, stages and results. | Off |
| [Bans](docs/modules.md#bans) | The players banned from the game servers. | Off |
| [Ban requests](docs/modules.md#ban-requests) | Players ask for a ban, and the community votes. | Off |
| [Game server administrators](docs/modules.md#game-server-administrators) | The administrators of the game servers, with their SourceMod flags and immunity. | Off |
| [Clips](docs/modules.md#clips) | Moments of the live broadcasts, marked by the players with `!clip`. | Off |
| [Match abandons](docs/modules.md#match-abandons) | Punishes, by rule, who leaves a match and does not come back. | Off |
| [Incidents](docs/modules.md#incidents) | Stops and records who hurts the own team, and records who dies alone. | Off |
| [Rules](docs/modules.md#rules) | A public page with the rules of the servers. | Off |
| [Streaming channels](docs/modules.md#streaming-channels) | The channels where the players stream, shown while they play. | Off |
| [Shared queue](docs/modules.md#shared-queue) | One queue of players for every game server. | Off |
| [Anti-Cheat](docs/modules.md#anti-cheat) | The Anti-Cheat page and who must use it. | Off |

The notifications, the commands page, the forced names, the administration, the public API and the backups are [always on](docs/modules.md#always-on).

## A short tour

The ranking of the season opens the site. Each player has a page with their results, statistics and relations, and each match has its details.

![The ranking of the current season](docs/images/en/ranking.webp)

The live server page follows the match in progress on each game server.

![The live server page](docs/images/en/server-live.webp)

Players spend the stars they earned as MVP in the weapon skin shop.

![The weapon skin shop](docs/images/en/skins.webp)

Championships have their own pages, with the teams, the standings, the bracket and the dates.

![The page of a championship](docs/images/en/championship.webp)

The [modules guide](docs/modules.md) shows every feature, and the [user manual](docs/manual/README.md) explains every page, how the numbers are calculated, and every setting, with screenshots.

## Installing

On a Linux VPS, one command installs the site:

```bash
curl -fsSL https://raw.githubusercontent.com/altair-sossai/l4d2-playstats-hub/main/deploy/install.sh | sudo bash
```

It prints the address of the site and a setup code. Open the address, paste the code, sign in with Steam, and the site guides you through the rest.

This command downloads the latest published version. The application can also be [run from the source](CONTRIBUTING.md#running-it).

| Guide | For |
|---|---|
| [Installing on a Linux VPS](docs/install-linux.md) | The recommended way. |
| [Installing with Docker](docs/install-docker.md) | If you already use containers. |
| [Installing on Azure](docs/install-azure.md) | A virtual machine or App Service. |
| [Connecting a game server](docs/game-server.md) | The plugins and their settings. |
| [Switching from the old site](docs/switch-from-old-site.md) | Replacing a running copy of the earlier site, step by step. |
| [User manual](docs/manual/README.md) | Every feature of the site, for administrators and players. |

## How it fits together

```text
 game server 1 ─┐
 game server 2 ─┼─ plugins ──>  L4D2 PlayStats Hub  ──>  visitors, in a browser
 game server N ─┘               (site + API + jobs)  ──>  players, inside the game
                                        │
                                   one database
```

The plugins send each map's statistics file and the live match to the site. The site stores the files, builds the matches and the rankings from them, and serves the pages.

## What stays outside this repository

| Repository | Why it stays separate |
|---|---|
| [l4d2-playstats](https://github.com/altair-sossai/l4d2-playstats) | NuGet package that parses the statistics files. It is useful on its own and this project uses it as a dependency. |
| [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets) | Weapon skin models, materials and photos. They are over 500 MB, so only the skin shop logic lives here. |

## Repositories this one replaced

The migration happened step by step. l4d2-playstats-api and l4d2-playstats-web were archived on 22 November 2026 and point to this repository.

| Repository | What it is | What happens to it |
|---|---|---|
| [l4d2-playstats-api](https://github.com/altair-sossai/l4d2-playstats-api) | Azure Functions API that stores the statistics files and computes matches, ranking and stars. | Replaced by this application; archived on 22 November 2026. |
| [l4d2-playstats-web](https://github.com/altair-sossai/l4d2-playstats-web) | Website with ranking, statistics, live server page and weapon skin shop. | Replaced by this application; archived on 22 November 2026. |
| [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) | Competitive server setup with custom plugins. | Its PlayStats plugins now live in [plugins/](plugins/README.md). |

## Documentation

| Document | Contents |
|---|---|
| [docs/manual/](docs/manual/README.md) | The user manual: every page and setting of the site, with screenshots. |
| [docs/modules.md](docs/modules.md) | What each module is for, what it does and what it needs, with screenshots. |
| [docs/install-linux.md](docs/install-linux.md) | Installing, updating and backing up on a Linux VPS. |
| [docs/install-docker.md](docs/install-docker.md) | Running the published image. |
| [docs/install-azure.md](docs/install-azure.md) | Running on Azure. |
| [docs/game-server.md](docs/game-server.md) | Connecting a game server, step by step. |
| [docs/public-api.md](docs/public-api.md) | The public read-only API: endpoints, conventions, limits and examples. |
| [docs/switch-from-old-site.md](docs/switch-from-old-site.md) | Moving from the earlier site to this one, and going back. |
| [docs/databases.md](docs/databases.md) | Using SQL Server, PostgreSQL or MySQL. |
| [plugins/README.md](plugins/README.md) | Every plugin, setting and command. |
| [docs/roadmap.md](docs/roadmap.md) | Design, decisions, what is done and what is open. |
| [docs/in-game-browser.md](docs/in-game-browser.md) | What the browser inside the game supports. |
| [docs/site-parity](docs/site-parity/README.md) | Every screen of the site being replaced, item by item, and its status here. |
| [CONTRIBUTING.md](CONTRIBUTING.md) | How the code is organised and the rules for changes. |
| [tools/screenshots](tools/screenshots/README.md) | The tool that takes the screenshots of the documentation. |
| [tools/e2e](tools/e2e/README.md) | The browser tests of the main pages, run by hand from the Actions tab or on your machine. |

English is the default language of this repository. Every document also has a Portuguese (`.pt.md`) and a Spanish (`.es.md`) version, except the proposals in [docs/proposals](docs/proposals), which are drafts in Portuguese.

## License

The application is released under the [MIT License](LICENSE). Anyone can use, change and share it, including commercially, as long as the copyright notice is kept.

The SourceMod plugins in [plugins/](plugins/) are released under [GPL-3.0](plugins/LICENSE), because SourceMod requires that of plugins built with its includes.
