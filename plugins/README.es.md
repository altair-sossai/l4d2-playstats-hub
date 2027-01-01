# Plugins del servidor de juego

🌐 [English](README.md) | [Português](README.pt.md) | **Español**

Los catorce plugins de SourceMod que conectan un servidor de Left 4 Dead 2 con L4D2 PlayStats Hub. Para instalarlos, copia todo lo que hay dentro de la carpeta `left4dead2` de este directorio (o del zip de la versión) en la carpeta `left4dead2` de tu servidor de juego, y luego define dos valores en `cfg/playstats.cfg`. Para una guía paso a paso, desde registrar el servidor en el sitio hasta la primera partida, consulta [Conectar un servidor de juego](../docs/game-server.es.md).

## Contenido

- [Qué hay en esta carpeta](#qué-hay-en-esta-carpeta)
- [Los plugins](#los-plugins)
- [Requisitos](#requisitos)
- [Instalación](#instalación)
- [Ajustes](#ajustes)
- [Modos de partida de L4D2 Competitive Rework](#modos-de-partida-de-l4d2-competitive-rework)
- [Actualizar](#actualizar)
- [Archivos de skins de armas y de patentes](#archivos-de-skins-de-armas-y-de-patentes)
- [Comandos](#comandos)
- [Verificar la instalación](#verificar-la-instalación)
- [Solución de problemas](#solución-de-problemas)
- [Qué llamadas hacen los plugins](#qué-llamadas-hacen-los-plugins)
- [Compilación](#compilación)
- [Probado en un servidor de juego](#probado-en-un-servidor-de-juego)
- [Licencia](#licencia)

## Qué hay en esta carpeta

La carpeta `left4dead2` tiene la misma estructura que la carpeta del juego de un servidor, así que cada archivo queda en su lugar al copiarla:

```text
plugins/
├── left4dead2/                      copia lo que hay dentro en la carpeta left4dead2 del servidor
│   ├── addons/sourcemod/
│   │   ├── plugins/                 l4d2_gameinfo_sync, l4d2_weapon_skins, l4d2_bans y l4d2_admins (.smx)
│   │   │   └── optional/            los otros nueve (.smx), que cargan los modos de partida
│   │   ├── scripting/               sus fuentes (.sp) y los archivos include para compilarlos
│   │   ├── translations/            textos del chat: inglés, pt, es, chi y zho
│   │   └── configs/weapon_skins.cfg las armas y skins que conoce el plugin de skins
│   ├── materials/sprites/           los íconos de las patentes (patent_<level>_v02.vmt y .vtf)
│   └── cfg/playstats.cfg            tu configuración: el único archivo que editas
├── build.ps1, build.sh              compilan los plugins en left4dead2/addons/sourcemod/plugins y en su carpeta optional
├── README.md, LICENSE, NOTICE.md    esta guía y la licencia (no van al servidor)
```

La carpeta del juego del servidor es la que tiene `gameinfo.txt`, `addons/` y `cfg/` dentro, por ejemplo `/home/steam/l4d2/left4dead2/` o `C:\l4d2\left4dead2\`.

Los archivos `.smx` del repositorio son siempre el resultado de compilar las fuentes que están a su lado: cada push lo verifica (consulta [Compilación](#compilación)).

## Los plugins

| Plugin | Qué hace | Módulo del sitio | Necesita |
|---|---|---|---|
| `l4d2_playstats_sync` | Le avisa al sitio cada 30 segundos que el servidor está activo y sube los archivos de estadísticas que escribe `l4d2_playstats`. Tiene el comando `sm_playstats_test`. Todo servidor lo necesita. | Siempre activo | REST in Pawn |
| `l4d2_gameinfo_sync` | Envía la partida en vivo: configuración, ronda, marcador, jugadores, eventos y chat. Lleva el chat del sitio al juego y ejecuta los comandos enviados desde el sitio. | Servidor en vivo, Chat del sitio, Comandos remotos | REST in Pawn, left4dhooks |
| `l4d2_ranking` | Abre la página del ranking dentro del juego con `!ranking` y la página de comandos con `!comandos` o `!commands`, y abre el ranking automáticamente para los jugadores que entran antes de que empiece una partida. | Ranking | REST in Pawn, left4dhooks |
| `l4d2_show_patent_icon` | Muestra el ícono de patente de cada jugador sobre su cabeza antes de que empiece una partida. | Ranking | REST in Pawn, left4dhooks, los sprites de patentes |
| `l4d2_weapon_skins` | Aplica las skins de armas que los jugadores compraron en la tienda. | Tienda de skins de armas | REST in Pawn, los modelos y materiales de las skins |
| `l4d2_bans` | Envía al sitio los baneos dados en el servidor (`sm_ban`, `sm_addban`, votaciones, otros plugins) y el `sm_unban`, consulta al sitio sobre cada jugador que se conecta y expulsa a los baneados. Los baneos que aplica quedan en la memoria del servidor: desde la 1.0.1 ya no ejecuta `writeid`, así que no reescribe `cfg/banned_user.cfg`. En varios servidores de juego que comparten una instalación, deja `cfg/banned_user.cfg` vacío: los baneos se consultan en el sitio cada vez que un jugador se conecta. | Baneos | REST in Pawn |
| `l4d2_server_redirect` | Cuando los dos equipos están completos y suficientes jugadores esperan como espectadores, avisa a los espectadores en el chat de otro servidor del sitio con plazas libres, con el comando `connect` para entrar en él. | Servidor en vivo | REST in Pawn |
| `l4d2_admins` | Lee del sitio los administradores de los servidores de juego cuando empieza el mapa, cada cinco minutos y con `sm_playstats_admins_sync`, y da a cada uno sus flags de SourceMod y su inmunidad, sumadas a las de `admins_simple.ini`. Guarda una copia en `addons/sourcemod/data/l4d2_admins_<puerto>.txt` y la usa mientras el sitio no responde. | Administradores de los servidores | REST in Pawn |
| `l4d2_shared_queue` | La cola de jugadores de `l4d2_queue` (de [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server)), con una sola cola guardada por el sitio para todos los servidores de juego: los jugadores entran al final a medida que se conectan, los ganadores de una partida vuelven al principio y los perdedores al final, los equipos se arman a partir de la cola al comienzo de una nueva partida, y `!fila` y `!vaga` funcionan como antes. Durante un partido de campeonato no toca los equipos (desde la 1.1.0). Cada servidor muestra y usa solo a sus propios jugadores, en el orden de la cola compartida. Reemplaza a `l4d2_queue`: nunca cargues los dos. | Cola compartida | REST in Pawn, left4dhooks, readyup |
| `l4d2_championship_access` | Reserva el servidor de un partido de campeonato a los jugadores de los dos equipos de la serie y al equipo del campeonato, mientras el sitio lo dice: cualquier otra persona es expulsada con "Este servidor está reservado para el partido del campeonato.", incluso quien ya estaba en el servidor. Solo para un campeonato con **Solo los participantes pueden entrar al servidor** activado. Cuando el sitio deja de responder durante el partido, el servidor sigue reservado hasta 10 minutos (desde la 1.1.1). También pone el servidor en el primer mapa del primer juego de la serie (desde la 1.1.0). | Campeonatos | REST in Pawn, left4dhooks |
| `l4d2_broadcast_accounts` | Lee del sitio la cuenta de transmisión de este servidor, la cuenta de Steam que transmite sus partidas desde dentro del juego como espectadora (**Cuenta de transmisión (opcional)** en la página del servidor, en la administración), cuando empieza el mapa, cuando el servidor sale de la hibernación y cada cinco minutos. Les dice a los otros plugins qué cliente es esa cuenta, para que `l4d2_shared_queue` (1.2.0) y `l4d2_server_redirect` (1.3.0) la dejen fuera. Desde la 1.1.0 también protege la cuenta: le da una entrada entre los admins de SourceMod sin ningún permiso y con inmunidad 101, por encima de la mayor que el sitio le da a un administrador (100), de modo que `sm_kick`, `sm_ban`, `sm_votekick`, `sm_voteban` y todo comando que respeta la inmunidad la rechazan como objetivo, y el `sm_kickspecs` de los modos de partida la deja en el servidor; y bloquea la votación de kick del juego (`callvote Kick`) contra ella. Un admin root y la consola del servidor todavía pueden quitarla. Desde la 1.2.0 mantiene la cuenta entre los espectadores, devolviéndola al instante cuando un comando u otro plugin la mueve a un equipo, y la desconecta después de que queda como único jugador en el servidor durante `l4d2_broadcast_alone_timeout` segundos, para que el servidor quede vacío. Guarda una copia en `addons/sourcemod/data/l4d2_broadcast_accounts_<puerto>.txt` y la usa mientras el sitio no responde. Solo para un servidor con cuenta de transmisión. | Ninguno | REST in Pawn |
| `l4d2_clip` | `!clip` guarda el momento de la partida como un clip del jugador en el sitio: un tramo de la transmisión en vivo del servidor en YouTube. El texto después del comando es la descripción, y `/clip` no muestra el comando en el chat. El sitio decide quién puede usarlo, la duración del clip y los límites, y el jugador lee la respuesta en el chat. Con `l4d2_broadcast_accounts` cargado, también le dice al sitio a quién mostraba la transmisión. | [Clips](../docs/modules.es.md#clips) | REST in Pawn |
| `l4d2_abandon` | Vigila quién deja una partida en curso. A quien no vuelve a tiempo lo envía al sitio, que quita la experiencia y banea. Una caída de conexión tiene más tiempo, y las expulsiones, los fallos del servidor, los sustitutos y las partidas ya incompletas o terminadas no cuentan. `!sub` pide un sustituto, `!accept` toma el lugar y `!endmatch` vota para terminar la partida. Deja fuera los juegos de campeonato. | [Abandonos de partida](../docs/modules.es.md#abandonos-de-partida) | REST in Pawn, left4dhooks, `readyup` |
| `l4d2_incidents` | Suma el daño de cada jugador a su propio equipo en la ronda, también a quien está caído: avisa en pantalla y, en el límite, sus disparos dejan de herir al equipo. Envía al sitio cada uno de esos casos y cada muerte o caída sin nadie detrás, con los disparos, los últimos contactos con los infectados, el camino, los jugadores y el chat en torno al momento. | [Incidencias](../docs/modules.es.md#incidencias) | REST in Pawn, left4dhooks, `readyup` |

Solo `l4d2_playstats_sync` es obligatorio. Cada uno de los demás funciona sin los otros; borra el `.smx` de un plugin que no quieras antes de copiar la carpeta, o después.

## Requisitos

| Qué | Lo necesita | Viene con L4D2 Competitive Rework | Dónde conseguirlo |
|---|---|---|---|
| Servidor dedicado de Left 4 Dead 2 | Todos | No | SteamCMD, app 222860 |
| Metamod:Source y SourceMod 1.12 | Todos | Sí | <https://www.sourcemod.net/downloads.php?branch=stable> |
| Extensión REST in Pawn 1.3 (`rip.ext`) | Los catorce | **No, la agregas tú** | <https://github.com/ErikMinekus/sm-ripext/releases> |
| Left 4 DHooks Direct (`left4dhooks`) | `l4d2_gameinfo_sync`, `l4d2_ranking`, `l4d2_show_patent_icon`, `l4d2_shared_queue`, `l4d2_championship_access`, `l4d2_abandon`, `l4d2_incidents` | Sí | <https://github.com/SilvDev/Left4DHooks/releases> |
| `l4d2_playstats` | Los archivos de estadísticas que sube `l4d2_playstats_sync` | Sí, en `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `readyup`, `pause`, `l4d_boss_percent`, `l4d2_hybrid_scoremod` o `l4d2_hybrid_scoremod_zone`, `l4d2_skill_detect` | Opcional: más datos en vivo en `l4d2_gameinfo_sync` (ready-up, pausas, porcentajes de los jefes, bonus, skeets y otros eventos) | Sí, en `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `l4d2_mix`, `l4d2_anti_cheat` | Opcional: el evento "mix started" y el estado del anti-cheat en `l4d2_gameinfo_sync`; `l4d2_mix` también impide que `l4d2_shared_queue` arme los equipos durante un mix | No | [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) |
| `readyup` | `l4d2_shared_queue`, `l4d2_abandon`, `l4d2_incidents` | Sí, en `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `lerpmonitor` | Opcional: `l4d2_shared_queue` deja fuera de los equipos a los jugadores con un lerp fuera de `sm_min_lerp` y `sm_max_lerp`, y `l4d2_abandon` no les deja tomar un lugar con `!accept` y cuenta como del propio jugador el paso a los espectadores por un lerp rechazado | Sí, en `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| Modelos y materiales de skins, y un FastDL para ellos y para los sprites de patentes (los sprites vienen en este paquete) | `l4d2_show_patent_icon`, `l4d2_weapon_skins` | No | [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets), consulta [Archivos de skins de armas y de patentes](#archivos-de-skins-de-armas-y-de-patentes) |
| Un servidor de juego registrado en el sitio | Todos | No | El sitio: **Administración → Servidores de juego** |

Los plugins se compilan con SourceMod 1.12.0.7260 y necesitan SourceMod 1.12 o más reciente. Los plugins opcionales se buscan por nombre mientras el servidor funciona: cuando uno de ellos no está cargado, `l4d2_gameinfo_sync` sigue funcionando y solo deja fuera esa parte. Los archivos include de `scripting/include` solo se necesitan para compilar; `l4d2util` y `colors` quedan compilados dentro de los plugins y no necesitan nada en el servidor.

Para instalar REST in Pawn, descarga `sm-ripext-<version>-linux.zip` o `-windows.zip` y extráelo en la carpeta `left4dead2` del servidor. Agrega `addons/sourcemod/extensions/rip.ext.so` (o `.dll`) y `addons/sourcemod/configs/ripext/ca-bundle.crt`, la lista de autoridades de certificación en las que confía para HTTPS. SourceMod la carga por sí solo cuando un plugin la necesita.

## Instalación

1. Instala lo que indican los [requisitos](#requisitos). En un servidor con L4D2 Competitive Rework, solo falta REST in Pawn.
2. Copia todo lo que hay dentro de `left4dead2/` en la carpeta `left4dead2` del servidor. Nada de esa carpeta reemplaza un archivo de SourceMod ni de L4D2 Competitive Rework, salvo archivos include de `addons/sourcemod/scripting/include` (consulta [Actualizar](#actualizar)).
3. En el sitio, abre **Administración → Servidores de juego**, crea el servidor y copia las dos líneas que muestra el sitio (`playstats_url` y `playstats_token`).
4. Abre `cfg/playstats.cfg` en el servidor y pega las dos líneas donde lo indica el archivo.
5. Agrega esta línea al final de `cfg/server.cfg`: `exec playstats.cfg`.
6. En un servidor con L4D2 Competitive Rework, agrega los plugins a `cfg/sharedplugins.cfg` (consulta [Modos de partida de L4D2 Competitive Rework](#modos-de-partida-de-l4d2-competitive-rework)).
7. Reinicia el servidor de juego.
8. Ejecuta `sm_playstats_test` en la consola del servidor (consulta [Verificar la instalación](#verificar-la-instalación)).

Copia la carpeta tal como está: `l4d2_gameinfo_sync`, `l4d2_weapon_skins`, `l4d2_bans` y `l4d2_admins` van en `addons/sourcemod/plugins/`, que SourceMod carga cuando arranca el servidor, y los otros nueve en `addons/sourcemod/plugins/optional/`, que solo carga un modo de partida (consulta [Modos de partida de L4D2 Competitive Rework](#modos-de-partida-de-l4d2-competitive-rework)). Es donde los servidores con L4D2 Competitive Rework ya los guardan, así que un servidor que usaba las versiones anteriores sigue cargándolos con las líneas que ya tiene. Mientras no haya un modo de partida cargado, `l4d2_playstats_sync` no funciona y el sitio muestra el servidor como fuera de línea; para mantenerlo conectado, agrega `sm plugins load optional/l4d2_playstats_sync.smx` al final de `cfg/server.cfg`.

## Ajustes

Todos los ajustes de los catorce plugins están en `cfg/playstats.cfg`, con una explicación encima de cada línea. Solo hay que cambiar la primera parte de ese archivo; el resto está desactivado con `//` y muestra el valor por defecto. `l4d2_championship_access`, `l4d2_clip`, `l4d2_abandon` y `l4d2_incidents` no tienen ajustes propios además de `playstats_url` y `playstats_token`.

Debes definir:

| Cvar | Plugin | Por defecto | Valores | Qué hacer |
|---|---|---|---|---|
| `playstats_url` | Los catorce | vacío | Dirección del sitio con `https://` o `http://`, sin barra al final | Pega la línea que muestra el sitio |
| `playstats_token` | Los catorce | vacío | `<identifier>:<key>`, tal como lo muestra el sitio | Pega la línea que muestra el sitio. Mantenlo en secreto |
| `sm_stats_writestats` | `l4d2_playstats` (Competitive Rework) | `0` | `0` desactivado, `1` escribe los archivos de estadísticas, `2` además escribe tablas legibles | Deja el `1` que define `cfg/playstats.cfg`, salvo que un modo de partida ya lo defina |

Puedes cambiar (cada línea está desactivada en el archivo, y el plugin usa el valor por defecto):

| Cvar | Plugin | Por defecto | Valores | Significado |
|---|---|---|---|---|
| `playstats_public_url` | `l4d2_ranking`, `l4d2_weapon_skins`, `l4d2_bans`, `l4d2_clip` | vacío | Una dirección, sin barra al final | Dirección del sitio que los jugadores leen: el aviso del ranking, el enlace de la tienda de skins y la dirección de un clip en el chat, y la página del baneo en el mensaje que recibe el jugador baneado. Vacío significa `playstats_url`. Ponla cuando los plugins llegan al sitio por una dirección IP pero los jugadores lo conocen por un nombre, por ejemplo `https://stats.example.com`. |
| `playstats_ingame_url` | `l4d2_ranking` | vacío | Una dirección, sin barra al final | Dirección que abre el navegador del juego. Vacío significa `playstats_url`. Pon una dirección `http://` simple cuando el panel se queda en blanco (ver más abajo). |
| `l4d2_server_id` | `l4d2_playstats_sync` (2.0.3 o posterior); también el `l4d2_playstats` de l4d2-zone-server (1.1.5 o posterior) | vacío | El identificador de este servidor de juego en el sitio, la parte del token antes de `:`; solo letras, números, `-` y `_` | Solo para varios servidores de juego que comparten una instalación (la misma carpeta `addons/sourcemod`), cada uno con su token. Los archivos de estadísticas se leen de `addons/sourcemod/logs/<identificador>/` en lugar de `logs/`, y el sitio compara el valor con el token. Necesita el `l4d2_playstats` de [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server), que escribe en esa carpeta; el de L4D2 Competitive Rework siempre escribe en `logs/`, así que déjalo vacío con ese. Desde la 2.0.4, un valor con otros caracteres se ignora, se usa `logs/`, y el log de errores lo avisa una vez. Consulta [Varios servidores de juego en una instalación](../docs/game-server.es.md#varios-servidores-de-juego-en-una-instalación). |
| `ranking_show_motd_panel` | `l4d2_ranking` | `1` | `0` o `1` | `0` hace que el plugin no abra ninguna página, ni siquiera con `!ranking`, `!comandos` o `!commands`. |
| `ranking_motd_path` | `l4d2_ranking` | `/` | Una ruta que empieza con `/` | Página que abre `!ranking`, desde la raíz del sitio: `/` es el ranking de la página inicial. |
| `ranking_commands_path` | `l4d2_ranking` | `/commands` | Una ruta que empieza con `/` | Página que abren `!comandos` y `!commands`, desde la raíz del sitio: `/commands` es la página de comandos del sitio. |
| `patent_icon_enabled` | `l4d2_show_patent_icon` | `0` | `0` o `1` | Activa los íconos de patente. Con `0` el plugin no pide las patentes al sitio y los jugadores no descargan los sprites. Actívalo solo cuando los sprites estén en el FastDL. |
| `patent_icon_version` | `l4d2_show_patent_icon` | `2` | `1` o más | Versión en los nombres de los archivos de sprites, `patent_<level>_v<version>`, ambos con dos dígitos. Los archivos del repositorio de assets son la versión `2`. |
| `patent_icon_max_level` | `l4d2_show_patent_icon` | `15` | `1` o más | Nivel de patente más alto que tiene un archivo de sprite. |
| `l4d2_redirect_enabled` | `l4d2_server_redirect` | `1` | `0` o `1` | `0` apaga el plugin: nunca pide los servidores al sitio. |
| `l4d2_redirect_interval` | `l4d2_server_redirect` | `120` | `30` o más | Segundos entre dos comprobaciones de los equipos y los espectadores. |
| `l4d2_redirect_min_spectators` | `l4d2_server_redirect` | `4` | `1` o más | Espectadores humanos necesarios, con los dos equipos completos, para mostrar otro servidor. |
| `l4d2_shared_queue_disconnect_timeout` | `l4d2_shared_queue` | `300` | `0` a `3600` | Segundos que un jugador que salió conserva su lugar en la cola. Usa el mismo valor en todos los servidores. |
| `l4d2_shared_queue_endmap_delay` | `l4d2_shared_queue` | `8.0` | `0` o más | Segundos después del final de la segunda ronda de un mapa hasta que la cola se muestra a todos, para que primero aparezcan el MVP y las estadísticas. |
| `l4d2_shared_queue_max_claims` | `l4d2_shared_queue` | `2` | `0` o más | Veces que un jugador puede tomar la plaza del mismo jugador con `!vaga` antes de que la partida empiece. |
| `l4d2_shared_queue_sync_interval` | `l4d2_shared_queue` | `15` | `5` a `60` | Segundos entre dos actualizaciones de la cola desde el sitio, que traen los cambios hechos por los otros servidores. |
| `l4d2_shared_queue_fill_afk_slot` | `l4d2_shared_queue` | `1` | `0` o `1` | Con `l4d2_afk_to_spec` de l4d2-zone-server (1.3.0 o más nuevo), el siguiente jugador de la cola toma la plaza de quien fue movido a los espectadores por ausencia en el ready-up de una partida nueva. `0` deja la plaza abierta. |
| `l4d2_broadcast_alone_timeout` | `l4d2_broadcast_accounts` | `600` | `0` o más | Segundos que la cuenta de transmisión se queda en el servidor sin ningún otro jugador antes de ser desconectada. `0` nunca la desconecta. |
| `gameinfo_related_accounts_chat` | `l4d2_gameinfo_sync` | `1` | `0` o `1` | Avisa en el chat cuando un jugador se conecta desde la misma dirección IP que otra cuenta vista antes. `0` solo lo muestra en la consola. El sitio tiene su propio ajuste para quién ve estas cuentas en la página del jugador ([Configuración > Privacidad](../docs/manual/administration.es.md#privacidad)). |
| `gameinfo_boomer_vomit_min_survivors` | `l4d2_gameinfo_sync` | `3` | `1` o más | Mínimo de supervivientes que un boomer debe vomitar para que el evento llegue al sitio. |
| `weapon_skins_enabled` | `l4d2_weapon_skins` | `0` | `0` o `1` | Activa las skins. Con `0` los jugadores no descargan los archivos de las skins y el plugin no consulta la tienda en el sitio; el límite de armas tiradas (`weapon_skins_pile_max`) sigue valiendo. Actívalo solo cuando los archivos de las skins estén en el servidor y en el FastDL. |
| `weapon_skins_kick_no_downloads` | `l4d2_weapon_skins` | `0` | `0` o `1` | Expulsa a los jugadores cuyo juego se niega a descargar los archivos del servidor (`cl_allowdownload 0`, o `cl_downloadfilter` distinto de `all` o `nosounds`). Con `0` juegan, y mientras uno de ellos esté en el servidor las skins quedan desactivadas en tercera persona para todos. |
| `weapon_skins_pile_radius` | `l4d2_weapon_skins` | `120.0` | `0` o más | Radio, en unidades del juego, usado para encontrar armas principales tiradas cerca unas de otras. |
| `weapon_skins_pile_max` | `l4d2_weapon_skins` | `3` | `0` o más | Máximo de armas principales tiradas que se mantienen dentro de ese radio; las más antiguas se eliminan. `0` lo desactiva. Vale también con las skins desactivadas. |
| `weapon_skins_preview_all` | `l4d2_weapon_skins` | `0` | `0` o `1` | Modo de prueba: todas las skins se descargan a partir del próximo mapa, y los admins con el flag config (`i`) o root pueden usar cualquiera sin comprarla y fuera del ready-up. Deja `0` en un servidor público. |

Dónde definirlos:

- En `cfg/playstats.cfg`, ejecutado desde `cfg/server.cfg` con `exec playstats.cfg`. El juego ejecuta `server.cfg` cada vez que carga un mapa, así que los valores se aplican de nuevo después de que un modo de partida recarga los plugins. Este es el lugar para todo ajuste que es igual en todos los modos de partida.
- Con `confogl_addcvar` en la configuración de un modo de partida, por ejemplo `cfg/cfgogl/zonemod/zonemod.cfg`, solo para un ajuste que debe ser distinto entre modos de partida. Entonces borra esa línea de `cfg/playstats.cfg`: un ajuste en los dos lugares cambia de un valor a otro en cada mapa, y Confogl muestra cada cambio en el chat.
- Nunca pongas `playstats_url` ni `playstats_token` en un modo de partida ni bajo `confogl_addcvar`: Confogl muestra en el chat el valor anterior y el nuevo de los ajustes que vigila, lo que mostraría el token a los jugadores.

La cvar del token está protegida: el juego nunca envía su valor a los jugadores, y el `sm_cvar` de SourceMod solo lo muestra a los admins con el flag de contraseña. Los plugins nunca lo muestran.

La página que abre `l4d2_ranking` es `<address><ranking_motd_path>?steamid=<SteamID64 of the player>`: la página de inicio de forma predeterminada. `!comandos` y `!commands` abren `<address>/commands?steamid=...` (`ranking_commands_path`). El navegador del juego es Chromium 18, de 2012, y no se espera que abra sitios HTTPS actuales. Si el panel se queda en blanco, sirve el sitio por HTTP simple en otra dirección o puerto y pon esa dirección en `playstats_ingame_url`. Consulta [docs/in-game-browser.es.md](../docs/in-game-browser.es.md).

`l4d2_gameinfo_sync` envía al sitio la dirección IP de cada jugador que se conecta, y el sitio la usa para encontrar cuentas que comparten una dirección. También ejecuta, como comandos del servidor, los comandos que los administradores del sitio envían desde la página **Comandos remotos**: quien controle una cuenta de administrador del sitio puede ejecutar cualquier comando del servidor, como con RCON. También ejecuta los comandos que el sitio pone en cola por sí solo, incluso con el módulo de comandos remotos desactivado, siempre que el módulo del servidor en vivo esté activado: `sm_aac sync` después de un cambio en los ajustes del Anti-Cheat, `sm_playstats_ban_sync` después de que se da, cambia o levanta un baneo, y `sm_playstats_admins_sync` después de un cambio en **Administración → Administradores**.

## Modos de partida de L4D2 Competitive Rework

Cuando carga un modo de partida, el gestor de plugins de Confogl descarga todos los plugins y carga solo los que aparecen en los archivos indicados por `confogl_match_execcfg_plugins`. En L4D2 Competitive Rework esa cvar se define en `cfg/server.cfg` como `generalfixes.cfg;confogl_plugins.cfg;sharedplugins.cfg`, y `cfg/sharedplugins.cfg` es el archivo pensado para tus propios plugins, cargado por todos los modos de partida.

Agrega estas líneas a `cfg/sharedplugins.cfg`, dejando fuera los plugins que no uses:

```text
sm plugins load optional/l4d2_playstats_sync.smx
sm plugins load l4d2_gameinfo_sync.smx
sm plugins load optional/l4d2_ranking.smx
sm plugins load optional/l4d2_show_patent_icon.smx
sm plugins load l4d2_weapon_skins.smx
sm plugins load l4d2_bans.smx
sm plugins load optional/l4d2_server_redirect.smx
sm plugins load l4d2_admins.smx
sm plugins load optional/l4d2_broadcast_accounts.smx
sm plugins load optional/l4d2_clip.smx
sm plugins load optional/l4d2_abandon.smx
sm plugins load optional/l4d2_incidents.smx
sm plugins load optional/l4d2_shared_queue.smx
sm plugins load optional/l4d2_championship_access.smx
```

Carga `l4d2_shared_queue` solo con el módulo **Cola compartida** encendido, y en lugar de `l4d2_queue`: si un modo de partida de l4d2-zone-server ya tiene `sm plugins load optional/l4d2_queue.smx`, reemplaza esa línea, porque los dos responden a `!fila` y `!vaga` y los dos moverían a los jugadores.

Carga `l4d2_championship_access` solo con el módulo **Campeonatos** encendido, cuando un campeonato reserva el servidor de sus partidos a sus jugadores (**Solo los participantes pueden entrar al servidor** en la pestaña Servidor del campeonato, consulta [Cómo funcionan las reglas](../docs/manual/championships.es.md#cómo-funcionan-las-reglas)). No está en las líneas que el sitio sugiere para un servidor nuevo.

Carga `l4d2_broadcast_accounts` solo en un servidor con cuenta de transmisión, en una comunidad que transmite sus partidas desde dentro del juego, y antes de `l4d2_shared_queue`. Tampoco está en las líneas sugeridas.

Carga `l4d2_clip` solo con el módulo **Clips** activado, en un servidor con las partidas transmitidas en YouTube, después de `l4d2_broadcast_accounts`. Tampoco está en las líneas sugeridas.

Carga `l4d2_abandon` solo con el módulo **Abandonos de partida** activado, después de `l4d2_broadcast_accounts`. Tampoco está en las líneas sugeridas. `l4d2_afk_to_spec`, `l4d2_early_victory` y `l4d2_vote_kick` de l4d2-zone-server son opcionales para él.

Carga `l4d2_incidents` solo con el módulo **Incidencias** activado, después de `l4d2_clip`, que cuenta al sitio a quién mostraba la transmisión en el clip de una incidencia. Tampoco está en las líneas sugeridas.

Sin esas líneas los nueve plugins de `optional/` nunca se cargan, y los cuatro de `addons/sourcemod/plugins/` se detienen cuando se carga un modo de partida.

Los modos de partida de L4D2 Competitive Rework ya cargan `optional/l4d2_playstats.smx` (en `confogl_plugins.cfg`) y los plugins opcionales que usa `l4d2_gameinfo_sync`. Los modos ZoneMod no definen `sm_stats_writestats`, por eso `cfg/playstats.cfg` lo pone en `1`. Si los modos de tu servidor lo definen con `confogl_addcvar`, borra esa línea de `cfg/playstats.cfg`.

En el sitio, **Administración → Modos de juego** decide qué modos de partida cuentan para el ranking. Las estadísticas se envían desde todos los modos.

## Actualizar

Copia de nuevo la carpeta `left4dead2` nueva sobre la anterior, excepto `cfg/playstats.cfg`, que guarda tu token. Luego reinicia el servidor mientras está vacío, para que cada plugin cargue en su nueva versión.

| Archivo | Se puede reemplazar al actualizar |
|---|---|
| `addons/sourcemod/plugins/*.smx` y `addons/sourcemod/plugins/optional/*.smx` | Sí. |
| `addons/sourcemod/translations/**` | Sí, salvo que hayas editado los textos. |
| `addons/sourcemod/configs/weapon_skins.cfg` | Sí, salvo que hayas agregado armas o skins propias. |
| `addons/sourcemod/scripting/**` | Sí para el servidor: solo se usa para compilar. Reemplaza archivos include con el mismo nombre, como `left4dhooks.inc` o `readyup.inc`; si compilas otros plugins en el servidor, no copies esta carpeta. |
| `cfg/playstats.cfg` | **No.** Tiene tu dirección y tu token. Sáltalo, o cópialo de nuevo y vuelve a pegar tus dos líneas. |

En Windows, cuando la copia pregunte por archivos que ya existen, reemplázalos y omite `playstats.cfg`. En Linux:

```bash
rsync -a --exclude cfg/playstats.cfg left4dead2/ /path/to/server/left4dead2/
```

El plugin de skins guarda dos archivos de caché en `addons/sourcemod/data/` (`weapon_skins_cache.json` y `weapon_skins_players_cache.json`), para poder aplicar las skins mientras el sitio está caído. La actualización no los toca.

## Archivos de skins de armas y de patentes

`l4d2_show_patent_icon` y `l4d2_weapon_skins` muestran archivos que no forman parte del juego, así que los jugadores deben descargarlos. Están en [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets):

| Archivos | En el servidor de juego | En el FastDL |
|---|---|---|
| `models/l4d2br/weapons/<weapon>/` (un modelo combinado por arma) | Sí, en la carpeta del juego | Sí |
| `materials/models/l4d2br/weapons/<weapon>_<id>/` (las texturas de cada skin) | Sí, en la carpeta del juego | Sí |
| `materials/sprites/patent_<level>_v02.vmt` y `.vtf` (íconos de patente), que también vienen en este paquete de plugins | Sí, en la carpeta del juego | Sí |

1. Copia `models/` y `materials/` del repositorio de assets en la carpeta `left4dead2` del servidor. Cada ruta `view_model`, `world_model`, `models` y `materials` de `addons/sourcemod/configs/weapon_skins.cfg` debe existir allí; cuando una no existe, el plugin omite esa arma o skin y, con las skins activadas, registra `models were not found on the server` o `materials were not found on the server`.
2. Pon `models/`, `materials/` y el contenido de `fastdl/` en un servidor web al que lleguen los jugadores, en una carpeta con la misma estructura que la carpeta del juego. Los archivos se sirven tal cual, sin `.bz2`.
3. Indícale al juego esa dirección en `cfg/server.cfg`:

   ```text
   sm_cvar sv_allowdownload 1
   sm_cvar sv_downloadurl "https://files.example.com/fastdl"
   ```

4. Activa las skins con `weapon_skins_enabled 1` en `cfg/playstats.cfg`, y reinicia el servidor mientras está vacío, para que los jugadores descarguen los archivos al conectarse y no durante un cambio de mapa.

Sin `sv_downloadurl`, el propio juego envía los archivos, muy despacio; con modelos grandes, los jugadores pueden desistir antes de terminar. Los plugins agregan los archivos a la lista de descargas en cada mapa: los sprites de patentes con `patent_icon_enabled 1`, y con `weapon_skins_enabled 1`, los modelos de todas las armas y los materiales de las skins que alguien compró (todas con `weapon_skins_preview_all 1`).

Los jugadores necesitan `cl_allowdownload 1` y `cl_downloadfilter all` (o `nosounds`) en su juego para descargar los archivos. `weapon_skins_kick_no_downloads 1` expulsa a quienes se niegan, con un mensaje que les dice qué cambiar.

Las skins que un jugador puede elegir vienen del sitio: `weapon_skins.cfg` asocia el nombre de cada skin con su arma, su familia de modelos y su carpeta de materiales, y la tienda del sitio vende las skins con los mismos nombres.

## Comandos

| Comando | Quién | Qué hace |
|---|---|---|
| `sm_playstats_test` | Consola del servidor, o admins con el flag root | Llama al sitio en el momento y muestra el resultado (ver más abajo). |
| `sm_playstats_admins_sync` | Consola del servidor; el sitio lo envía después de un cambio en **Administración → Administradores** | Lee del sitio, en el momento, los administradores de los servidores de juego. |
| `sm_playstats_ban_sync <SteamID64>` | Consola del servidor; el sitio lo envía después de que se da, cambia o levanta un baneo | Pregunta al sitio por el baneo de ese jugador: expulsa al jugador cuando está baneado, quita el baneo del servidor cuando no. |
| `sm_shared_queue_status` | Consola del servidor | Muestra la cola de este servidor tal como la ve el plugin, quién está conectado y quién sale de la cola en cuántos segundos, los equipos iniciales de la partida, el equipo ganador y cuántos cambios esperan al sitio. |
| `sm_championship_access_status` | Consola del servidor | Muestra si el servidor está reservado para un partido de campeonato, con el nombre del campeonato y cuántos jugadores de los equipos y del equipo del campeonato pueden entrar, o que está abierto a todos. |
| `sm_abandon_status` | Consola del servidor | Muestra si la regla de abandono está activa y si castiga o solo registra, si hay una partida en seguimiento, cada jugador que debe quedarse en ella o está fuera, con los segundos que le quedan para volver, y cuántos abandonos esperan al sitio. |
| `sm_fila`, `sm_queue` (`!fila`, `!queue`) | Todos | Muestra la cola de los jugadores conectados a este servidor, en el orden de la cola compartida, sin los jugadores de los equipos iniciales. |
| `sm_vaga`, `sm_slot` (`!vaga`, `!slot`) | Todos | Antes de que empiece una nueva partida, un espectador más adelante en la cola toma la plaza del último de la cola que está jugando; durante la partida, un jugador de los equipos iniciales recupera su plaza. |
| `sm_sub`, `sm_substituto` (`!sub`, `!substituto`) | Jugadores de una partida que `l4d2_abandon` sigue | Pide un sustituto: se avisa a todos, y a los espectadores de nuevo cada 3 minutos, hasta que alguien acepte. Cada jugador puede pedirlo una vez cada 30 segundos. |
| `sm_accept`, `sm_aceitar` (`!accept`, `!aceitar`) | Espectadores | Toma el lugar del jugador que pidió un sustituto primero: ese jugador pasa a los espectadores sin abandono, y la partida cuenta para el sustituto desde entonces. Se rechaza con un lerp fuera de `sm_min_lerp` y `sm_max_lerp`, y mientras ese jugador controla el tank. |
| `sm_endmatch`, `sm_encerrar` (`!endmatch`, `!encerrar`) | Jugadores en los equipos | Vota para terminar la partida. Con el porcentaje de los jugadores en los equipos definido en el sitio (60% por defecto), todos los que están en el servidor quedan libres para irse; el mapa no cambia. |
| `sm_clip [descripción]` (`!clip`) | Todos; el sitio decide quién puede usarlo | Guarda este momento de la transmisión en vivo del servidor como un clip del jugador en el sitio. El texto después del comando es la descripción. |
| `sm_ranking` (`!ranking`) | Todos | Abre la página del ranking dentro del juego. |
| `sm_comandos`, `sm_commands` (`!comandos`, `!commands`) | Todos | Abre la página con los comandos del servidor dentro del juego. |
| `sm_skin`, `sm_skins` (`!skin`) | Todos | `!skin` muestra la ayuda; `!skin next`, `!skin prev`, `!skin <name>` y `!skin default` eligen la skin del arma en la mano, o del arma indicada después; `!skin status` muestra las monedas y las skins que tienes. Los supervivientes cambian de skin durante el ready-up. |
| `sm_skin on`, `sm_skin off`, `sm_skin test <skin\|default> [weapon]` | Admins con el flag config (`i`) o root; `on` y `off` también desde la consola del servidor | `on` y `off` tienen prioridad sobre `weapon_skins_enabled` hasta que el plugin se carga de nuevo (un reinicio, o un modo de partida que recarga los plugins). Si se activan cuando las skins estaban desactivadas desde el inicio del mapa, aparecen a partir del próximo mapa, cuando los jugadores descargan los archivos. `test` prueba una skin en ti mismo hasta que cambia el mapa, sin comprarla. El acceso se puede cambiar con el override `sm_weaponskins_admin` en `addons/sourcemod/configs/admin_overrides.cfg`. |

La página en vivo del sitio marca como admin a todo jugador con el flag generic (`b`) o root. Para cambiarlo, usa el override `sm_playstats_live_admin` en `addons/sourcemod/configs/admin_overrides.cfg`.

## Verificar la instalación

1. En la consola del servidor, ejecuta `sm exts list`. Una línea debe ser `REST in Pawn`. Si falta, REST in Pawn no está instalado, o no es la versión para tu sistema.
2. Ejecuta `sm plugins list`. Debe mostrar `L4D2 - Player Statistics Sync` y los demás plugins que copiaste, ninguno marcado como fallido. Cuando un plugin no puede cargar, SourceMod lo muestra con el motivo, por ejemplo una extensión o un plugin necesario que no está funcionando.
3. Ejecuta `sm_playstats_test`. Primero muestra el resultado de la última llamada automática, luego llama al sitio y muestra una de las líneas de abajo.
4. En el sitio, abre **Administración → Servidores de juego** y el servidor. Su estado cambia por sí solo a **Conectado**, con una lista de verificación: conexión con este sitio, plugin de envío de estadísticas cargado, escritura de estadísticas activada, primer archivo de estadísticas recibido (después del primer mapa completo), datos de la partida en vivo llegando, el plugin de skins cuando la tienda está activada, y si `l4d2_server_id` coincide con el token cuando está definido.

| Resultado de `sm_playstats_test` | Significado |
|---|---|
| `Connected to the site "..." as the game server "..."` | Todo está bien. Las líneas siguientes muestran los módulos activados en el sitio, los plugins cargados, si la escritura de estadísticas está activada, y cuántos archivos de estadísticas están esperando y en qué carpeta. |
| `URL not set` | `playstats_url` está vacío. |
| `Token not set` | `playstats_token` está vacío. |
| `Cannot reach ...` | La dirección no respondió. El texto entre paréntesis es el error de la conexión. |
| `Unknown identifier` | El sitio no tiene ningún servidor de juego con el identificador del token. |
| `Wrong key` | El identificador existe, pero la clave no coincide. |
| `Token not accepted` | El token no tiene la forma `<identifier>:<key>`. |
| `This game server is disabled on the site` | Un administrador desactivó el servidor en el sitio. |
| `... answered HTTP ...` | Algo responde en esa dirección, pero no es L4D2 PlayStats Hub. |

Por RCON solo vuelven las primeras líneas, porque la respuesta del sitio llega después de que el comando terminó. Usa la consola del servidor, o ejecuta el comando dentro del juego como admin root.

Los plugins escriben un problema una sola vez en el registro de errores de SourceMod (`addons/sourcemod/logs/errors_<date>.log`) cuando empieza, y una línea en el registro de SourceMod (`addons/sourcemod/logs/L<date>.log`) cuando se resuelve, para que un sitio caído no llene los registros. Los archivos de estadísticas de `l4d2_playstats` están en la misma carpeta `addons/sourcemod/logs/`, o en `addons/sourcemod/logs/<l4d2_server_id>/` cuando ese ajuste está definido.

## Solución de problemas

| Lo que ves | Causa y solución |
|---|---|
| `sm_playstats_test` es un comando desconocido | `l4d2_playstats_sync.smx` no está cargado. Verifica que esté en `addons/sourcemod/plugins/optional/`, y busca su error en `sm plugins list`. Con L4D2 Competitive Rework, revisa `cfg/sharedplugins.cfg`. |
| `sm plugins list` dice que un plugin necesita la extensión REST in Pawn (`rip.ext`) | Falta REST in Pawn, o es la versión de otro sistema. Instala el zip correcto y reinicia el servidor. |
| `sm plugins list` dice que un plugin necesita el plugin `left4dhooks` | `left4dhooks.smx` no está cargado. Instala Left 4 DHooks Direct con sus archivos gamedata. |
| `URL not set` o `Token not set` | Las líneas no se ejecutaron. Verifica que `cfg/server.cfg` termine con `exec playstats.cfg`, que las dos líneas de `cfg/playstats.cfg` no empiecen con `//`, y reinicia el servidor. |
| `Unknown identifier`, `Wrong key` o `Token not accepted` | Pega de nuevo el token desde la página del servidor en el sitio. Si se perdió la clave, haz clic allí en **Generar una nueva clave** y pega la línea nueva. |
| `Cannot reach ...` con un timeout o "Couldn't resolve host" | El servidor de juego no puede abrir el sitio. Desde la máquina del servidor de juego, ejecuta `curl -I <playstats_url>`. Revisa la dirección, el DNS, el firewall, y que el sitio esté funcionando. |
| `Cannot reach ...` con "SSL certificate problem" | El certificado del sitio no es de confianza. Usa un certificado de una autoridad pública, como Let's Encrypt; los certificados autofirmados no funcionan. Si el certificado está bien, `addons/sourcemod/configs/ripext/ca-bundle.crt` puede estar desactualizado: reemplázalo por el de la última versión de REST in Pawn. |
| `... answered HTTP 301`, `302`, `404` o `405` | La dirección no es el propio sitio, o redirige. Usa la dirección final, normalmente con `https://`: una redirección puede convertir el POST del plugin en un GET. |
| Conectado, pero no llega ningún archivo de estadísticas | Juega un mapa completo en versus. Verifica que `l4d2_playstats` esté cargado en ese modo de partida y que `sm_playstats_test` diga que la escritura de estadísticas está activada. Con `l4d2_server_id` definido, `l4d2_playstats` debe ser el de l4d2-zone-server. |
| Las partidas llegan pero no cuentan para el ranking | En el sitio, abre **Administración → Modos de juego** y mira en qué regla cae la configuración. |
| Los plugins funcionan fuera de las partidas pero se detienen cuando carga un modo de partida | No están en `cfg/sharedplugins.cfg` (consulta [Modos de partida de L4D2 Competitive Rework](#modos-de-partida-de-l4d2-competitive-rework)). |
| Confogl muestra "Tracked Server CVar ... changed" en cada mapa | El mismo ajuste está en `cfg/playstats.cfg` y bajo `confogl_addcvar`. Déjalo en un solo lugar. |
| `!ranking` abre un panel vacío | Pon en `playstats_ingame_url` una dirección HTTP simple del sitio. |
| El chat muestra la dirección IP del sitio en lugar de su nombre | Pon en `playstats_public_url` la dirección que conocen los jugadores, por ejemplo `https://stats.example.com`. |
| Los íconos de patente no aparecen | Revisa `patent_icon_enabled 1`. Después, puede que los jugadores no tengan los sprites: revisa `sv_downloadurl` y que `patent_icon_version` coincida con los nombres de los archivos. |
| Los jugadores son expulsados con "Este servidor está reservado para el partido del campeonato." | Una serie de un campeonato con **Solo los participantes pueden entrar al servidor** se está jugando ahora en este servidor, y solo los jugadores de los dos equipos y el equipo de la pestaña Servidor del campeonato pueden entrar; `sm_championship_access_status` lo muestra. Añade a la persona al equipo en el sitio o, cuando la serie está en el servidor equivocado, elige el correcto en la ventana de la serie, en la pestaña Juegos. |
| Las skins nunca aparecen | Revisa `weapon_skins_enabled 1`, que el módulo esté activado en **Administración → Módulos**, que los archivos estén en el servidor (busca `not found on the server` en el registro de errores) y en el FastDL, y que la skin se haya comprado en el sitio. |

## Qué llamadas hacen los plugins

Cada solicitud lleva el encabezado `Authorization: <playstats_token>`. Los valores SteamID64 viajan como texto.

| Plugin | Solicitud |
|---|---|
| `l4d2_playstats_sync` | `POST /api/servers/heartbeat`, `POST /api/statistics` |
| `l4d2_gameinfo_sync` | `PUT /api/game-info/configuration`, `PUT /api/game-info/round`, `PUT /api/game-info/scoreboard`, `PUT /api/game-info/players`, `PUT /api/game-info/messages`, `POST /api/game-info/events`, `POST /api/game-info/player-connection-info`, `GET /api/game-info/server-command/dequeue`, `GET /api/external-chat` |
| `l4d2_ranking` | Ninguna. Abre `ranking_motd_path` (`/` de forma predeterminada) y `ranking_commands_path` (`/commands`), cada uno con `?steamid=...`, en el juego del jugador. |
| `l4d2_show_patent_icon` | `GET /api/players/patents` |
| `l4d2_weapon_skins` | `GET /api/skins`, `GET /api/players/skins`, `GET /api/players/{id}/wallet`, `POST /api/players/{id}/skins/equip` |
| `l4d2_bans` | `POST /api/bans/connections` cuando un jugador se conecta, `POST /api/bans` y `POST /api/bans/lift` cuando el servidor banea o desbanea, `GET /api/bans/{id}` para `sm_playstats_ban_sync` |
| `l4d2_server_redirect` | `GET /api/servers`, solo cuando los dos equipos están completos y suficientes jugadores esperan como espectadores |
| `l4d2_admins` | `GET /api/server-administrators` cuando empieza el mapa, cada cinco minutos y con `sm_playstats_admins_sync` |
| `l4d2_shared_queue` | `POST /api/queue/connections` y `POST /api/queue/disconnections` para cada jugador, `PUT /api/queue/players` cuando carga y cada `l4d2_shared_queue_sync_interval` segundos, `PUT /api/queue/teams` cuando empieza una nueva partida, `PUT /api/queue/winner` al final de cada mapa, `POST /api/queue/reorganize` al comienzo de una nueva partida |
| `l4d2_championship_access` | `GET /api/championship-access` cuando se ejecutan los archivos de configuración, cada 30 segundos, y cuando se conecta un jugador que no está en la lista mientras el servidor está reservado |
| `l4d2_broadcast_accounts` | `GET /api/broadcast-accounts` cuando se ejecutan los archivos de configuración, cuando el servidor sale de la hibernación y cada cinco minutos |
| `l4d2_clip` | `POST /api/clips` cuando un jugador escribe el comando, y `PUT /api/clips/{id}/camera` una vez, después del último segundo que el clip puede tener |
| `l4d2_abandon` | `GET /api/abandons/settings` cuando empieza un mapa, y `POST /api/abandons` cuando un jugador no volvió a tiempo |
| `l4d2_incidents` | `GET /api/incidents/settings` cuando empieza un mapa y cuando empieza una ronda, y `POST /api/incidents` 15 segundos después de una incidencia |
| `l4d2-anti-cheat` (aparte, 1.7.0 o posterior, con `l4d2_web_url` y `playstats_token`; 1.8.0 o posterior para el `enforce` de los campeonatos) | `GET /api/anti-cheat-access/server`, `PUT /api/anti-cheat-access/server/mode`, `POST /api/anti-cheat-access/server/{list}`, `DELETE /api/anti-cheat-access/server/{list}?player=<steamid>` |

El heartbeat se envía cuando se ejecutaron los archivos de configuración, luego cada 30 segundos mientras el servidor no está hibernando, y justo después de que cambia `playstats_url` o `playstats_token`. Solo hay un heartbeat en curso a la vez, con los timeouts por defecto de REST in Pawn (10 segundos para conectar, 30 en total). Lleva el valor de `l4d2_server_id` como `serverId`, que el sitio compara con el identificador del token.

Los archivos de estadísticas se leen de `addons/sourcemod/logs/`, o de `logs/<l4d2_server_id>/` cuando ese ajuste está definido, y se envían de uno en uno, dos segundos después de cada fin de ronda, cuando `l4d2_playstats` ya escribió el archivo, y diez segundos después de cada inicio de ronda. Cuando el sitio no responde, los archivos se quedan en el servidor y se intentan de nuevo en el siguiente inicio o fin de ronda. Un archivo para el que el sitio respondió "not ready" se vuelve a enviar solo después de que cambia, o después de 30 minutos. Un archivo se borra del servidor de juego solo cuando el sitio lo indica.

`l4d2_gameinfo_sync` envía los datos en vivo cada 5 segundos, con un timeout de conexión de 3 segundos y un timeout total de 5 segundos. Una solicitud de configuración, ronda, marcador, jugadores, chat del sitio o comandos no se envía mientras la anterior del mismo tipo sigue esperando, así que un sitio lento no las acumula. Cuando un módulo está desactivado en el sitio, sus solicitudes reciben `404` y los plugins las ignoran; el plugin de skins lo registra una sola vez.

`l4d2_server_redirect` comprueba los equipos cada `l4d2_redirect_interval` segundos. Llama al sitio solo cuando los dos equipos están completos con jugadores humanos (`survivor_limit` supervivientes y `z_max_player_zombies` infectados) y al menos `l4d2_redirect_min_spectators` espectadores humanos esperan, una solicitud a la vez, con un timeout de conexión de 3 segundos y un timeout total de 5 segundos. De la respuesta toma los otros servidores del sitio que tienen dirección y plazas libres, en línea o no (un servidor vacío hiberna y deja de enviar el heartbeat, así que aparece desconectado; uno que nunca se conectó queda fuera) (dos equipos del `teamSize` que informa el sitio, 4 cuando no se sabe, menos los jugadores conectados allí) y muestra el que tiene más plazas libres, el primero de la lista del sitio en caso de empate, solo a los espectadores: su nombre y cuántos jugadores tiene en una línea corta y, en la línea de abajo, solo el `connect <dirección>` para escribir en la consola. No abre la ventana de conexión. Cada jugador lo ve una sola vez: el plugin guarda las cuentas de Steam que ya lo recibieron hasta que se cargue de nuevo o el servidor se reinicie, y no llama al sitio mientras todos los espectadores que esperan ya lo vieron. El servidor se reconoce por `l4d2_server_id`, o por el identificador de `playstats_token` cuando ese ajuste está vacío, así que nunca se muestra a sí mismo. Cuando el sitio no responde, o el módulo del servidor en vivo está apagado, no muestra nada. Desde la 1.3.0, con `l4d2_broadcast_accounts` cargado, la cuenta de transmisión del servidor no cuenta entre los espectadores que esperan y no recibe el aviso de otro servidor.

`l4d2_shared_queue` mantiene las reglas de `l4d2_queue` y lleva la cola misma al sitio. Envía cada cambio en orden, una solicitud a la vez, con 3 segundos de límite para conectar y 5 en total; cada respuesta trae la cola de este servidor, los jugadores cuyo último servidor es este, en el orden de la cola compartida, con los segundos que les quedan a los que salieron. El plugin también aplica cada cambio al instante en su propia copia, así `!fila`, `!vaga` y los equipos nunca esperan al sitio. Cuando el sitio no responde, los cambios esperan y se envían de nuevo cada 10 segundos, hasta 256; cuando el sitio responde un error, como `404` con el módulo apagado, el cambio se descarta y el servidor mantiene una cola propia hasta que el módulo se encienda de nuevo. Al comienzo de una nueva partida, pone a los ganadores al principio y a los perdedores, mezclados, al final de su propia copia, como hace `l4d2_queue`, y envía ese orden al sitio, así los ganadores van al principio de la cola compartida y los perdedores al final. Cuando el sitio vuelve después de una falla, el plugin envía primero los jugadores de este servidor en el orden de su copia, así una cola que el sitio descartó vuelve en el mismo orden. Un jugador que pasa de un servidor al otro conserva su lugar: el sitio cuenta al jugador como conectado al último servidor que lo dijo, y una desconexión del servidor anterior que llegue después no inicia el tiempo de salida. Un jugador que ningún servidor menciona durante dos minutos, como cuando un servidor se detiene, cuenta como ido y deja la cola después de otros `l4d2_shared_queue_disconnect_timeout` segundos. Los jugadores se identifican por su SteamID64. El plugin no guarda archivo: sin el sitio, la cola empieza vacía cuando el servidor se reinicia. Con el sitio, los equipos y el ganador de la última partida vuelven después de un reinicio, durante una hora.

Desde la 1.1.0 la cola queda apagada mientras `l4d2_championship_access` reserva el servidor para un partido de campeonato (`l4d2_championship_game` vale `1`), y hasta que ese juego termina en el servidor: el plugin no mueve a nadie, ni al comienzo de cada juego ni con `!vaga`, así cada equipo elige quién juega y cambia jugadores desde el menú de equipos; `!fila` y `!vaga` solo lo avisan. El resultado de un juego de campeonato tampoco cambia la cola. Los jugadores siguen entrando y saliendo de la cola a medida que se conectan y se desconectan.

Desde la 1.2.0, con `l4d2_broadcast_accounts` cargado, la cuenta de transmisión del servidor nunca entra en la cola: `!fila` no la lista, el plugin no la mueve a un equipo y no cuenta como jugador para el aviso de `!vaga`. Sin ese plugin, la cola funciona como antes.

`l4d2_championship_access` pregunta al sitio si este servidor está reservado para un partido de campeonato. La respuesta es `{"active":true,"championship":"<nombre>","series":12,"firstMap":"c1m1_hotel","players":["7656...", ...]}`, con el SteamID64 de los jugadores de los dos equipos de la serie y del equipo del campeonato, o `{"active":false,"championship":null,"players":[]}`. El sitio dice `active` solo mientras las reglas de una serie de un campeonato en curso valen para este servidor y el campeonato tiene **Solo los participantes pueden entrar al servidor** activado; con el módulo Campeonatos apagado siempre dice `false`. Mientras está activo, el plugin expulsa a todo jugador humano que no está en la lista, incluso a los que ya estaban en el servidor, con el texto `ReservedServer` de sus traducciones, y escribe cada expulsión y cada cambio de estado en el registro de SourceMod. Los bots y SourceTV quedan fuera, y un jugador cuya cuenta de Steam aún no se confirmó se verifica en cuanto se confirma. Cuando `playstats_url` está vacío, el sitio no responde o responde un error, como `401` por un token equivocado, el plugin deja el servidor abierto a todos: nunca reserva el servidor sin una respuesta del sitio. Con el servidor ya reservado, desde la versión 1.1.1, la última respuesta sigue valiendo hasta 10 minutos, para que una falla corta o una actualización del sitio no abra el servidor en medio del partido; se abre cuando el sitio dice que el partido terminó, o después de esos 10 minutos. Desde la 1.1.2 la solicitud se rinde después de 3 segundos para conectar o 5 en total, solo una está en camino a la vez, y una respuesta sin `players` cuenta como falta de respuesta. Los administradores del sitio no entran por ser administradores: solo entra el equipo del campeonato.

`firstMap` es el primer mapa de la campaña del primer juego, y solo viene mientras ningún juego de la serie empezó y esa campaña está elegida. Desde la 1.1.0 el plugin cambia a él una vez por serie, 10 segundos después de un aviso en el chat: una partida de otras personas que las reglas del campeonato interrumpieron termina ahí, y el servidor espera el juego en el ready-up. No toca el mapa cuando ya es el correcto, ni cuando solo participantes están jugando una partida que ya empezó. El cambio llega como mínimo 15 segundos después de cargar un mapa, y necesita el modo de partida que carga el plugin: en un servidor vacío y sin modo de partida, ocurre después de que alguien carga el modo. Cuando el mapa no está en el servidor, el plugin lo escribe en el registro de errores y no cambia nada.

Mientras el servidor está reservado, la cvar `l4d2_championship_game` vale `1`, para que la lean otros plugins, como `l4d2_shared_queue`, que entonces no toca los equipos, y `l4d2_connect_announce` de l4d2-zone-server, que entonces se queda callado; y el juego no anuncia en el chat la salida de un jugador expulsado.

`l4d2_broadcast_accounts` pregunta al sitio cuál es la cuenta de transmisión de este servidor. La respuesta es `{"accounts":["7656..."]}`, con el SteamID64 de la cuenta elegida en **Cuenta de transmisión (opcional)** en la página del servidor, o `{"accounts":[]}` cuando el servidor no tiene ninguna. No necesita ningún módulo del sitio. El plugin guarda la respuesta en `addons/sourcemod/data/l4d2_broadcast_accounts_<puerto>.txt` y usa esa copia mientras el sitio no responde. Por sí solo no les hace nada a los jugadores: los otros plugins le preguntan si un cliente es la cuenta de transmisión con la función nativa `L4D2Broadcast_IsBroadcastAccount(client)` de `scripting/include/l4d2_broadcast_accounts.inc`, que solo es verdadera después de que Steam confirma la cuenta. Todos la usan de forma opcional y funcionan como antes sin él: `l4d2_shared_queue` 1.2.0 y `l4d2_server_redirect` 1.3.0 de aquí, `l4d2_afk_to_spec` de l4d2-zone-server, que no la cuenta como alguien que espera una plaza, y `l4d2_stream_camera` de L4D2 Match Stream, que dirige la cámara de esa cuenta. El sitio también añade la cuenta de transmisión del servidor a los `players` de `GET /api/championship-access`, así `l4d2_championship_access` no la expulsa de un servidor reservado.

Desde la 1.2.0 el plugin también actúa sobre la propia cuenta. Cuando la cuenta cambia de equipo (`player_team`), vuelve a los espectadores en el frame siguiente, sea quien sea que la movió: la propia cuenta, un comando como `sm_swapto` u otro plugin. Y cada 5 segundos el plugin comprueba si hay otro humano conectado: después de `l4d2_broadcast_alone_timeout` segundos sin ninguno, desconecta la cuenta con el motivo `The server has no players` y lo registra en el log de SourceMod. El programa que transmite sale solo cuando la partida termina, así que esto sirve para una cuenta que se quedó atrás. Mantén el valor por encima del tiempo que ese programa espera para salir (5 minutos en L4D2 Match Stream), o la cuenta vuelve hasta que el programa desiste.

`l4d2_clip` envía `{"communityId":"7656...","name":"...","team":2,"description":"..."}`, una solicitud a la vez para cada jugador; desde la 1.0.1 la siguiente de ese jugador espera 3 segundos después de una respuesta, o el `waitInSeconds` de un `Cooldown`, y hasta entonces responde el propio plugin. La respuesta es `{"status":"Created","id":12,"secondsBefore":45,"secondsAfter":15,"cameraBefore":120,"cameraAfter":60}`, u otro `status` con el motivo: `NoBroadcast`, `Cooldown` (con `waitInSeconds`), `LimitReached` (con `maximum`) o `SpectatorsNotAllowed`; `404` quiere decir que el módulo está desactivado. Con `l4d2_broadcast_accounts` cargado, el plugin comprueba cada segundo a quién mira la cuenta de transmisión y, después del clip, envía los tramos de los `cameraBefore` y `cameraAfter` segundos alrededor del comando, en segundos desde él: `{"stretches":[{"communityId":"7656...","from":-40,"to":12.5}]}`.

`l4d2_abandon` envía `{"communityId":"7656...","name":"...","map":"...","kind":"Quit","secondsAgo":300}`, donde `kind` es `Quit`, `Spectators`, `Away` o `ConnectionLost`. La respuesta es `{"outcome":"Applied","step":1,"points":150,"banInHours":48}`; `outcome` también puede ser `Recorded` (el módulo solo registra), `Repeated` (el mismo abandono ya se envió) o `Excused` (el jugador ya estaba baneado). Mientras el sitio no responde, lo envía de nuevo cada 30 segundos. `sm_abandon_status`, en la consola del servidor, muestra quién tiene que quedarse en la partida y quién está fuera. Cuando sale el último jugador, quien todavía tenía que volver queda guardado en `addons/sourcemod/data/l4d2_abandon_<puerto>.txt`, para un servidor que se reinicia cuando se vacía.

Desde la 1.0.3 un lugar cuenta como ocupado después de 3 segundos en el equipo. Mientras todos los lugares de los dos equipos están ocupados, el jugador que está fuera del equipo y en el servidor no tiene adónde volver, sea cual sea el motivo de la salida: el plugin deja de esperar, no le pide que vuelva, y el tiempo no vuelve si un lugar se abre después. Quien toma un lugar de una partida en curso, con o sin `!accept`, tiene que quedarse desde entonces, y quien lo toma de nuevo empieza con el tiempo entero. Pasar a los espectadores por una configuración del propio juego cuenta como `!s`: un lerp que `lerpmonitor` rechazó, tasas que `ratemonitor` rechazó (con `rm_countermeasure 2`), ambos reconocidos porque el jugador es movido en el mismo instante en que llegan sus configuraciones, y la tercera persona que `l4d_thirdpersonshoulderblock` bloquea, que el plugin pregunta al juego del jugador (`c_thirdpersonshoulder`). Los tres son opcionales y se leen donde están cargados; ser movido por un administrador o por un mix sigue sin ser abandono.

`l4d2_incidents` envía `{"communityId":"7656...","name":"...","map":"...","kind":"TeamDamage","secondsAgo":15,"details":{...}}`, donde `kind` es `TeamDamage`, `Death` o `Fall`. Cuenta el daño que llegó a la vida, desde que la ronda empieza, y guarda la cuenta por SteamID64. Los disparos se bloquean antes de convertirse en daño, porque `l4d2_godframes_control_merge` aplica el daño de las escopetas de una forma que ningún plugin puede bloquear. Una muerte cuenta cuando ningún jugador y ningún infectado la causó: una caída, un `trigger_hurt`, un comando kill o daño propio; quien ya estaba caído queda fuera. La respuesta es `{"outcome":"Recorded","id":1,"clipId":0,...}`. Mientras el sitio no responde, lo envía de nuevo cada 30 segundos, y lo que queda al descargarse el plugin se guarda en `addons/sourcemod/data/l4d2_incidents_<puerto>.json`.

El código compartido está en `scripting/include/l4d2_playstats_hub.inc`: las cvars compartidas, la solicitud con el token (`PlayStatsHub_CreateShortRequest` se rinde después de 3 segundos para conectar o 5 en total), la dirección del sitio como la muestra el chat, y el heartbeat.

## Compilación

Solo necesitas esto para modificar los plugins. El compilador es `spcomp`, del paquete de SourceMod (`addons/sourcemod/scripting/`). Los plugins del repositorio se compilan con **SourceMod 1.12.0.7260**; descarga esa versión de <https://github.com/alliedmodders/sourcemod/releases/tag/1.12.0.7260> y descomprímela en `plugins/.sourcemod/` (ignorada por Git), o indícala con `SPCOMP`.

Windows:

```powershell
./build.ps1
./build.ps1 -Spcomp "C:\sourcemod\addons\sourcemod\scripting\spcomp.exe"
```

Linux y macOS:

```bash
./build.sh
SPCOMP=~/sourcemod/addons/sourcemod/scripting/spcomp64 ./build.sh
```

Ambos compilan cada archivo `.sp` de `left4dead2/addons/sourcemod/scripting/` directamente en `left4dead2/addons/sourcemod/plugins/`, y `l4d2_abandon`, `l4d2_broadcast_accounts`, `l4d2_championship_access`, `l4d2_clip`, `l4d2_incidents`, `l4d2_playstats_sync`, `l4d2_ranking`, `l4d2_server_redirect`, `l4d2_shared_queue` y `l4d2_show_patent_icon` en su carpeta `optional/`. Haz commit de los archivos `.smx` junto con las fuentes. Los archivos include estándar de SourceMod se toman de la carpeta `include` que está junto al compilador; define `SOURCEMOD_INCLUDE` si están en otro lugar.

La compilación es reproducible: las mismas fuentes y el mismo compilador dan los mismos bytes en Windows y en Linux. Para lograrlo, los scripts compilan en una carpeta temporal con rutas de include relativas, fijan la fecha y la hora de compilación que SourceMod incluye (`__DATE__` y `__TIME__`), escriben los plugins sin comprimir (`-z0`, porque zlib no comprime igual en todos los sistemas) y cada plugin define el tamaño de su pila con `#pragma dynamic` (si no, la estimación del compilador cambia de una ejecución a otra). Cada plugin también se compila una vez con `-E`, así que cualquier advertencia hace fallar la compilación.

`./build.sh --check` (o `./build.ps1 -Check`) compila en la carpeta temporal y falla si un `.smx` del repositorio falta, es distinto del resultado, no tiene fuente, o no está en su carpeta. El workflow `Plugins` lo ejecuta en cada push y pull request que toca `plugins/`, con SourceMod 1.12.0.7260 verificado con su SHA-256, y guarda la carpeta `left4dead2` como artefacto de la ejecución. El workflow de versiones ejecuta la misma verificación y empaqueta la carpeta `left4dead2` del repositorio, esta guía, la licencia y el aviso en `l4d2-playstats-hub-plugins.zip`.

Reglas del código: comentarios solo para el porqué que el código no muestra, constantes como `#define` al inicio del archivo, y los archivos include de terceros se quedan exactamente como vinieron.

## Probado en un servidor de juego

Los plugins funcionan en los servidores de juego de [l4d2.com.br](https://l4d2.com.br/), servidores Linux basados en L4D2 Competitive Rework. Algunos de ellos también se probaron en un servidor de juego local en Windows con ZoneMod, con bots en el lugar de la mayoría de los jugadores. La compilación se verifica en Windows y en Linux, y los plugins compilan sin advertencias. Aún sin probar: un servidor sin L4D2 Competitive Rework. El texto exacto de los mensajes propios de SourceMod puede cambiar con su versión, así que esta guía los describe en lugar de citarlos.

## Licencia

Los plugins se publican bajo la [GNU General Public License, versión 3](LICENSE), como exige SourceMod. [NOTICE.md](NOTICE.md) lista los archivos include de terceros y de dónde vienen.
