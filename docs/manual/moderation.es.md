# Moderación

🌐 [English](moderation.md) | [Português](moderation.pt.md) | **Español**

Las herramientas que tiene un administrador para tratar con los jugadores: castigos en el ranking, baneos del chat del sitio, comandos enviados a un servidor de juego y las cuentas que comparten una dirección.

[Volver al manual](README.es.md)

## Contenido

- [Castigos](#castigos)
- [Chat del sitio](#chat-del-sitio)
- [Comandos remotos](#comandos-remotos)
- [Conexiones de jugadores](#conexiones-de-jugadores)
- [Nombres forzados](#nombres-forzados)

## Castigos

Un castigo le quita puntos de experiencia a un jugador. Tiene una fecha y cuenta en todo ranking que contiene esa fecha: la temporada, el año y todos los tiempos.

Abre **Administración > Castigos** (`/admin/punishments`). La página muestra cuántos castigos están en vigor y cuánta experiencia quitan, una búsqueda por nombre, Steam ID o motivo, y dos pestañas: **En vigor** y **Quitados**.

Para castigar a un jugador:

1. Haz clic en **Añadir**, o en **Castigar** junto a **Castigo** en la página del jugador, que abre el mismo formulario con el jugador ya elegido.
2. Elige al jugador por Steam ID, por el enlace del perfil o con el botón de búsqueda. El botón de lista de al lado abre las partidas más recientes: elige una y después al jugador entre los que la jugaron, y la **Partida** y la **Fecha del castigo** también se rellenan.
3. Escribe la **Experiencia perdida**, de 1 a 10000. El valor por defecto viene de [Configuración > Puntos del ranking](administration.es.md#puntos-del-ranking).
4. Elige la **Fecha del castigo**: cuándo ocurrió, que no puede estar en el futuro. El castigo cuenta solo en los rankings que contienen esa fecha, así que una fecha pasada castiga en un ranking que ya terminó.
5. Elige el **Motivo**: **Rage quit (RQ): abandonó la partida**, **Jugador tóxico**, u **Otros** para escribir el tuyo, de hasta 300 caracteres. Todos lo leen en la página del jugador, en el idioma del administrador que lo guardó.
6. Si quieres, escribe el número de la **Partida** donde ocurrió.

Los rankings se calculan de nuevo y el jugador recibe una notificación.

- Varios castigos se suman. La experiencia de un jugador nunca baja de cero.
- **Detalles** muestra quién aplicó el castigo y cuándo, quién lo cambió por última vez y la partida.
- **Editar** cambia los puntos, la fecha, el motivo o la partida de un castigo en vigor. Una nueva fecha lleva el castigo a los rankings que contienen esa fecha.

Un castigo puede salir de los rankings de tres formas. Todas devuelven los puntos:

| Acción | Qué pasa |
| --- | --- |
| **Revocar** | Sigue en la página del jugador, marcado como **Revocado**, con el motivo y quién lo revocó. |
| **Ocultar** | Solo los administradores lo ven, en la pestaña **Quitados** y en la página del jugador. |
| **Eliminar** | Se borra para siempre. No se puede deshacer. |

Un castigo revocado todavía se puede ocultar o eliminar, y uno oculto se puede eliminar.

Los castigos necesitan el módulo del ranking.

## Chat del sitio

Con el módulo del chat del sitio activado, los jugadores que iniciaron sesión pueden escribir en el chat de un servidor de juego desde la [página del servidor en vivo](live-server.es.md#escribir-en-el-chat-desde-el-sitio). **Administración > Chat del sitio** tiene dos pestañas:

- **Mensajes recientes del chat** lista a quienes escribieron en el chat del sitio en la última hora, con el último mensaje. **Banear** abre la [ventana de banear](bans.es.md#qué-impide-un-baneo) con el jugador y **Escribir en el chat del sitio** elegidos.
- **Límites** define los segundos entre dos mensajes cualesquiera en un servidor de juego (15 de forma predeterminada), los segundos entre dos mensajes del mismo jugador (30) y el máximo de caracteres por mensaje (200, que también es lo máximo que acepta el chat del juego). 0 desactiva un límite, y los administradores no quedan sujetos a ellos. La misma pestaña [pausa](pauses.es.md) los mensajes.

Los jugadores baneados del chat están en la [página de baneos](bans.es.md#para-administradores), con los demás baneos. El jugador baneado ve el motivo y el final en lugar del cuadro de chat. Un baneo se aplica al chat del sitio de todos los servidores de juego y no silencia al jugador dentro del juego; eso se hace con las herramientas del servidor de juego.

Un campeonato también puede cerrar el chat del sitio en el servidor de su partido cerca de la fecha de cada serie, para todos menos los administradores, con **Cerrar el chat del sitio en el servidor** en su pestaña [Servidor](championships.es.md#servidor). Eso cierra solo ese servidor, mientras que la [pausa](pauses.es.md) de los mensajes los cierra todos.

## Comandos remotos

Con el módulo de comandos remotos activado, los administradores pueden enviar comandos de SourceMod desde el sitio a un servidor de juego, sin RCON.

![Los comandos remotos y el registro de auditoría](../images/es/admin-remote-commands.webp)

1. Haz clic en **Enviar un comando** y elige el servidor.
2. Escribe el comando: `sm_command`, `!command` o `/command`, con sus argumentos. `!forcestart` y `/forcestart` se envían como `sm_forcestart`. Un comando no puede contener `;` y tiene como máximo 256 caracteres.
   O haz clic en el botón de la terminal junto al cuadro: lista los comandos de la terminal de la página en vivo con lo que hace cada uno y pide cada argumento paso a paso (modo de partida, campaña, equipo, duración, motivo; el nombre del jugador se escribe, ya que esta página no lista quién está conectado). El comando armado llena el cuadro, y aún puedes editarlo antes de enviarlo.
3. Haz clic en **Enviar**.

El comando queda en cola. El servidor de juego le pide al sitio los comandos en cola en su próxima consulta y ejecuta el comando. Si ningún servidor de juego lo recoge en los minutos definidos en la pestaña **Página del servidor en vivo** de [Administración > Servidores de juego](administration.es.md#servidores-de-juego) (5 por defecto), se descarta.

Cada comando queda en el **Registro de auditoría**: el comando, el administrador, el servidor, cuándo se envió, y si se entregó al servidor de juego y cuándo. El registro muestra 50 comandos por página, los más recientes primero, y los contadores muestran cuántos comandos se enviaron y cuántos se entregaron en total. El registro también lista los comandos que el sitio envía por sí solo a cada servidor de juego: `sm_aac sync` después de un cambio en los [Ajustes del Anti-Cheat](anti-cheat.es.md#para-administradores), `sm_playstats_ban_sync` después de que se da, cambia o levanta un [baneo](bans.es.md) de los servidores de juego, y `sm_playstats_admins_sync` después de un cambio en la página [Administradores](administration.es.md#administradores). Estos se envían incluso con este módulo desactivado, siempre que el módulo del [servidor en vivo](live-server.es.md) esté activado.

Los administradores también pueden enviar un comando desde el cuadro de chat de la página del servidor en vivo, y el botón **Terminal** de esa página ayuda a armarlo.

## Conexiones de jugadores

Con el módulo del servidor en vivo activado, los servidores de juego informan la dirección desde la que se conecta cada jugador. **Administración > Conexiones de jugadores** encuentra las cuentas que se conectaron desde la misma dirección que un jugador, lo que a menudo significa una segunda cuenta.

![Las cuentas que comparten una dirección con un jugador](../images/es/admin-player-connections.webp)

Escribe el Steam ID o el enlace del perfil del jugador y haz clic en **Buscar**, o haz clic en el botón de jugador junto al campo y elige en la [búsqueda de jugadores](administration.es.md#la-búsqueda-de-jugadores); la búsqueda se hace en cuanto eliges. La página muestra:

- cuántas conexiones tiene el jugador y cuántas otras cuentas usaron la misma dirección;
- cada cuenta, con su Steam ID (el SteamID64 aparece al pasar el ratón), cuándo se vio por primera y por última vez, y cuántas conexiones tiene.

La dirección en sí nunca se muestra. Las conexiones de más de tres meses se borran.

Las mismas cuentas se muestran en la página del jugador como [Cuentas relacionadas](players.es.md#cuentas-relacionadas), a todos los visitantes o solo a los administradores, según [Configuración > Privacidad](administration.es.md#privacidad).

### Incluir las cuentas relacionadas

Cuando añades un jugador a una lista del sitio, el sitio comprueba si la cuenta tiene cuentas relacionadas: otras cuentas de Steam que se conectaron desde la misma dirección, normalmente cuentas alternativas de la misma persona. Si alguna todavía no está en esa lista, la ventana **Cuentas relacionadas** se abre antes de guardar. Muestra cada cuenta con su foto, nombre, Steam ID, cuándo se vio por última vez y cuántas conexiones tiene, y pregunta si también hay que incluirlas:

- **Sí, incluirlas también** guarda al jugador y las cuentas marcadas de una sola vez. Todas las cuentas empiezan marcadas; desmarca una para dejarla fuera.
- **No, solo esta cuenta** guarda solo al jugador que elegiste.
- Cerrar la ventana vuelve a la ventana anterior sin guardar nada.

Las cuentas que ya están en la lista aparecen atenuadas, con una etiqueta como **Ya baneado**, y no se modifican. Sin cuentas relacionadas, o con todas ya en la lista, no se pregunta nada. La ventana aparece al:

- banear a un jugador, sea lo que sea que [impida el baneo](bans.es.md#qué-impide-un-baneo): las cuentas relacionadas reciben las mismas opciones, el mismo final y el mismo motivo;
- añadir un [nombre forzado](#nombres-forzados): reciben el mismo nombre (editar un nombre que ya está en la lista no pregunta);
- bloquear a un votante del [ranking de la comunidad](community-ranking.es.md#para-administradores), desde cualquier botón **Bloquear**: con **Bloquear y eliminar los votos**, sus votos también se eliminan;
- añadir un jugador a una [lista del Anti-Cheat](anti-cheat.es.md#para-administradores).

Después de un bloqueo o de un nombre forzado, el mensaje de la página dice cuántas cuentas relacionadas se incluyeron. El sitio solo incluye cuentas que realmente comparten una dirección con el jugador. La lista de administradores no pregunta a propósito: compartir una dirección no prueba que dos cuentas sean de la misma persona, y un administrador siempre se elige uno por uno.

## Nombres forzados

**Administración > Nombres forzados** guarda una lista de jugadores que siempre deben usar un nombre fijo.

- En el sitio, el nombre forzado reemplaza el nombre del jugador en todas partes: los rankings, la página del jugador, las partidas y sus estadísticas, el servidor en vivo, el chat, el ranking de la comunidad y la administración. La búsqueda de jugadores también encuentra al jugador por el nombre forzado. Los nombres usados antes siguen en la lista de nombres anteriores.
- En los servidores de juego, el plugin `l4d2_forced_names` le cambia el nombre al jugador cuando entra y cada vez que este cambia su nombre. Con `l4d2_forced_names_hub 1`, el plugin lee esta lista al comienzo de cada ronda y la combina con su archivo `configs/forced_names.cfg`; cuando los dos tienen el mismo jugador, vale el nombre del sitio.
- Durante un campeonato, la lista que leen los servidores de juego puede llevar la sigla del equipo delante del nombre, como `SIGLA | Nombre`, cerca de la fecha de cada serie. Se activa en la [configuración del campeonato](championships.es.md#configuración) y solo cambia los nombres en los servidores de juego.

![Los nombres forzados](../images/es/admin-forced-names.webp)

La lista muestra 20 jugadores por página y tiene búsqueda por nombre o Steam ID. **Añadir** abre una ventana con el jugador (en cualquier formato de Steam ID, o elegido con la búsqueda de jugadores) y el nombre; **Editar** cambia el nombre de un jugador que ya está en la lista, y **Quitar** lo saca después de una confirmación. Al añadir, si el jugador tiene [cuentas relacionadas](#incluir-las-cuentas-relacionadas), el sitio pregunta si también hay que darles el mismo nombre. **Importar** recibe el contenido de un archivo `forced_names.cfg`: cada línea con un Steam ID y un nombre entre comillas se añade, o actualiza el nombre que ya está en la lista, y un mensaje dice cuántos se añadieron, actualizaron y omitieron.

![Añadir un nombre forzado](../images/es/admin-forced-names-add.webp)

![Importar un archivo forced_names.cfg](../images/es/admin-forced-names-import.webp)

Los nombres forzados forman parte del registro de jugadores del sitio: cada uno se guarda en el perfil del jugador, con quién lo definió y cuándo, y agregar, editar o quitar uno cambia el [nombre del jugador](players.es.md#el-nombre-del-jugador) en todas las páginas al instante. La página, la importación y la lista que leen los servidores de juego funcionan como antes.

Los servidores de juego leen la lista en `GET <sitio>/api/forced-names` con su token, como se describe en [Conectar un servidor de juego](../game-server.es.md).

### Solicitudes de nombre

Un jugador que entró con Steam pide un nuevo nombre en **Mi nombre**, en el menú de configuración de arriba, o en **Cambiar nombre**, junto al nombre en su propia página. La página lista las solicitudes del jugador con su estado; **Pedir un nuevo nombre** abre una ventana con el nombre, y **Cancelar la solicitud** retira una solicitud en espera. Un jugador tiene una solicitud en espera a la vez, y puede pedir de nuevo después de la respuesta.

Los administradores reciben un [aviso](notifications.es.md) y responden en la pestaña **Solicitudes de nombre** de **Nombres forzados**, con 20 solicitudes por página, las que están en espera primero y la misma búsqueda. **Aprobar** pone al jugador en la lista de nombres forzados con el nombre pedido, y **Rechazar** conserva el nombre actual. Los dos piden confirmación, y el jugador recibe un aviso. El nombre solo cambia después de la aprobación.

