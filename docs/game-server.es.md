# Conectar un servidor de juego

🌐 [English](game-server.md) | [Português](game-server.pt.md) | **Español**

Cómo hacer que un servidor de Left 4 Dead 2 envíe sus partidas a tu sitio, paso a paso. Repites estos pasos para cada servidor de juego; un sitio puede recibir cualquier cantidad de ellos. Cada ajuste, comando y archivo se describe en detalle en [la guía de los plugins](../plugins/README.es.md).

## Contenido

- [Lo que necesita el servidor de juego](#lo-que-necesita-el-servidor-de-juego)
- [Paso 1: registra el servidor en el sitio](#paso-1-registra-el-servidor-en-el-sitio)
- [Paso 2: instala REST in Pawn](#paso-2-instala-rest-in-pawn)
- [Paso 3: copia los plugins](#paso-3-copia-los-plugins)
- [Paso 4: define la dirección y el token](#paso-4-define-la-dirección-y-el-token)
- [Paso 5: carga los plugins en tus modos de partida](#paso-5-carga-los-plugins-en-tus-modos-de-partida)
- [Paso 6: verifica la conexión](#paso-6-verifica-la-conexión)
- [Varios servidores de juego en una instalación](#varios-servidores-de-juego-en-una-instalación)
- [Opcional: skins de armas e íconos de patente](#opcional-skins-de-armas-e-íconos-de-patente)
- [Opcional: el plugin del Anti-Cheat](#opcional-el-plugin-del-anti-cheat)
- [El ranking dentro del juego](#el-ranking-dentro-del-juego)
- [El mix por el ranking de la comunidad](#el-mix-por-el-ranking-de-la-comunidad)
- [Qué significa cada estado](#qué-significa-cada-estado)
- [Actualizar los plugins](#actualizar-los-plugins)
- [Si vienes de la configuración anterior](#si-vienes-de-la-configuración-anterior)
- [Si algo sale mal](#si-algo-sale-mal)

## Lo que necesita el servidor de juego

Los plugins están hechos para servidores basados en [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework), como los servidores ZoneMod. Competitive Rework ya trae casi todo lo que necesitan:

| Requisito | Por qué | Viene con Competitive Rework |
|---|---|---|
| SourceMod 1.12 o más reciente | Ejecuta los plugins. | Sí |
| Extensión [REST in Pawn](https://github.com/ErikMinekus/sm-ripext/releases) | Permite que los plugins llamen al sitio. | **No: paso 2** |
| [Left 4 DHooks Direct](https://github.com/SilvDev/Left4DHooks/releases) (`left4dhooks`) | Lo usan los plugins de partida en vivo, ranking y patentes. | Sí |
| Plugin `l4d2_playstats` | Escribe el archivo de estadísticas de cada mapa. | Sí |
| `readyup`, `pause`, `l4d_boss_percent`, `l4d2_hybrid_scoremod`, `l4d2_skill_detect` | Opcional: más detalles en la partida en vivo. | Sí |

En un servidor sin Competitive Rework, instala primero SourceMod 1.12 y Left 4 DHooks Direct; las estadísticas necesitan `l4d2_playstats`, que solo viene con Competitive Rework. La lista completa, con enlaces, está en [los requisitos de la guía de los plugins](../plugins/README.es.md#requisitos).

## Paso 1: registra el servidor en el sitio

1. Inicia sesión en el sitio como administrador.
2. Abre **Administración → Servidores de juego**.
3. Haz clic en **Añadir**, escribe un nombre y haz clic en **Guardar**.

El sitio muestra dos líneas con la dirección del sitio y el token de este servidor:

```text
playstats_url "https://stats.example.com"
playstats_token "my-server:3f9c…"
```

Cópialas ahora. La clave dentro del token se muestra una sola vez. Si la pierdes, haz clic en **Generar una nueva clave** en la misma página; la clave anterior deja de funcionar en el acto.

## Paso 2: instala REST in Pawn

1. Descarga el último `sm-ripext-<version>-linux.zip` (servidor Linux) o `sm-ripext-<version>-windows.zip` (servidor Windows) de las [versiones de REST in Pawn](https://github.com/ErikMinekus/sm-ripext/releases).
2. Extráelo en la carpeta `left4dead2` del servidor, la que tiene `gameinfo.txt`. Agrega `addons/sourcemod/extensions/rip.ext.so` (o `.dll`) y `addons/sourcemod/configs/ripext/ca-bundle.crt`.

Sáltate este paso si `sm exts list`, en la consola del servidor, ya muestra `REST in Pawn`.

## Paso 3: copia los plugins

Consigue los plugins de una de estas dos formas:

- descarga `l4d2-playstats-hub-plugins.zip` de la [página de versiones](https://github.com/altair-sossai/l4d2-playstats-hub/releases) y extráelo, o
- descarga o clona [este repositorio](https://github.com/altair-sossai/l4d2-playstats-hub) y abre su carpeta `plugins`.

Ambos tienen una carpeta llamada `left4dead2` con la misma estructura que la carpeta del juego del servidor. **Copia todo lo que hay dentro de esa carpeta `left4dead2` en la carpeta `left4dead2` del servidor.** Cada archivo queda en su lugar:

| Archivo | Qué es |
|---|---|
| `addons/sourcemod/plugins/*.smx` | `l4d2_gameinfo_sync`, `l4d2_weapon_skins`, `l4d2_bans` y `l4d2_admins`. |
| `addons/sourcemod/plugins/optional/*.smx` | `l4d2_playstats_sync`, `l4d2_ranking`, `l4d2_show_patent_icon`, `l4d2_server_redirect`, `l4d2_shared_queue`, `l4d2_championship_access`, `l4d2_broadcast_accounts`, `l4d2_clip`, `l4d2_abandon` y `l4d2_incidents`, que cargan los modos de partida. |
| `addons/sourcemod/scripting/` | Sus fuentes, solo para compilar. |
| `addons/sourcemod/translations/` | Los textos del chat. |
| `addons/sourcemod/configs/weapon_skins.cfg` | Las armas y skins del plugin de skins. |
| `cfg/playstats.cfg` | Tus ajustes. Lo editas en el siguiente paso. |

Los plugins de `optional/` solo se cargan con un modo de partida (paso 5), que es donde los servidores con Competitive Rework ya los guardan. Para que el sitio vea el servidor mientras no se juega ninguna partida, el paso 4 también carga `l4d2_playstats_sync` desde `cfg/server.cfg`.

`l4d2_playstats_sync.smx` es el único que todo servidor necesita. Borra el `.smx` de los plugins que no quieras:

| Plugin | Qué hace | Módulo del sitio |
|---|---|---|
| `l4d2_playstats_sync` | Envía los archivos de estadísticas y le avisa al sitio que el servidor está activo. | Siempre necesario |
| `l4d2_gameinfo_sync` | Envía la partida en vivo: marcador, jugadores, eventos y chat. | Servidor en vivo |
| `l4d2_ranking` | Abre el ranking dentro del juego con `!ranking`, y los comandos del servidor con `!comandos` o `!commands`. | Ranking |
| `l4d2_show_patent_icon` | Muestra el ícono de patente de cada jugador en el juego. | Ranking |
| `l4d2_weapon_skins` | Aplica las skins de armas que tienen los jugadores. | Tienda de skins de armas |
| `l4d2_bans` | Envía los baneos del servidor al sitio y mantiene fuera a los jugadores baneados. | Baneos |
| `l4d2_server_redirect` | Cuando los dos equipos están llenos y hay jugadores esperando como espectadores, avisa a los espectadores en el chat de otro servidor del sitio con plazas libres. Los jugadores de los otros servidores vienen de su `l4d2_gameinfo_sync`. | Servidor en vivo |
| `l4d2_shared_queue` | Mantiene una sola cola de jugadores para todos los servidores de juego del sitio, con las reglas de `l4d2_queue`: los ganadores se quedan al principio y los perdedores van al final, también cuando cambian de servidor. Cárgalo en lugar de `l4d2_queue`, nunca los dos. | Cola compartida |
| `l4d2_admins` | Da a los administradores elegidos en el sitio sus flags de SourceMod en el servidor, en lugar de `admins_simple.ini`. | Administradores de los servidores |
| `l4d2_championship_access` | Durante un partido de campeonato, expulsa del servidor del partido a quien no es jugador de los dos equipos ni del equipo del campeonato. | Campeonatos |
| `l4d2_broadcast_accounts` | Les dice a los otros plugins qué cuenta de Steam transmite las partidas del servidor desde dentro del juego, la elegida en la página del servidor en el sitio, para que la cola y el conteo de los espectadores que esperan la dejen fuera. Mantiene esa cuenta entre los espectadores y la desconecta cuando no queda ningún jugador en el servidor. Solo para un servidor con cuenta de transmisión. | Ninguno |
| `l4d2_clip` | Guarda un momento de la transmisión en vivo de la partida como un clip del jugador en el sitio, con `!clip`. Solo para un servidor con las partidas transmitidas en YouTube. | Clips |
| `l4d2_abandon` | Avisa al sitio quién dejó una partida en curso y no volvió a tiempo, y da a los jugadores `!sub`, `!accept` y `!endmatch`. El sitio quita la experiencia y banea. | Abandonos de partida |
| `l4d2_incidents` | Suma lo que cada jugador le hace a su propio equipo en la ronda, avisa y, en el límite, impide que sus disparos lo hieran. Cuenta al sitio cada caso, y cada muerte sin nadie detrás. | Incidencias |

## Paso 4: define la dirección y el token

1. Abre `cfg/playstats.cfg` en el servidor.
2. Pega las dos líneas del paso 1 donde el archivo dice `Paste the two lines here`.
3. Abre `cfg/server.cfg` y agrega estas líneas al final:

   ```text
   exec playstats.cfg
   sm plugins load optional/l4d2_playstats_sync.smx
   ```

Es todo lo que debes cambiar. El resto de `cfg/playstats.cfg` lista todos los demás ajustes de los catorce plugins, desactivados con `//` y con su valor por defecto; cada uno tiene una explicación encima.

`cfg/playstats.cfg` también activa `sm_stats_writestats 1`, que hace que `l4d2_playstats` escriba los archivos de estadísticas. Su valor por defecto es `0`, y los modos de partida ZoneMod de Competitive Rework no lo cambian. Si tus modos de partida ya lo definen con `confogl_addcvar`, borra esa línea de `cfg/playstats.cfg`.

Cada ajuste va en un solo lugar: `cfg/playstats.cfg` para los que son iguales en todos los modos de partida, o `confogl_addcvar` en un modo de partida para uno que debe ser distinto. Nunca definas `playstats_url` ni `playstats_token` con `confogl_addcvar`: Confogl muestra en el chat el valor anterior y el nuevo de los ajustes que vigila, y los jugadores verían el token.

## Paso 5: carga los plugins en tus modos de partida

Cuando se carga un modo de partida de Competitive Rework, este descarga todos los plugins y carga solo los de sus listas. La lista compartida por todos los modos es `cfg/sharedplugins.cfg`. Agrégale estas líneas, dejando fuera los plugins que borraste:

```text
sm plugins load optional/l4d2_playstats_sync.smx
sm plugins load l4d2_gameinfo_sync.smx
sm plugins load optional/l4d2_ranking.smx
sm plugins load optional/l4d2_show_patent_icon.smx
sm plugins load l4d2_weapon_skins.smx
sm plugins load l4d2_bans.smx
sm plugins load optional/l4d2_server_redirect.smx
sm plugins load l4d2_admins.smx
```

Con el módulo Cola compartida, cambia también `sm plugins load optional/l4d2_queue.smx` en el `shared_plugins.cfg` de tus modos de partida por `sm plugins load optional/l4d2_shared_queue.smx`, y los ajustes `l4d2_queue_*` por los `l4d2_shared_queue_*` con el mismo valor. Los dos plugins de cola nunca deben cargarse juntos, y todos los servidores deben usar el mismo `l4d2_shared_queue_disconnect_timeout`.

Con el módulo Campeonatos, cuando un campeonato debe reservar el servidor de sus partidos a los jugadores de los dos equipos y a su equipo (**Solo los participantes pueden entrar al servidor** en su pestaña Servidor), añade también `sm plugins load optional/l4d2_championship_access.smx` a `cfg/sharedplugins.cfg`. No tiene ajustes propios. Consulta [Cómo funcionan las reglas](manual/championships.es.md#cómo-funcionan-las-reglas).

Cuando el servidor tiene una cuenta de transmisión (**Cuenta de transmisión (opcional)** en la página del servidor, consulta [La página de un servidor](manual/administration.es.md#la-página-de-un-servidor)), añade también `sm plugins load optional/l4d2_broadcast_accounts.smx`, antes de la línea de `l4d2_shared_queue`. Lee la cuenta del sitio y les dice a los otros plugins qué jugador es: `l4d2_shared_queue` la deja fuera de la cola y de los equipos, y `l4d2_server_redirect` no la cuenta como espectador que espera. Su único ajuste es `l4d2_broadcast_alone_timeout`, en `cfg/playstats.cfg`: los segundos que la cuenta se queda sola en el servidor antes de ser desconectada (600 por defecto, 0 nunca).

Con el módulo Clips, en un servidor con las partidas transmitidas en YouTube, añade también `sm plugins load optional/l4d2_clip.smx`, después de la línea de `l4d2_broadcast_accounts`, que le dice a quién mostraba la transmisión. No tiene ajustes propios: la duración de los clips y los límites están en **Administración > Clips**. Consulta [Clips](manual/clips.es.md).

Con el módulo Abandonos de partida, añade también `sm plugins load optional/l4d2_abandon.smx`, después de la línea de `l4d2_broadcast_accounts`. No tiene ajustes propios: los tiempos, los castigos y si ya castiga están en **Administración > Abandonos de partida**. Con `l4d2_afk_to_spec`, `l4d2_early_victory` y `l4d2_vote_kick` de [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) cargados, también sabe a quién movieron por ausencia, cuándo una partida se decidió antes y a quién expulsaron por voto. Consulta [Reglas, abandonos de partida e incidencias](manual/rules.es.md).

Con el módulo Incidencias, añade también `sm plugins load optional/l4d2_incidents.smx`, después de la línea de `l4d2_clip`. Necesita `readyup` y no tiene ajustes propios: los límites, los castigos y lo que se registra están en **Administración > Incidencias**.

Luego reinicia el servidor de juego.

Las estadísticas se envían desde todos los modos. En el sitio, **Administración → Modos de juego** decide qué modos cuentan para el ranking.

## Paso 6: verifica la conexión

En el sitio, la página del servidor de juego se actualiza sola. En unos segundos debería decir **Conectado**, con una lista de lo que se encontró:

- Conexión con este sitio
- Plugin de envío de estadísticas cargado
- Escritura de estadísticas activada (se activa cuando un modo de partida carga `l4d2_playstats`)
- Primer archivo de estadísticas recibido (después del primer mapa completo)
- Datos de la partida en vivo llegando (cuando el módulo de servidor en vivo está activado)
- Plugin de skins de armas cargado (cuando el módulo de tienda de skins está activado)
- El ID del servidor en l4d2_server_id coincide con este servidor (solo cuando `l4d2_server_id` está definido; consulta [Varios servidores de juego en una instalación](#varios-servidores-de-juego-en-una-instalación))

También puedes verificarlo desde el servidor de juego. Escribe esto en su consola:

```text
sm exts list
sm plugins list
sm_playstats_test
```

`sm exts list` debe mostrar `REST in Pawn`, y `sm plugins list` debe mostrar los plugins que copiaste, ninguno marcado como fallido. `sm_playstats_test` responde con el nombre del servidor y del sitio, los módulos activados y los plugins cargados, o dice exactamente qué está mal. [La guía de los plugins](../plugins/README.es.md#verificar-la-instalación) explica cada respuesta.

## Varios servidores de juego en una instalación

Algunas máquinas ejecutan varios servidores de juego desde una sola copia del juego, con la misma carpeta `addons/sourcemod`, cada uno iniciado con su propio archivo de configuración (por ejemplo con `+servercfgfile server-1.cfg`). Registra cada uno en el sitio y dale a cada uno su propio token (paso 1).

También comparten la carpeta `addons/sourcemod/logs/`, donde `l4d2_playstats` escribe los archivos de estadísticas. Sin nada más, cada `l4d2_playstats_sync` envía también los archivos de los otros servidores, y sus partidas se acreditan al servidor equivocado. El ajuste `l4d2_server_id` le da a cada servidor su propia carpeta:

1. En el archivo de configuración de cada servidor, define su token y, en `l4d2_server_id`, el identificador de ese servidor en el sitio: la parte del token antes de `:`, exactamente como está.

   ```text
   // cfg/server-1.cfg
   playstats_token "server-1:3f9c…"
   l4d2_server_id "server-1"
   ```

   ```text
   // cfg/server-2.cfg
   playstats_token "server-2:8a1d…"
   l4d2_server_id "server-2"
   ```

   Deja lo que es igual para todos los servidores, como `playstats_url`, en `cfg/playstats.cfg`, y quita de ahí `playstats_token`.

2. Usa el `l4d2_playstats` de [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) (versión 1.1.5 o posterior). Con `l4d2_server_id` definido, escribe los archivos en `addons/sourcemod/logs/<identificador>/`, y `l4d2_playstats_sync` (2.0.3 o posterior) lee y envía solo esa carpeta:

   ```text
   addons/sourcemod/logs/server-1/   archivos de server-1
   addons/sourcemod/logs/server-2/   archivos de server-2
   ```

3. Reinicia los servidores mientras están vacíos.

El `l4d2_playstats` de L4D2 Competitive Rework siempre escribe en `logs/`: con él, no definas `l4d2_server_id`, o los archivos nunca se envían. Sin `l4d2_server_id`, los dos plugins usan `logs/` como antes, que es lo correcto para un solo servidor.

`sm_playstats_test` muestra la carpeta que lee. En el sitio, la página de cada servidor muestra la comprobación **El ID del servidor en l4d2_server_id coincide con este servidor**, y una alerta roja cuando el valor no es el identificador del token: dos servidores pueden tener los archivos intercambiados, lo que mezcla sus estadísticas.

`l4d2_bans` (1.0.1 o posterior) guarda los baneos que aplica en la memoria del servidor y no reescribe `cfg/banned_user.cfg`, que un servidor sobrescribiría en el otro. Los baneos quedan en el sitio, que se consulta cada vez que un jugador se conecta.

## Opcional: skins de armas e íconos de patente

Los íconos de patente y las skins de armas son archivos que no forman parte del juego, así que los jugadores los descargan de tu servidor. Están en [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets).

1. Copia sus carpetas `models/` y `materials/` en la carpeta `left4dead2` del servidor.
2. Pon `models/`, `materials/` y el contenido de `fastdl/` en un servidor web al que lleguen los jugadores (un FastDL), con la misma estructura que la carpeta del juego.
3. En `cfg/server.cfg`, define `sm_cvar sv_allowdownload 1` y `sm_cvar sv_downloadurl "<address of that folder>"`.
4. En `cfg/playstats.cfg`, activa las skins: borra el `//` delante de `weapon_skins_enabled` y ponlo en `"1"`.
5. Para mostrar también los íconos de patente, haz lo mismo con `patent_icon_enabled`.
6. Reinicia el servidor mientras está vacío.

Los detalles, y cómo verificar que los archivos se encuentran, están en [Archivos de skins de armas y de patentes](../plugins/README.es.md#archivos-de-skins-de-armas-y-de-patentes).

## Opcional: el plugin del Anti-Cheat

El plugin de anti-cheat (`l4d2-anti-cheat.smx`, versión 1.7.0 o posterior) no forma parte de este paquete: viene con el programa Anti-Cheat y su propio servicio. Conectado al sitio, lee del sitio quién debe usar el Anti-Cheat, y los cambios hechos en el juego con `!aac config` se guardan en el sitio. Consulta [Quién debe usar el Anti-Cheat](manual/anti-cheat.es.md#quién-debe-usar-el-anti-cheat). Se autentica con `playstats_token`, tanto en este sitio como en su propio servicio.

1. En el sitio, activa el módulo **Anti-Cheat** en **Administración → Módulos**.
2. Añade esta línea a `cfg/playstats.cfg`, con la misma dirección que `playstats_url`:

   ```text
   l4d2_web_url "https://stats.example.com"
   ```

3. Elige el modo que usa el servidor de juego hasta que se guarde uno en el sitio, con `anti_cheat_mode` en el `shared_cvars.cfg` de tus modos de partida, por ejemplo `confogl_addcvar anti_cheat_mode 1`.
4. Reinicia el servidor mientras está vacío.

| Ajuste | Qué significa |
|---|---|
| `l4d2_web_url` | La dirección de este sitio. El plugin llama a `<dirección>/api/anti-cheat-access/server`. |
| `anti_cheat_mode` | `0`: todos deben usar el Anti-Cheat, excepto los jugadores de la whitelist. `1`: solo los jugadores de la lista obligatoria deben usarlo (el valor predeterminado del plugin). El modo guardado en **Administración → Ajustes del Anti-Cheat** prevalece; este valor solo cuenta hasta que se guarde un modo allí. |

Con `anti_cheat_enabled 0` en los modos de partida, la versión 1.6.0 del plugin permite que los jugadores activen el Anti-Cheat en la partida con `!aac vote`; consulta [Activado por los jugadores](manual/anti-cheat.es.md#activado-por-los-jugadores).

Durante un partido de un campeonato cuya configuración hace el Anti-Cheat obligatorio para todos, el servidor del partido recibe las reglas del campeonato en lugar de las del sitio, con `"enforce": true`: la versión 1.8.0 o más nueva del plugin activa entonces la fiscalización incluso con `anti_cheat_enabled 0` y sin votación, hasta que terminan las reglas o un administrador escribe `!aac off`. Consulta [Cómo funcionan las reglas](manual/championships.es.md#cómo-funcionan-las-reglas).

Las versiones anteriores a la 1.7.0 leían el token de `l4d2_web_secret`. Ese ajuste ya no existe: bórralo de tus archivos.

Después de un cambio en el sitio, `l4d2_gameinfo_sync` ejecuta `sm_aac sync` en el servidor de juego en segundos. Sin el módulo de servidor en vivo, el plugin lee el sitio por sí mismo cada minuto. Para verificar la conexión, escribe `sm_aac sync` y luego `sm_aac list` en la consola del servidor de juego, o pregunta al sitio desde esa máquina:

```text
curl -H "Authorization: my-server:3f9c…" https://stats.example.com/api/anti-cheat-access/server
```

La respuesta trae el modo (`null` hasta que se guarde uno) y las dos listas. Mientras las reglas de un campeonato valen para ese servidor, trae `"mode": "everyone"`, los jugadores eximidos por el campeonato en `whitelist` y `"enforce": true`; los demás servidores no reciben `enforce`. `401` significa que el token está mal, y `404` que el módulo Anti-Cheat está desactivado.

### La clave de servicio del Anti-Cheat

El servicio del Anti-Cheat le pregunta a este sitio si el token de un servidor de juego es válido, y qué servidores de juego mostrar en la elección de servidor del programa Anti-Cheat. Para eso necesita una clave:

1. En el sitio, abre **Administración → Ajustes del Anti-Cheat**, pestaña **Página del Anti-Cheat**, y haz clic en **Generar clave** en el panel **Clave de servicio del Anti-Cheat**.
2. Copia la clave. Se muestra una sola vez y el sitio guarda solo un hash de ella; generar una nueva hace que la anterior deje de funcionar al instante.
3. En la configuración del servicio del Anti-Cheat, pon la clave en `Hub:ServiceKey` y la dirección de este sitio en `Hub:Url`, por ejemplo `http://127.0.0.1:5000` cuando los dos se ejecutan en la misma máquina.

El servicio envía la clave en la cabecera `Authorization: Bearer <clave>` y llama a:

| Petición | Respuesta |
|---|---|
| `POST /api/anti-cheat/servers/validate` con `{"token":"<identificador>:<clave>"}` | `200` con `publicId`, `name`, `address` y `enabled` (siempre `true`) solo para un token válido de un servidor de juego activo; `404` para un identificador desconocido, una clave equivocada o un servidor de juego desactivado, así que solo un `200` acepta el servidor. No cambia el estado del servidor de juego en el sitio. |
| `GET /api/anti-cheat/servers` | Los servidores de juego activados, con `publicId`, `name` (el hostname), `address`, `description` (el texto que el administrador escribió para los jugadores), `online`, `map`, `maxPlayers`, `inReadyUp`, y `survivors`, `infected` y `spectators` como `[{"name"}]`, sin los bots. Los campos sin valor se omiten. Los jugadores vienen de los datos del servidor en vivo, así que las listas necesitan el módulo de servidor en vivo. |

Las dos responden `401` cuando falta la clave o está mal, o cuando no se generó ninguna, y `404` cuando el módulo Anti-Cheat está desactivado. Las respuestas llevan `Cache-Control: no-store`.

## El ranking dentro del juego

`!ranking` abre el ranking de la página de inicio del sitio en el navegador del propio juego, y `!comandos` y `!commands` abren la página Comandos del sitio, `/commands` (`ranking_commands_path`). Las páginas abiertas desde el juego no muestran la invitación a votar en el ranking de la comunidad. Ese navegador es de 2012 y no se espera que abra sitios HTTPS actuales, así que dale una dirección HTTP simple de tu sitio en `cfg/playstats.cfg`:

```text
playstats_ingame_url "http://203.0.113.10:5080"
```

Cuando `playstats_ingame_url` está vacío, el plugin usa `playstats_url`. No uses una dirección HTTPS ni una que redirija a HTTPS: el panel queda vacío. [Instalar en un VPS Linux](install-linux.es.md#la-dirección-usada-dentro-del-juego) explica qué dirección usar.

La dirección que los jugadores leen en el chat (el aviso del ranking, el enlace de la tienda de skins y la dirección de un clip) y en el mensaje que recibe un jugador baneado es `playstats_public_url`; cuando está vacío, los plugins muestran `playstats_url`. Ponla cuando los plugins llegan al sitio por una dirección IP pero los jugadores lo conocen por un nombre:

```text
playstats_public_url "https://stats.example.com"
```

## El mix por el ranking de la comunidad

Con el módulo del ranking de la comunidad activado, un servidor de juego puede pedirle al sitio que divida a los jugadores en dos equipos equilibrados según su puntuación de la comunidad. El comando `!rmix` del plugin de mix lo usa.

```text
POST <playstats_url>/api/community/mix
Authorization: <el token del servidor>
{ "players": ["76561198000000001", "76561198000000002", ...] }
```

| Respuesta | Cuándo |
|---|---|
| `200` con `survivors`, `infected` y `survivorsChance` | Todos los jugadores están en el ranking de la comunidad. |
| `409` con `error: "unranked"` y `players` | Algunos jugadores no están en el ranking de la comunidad: tienen menos comparaciones que **Mínimo de comparaciones**. El mix no empieza. |
| `400` | La lista está vacía, es impar, tiene más de 16, repite un jugador o tiene un SteamID64 inválido. |
| `404` | El módulo del ranking de la comunidad está desactivado. |

El sitio prueba todas las divisiones, se queda con las que dejan los equipos más cercanos en puntuación media, mejor jugador, dispersión e incertidumbre, y sortea una de ellas, para que los mismos jugadores no caigan siempre en los mismos equipos. Qué equipo empieza como supervivientes también se sortea.

## Qué significa cada estado

| Estado | Significado | Qué hacer |
|---|---|---|
| Esperando la primera conexión | El servidor nunca llegó al sitio. | Revisa `cfg/playstats.cfg` y la línea `exec playstats.cfg`, y que `l4d2_playstats_sync.smx` esté cargado. Ejecuta `sm_playstats_test`. |
| Conectado | Llegó un heartbeat en los últimos segundos. | Nada. |
| Fuera de línea | El servidor se vio antes pero no ahora. | Normal mientras el servidor de juego está apagado, o vacío e hibernando. |
| Clave inválida | El identificador llegó con la clave equivocada. | Pega de nuevo el token, o genera una nueva clave en el sitio. |

## Actualizar los plugins

Copia la carpeta `left4dead2` nueva sobre la anterior, **excepto `cfg/playstats.cfg`**, que tiene tu dirección y tu token. Todos los demás archivos se pueden reemplazar; consulta [Actualizar](../plugins/README.es.md#actualizar) para las excepciones y un comando que omite ese archivo. Luego reinicia el servidor mientras está vacío.

## Si vienes de la configuración anterior

Si el servidor de juego usaba los plugins anteriores, quita sus ajustes, o seguirán apuntando a las direcciones antiguas:

| Ajuste anterior | Ahora |
|---|---|
| `playstats_url` apuntando a la API antigua | La dirección de este sitio |
| `playstats_access_token` | `playstats_token` |
| `l4d2_web_url`, `l4d2_web_secret` | Los plugins de PlayStats ya no los leen: usan `playstats_url` y `playstats_token`. Solo el plugin de anti-cheat todavía lee `l4d2_web_url`; desde su versión 1.7.0 usa `playstats_token` y `l4d2_web_secret` puede irse. Consulta [Opcional: el plugin del Anti-Cheat](#opcional-el-plugin-del-anti-cheat). |
| `ranking_url` | `playstats_ingame_url`, solo si el juego necesita otra dirección |
| El nombre del sitio en el aviso del ranking y la dirección del enlace de la tienda de skins (`l4d2_web_url`) | `playstats_public_url`, solo si los jugadores conocen el sitio por otra dirección |

Búscalos en `cfg/server.cfg`, en tu archivo de secretos, y en el `shared_cvars.cfg` de cada modo de partida. Los ajustes antiguos definidos con `confogl_addcvar playstats_url` también deben irse, para que `cfg/playstats.cfg` sea el único lugar de la dirección y el token. Copia los nuevos archivos `.smx` encima de los antiguos: los tres de `addons/sourcemod/plugins/optional/` reemplazan a los anteriores ahí, así que los modos de partida siguen cargándolos con las líneas que ya tienen. Si hay una copia antigua de alguno de ellos en `addons/sourcemod/plugins/` mismo, bórrala, para que haya una sola copia de cada plugin.

Para el cambio completo del sitio anterior a este, con el orden de los pasos y cómo volver atrás, consulta [Cambiar desde el sitio antiguo](switch-from-old-site.es.md).

## Si algo sale mal

| Lo que ves | Qué hacer |
|---|---|
| `sm_playstats_test` es un comando desconocido | `l4d2_playstats_sync.smx` no está cargado. Revisa la carpeta y ejecuta `sm plugins list` para ver su error. |
| Un plugin necesita REST in Pawn | Repite el paso 2 con el zip del sistema del servidor. |
| "URL not set" o "Token not set" | Las líneas no se ejecutaron. Verifica que `cfg/server.cfg` termine con `exec playstats.cfg` y que tus dos líneas de `cfg/playstats.cfg` no empiecen con `//`. |
| "Unknown identifier", "Wrong key" o "Token not accepted" | Pega de nuevo el token, o genera una nueva clave en el sitio. |
| "Cannot reach ..." | El servidor de juego no puede abrir el sitio. Prueba la dirección desde esa máquina con `curl -I`, revisa el firewall, y consulta [Solución de problemas](../plugins/README.es.md#solución-de-problemas) para los errores de HTTPS. |
| Funciona fuera de las partidas, se detiene cuando se carga un modo de partida | Haz el paso 5. |
| Conectado, pero no llega ningún archivo de estadísticas | Juega un mapa completo en versus. Verifica que `sm_playstats_test` diga que la escritura de estadísticas está activada durante la partida. Con `l4d2_server_id` definido, `l4d2_playstats` debe ser el de l4d2-zone-server; consulta [Varios servidores de juego en una instalación](#varios-servidores-de-juego-en-una-instalación). |
| Una alerta roja dice que el servidor de juego informa otro identificador en `l4d2_server_id` | `l4d2_server_id` no es el identificador del token de ese servidor. Corrige el archivo de configuración del servidor; cuando dos servidores tienen los valores del otro, sus archivos se intercambiaron y sus partidas fueron al servidor equivocado. |
| Las partidas llegan pero no cuentan para el ranking | En el sitio, abre **Administración → Modos de juego** y mira en qué regla cae la configuración. |
| `!ranking` abre un panel vacío | Pon en `playstats_ingame_url` una dirección HTTP simple del sitio. |
