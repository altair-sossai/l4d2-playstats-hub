# Administración

🌐 [English](administration.md) | [Português](administration.pt.md) | **Español**

El área de administración es donde se configura el sitio. Solo está abierta para los administradores: **Admin** en el menú de arriba, o `/admin`. Todas las páginas del área tienen el [menú de administración](#el-menú-de-administración) a la izquierda.

Esta página cubre la vista general, los servidores de juego, los módulos, la configuración, los administradores y la copia de seguridad. Las demás páginas de administración se explican junto con su función:

| Elemento del menú | Se explica en |
|---|---|
| Patentes | [Patentes](patents.es.md) |
| Modos de juego, Campañas | [Modos de juego y campañas](game-modes-and-campaigns.es.md) |
| Compras, Precios, Catálogo, Ajustes de la tienda | [Tienda de skins de armas > Para administradores](skin-shop.es.md#para-administradores) |
| Ranking de la comunidad | [Ranking de la comunidad > Para administradores](community-ranking.es.md#para-administradores) |
| Chat del sitio, Comandos remotos, Conexiones de jugadores, Nombres forzados | [Moderación](moderation.es.md) |
| Ajustes del Anti-Cheat | [Anti-Cheat > Para administradores](anti-cheat.es.md#para-administradores) |
| Campeonatos | [Campeonatos > Para administradores](championships.es.md#para-administradores) |
| Baneos | [Baneos > Para administradores](bans.es.md#para-administradores) |
| Solicitudes de baneo | [Solicitudes de baneo > Para administradores](ban-requests.es.md#para-administradores) |
| Castigos | [Moderación > Castigos](moderation.es.md#castigos) |
| Abandonos de partida | [Reglas, abandonos de partida e incidencias > Para administradores](rules.es.md#para-administradores) |
| Incidencias | [Reglas, abandonos de partida e incidencias > Fuego amigo e incidencias](rules.es.md#fuego-amigo-e-incidencias) |
| Reglas | [Reglas, abandonos de partida e incidencias > La página Reglas](rules.es.md#la-página-reglas) |
| Clips | [Clips > Para administradores](clips.es.md#para-administradores) |
| Canales de streaming | [Canales de streaming > Revisar las solicitudes](streaming-channels.es.md#revisar-las-solicitudes) |

Un elemento cuyo módulo está desactivado no aparece en el menú.

[Volver al manual](README.es.md)

## Contenido

- [El menú de administración](#el-menú-de-administración)
- [Vista general](#vista-general)
- [Servidores de juego](#servidores-de-juego)
- [Módulos](#módulos)
- [Configuración](#configuración)
- [Administradores](#administradores)
- [Copia de seguridad](#copia-de-seguridad)

## El menú de administración

Todas las páginas de administración tienen el mismo menú a la izquierda, con la página en la que estás resaltada. La página de un servidor de juego resalta **Servidores de juego**. El menú agrupa las páginas:

| Grupo | Páginas |
|---|---|
| Sitio | Vista general, Configuración, Módulos, Administradores, Copia de seguridad, Reglas |
| Servidores de juego | Servidores de juego, Comandos remotos, Conexiones de jugadores |
| Moderación | Baneos, Solicitudes de baneo, Castigos, Abandonos de partida, Incidencias, Chat del sitio, Nombres forzados, Clips, Canales de streaming |
| Ranking | Modos de juego, Campañas, Patentes, Ranking de la comunidad |
| Campeonatos | Campeonatos |
| Tienda de skins | Compras, Precios, Catálogo, Ajustes de la tienda |
| Anti-Cheat | Ajustes del Anti-Cheat |

Una página cuyo módulo está desactivado no aparece en el menú, y un grupo que se queda sin páginas desaparece. En una página larga, el menú sigue a la vista mientras te desplazas. El menú de arriba del sitio sigue igual, con **Admin** para volver aquí desde cualquier página.

En el teléfono, el menú queda plegado en una barra encima de la página, que muestra la página en la que estás. Tócala para abrir la lista completa:

![El menú de administración abierto en un teléfono](../images/es/admin-phone-menu.webp)

## Vista general

![La vista general del área de administración](../images/es/admin-overview.webp)

- **Los contadores**: servidores de juego, archivos de estadísticas recibidos, partidas, partidas del ranking, jugadores y temporadas.
- **Un aviso** cuando las configuraciones de juego vistas en tus servidores no coinciden con ninguna [regla de modo de juego](game-modes-and-campaigns.es.md#modos-de-juego). Sus partidas no cuentan para el ranking hasta que una regla las cubra. **Revisar los modos de juego** abre la página.
- **Servidores de juego**: cada servidor con su estado y la cantidad de archivos que envió.
- **Mantenimiento > Reprocesar todas las partidas**: reconstruye todas las partidas a partir de los archivos de estadísticas guardados, con los modos de juego y las campañas actuales y la opción sobre mapas desconocidos. Úsalo después de cambiar esas reglas si las partidas antiguas también deben seguirlas. Pide confirmación y dice cuántas partidas se reconstruyeron. Con muchos datos, tarda un rato.

## Servidores de juego

![La lista de servidores de juego](../images/es/admin-servers.webp)

La pestaña **Servidores de juego** lista los servidores, 20 por página, con su identificador, su estado y la cantidad de archivos de estadísticas. **Editar** en una fila abre la [página del servidor](#la-página-de-un-servidor), y **Eliminar** lo borra después de una confirmación; un servidor que ya envió archivos de estadísticas solo se puede desactivar. El botón **Añadir**, encima de la lista a la derecha, abre la ventana **Añadir un servidor de juego**, que pide:

| Campo | Para qué sirve |
|---|---|
| Nombre del servidor | El nombre que se muestra en el sitio. |
| Dirección a la que se conectan los jugadores (opcional) | Se muestra en la página del servidor en vivo con un botón para copiar, y la usa el botón `connect`. Por ejemplo `play.example.com:27015` o una IP y un puerto. |
| Dirección alternativa, como un nombre DNS (opcional) | Se muestra junto a la dirección, como una segunda forma de conectarse. Cada una de las dos direcciones es un nombre DNS o una IP, con o sin puerto; cualquier otro texto se rechaza. |
| Descripción (opcional) | Un texto simple y corto, de hasta 300 caracteres, que se muestra debajo del nombre en la página del servidor en vivo para ayudar a los jugadores a elegir, como "para quien quiere jugar en serio" y "para quien quiere jugar tranquilo". No cambia cómo cuenta el servidor para el ranking. |

![Añadir un servidor de juego](../images/es/admin-servers-add.webp)

La pestaña **Página del servidor en vivo** define para todos los servidores, con **Guardar** al final: el retraso de la página en vivo (15 segundos), cada cuánto se actualiza una página en vivo abierta (2600 ms), los segundos sin señal hasta que el servidor aparece offline (90) y los minutos que un comando remoto espera al servidor (5).

![La pestaña Página del servidor en vivo](../images/es/admin-servers-live.webp)

Después de **Guardar**, la página del servidor nuevo muestra el token una sola vez, con las instrucciones. Cópialo en ese momento: consulta [Configuración inicial > Paso 4](first-run.es.md#paso-4-el-servidor-de-juego).

### La página de un servidor

![La página de un servidor de juego](../images/es/admin-server.webp)

| Pestaña | Qué tiene |
|---|---|
| Conexión | **Cómo conectar este servidor**: la descarga de los plugins, las dos líneas para `cfg/playstats.cfg` (con `exec playstats.cfg` en `cfg/server.cfg`), las líneas `sm plugins load` para `cfg/sharedplugins.cfg` y qué hacer después. Después de la primera vez, la parte de la clave del token se muestra como `TU-CLAVE`, porque el sitio no la guarda. Debajo, **Estado**: el [estado de la conexión](first-run.es.md#el-estado-de-la-conexión) y la lista de verificación, actualizados cada 3 segundos, y el último nombre de host, mapa, configuración y versión de SourceMod que informó el servidor. |
| Detalles | El nombre, las dos direcciones, la descripción, **Activado** y el identificador, con **Guardar** debajo del panel. Un servidor desactivado no se muestra en la página del servidor en vivo, y el sitio rechaza lo que envía. |
| Transmisión | La cuenta de transmisión del servidor y lo que hace el programa que transmite sus partidas, con su propio **Guardar**. Ver abajo. |
| Clave de transmisión | **Generar una clave de transmisión** crea el token del programa que transmite las partidas de este servidor y lo muestra una sola vez, en esta pestaña. Ver abajo. |
| Clave | **Generar una nueva clave** crea un token nuevo y lo muestra una sola vez, en la pestaña Conexión. El servidor de juego queda desconectado hasta que su configuración tenga el token nuevo. |
| Eliminar | **Eliminar** borra un servidor que nunca envió un archivo de estadísticas; un servidor con archivos solo se puede desactivar. |

El identificador se crea a partir del nombre cuando se crea el servidor y nunca cambia. Cambiarle el nombre a un servidor no cambia su token.

En la pestaña Transmisión, **Cuenta de transmisión (opcional)** recibe el SteamID o el enlace del perfil de la cuenta de Steam que transmite las partidas de este servidor desde dentro del juego: una cuenta espectadora usada solo para eso, por ejemplo con el proyecto separado L4D2 Match Stream. Vacío significa que el servidor no tiene cuenta de transmisión. En este servidor, el sitio y los plugins tratan la cuenta como si no fuera un jugador: se queda como espectadora, queda fuera de la cola, no aparece entre los espectadores de la página del servidor en vivo ni en la respuesta de la [API pública](../public-api.es.md) para el servidor, no cuenta entre los espectadores que esperan una plaza y, durante un partido de campeonato que reserva el servidor a los participantes, puede entrar, como el equipo del campeonato. Lo que ocurre dentro del juego (la cola y los espectadores que esperan) necesita el plugin `l4d2_broadcast_accounts` en el servidor de juego (consulta [la guía de los plugins](../../plugins/README.es.md#los-plugins)).

El resto de la pestaña es para el programa que transmite las partidas de este servidor, como L4D2 Match Stream. El sitio guarda estos valores y el programa los lee cada minuto, así que ninguno se configura en la máquina que transmite:

| Campo | Vacío usa | Qué hace |
|---|---|---|
| Transmitir las partidas de este servidor | Desactivado | Mientras está activado, el programa entra en el servidor y sale al aire cuando empieza una partida. Desactivarlo durante una transmisión la termina, como cuando la partida acaba. |
| Título de la transmisión (opcional) | `{campaign} {score} \| {server}` | El título en YouTube: `{campaign}` se convierte en el nombre de la campaña, `{score}` en el marcador, `{server}` en el nombre del servidor y `{date}` en el día y la hora en que empezó la transmisión. Hasta 100 caracteres. |
| Quién puede ver la transmisión | Pública | **Pública** muestra la transmisión en el canal, **No listada** la deja para quien tiene el enlace, y **Privada** para el dueño del canal; el video de una transmisión privada no aparece en la [página del servidor](live-server.es.md). |
| Mínimo de jugadores | 4 | Cuántos jugadores, supervivientes e infectados juntos, necesita el servidor para que empiece una transmisión. De 1 a 30. |
| Empieza tras (s) | 30 | Cuánto tiempo debe tener el servidor esos jugadores antes de que el programa entre en él. De 0 a 600. |
| Termina tras (s) | 300 | Cuánto tiempo debe estar el servidor sin esos jugadores antes de que termine la transmisión, para que una pausa o un cambio de mapa no la termine. De 30 a 3600. |
| Retraso (s) | 60 | Cuánto tiempo detrás del juego lo muestra la transmisión, para que nadie que la vea pueda decirle a un equipo dónde está el otro. De 60 a 900. No es el retraso de la página en vivo, que la pestaña **Página del servidor en vivo** de los servidores de juego define para todos los servidores. |
| Calidad del video | 1080p | El tamaño del video de la transmisión: **720p** (1280x720) o **1080p** (1920x1080). |
| Fotogramas por segundo | 60 | Cuántos fotogramas tiene el video de la transmisión por segundo: **30** o **60**. |
| Tasa de bits (kbps) | Automática | Cuántos datos usa el video de la transmisión por segundo. De 2000 a 20000. Vacío usa la tasa de bits de la calidad y de los fotogramas por segundo elegidos: 4000 para 720p a 30, 6000 para 720p a 60, 8000 para 1080p a 30 y 12000 para 1080p a 60. Medido en la máquina del proyecto, 1080p solo se ve mejor que 720p a partir de unos 9000 kbps; por debajo, elige 720p. |
| Máx. por partida | 3 | Cuántas transmisiones puede tener una partida: la primera y las abiertas después de que YouTube terminó una en medio de la partida. Después de la última, el resto de la partida no se transmite. De 1 a 10. |

**Guardar** guarda la cuenta y estos valores juntos: un texto que no es una cuenta de Steam, o un valor fuera de su rango, se rechaza y no se guarda nada. Ninguno de estos valores está en la [API pública](../public-api.es.md).

El programa entra en el sitio con la **clave de transmisión** del servidor, generada en la pestaña Clave de transmisión. El token se muestra una sola vez y va en los ajustes del programa (`Stream__Hub__Key` en L4D2 Match Stream). No es la clave del servidor de juego: solo lee los valores de arriba (`GET /api/broadcast/settings`) le pide al sitio el acceso al canal de YouTube (`POST /api/broadcast/youtube-token`, consulta [Transmisiones](#transmisiones)) y le avisa al sitio qué video está al aire (`PUT /api/broadcast/on-air` cada pocos segundos mientras YouTube muestra la transmisión, `DELETE` cuando termina), y la clave del servidor de juego no hace ninguna de esas cosas. El sitio guarda el video en memoria y lo muestra en la [página en vivo](live-server.es.md#la-página-en-vivo) del servidor; un video del que el programa dejó de avisar sale de la página después de 90 segundos. Una nueva clave de transmisión detiene el programa hasta que sus ajustes tengan el token nuevo. **Quitar la clave de transmisión**, en la misma pestaña, deja el servidor sin clave de transmisión: el programa es rechazado hasta que se genere una nueva clave. La pestaña también muestra cuándo el programa hizo la última solicitud con la clave; el sitio guarda esa hora en memoria, así que empieza vacía cada vez que el sitio se reinicia.

## Módulos

![Los módulos](../images/es/admin-modules.webp)

El núcleo siempre está activado: el registro de servidores de juego, la subida de estadísticas, el inicio de sesión con Steam y el área de administración. Todo lo demás es un módulo. Un módulo desactivado desaparece del menú, y sus páginas y su API responden como no encontradas. Desactivar un módulo no borra nada; sus datos vuelven cuando se activa de nuevo. La [guía de los módulos](../modules.es.md) muestra qué hace cada módulo, con capturas de pantalla.

| Módulo | Qué contiene | Necesita | Predeterminado | Cuando está desactivado |
|---|---|---|---|---|
| Ranking y estadísticas | Ranking, partidas, jugadores, patentes y castigos. | | Activado | La primera página muestra un texto corto de bienvenida. Las partidas se siguen construyendo a partir de los archivos, sin que se vean. Los enlaces de jugador siguen abriendo la [página básica del jugador](players.es.md#un-jugador-sin-estadísticas), con el perfil de Steam, pero sin estadísticas. |
| Servidor en vivo | La partida en curso en cada servidor. | | Activado | No hay elemento **Servidor** en el menú. Los datos en vivo de los plugins se rechazan. Las cuentas relacionadas y las conexiones de jugadores no se muestran, elijas lo que elijas en [Privacidad](#privacidad). |
| Chat del sitio | Escribir en el chat del juego desde la página en vivo, los límites y los baneos del chat. | Servidor en vivo | Desactivado | No hay cuadro de chat en la página en vivo ni página **Chat del sitio**. |
| Comandos remotos | Comandos que los administradores envían desde el sitio a un servidor de juego. | Servidor en vivo | Desactivado | No hay página **Comandos remotos** ni terminal en la página en vivo. |
| Tienda de skins de armas | Estrellas, compras, regalos y skins equipadas. | Ranking | Desactivado | No hay elemento **Skins** en el menú, ni estrellas en la barra del menú, ni pestaña Skins en la página del jugador. El servidor de juego no recibe skins. |
| Ranking de la comunidad | Votación por parejas y su ranking. | | Desactivado | No hay elemento **Comunidad** en el menú. |
| Canales de streaming | Los [canales](streaming-channels.es.md) donde los jugadores transmiten en vivo, aprobados por la administración y mostrados mientras juegan. | | Desactivado | Sin la página **Mis canales** ni la página **Canales de streaming** en la administración. Los canales no se muestran en las páginas de los jugadores ni en la página en vivo. |
| Cola compartida | Una sola cola de jugadores para todos los servidores de juego, guardada por el sitio para el plugin `l4d2_shared_queue`. | | Desactivado | El sitio no responde al plugin, y cada servidor de juego mantiene una cola propia. |
| Clips | [Clips](clips.es.md) de las transmisiones en vivo, hechos por los jugadores con `!clip`. | Servidor en vivo | Desactivado | Sin **Clips** ni **Mis clips** en los menús, sin la pestaña Clips en la página del jugador, y el comando responde que los clips no están disponibles. |
| Abandonos de partida | Quita experiencia y banea a [quien deja una partida](rules.es.md) y no vuelve. | Ranking, Bans | Desactivado | Los servidores de juego dejan de vigilar quién sale. Los castigos ya dados siguen. |
| Incidencias | Detiene y registra a quien hiere a su propio equipo, y registra a quien muere solo. [Mira cómo](rules.es.md#fuego-amigo-e-incidencias). | Ranking, Bans | Desactivado | Nadie es detenido y nada se registra desde la siguiente ronda. Lo registrado, sus clips y los castigos siguen. |
| Reglas | La página [Reglas](rules.es.md), enlazada en el menú. | | Desactivado | Sin **Reglas** en el menú. El texto se conserva. |
| Anti-Cheat | La página con la descarga y las instrucciones del Anti-Cheat, y quién debe usar el Anti-Cheat en los servidores de juego. | | Desactivado | No hay elemento **Anti-Cheat** en el menú ni página **Ajustes del Anti-Cheat**. El plugin de anti-cheat no recibe modo ni listas del sitio. |
| Campeonatos | Campeonatos con participantes, equipos, draft, fases, cuadros, fechas y resultados. | | Desactivado | No hay elemento **Campeonatos** en el menú ni página **Campeonatos** en la administración. Los servidores de juego no siguen reglas de campeonato, y `l4d2_championship_access` no expulsa a nadie. |
| Baneos | Los jugadores baneados de los servidores, los baneos dados en el juego y las alertas de cuentas relacionadas. | | Desactivado | No hay elemento **Baneos** en el menú **Más**, ni aviso en las páginas de los jugadores, ni importación, ni alertas. La página **Baneos** de la administración sigue para lo que impiden los otros módulos. Los servidores dejan entrar a todos. |
| Solicitudes de baneo | Los jugadores [piden un baneo](ban-requests.es.md), y la comunidad vota. | Baneos | Desactivado | No hay página **Solicitudes de baneo** ni botón en las páginas de los jugadores. El tiempo de las votaciones se detiene. |
| Administradores de los servidores | Los administradores de los servidores de juego, con sus flags de SourceMod y su inmunidad. | | Desactivado | El sitio no pasa la lista a los servidores, que se quedan con la última lista que leyeron. |

Un módulo cuyo requisito está desactivado se comporta como desactivado, aunque su propia casilla esté marcada.

Para detener una acción y mantener visible el módulo, usa una [pausa](pauses.es.md). **Modo de solo lectura**, debajo de los módulos, pausa todas las acciones de los jugadores.

## Configuración

![La página de configuración](../images/es/admin-settings.webp)

### Sitio

| Ajuste | Qué hace |
|---|---|
| Nombre del sitio | Se muestra en el menú cuando no hay logo y en el título de todas las páginas. |
| Dirección pública del sitio | La dirección que se escribe en las instrucciones para los servidores de juego (`playstats_url`). Déjala vacía para usar la dirección que estás usando ahora. Complétala cuando abres la administración por una dirección distinta de la que usan los servidores de juego, por ejemplo `https://stats.example.com`. |
| Idioma predeterminado | El idioma de los visitantes que no eligieron uno. |
| Zona horaria | El reloj del sitio: las fechas en las páginas, el día para los límites de votos y el inicio y el fin de cada temporada. Usa un nombre como `America/Sao_Paulo` o `Europe/Lisbon`. |
| Clave de la Steam Web API (opcional) | Los avatares y los nombres se cargan sin ella; con una clave se cargan más rápido. La clave también permite al sitio leer los [datos de Steam](players.es.md#datos-de-steam) de los jugadores: horas en Left 4 Dead 2, nivel de Steam, fecha de creación de la cuenta y baneos, y el nombre de Steam usado en el [nombre del jugador](players.es.md#el-nombre-del-jugador). |

### Apariencia

| Ajuste | Qué hace |
|---|---|
| Logo del sitio | PNG, JPG, WEBP o GIF de hasta 1 MB, que se muestra en el menú en lugar del nombre del sitio. **Quitar el logo y mostrar el nombre del sitio** vuelve al nombre. |
| Enlaces del pie de página | Una lista con descripción y dirección para cada enlace. **Añadir un enlace** crea una línea, las flechas cambian el orden y la papelera la quita. La dirección debe empezar con http:// o https://. Sin enlaces, el pie muestra solo el enlace del proyecto. |
| Palabras clave para buscadores (opcional) | Separadas por comas. Van en la etiqueta de palabras clave de todas las páginas. |
| ID de Google Analytics (opcional) | Con un ID como `G-XXXXXXXXXX`, todas las páginas cargan el script de Google Analytics. Vacío no carga nada. |

![La pestaña Apariencia, con los enlaces del pie de página](../images/es/admin-settings-appearance.webp)

### Temporadas

| Ajuste | Qué hace |
|---|---|
| Duración de la temporada, en meses | De 1 a 24. Un cambio se aplica a partir de la próxima temporada; las temporadas que ya existen conservan sus fechas. Consulta [Temporadas e historia](seasons-and-history.es.md). |

### Puntos del ranking

| Ajuste | Predeterminado | Qué hace |
|---|---|---|
| Victoria | 85 | Experiencia por una partida ganada. |
| Derrotas | −80 | Experiencia por una partida perdida. |
| Rage quit | −150 | Experiencia por salir de una partida antes del final. Reemplaza todo lo demás de esa partida. |
| MVP de SI | 8 | Experiencia por cada premio de MVP de SI. |
| MVP de CI | 6 | Experiencia por cada premio de MVP de CI. |
| Tank wipe | 50 | Experiencia por cada [tank wipe](ranking.es.md#tank-wipes). 0 no da ninguna. |
| Mínimo de partidas | 0 | Partidas (victorias más derrotas) que un jugador necesita para aparecer en la lista. |
| Jugadores en la lista | 100 | Cuántos jugadores, como máximo, lista el ranking de la página de inicio y de las temporadas anteriores, hasta 500. |
| Visibles al inicio | 50 | Cuántos de ellos aparecen antes de **Mostrar más**. |
| Partidas para promedios | 20 | Partidas que el jugador necesita en la temporada para aparecer en los destacados medidos por partida del [resultado de una temporada](seasons-and-history.es.md#el-resultado-de-una-temporada), de 1 a 500. 1 incluye a todos. |
| Partidas por página | 50 | De 10 a 200. |
| Partidas del jugador | 50 | De 10 a 200. |
| Castigo predeterminado | 150 | El valor que ya viene rellenado al castigar a un jugador en [Moderación > Castigos](moderation.es.md#castigos). |
| Horas entre partidas | 6 | Los archivos de un servidor de juego más separados que esto pertenecen a partidas distintas. Vale para las partidas nuevas, o para todas después de **Reprocesar todas las partidas**. |
| Conservar las partidas jugadas en mapas que no están en la lista de campañas | Activado | Consulta [Partidas > Cómo los archivos se convierten en partidas](matches.es.md#cómo-los-archivos-se-convierten-en-partidas). |

![La pestaña Puntos del ranking](../images/es/admin-settings-ranking.webp)

Los puntos se aplican a todas las temporadas de inmediato, incluidas las pasadas, porque los rankings se calculan a partir de las partidas. La opción sobre mapas desconocidos se aplica a las partidas nuevas, o a todas después de **Reprocesar todas las partidas**.

[Ranking](ranking.es.md#cómo-se-calcula-la-experiencia) explica cómo se usan estos valores.

### Privacidad

| Ajuste | Valor predeterminado | Qué hace |
|---|---|---|
| Quién puede ver las cuentas relacionadas | Todos | **Todos** muestra el panel [Cuentas relacionadas](players.es.md#cuentas-relacionadas) a cada visitante, como hacía el sitio antiguo. **Solo administradores** lo oculta a los visitantes y a los jugadores que no son administradores, en la página del jugador y en la página de un jugador que no está en el ranking. |
| Meses de conexiones | 3 | Las conexiones que no se ven desde hace más tiempo que esto, con sus direcciones IP, se borran todos los días. De 1 a 60. |

Este ajuste solo afecta al sitio. El plugin `l4d2_gameinfo_sync` sigue anunciando las cuentas relacionadas en el chat del juego mientras `gameinfo_related_accounts_chat` esté en `1`; ponlo en `0` en `cfg/playstats.cfg` para sacarlas también del chat. Los administradores siempre ven las conexiones en [Moderación > Conexiones de jugadores](moderation.es.md#conexiones-de-jugadores).

### Transmisiones

Las claves del canal de YouTube al que se transmiten las partidas, para el programa que las transmite (consulta [La página de un servidor](#la-página-de-un-servidor)). Vienen de un proyecto de Google Cloud; la [guía de L4D2 Match Stream](https://github.com/altair-sossai/l4d2-match-stream/blob/main/README.es.md#3-youtube) muestra cómo crearlas. Un canal sirve a todos los servidores de juego.

| Ajuste | Qué hace |
|---|---|
| Dirección del canal | La dirección del canal de YouTube, empezando con `https://`. Con ella, `/youtube` y `/yt` en el sitio llevan al visitante al canal, el canal pasa a tener una dirección corta para compartir, y la página en vivo de un servidor al aire invita al visitante a suscribirse a él; vacía, esas dos direcciones responden que la página no se encontró y la invitación no se muestra. Quitar las claves la mantiene. |
| Client ID | El client ID del cliente de OAuth del proyecto de Google Cloud. Un campo vacío mantiene el guardado. |
| Client secret | El client secret de ese cliente. Nunca se vuelve a escribir en la página: un campo vacío mantiene el guardado. |
| Refresh token | El refresh token del canal. Nunca se vuelve a escribir en la página: un campo vacío mantiene el guardado. |
| Quitar las claves de YouTube guardadas | Borra los tres valores. |
| Mostrar un botón de YouTube en las partidas que fueron transmitidas | Activado por defecto. El botón abre el video donde empieza la partida, en [Últimas partidas](matches.es.md#la-lista-de-partidas), en la página de la partida y en la página de un jugador. Solo aparece en las transmisiones hechas desde que el sitio guarda la posición del video, y un video eliminado de YouTube deja el botón sin video. |
| Segundos antes | Cuánto del video viene antes del comienzo de la partida cuando el botón lo abre. De 0 a 300, 5 por defecto. |
| Ajuste (s) | Mueve el comienzo de todas las partidas y de todos los [clips](clips.es.md) en el video, también los ya hechos: un número positivo cuando empiezan demasiado pronto, uno negativo cuando empiezan demasiado tarde. De -60 a 60, 0 por defecto. |

El client secret y el refresh token se guardan cifrados, con la [clave de secretos](backups-and-updates.es.md#la-clave-de-secretos). Nunca salen del sitio: cuando el programa tiene que crear, renombrar o terminar una transmisión, se lo pide al sitio, el sitio le pide a Google un acceso que dura cerca de una hora, y solo ese acceso va al programa. El sitio guarda ese acceso en memoria y entrega el mismo hasta cinco minutos antes de que expire, así que a Google se le pregunta cerca de una vez por hora; un acceso solo se entrega con las claves con las que se pidió, así que después de que las claves cambian el sitio le pregunta a Google de nuevo. Cada acceso entregado se escribe en el log del sitio con el servidor y la dirección que lo pidió, nunca con el propio acceso. Los programas de una misma dirección pueden hacer 60 solicitudes por minuto en total, sea cual sea el servidor; por encima de eso el sitio responde `429` con los segundos de espera en `Retry-After`.

## Administradores

![Los administradores](../images/es/admin-administrators.webp)

El acceso al sitio y el acceso a los servidores de juego son independientes. Un **administrador del sitio** tiene acceso a toda la administración. Un **administrador de los servidores de juego** recibe flags de SourceMod en todos los servidores. Un jugador puede ser uno, el otro o los dos. La lista muestra a cada administrador, 20 por página, con una marca en **Sitio** y las flags en **Servidores de juego** (**Root** en rojo cuando la flag es `z`); el filtro encima de la lista muestra a todos, solo el sitio o solo los servidores de juego. **Detalles**, en cada fila, muestra el Steam ID, los accesos, la inmunidad, desde cuándo y el último cambio. El botón **Añadir**, encima de la lista a la derecha, abre una ventana que pide la cuenta, como SteamID64, como Steam ID con el formato `STEAM_1:0:123` o `[U:1:123]`, o como enlace del perfil, un nombre opcional y el acceso: **Administrador del sitio**, **Administrador de los servidores de juego** o los dos. El botón de búsqueda junto al campo abre la [búsqueda de jugadores](#la-búsqueda-de-jugadores); el jugador elegido también completa el nombre cuando está vacío. **Editar**, en cada fila, abre la misma ventana. **Quitar** le retira todo el acceso después de una confirmación. No puedes quitarte a ti mismo ni quitar tu propio acceso al sitio, y el último administrador del sitio no se puede quitar. El jugador recibe una [notificación](notifications.es.md) cuando gana o pierde los servidores de juego.

![Añadir un administrador](../images/es/admin-administrators-add.webp)

Si pierdes el acceso a todas las cuentas de administrador, agrega una desde la máquina donde se ejecuta el sitio:

- Linux: `playstats-hub add-admin <SteamID64>`
- Docker: `docker compose exec -u app hub dotnet L4D2PlayStats.Hub.Web.dll admin add <SteamID64>`

El SteamID64 es el número largo de la dirección de un perfil de Steam, como `76561198000000000`.

### Administradores de los servidores de juego

Los servidores de juego leen los administradores del sitio con el plugin `l4d2_admins`, en lugar de `addons/sourcemod/configs/admins_simple.ini`. El [módulo](#módulos) **Administradores de los servidores** tiene que estar activado.

En **Administrador de los servidores de juego**, marca las flags de SourceMod del jugador. Cada flag muestra lo que permite y los comandos del sitio que la necesitan, y la ventana **Detalles** de un administrador lista todos los comandos que puede usar. Las más usadas son:

| Flag | Nombre | Lo que permite en los servidores de L4D2 Competitive Rework |
|---|---|---|
| `b` | Admin genérico | El menú de admin (`!admin`), `sm_who` y lo que los plugins dan a cualquier admin; la página en vivo muestra al jugador como admin |
| `c` | Expulsar | Expulsar jugadores, moverlos entre equipos (`!swap`, `!swapto`, `!swapteams`) y `!slots` |
| `d` | Banear | Banear, forzar un inicio o una pausa, colocar al Tank y a la Witch y registrar casters |
| `f` | Matar | Matar jugadores, elegir al Tank (`!givetank`, `!tankshuffle`) y `!fix` sin votación |
| `g` | Cambiar mapa | Cambiar el mapa (`!map`), los comandos del mix, las próximas campañas y la lista de campañas (`!listcampaigns`, `!refreshcampaigns`) |
| `i` | Configs | Ejecutar archivos de config, forzar o descargar un modo de partida (`!forcematch`, `!resetmatch`) y activar o desactivar las skins de armas (`!skin`) |
| `j` | Chat | Mensajes de admin, silenciar la voz y bloquear el chat |
| `k` | Votaciones | Iniciar votaciones |
| `z` | Root | Todo, incluidas las flags que pidan los plugins; `!aac` y `!crash` la necesitan |

Las otras flags son `a` (plaza reservada), `e` (quitar baneos), `h` (variables del servidor), `l` (contraseña), `m` (RCON), `n` (cheats) y de `o` a `t` (flags personalizadas, libres para los plugins que las pidan). **Root** marca solo `z`, que ya da todo; **Admin completo** marca todas las flags estándar de `a` a `n`; **Limpiar** las desmarca todas. La **Inmunidad**, de 0 a 100, impide que un admin expulse, banee o mate a un admin con inmunidad mayor; los valores iguales siguen el `sm_immunity_mode` del servidor. Los grupos de SourceMod no se usan: cada administrador tiene sus propias flags.

Un cambio llega a los servidores al momento por el módulo del [servidor en vivo](live-server.es.md), y el plugin también lee la lista cuando empieza un mapa y cada cinco minutos. Cada servidor guarda una copia de la lista en `addons/sourcemod/data`, que usa cuando el sitio no responde.

**Importar** lee el texto de un `admins_simple.ini`: cada línea con un Steam ID, como `"STEAM_0:1:12345678" "99:z"`, pasa a ser un administrador de los servidores de juego con esas flags y esa inmunidad, con el nombre del comentario justo encima de la línea; un comentario hecho solo de barras, o que es una línea de admin desactivada con `//`, no da nombre. Las líneas con grupo (`@nombre`), dirección IP, nombre o contraseña, o que no se pueden leer, quedan fuera: el mensaje después de la importación las cuenta y lista las 20 primeras. El acceso al sitio no cambia, y un jugador que ya está en la lista conserva su nombre. Después de importar, deja en el archivo solo las cuentas que quieras como emergencia, porque el servidor suma las flags del archivo a las del sitio.

### La búsqueda de jugadores

Cada campo de la administración que recibe un jugador tiene al lado un botón que abre la misma ventana de búsqueda: administradores, votantes del ranking de la comunidad, conexiones de jugadores, baneos del chat, las listas del Anti-Cheat y los regalos de skins. Lista los jugadores que jugaron una partida o se conectaron a un servidor de juego, de los más recientes a los más antiguos, con su foto, nombre, Steam ID, cuándo se vieron por última vez y su posición en el ranking actual. Escribe parte de un nombre o un Steam ID en cualquier formato para filtrar, y **Cargar más** muestra los siguientes jugadores. Al hacer clic en un jugador se completa el campo. Un Steam ID que nunca jugó aquí también se puede elegir.

## Copia de seguridad

![La página de copia de seguridad](../images/es/admin-backup.webp)

El sitio sube un zip de sus datos a un contenedor de Azure Storage cada pocas horas. [Copias de seguridad y actualizaciones > Copia automática en Azure Storage](backups-and-updates.es.md#copia-automática-en-azure-storage) explica qué contiene el zip, cómo crear el contenedor y cómo restaurar un zip.

| Campo | Qué hace |
|---|---|
| Hacer copias automáticamente | Activa la programación. **Hacer una copia ahora** funciona también con ella desactivada. |
| Destino | **Dirección del contenedor con un token SAS**, la recomendada, o **Cadena de conexión de la cuenta de almacenamiento y un contenedor**. |
| Dirección del contenedor con un token SAS | `https://<cuenta>.blob.core.windows.net/<contenedor>?sv=...&sig=...`: un SAS de ese contenedor con los permisos Read, Add, Create, Write, Delete y List. |
| Cadena de conexión | La cadena de conexión de la cuenta de almacenamiento, en **Claves de acceso** del portal de Azure. |
| Contenedor | Solo con una cadena de conexión. El contenedor se crea si no existe. |
| Cada, en horas | De 1 a 168. 8 por defecto. |
| Copias a conservar | De 1 a 1000. 30 por defecto. Después de cada copia se borran los archivos más antiguos que pasen de este número. |
| Prefijo del archivo | El comienzo del nombre de los archivos, `hub-backup` por defecto. Solo se cuentan y se borran los archivos con este prefijo. |

![La pestaña Azure Storage](../images/es/admin-backup-storage.webp)

La dirección y la cadena de conexión son secretos. Una vez guardadas, la página solo las muestra enmascaradas, como `https://<cuenta>.blob.core.windows.net/<contenedor>?••••••••`; deja el campo vacío para conservar la guardada, o escribe una nueva para reemplazarla. Tampoco se escriben nunca en el registro.

- **Estado** muestra si la programación está activada, la última copia que salió bien, cuándo se hace la próxima y el resultado de la última verificación.
- **Hacer una copia ahora** hace una copia en el momento. **Probar la conexión** sube un archivo pequeño de prueba, comprueba que el contenedor lo lista y lo borra, sin hacer una copia. **Verificar ahora** descarga el zip más reciente del contenedor y comprueba que se restaura: el zip y su manifiesto, la comprobación de integridad de SQLite en `hub.db` y el número de partidas, archivos de estadísticas, jugadores y ajustes. La misma comprobación se ejecuta después de cada copia. Necesita SQLite; con otras bases de datos el botón está desactivado.
- **Copias recientes** lista las últimas 20 ejecuciones, programadas o manuales, con el archivo, su tamaño, cuánto tardó y, para una copia que falló, el error. Una copia que falló se intenta otra vez 30 minutos después. La columna **Verificada** muestra la comprobación de cada zip: **Verificada** (pasa el ratón sobre el icono de ayuda para ver los recuentos), **Verificación fallida** con el motivo, o **No disponible** sin SQLite. [Comprobar que cada copia se restaura](backups-and-updates.es.md#comprobar-que-cada-copia-se-restaura) lo explica.
- En un sitio que no usa SQLite, la página avisa que la base de datos no está en el zip.
- La página muestra dónde está la [clave de secretos](backups-and-updates.es.md#la-clave-de-secretos), la clave que cifra estos secretos, la clave de la API de Steam y las claves del canal de YouTube en la base de datos, y avisa que no está en el zip: guarda una copia de ella aparte. Cuando la clave no se puede cargar, la página lo avisa en rojo, y el registro dice por qué.
