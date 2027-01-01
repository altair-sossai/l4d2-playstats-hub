# Módulos

🌐 [English](modules.md) | [Português](modules.pt.md) | **Español**

Para qué sirve cada módulo de L4D2 PlayStats Hub, qué hace, quién lo usa y qué necesita. Un módulo es una función que el administrador activa o desactiva; algunas partes están siempre activas. Esta página es el resumen: cada sección lleva a la página del [manual de usuario](manual/README.es.md) con todos los detalles y todos los ajustes.

## Contenido

- [Los módulos en resumen](#los-módulos-en-resumen)
- [Activar o desactivar un módulo](#activar-o-desactivar-un-módulo)
- [Ranking y estadísticas](#ranking-y-estadísticas)
- [Servidor en vivo](#servidor-en-vivo)
- [Chat del sitio](#chat-del-sitio)
- [Comandos remotos](#comandos-remotos)
- [Tienda de skins de armas](#tienda-de-skins-de-armas)
- [Ranking de la comunidad](#ranking-de-la-comunidad)
- [Campeonatos](#campeonatos)
- [Baneos](#baneos)
- [Solicitudes de baneo](#solicitudes-de-baneo)
- [Administradores de los servidores](#administradores-de-los-servidores)
- [Clips](#clips)
- [Abandonos de partida](#abandonos-de-partida)
- [Incidencias](#incidencias)
- [Reglas](#reglas)
- [Canales de streaming](#canales-de-streaming)
- [Cola compartida](#cola-compartida)
- [Anti-Cheat](#anti-cheat)
- [Siempre activo](#siempre-activo)
  - [Servidores de juego y envío de estadísticas](#servidores-de-juego-y-envío-de-estadísticas)
  - [Notificaciones](#notificaciones)
  - [Página de comandos](#página-de-comandos)
  - [Nombres forzados](#nombres-forzados)
  - [Administración](#administración)
  - [API pública](#api-pública)
  - [Copias de seguridad](#copias-de-seguridad)
  - [Idiomas, temas y teléfonos](#idiomas-temas-y-teléfonos)

## Los módulos en resumen

| Módulo | Para qué sirve | Por defecto | Necesita | Plugin del servidor de juego |
|---|---|---|---|---|
| [Ranking y estadísticas](#ranking-y-estadísticas) | El ranking, las partidas, los jugadores y las temporadas. | Activado | | `l4d2_ranking` y `l4d2_show_patent_icon` (opcionales) |
| [Servidor en vivo](#servidor-en-vivo) | La partida en curso en cada servidor de juego. | Activado | | `l4d2_gameinfo_sync`; `l4d2_server_redirect` (opcional) |
| [Chat del sitio](#chat-del-sitio) | Escribir en el chat del juego desde el sitio. | Desactivado | Servidor en vivo | `l4d2_gameinfo_sync` |
| [Comandos remotos](#comandos-remotos) | Enviar comandos del sitio a un servidor de juego. | Desactivado | Servidor en vivo | `l4d2_gameinfo_sync` |
| [Tienda de skins de armas](#tienda-de-skins-de-armas) | Gastar las estrellas de los MVP en skins de armas. | Desactivado | Ranking y estadísticas | `l4d2_weapon_skins` |
| [Ranking de la comunidad](#ranking-de-la-comunidad) | Un segundo ranking, votado por los jugadores. | Desactivado | | Ninguno |
| [Campeonatos](#campeonatos) | Campeonatos con equipos, draft, fases y resultados. | Desactivado | | Ninguno además de las estadísticas; `l4d2_championship_access` para reservar el servidor de un partido a sus jugadores |
| [Baneos](#baneos) | Los jugadores baneados de los servidores de juego. | Desactivado | | `l4d2_bans` |
| [Solicitudes de baneo](#solicitudes-de-baneo) | Los jugadores piden un baneo, y la comunidad vota. | Desactivado | Baneos | |
| [Administradores de los servidores](#administradores-de-los-servidores) | Los administradores de los servidores de juego, con sus flags de SourceMod y su inmunidad. | Desactivado | | `l4d2_admins` |
| [Clips](#clips) | Momentos de las transmisiones en vivo, marcados por los jugadores con `!clip`. | Desactivado | Servidor en vivo | `l4d2_clip` |
| [Abandonos de partida](#abandonos-de-partida) | Castiga, por regla, a quien deja una partida y no vuelve. | Desactivado | Ranking, Bans | `l4d2_abandon` |
| [Incidencias](#incidencias) | Detiene y registra a quien hiere a su propio equipo, y registra a quien muere solo. | Desactivado | Ranking, Bans | `l4d2_incidents` |
| [Reglas](#reglas) | Una página pública con las reglas de los servidores. | Desactivado | | |
| [Canales de streaming](#canales-de-streaming) | Los canales donde los jugadores transmiten en vivo, mostrados mientras juegan. | Desactivado | | Ninguno |
| [Cola compartida](#cola-compartida) | Una sola cola de jugadores para todos los servidores de juego. | Desactivado | | `l4d2_shared_queue`, en lugar de `l4d2_queue` |
| [Anti-Cheat](#anti-cheat) | La página del Anti-Cheat y quién debe usarlo. | Desactivado | | El plugin del Anti-Cheat, un proyecto aparte |

Todo servidor de juego necesita también `l4d2_playstats_sync`, que envía los archivos de estadísticas. Los catorce plugins de este repositorio están descritos en la [guía de los plugins](../plugins/README.es.md).

## Activar o desactivar un módulo

El administrador elige los módulos en el tercer paso de la [configuración inicial](manual/first-run.es.md#paso-3-los-módulos) y, más tarde, en **Administración > Módulos** (`/admin/modules`): marca el módulo y haz clic en **Guardar**. El **?** junto a cada nombre explica qué cambia.

![Los módulos en el área de administración](images/es/admin-modules.webp)

- Un módulo desactivado desaparece de los menús, y sus páginas y su API responden como no encontradas.
- Desactivar un módulo no borra nada. Sus datos vuelven cuando se activa de nuevo.
- Un módulo cuyo requisito está desactivado se comporta como desactivado, aunque su propia casilla esté marcada.

Consulta [Administración > Módulos](manual/administration.es.md#módulos).

## Ranking y estadísticas

| | |
|---|---|
| Para qué sirve | Convierte cada partida jugada en tus servidores en un ranking, un historial y una página para cada jugador. |
| Por defecto | Activado |
| Necesita | `l4d2_playstats_sync` en los servidores de juego. Opcionales: `l4d2_ranking` para `!ranking` dentro del juego y `l4d2_show_patent_icon` para los íconos de patente. |
| Manual | [Ranking](manual/ranking.es.md), [Temporadas e historia](manual/seasons-and-history.es.md), [Patentes](manual/patents.es.md), [Partidas](manual/matches.es.md), [Jugadores](manual/players.es.md), [Modos de juego y campañas](manual/game-modes-and-campaigns.es.md), [Moderación > Castigos](manual/moderation.es.md#castigos) |

El ranking de la temporada actual abre el sitio: posición, patente, experiencia, victorias y derrotas, MVP, tank wipes, porcentaje de victorias y rage quits. Un selector abre las otras temporadas, un año entero o todo el tiempo.

![El ranking de la temporada actual](images/es/ranking.webp)

- **Visitantes y jugadores**
  - **Partidas**: todas las partidas, con el marcador de cada mapa, los jugadores y las estadísticas de cada equipo y de cada mapa.
  - **Jugadores**: la lista de jugadores, la página de cada uno (resultados, campañas, skins, con quién y contra quién juega) y la comparación de dos jugadores.
  - **Patentes**: 15 niveles, según la experiencia de la temporada.
  - **Dentro del juego**: `!ranking` abre el ranking en el navegador del propio juego.
- **Administradores**
  - Deciden qué modos de juego cuentan, qué mapas forman una campaña, cuántos puntos da cada resultado y cuánto dura una temporada.
  - Castigan a un jugador con una fecha que cuenta en la temporada, el año y todos los tiempos, editan el marcador de un mapa, cambian un jugador en una partida, eliminan un mapa o una partida completa y reconstruyen todas las partidas a partir de los archivos guardados.

![Una partida, con los equipos y el resultado de cada mapa](images/es/match.webp)

![La página de un jugador](images/es/player.webp)

Con el módulo desactivado, la primera página muestra un breve texto de bienvenida y las partidas se siguen construyendo, sin mostrarse.

## Servidor en vivo

| | |
|---|---|
| Para qué sirve | Sigue la partida en curso en cada servidor de juego, desde el navegador. |
| Por defecto | Activado |
| Necesita | `l4d2_gameinfo_sync` en los servidores de juego. Opcional: `l4d2_server_redirect`, que avisa a los espectadores de un servidor lleno de otro servidor con plazas libres. |
| Manual | [Servidor en vivo](manual/live-server.es.md), [Moderación > Conexiones de jugadores](manual/moderation.es.md#conexiones-de-jugadores) |

**Servidor**, en el menú, abre la lista de servidores de juego, o la página en vivo cuando solo hay uno.

![La página en vivo de un servidor durante una partida](images/es/server-live.webp)

- **Visitantes y jugadores**
  - El marcador, el bono, dónde aparecen el Tank y la Witch, los supervivientes con su salud y sus armas, los infectados con su clase y su daño, los espectadores.
  - Los eventos de la partida (skeets, crowns, Tank, pausas) y el chat del juego.
  - La dirección del servidor con un botón para copiarla, y el número de jugadores conectados junto al nombre del sitio en todas las páginas.
- **Administradores**
  - Definen el retraso de la página en vivo (15 segundos por defecto) y cada cuánto se actualiza.
  - **Conexiones de jugadores**: las cuentas que se conectaron desde la misma dirección que un jugador. La dirección en sí nunca se muestra.

## Chat del sitio

| | |
|---|---|
| Para qué sirve | Permite que los jugadores que iniciaron sesión escriban en el chat de un servidor de juego desde la página en vivo. |
| Por defecto | Desactivado |
| Necesita | El módulo [Servidor en vivo](#servidor-en-vivo) y `l4d2_gameinfo_sync`. |
| Manual | [Servidor en vivo > Escribir en el chat desde el sitio](manual/live-server.es.md#escribir-en-el-chat-desde-el-sitio), [Moderación > Chat del sitio](manual/moderation.es.md#chat-del-sitio) |

- **Jugadores** que iniciaron sesión con Steam escriben en el cuadro bajo el chat de la página en vivo. El mensaje aparece en el juego.
- **Administradores** banean a un jugador del chat del sitio y definen las pausas entre mensajes y su tamaño. Un baneo del chat no silencia al jugador dentro del juego y no es un baneo del servidor: eso es el módulo [Baneos](#baneos).

## Comandos remotos

| | |
|---|---|
| Para qué sirve | Envía comandos de SourceMod del sitio a un servidor de juego, sin RCON. |
| Por defecto | Desactivado |
| Necesita | El módulo [Servidor en vivo](#servidor-en-vivo) y `l4d2_gameinfo_sync`. |
| Manual | [Moderación > Comandos remotos](manual/moderation.es.md#comandos-remotos) |

Solo lo usan los **administradores**:

- Escriben un comando, como `sm_forcestart`, o lo arman paso a paso con el botón del terminal. El servidor de juego lo recoge en su siguiente consulta.
- Envían un comando desde el cuadro de chat de la página en vivo.
- Leen el registro de auditoría: cada comando, quién lo envió, cuándo, y si fue entregado.

![Los comandos remotos y el registro de auditoría](images/es/admin-remote-commands.webp)

## Tienda de skins de armas

| | |
|---|---|
| Para qué sirve | Recompensa a los jugadores: cada MVP de una partida clasificatoria da una estrella, y las estrellas compran skins de armas. |
| Por defecto | Desactivado |
| Necesita | El módulo [Ranking y estadísticas](#ranking-y-estadísticas), `l4d2_weapon_skins` y los modelos y materiales de las skins en un FastDL (consulta [Conectar un servidor de juego](game-server.es.md#opcional-skins-de-armas-e-íconos-de-patente)). |
| Manual | [Tienda de skins de armas](manual/skin-shop.es.md) |

![La tienda de skins de armas](images/es/skins.webp)

- **Visitantes** ven el catálogo, por arma y rareza, con fotos de cada skin.
- **Jugadores** compran skins con sus estrellas, las equipan en el sitio o con `!skin` en el juego y ven su saldo en la barra del menú. Las skins compradas en una temporada se reembolsan cuando termina.
- **Administradores** regalan skins, reembolsan compras, cambian precios, importan el catálogo y desactivan el reembolso de la temporada. El catálogo viene con el sitio y se importa la primera vez que se activa el módulo.

![Las skins de un jugador](images/es/skins-mine.webp)

## Ranking de la comunidad

| | |
|---|---|
| Para qué sirve | Un segundo ranking, hecho con lo que los jugadores piensan unos de otros. |
| Por defecto | Desactivado |
| Necesita | Nada más. Los votos usan a los jugadores que jugaron en tus servidores. |
| Manual | [Ranking de la comunidad](manual/community-ranking.es.md) |

![El ranking de la comunidad](images/es/community.webp)

- **Visitantes** ven el ranking y los últimos votos.
- **Jugadores** con partidas suficientes eligen al mejor de dos jugadores: izquierda, derecha, mismo nivel o "no lo sé". Hay un límite de votos por día, y cada pareja se pregunta una sola vez.
- **Administradores** definen los límites y los mínimos, bloquean a un votante y borran votos.
- **Servidores de juego** pueden pedir dos equipos equilibrados según este ranking, para un mix (consulta [Conectar un servidor de juego](game-server.es.md#el-mix-por-el-ranking-de-la-comunidad)).

![Votar sobre una pareja de jugadores](images/es/community-vote.webp)

## Campeonatos

| | |
|---|---|
| Para qué sirve | Organiza campeonatos en tus servidores de juego, desde la inscripción hasta la final. |
| Por defecto | Desactivado |
| Necesita | Nada más. Los resultados salen de los archivos de estadísticas, así que los servidores de juego solo necesitan `l4d2_playstats_sync`. El [Anti-Cheat](#anti-cheat) y el [Ranking](#ranking-y-estadísticas) son opcionales. `l4d2_championship_access` solo hace falta para reservar el servidor de un partido a los jugadores de los dos equipos y al equipo del campeonato. |
| Manual | [Campeonatos](manual/championships.es.md) |

**Campeonatos**, en el menú, lista todos los campeonatos: los que están en curso arriba y los terminados con su campeón.

![La página de campeonatos](images/es/championships.webp)

Cada campeonato tiene sus propias páginas, con su banner y su logo: una vista general con el próximo juego, los equipos y el formato, y las pestañas Reglas, Equipos, Draft, Clasificación, Cuadro, Juegos y Estadísticas.

![La página de un campeonato](images/es/championship.webp)

- **Visitantes** siguen todo: la clasificación, el cuadro, las fechas (con enlace al calendario) y los resultados.
- **Jugadores** piden participar, cuando la administración lo permite, con un mensaje. La administración aprueba o rechaza cada pedido.
- **Capitanes y vicecapitanes** tienen el **área del capitán**: eligen jugadores en el draft, proponen nombre, tag y bandera del equipo, proponen y aceptan fechas, vetan campañas y eligen las campañas de sus juegos.
- **Administradores** crean el campeonato a partir de un formato, eligen a los participantes y cómo se forman los equipos, arman las fases y pueden decidir todo lo que deciden los capitanes. También eligen qué campañas se pueden jugar, si el Anti-Cheat es obligatorio, y un día y una hora sugeridos para los juegos.
- **El servidor de cada partido** sigue las reglas que elige la administración cerca de la fecha de la serie: todos deben usar el Anti-Cheat, excepto los jugadores que la administración exime, el chat del sitio de ese servidor queda cerrado, y solo los jugadores de los dos equipos y el equipo del campeonato pueden entrar en él. Las series se pueden jugar con o sin el finale.

| Parte | Opciones |
|---|---|
| Formatos | Liga, eliminatoria, liga seguida de eliminatoria, grupos seguidos de eliminatoria. Cada fase se puede cambiar hasta que se arma. |
| Formación de los equipos | Manual, ruleta, bombos, draft en serpiente o draft en línea. |
| Campañas | Sorteadas para cada ronda, elegidas por los equipos o elegidas por la administración, con vetos y una lista de campañas permitidas; un veto o una campaña que el equipo no elige a tiempo lo sortea el sitio (por defecto 72 h y 24 h antes de la serie). |
| Resultados | Enlazados solos a la partida del servidor, enlazados a mano, escritos o por walkover, con penalizaciones. |

![El cuadro de la fase eliminatoria](images/es/championship-bracket.webp)

![El área del capitán, con lo que el equipo tiene que hacer](images/es/championship-captain.webp)

![Los juegos de un campeonato en el área de administración](images/es/admin-championship-games.webp)

Los juegos son partidas normales del servidor: cuentan para el ranking como cualquier otra.

## Baneos

| | |
|---|---|
| Para qué sirve | Guarda los baneos de todos los servidores de juego en una sola lista, pública, con el motivo y el fin de cada uno. |
| Por defecto | Desactivado |
| Necesita | `l4d2_bans` en los servidores de juego. Con el módulo [Servidor en vivo](#servidor-en-vivo), un baneo hecho en el sitio llega a los servidores al instante; sin él, la próxima vez que el jugador se conecte. |
| Manual | [Baneos](manual/bans.es.md) |

![La lista pública de baneos](images/es/bans.webp)

- **Visitantes** ven en **Más > Baneos** quién está baneado ahora, por qué, hasta cuándo y por quién. La página de un jugador baneado empieza con un aviso. Las direcciones IP y las cuentas relacionadas nunca son públicas.
- **Jugadores** baneados no entran en ninguno de los servidores de juego y reciben un aviso en la campana.
- **Administradores** banean con una duración y un motivo, editan, levantan el baneo, importan un archivo `banned_user.cfg` y leen el historial de los baneos terminados. Los baneos dados en el juego con `sm_ban`, `sm_addban`, una votación u otro plugin llegan solos, y `sm_unban` los levanta.
- **Alertas** avisan a los administradores cuando una cuenta se conecta desde la misma dirección IP que una cuenta baneada.

![El aviso en la página de un jugador baneado](images/es/player-ban.webp)

![Los baneos en el área de administración](images/es/admin-bans.webp)

![Las alertas de cuentas relacionadas](images/es/admin-bans-alerts.webp)

## Solicitudes de baneo

| | |
|---|---|
| Para qué sirve | Permite que los jugadores pidan el baneo de alguien con o contra quien jugaron, y que la comunidad vote. |
| Por defecto | Desactivado |
| Necesita | El módulo [Baneos](#baneos). |
| Manual | [Solicitudes de baneo](manual/ban-requests.es.md) |

- **Jugadores** con sesión de Steam escriben una solicitud con un motivo, la siguen y votan sí o no cuando la administración abre una votación.
- **Administradores** leen cada solicitud primero: la rechazan, banean al momento o abren una votación, ven las cuentas relacionadas entre los votantes, anulan votos e impiden a quien abusa.

## Administradores de los servidores

| | |
|---|---|
| Para qué sirve | Guarda en el sitio los administradores de los servidores de juego, con sus flags de SourceMod y su inmunidad, en lugar del `admins_simple.ini` de cada servidor. |
| Por defecto | Desactivado |
| Necesita | `l4d2_admins` en los servidores de juego. Con el módulo [Servidor en vivo](#servidor-en-vivo), un cambio llega a los servidores al momento; sin él, cuando empieza un mapa o en hasta cinco minutos. |
| Manual | [Administración > Administradores de los servidores de juego](manual/administration.es.md#administradores-de-los-servidores-de-juego) |

![Los administradores](images/es/admin-administrators.webp)

- **Administradores** del sitio eligen en **Administración > Administradores** quién es administrador del sitio, de los servidores de juego o de ambos, y pueden importar un `admins_simple.ini`.
- **Administradores de los servidores de juego** reciben las flags y la inmunidad elegidas en todos los servidores de juego. No tienen acceso al área de administración del sitio.
- **Los servidores de juego** leen la lista en `GET /api/server-administrators` con su token, y guardan una copia para cuando el sitio no responde.

## Clips

| | |
|---|---|
| Para qué sirve | Permite que un jugador guarde un momento de la partida con `!clip`: un tramo de la transmisión en vivo del servidor en YouTube, con la partida, el chat y los eventos. |
| Por defecto | Desactivado |
| Necesita | El módulo [Servidor en vivo](#servidor-en-vivo), el plugin `l4d2_clip` y [l4d2-match-stream](https://github.com/altair-sossai/l4d2-match-stream), el programa que transmite las partidas del servidor. |
| Manual | [Clips](manual/clips.es.md) |

![La lista pública de clips](images/es/clips.webp)

- **Los jugadores** escriben `!clip` en el juego. En **Mis clips** ajustan el principio y el final, escriben una descripción y eligen si todos pueden verlo.
- **Los visitantes** ven los clips mostrados a todos en **Más > Clips** y en la página de cada jugador.
- **Los administradores** ven todos los clips, quitan los impropios y eligen la duración, los límites y quién puede usar el comando en **Administración > Clips**.
- **El sitio** no guarda video: una transmisión eliminada de YouTube se lleva el video de sus clips.

## Abandonos de partida

| | |
|---|---|
| Para qué sirve | Quita experiencia y banea, por regla y sin que nadie decida, a quien deja una partida en curso y no vuelve a tiempo. |
| Por defecto | Desactivado, y empieza solo registrando |
| Necesita | Los módulos [Ranking](#ranking-y-estadísticas) y [Baneos](#baneos) y el plugin `l4d2_abandon`. |
| Manual | [Reglas, abandonos de partida e incidencias](manual/rules.es.md) |

- **Los jugadores** tienen unos minutos para volver, piden un sustituto con `!sub` y votan para terminar la partida con `!endmatch`.
- **Los administradores** eligen los tiempos y los castigos, ven cada abandono y deshacen uno equivocado en **Administración > Abandonos de partida**.

![Los abandonos de partida en el área de administración](images/es/admin-abandons.webp)

## Incidencias

| | |
|---|---|
| Para qué sirve | Detiene a quien sigue hiriendo a su propio equipo en una ronda, y registra el fuego amigo y las muertes sin nadie detrás, con todo lo que el juego vio en torno al momento. |
| Por defecto | Desactivado, y empieza solo registrando |
| Necesita | Los módulos [Ranking](#ranking-y-estadísticas) y [Baneos](#baneos) y el plugin `l4d2_incidents`. |
| Manual | [Reglas, abandonos de partida e incidencias](manual/rules.es.md#fuego-amigo-e-incidencias) |

- **Los jugadores** ven un aviso en pantalla antes del límite. Por encima, sus disparos ya no hieren al equipo hasta que termina la ronda.
- **Los administradores** eligen los límites y los castigos, abren cada incidencia con su clip y deciden en **Administración > Incidencias**. Una muerte nunca se castiga sola.

![Una incidencia en el área de administración](images/es/admin-incident.webp)

## Reglas

| | |
|---|---|
| Para qué sirve | Una página pública, enlazada en el menú, con las reglas de los servidores. |
| Por defecto | Desactivado |
| Necesita | Nada. |
| Manual | [Reglas, abandonos de partida e incidencias](manual/rules.es.md) |

![La página Reglas](images/es/rules.webp)

- **Los administradores** escriben el texto en cada idioma en **Administración > Reglas**.
- **Los visitantes** lo leen en su idioma. Con los abandonos de partida o las incidencias activados, la página también los explica, con los valores en vigor.

## Canales de streaming

| | |
|---|---|
| Para qué sirve | Permite que los jugadores muestren los canales de YouTube, Twitch, Kick y TikTok donde transmiten en vivo, después de que la administración apruebe cada uno. |
| Por defecto | Desactivado |
| Necesita | Nada. Con el módulo [Servidor en vivo](#servidor-en-vivo), los canales también aparecen en la página en vivo mientras el jugador está conectado. |
| Manual | [Canales de streaming](manual/streaming-channels.es.md) |

- **Los jugadores** añaden un canal para cada plataforma en **Mis canales**, y piden cambiarlo. Un canal nuevo o un cambio espera a la administración, una solicitud a la vez para cada canal; ocultar, mostrar y quitar se hacen de inmediato.
- **Los administradores** aprueban o rechazan las solicitudes en **Administración > Canales de streaming**, y pueden borrar un canal de inmediato. Un baneo que bloquea los canales de streaming oculta los canales de un jugador e impide las solicitudes.
- **Los visitantes** ven los canales en la página del jugador y, mientras el jugador está conectado, un panel **Sigue en vivo** en la página en vivo.

## Cola compartida

| | |
|---|---|
| Para qué sirve | Mantiene una sola cola de jugadores para todos los servidores de juego, para que un jugador que pierde una partida y pasa a otro servidor no se adelante a quienes esperan allí. |
| Por defecto | Desactivado |
| Necesita | `l4d2_shared_queue` en los servidores de juego, cargado en lugar del `l4d2_queue` de Competitive Rework. |
| Manual | Ninguno: la cola no tiene página en el sitio. Sus ajustes están en la [guía de los plugins](../plugins/README.es.md). |

- **Los jugadores** usan los mismos comandos de antes: `!fila` muestra la cola del servidor donde están, numerada desde 1, y `!vaga` pide una plaza.
- **Las reglas** son las de `l4d2_queue`: los jugadores entran al final de la cola a medida que llegan, al comienzo de una nueva partida los ganadores van al principio y los perdedores, mezclados, al final, y quien sale mantiene su lugar durante `l4d2_shared_queue_disconnect_timeout` segundos (300 por defecto). La cola es una sola para todos los servidores: cada servidor ve solo a sus propios jugadores, en el orden de la cola compartida, y quien cambia de servidor mantiene su lugar. Durante un partido de campeonato en un servidor reservado a sus participantes, la cola queda apagada en ese servidor: nadie es movido y el resultado no cuenta para la cola.
- **Los administradores** solo encienden el módulo. Con él apagado, el sitio no responde al plugin, y cada servidor mantiene una cola propia, como hace `l4d2_queue`.

## Anti-Cheat

| | |
|---|---|
| Para qué sirve | Ofrece el programa Anti-Cheat a los jugadores y decide quién debe usarlo en los servidores de juego. |
| Por defecto | Desactivado |
| Necesita | El programa Anti-Cheat y el plugin del Anti-Cheat del servidor de juego, que son proyectos aparte y no forman parte de este repositorio (consulta [Conectar un servidor de juego](game-server.es.md#opcional-el-plugin-del-anti-cheat)). |
| Manual | [Anti-Cheat](manual/anti-cheat.es.md) |

![La página del Anti-Cheat](images/es/anti-cheat.webp)

- **Visitantes** encuentran la descarga, cómo verificar el archivo, cómo usarlo y las respuestas a los problemas comunes.
- **Jugadores** que iniciaron sesión leen si su cuenta debe tener el Anti-Cheat abierto.
- **Administradores** eligen el modo (todos menos una lista de excepciones, o solo una lista de jugadores) y mantienen las dos listas.

![Los ajustes del Anti-Cheat](images/es/admin-anti-cheat.webp)

## Siempre activo

Estas partes no tienen interruptor: funcionan con cualquier módulo activado.

### Servidores de juego y envío de estadísticas

Cada servidor de juego se registra en **Administración > Servidores de juego** y recibe un token. Los plugins envían con él los archivos de estadísticas, y el sitio muestra si cada servidor está conectado y qué falta. Varios servidores alimentan el mismo sitio, y los resultados de un jugador se suman entre todos.

![La lista de servidores de juego](images/es/admin-servers.webp)

Manual: [Administración > Servidores de juego](manual/administration.es.md#servidores-de-juego), [Conectar un servidor de juego](game-server.es.md).

### Notificaciones

Una campana en la barra superior le cuenta a cada jugador que inició sesión lo que le concierne: un campeonato en el que puede participar, un pedido respondido, su turno en el draft, una serie programada, un castigo, un baneo, un regalo. Los administradores reciben aviso de lo que los espera, como un pedido para participar, una nueva bandera de equipo o una alerta de baneo. Las no leídas se cuentan en la campana, y `/notifications` las lista todas. Se guardan 90 días. Cuáles llegan depende de los módulos activados.

![La campana, con las últimas notificaciones](images/es/notifications-bell.webp)

![La página de notificaciones](images/es/notifications.webp)

Manual: [Notificaciones](manual/notifications.es.md).

### Página de comandos

**Más > Comandos** enseña todos los comandos de los servidores de juego, con búsqueda y ejemplos. Un comando que necesita un módulo desactivado queda oculto.

![La página de comandos](images/es/commands.webp)

Manual: [Comandos del servidor de juego](manual/commands.es.md).

### Nombres forzados

Los administradores le dan a un jugador un nombre fijo, usado en todas las páginas del sitio y, con el plugin `l4d2_forced_names`, en el juego. Los jugadores piden un nuevo nombre en el sitio, y los administradores aprueban o rechazan la solicitud.

![Los nombres forzados](images/es/admin-forced-names.webp)

Manual: [Moderación > Nombres forzados](manual/moderation.es.md#nombres-forzados).

### Administración

**Admin**, en el menú, abre el área de administración: la vista general, la configuración, los módulos, los administradores y una página para cada función. Se entra con Steam, y todo cambio pide confirmación.

![La vista general del área de administración](images/es/admin-overview.webp)

Manual: [Administración](manual/administration.es.md), [Configuración inicial](manual/first-run.es.md).

### API pública

Cada sitio tiene una API pública con los mismos datos que muestran sus páginas: el ranking, los jugadores, las partidas, los campeonatos, los servidores en vivo, los baneos y más. Es de solo lectura, devuelve JSON y no necesita clave, y `/api/docs` es su referencia interactiva. Los endpoints de un módulo desactivado responden como no encontrados.

Guía: [API pública](public-api.es.md).

### Copias de seguridad

El sitio sube un zip de sus datos a un contenedor de Azure Storage cada algunas horas, comprueba que se puede restaurar y avisa a los administradores cuando una copia falla. Está desactivado hasta que se define un destino.

![La página de copias de seguridad](images/es/admin-backup.webp)

Manual: [Copias de seguridad y actualizaciones](manual/backups-and-updates.es.md).

### Idiomas, temas y teléfonos

Todas las páginas existen en inglés, portugués y español, en un tema oscuro y uno claro, y caben en un teléfono.

![El ranking en el teléfono](images/es/phone-ranking.webp)

Manual: [Idiomas, temas y teléfonos](manual/languages-and-themes.es.md).
