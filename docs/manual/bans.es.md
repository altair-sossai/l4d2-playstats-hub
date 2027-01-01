# Baneos

🌐 [English](bans.md) | [Português](bans.pt.md) | **Español**

Los baneos del sitio son una sola lista: cada uno dice qué ya no puede hacer el jugador, como entrar en los servidores o escribir en el chat del sitio. El módulo Baneos guarda a los jugadores baneados de los servidores. Los baneos dados en el juego con los comandos de siempre de SourceMod llegan solos, los administradores también pueden banear desde el sitio, y los servidores consultan al sitio sobre cada jugador que se conecta. Todos pueden ver quién está baneado, por qué y cuándo termina el baneo.

[Volver al manual](README.es.md)

## Contenido

- [Encender el módulo](#encender-el-módulo)
- [Para jugadores](#para-jugadores)
- [Qué impide un baneo](#qué-impide-un-baneo)
- [Para administradores](#para-administradores)
- [Baneos dados en el juego](#baneos-dados-en-el-juego)
- [Cómo los servidores aplican los baneos](#cómo-los-servidores-aplican-los-baneos)
- [Cuentas relacionadas y alertas](#cuentas-relacionadas-y-alertas)
- [Importar banned_user.cfg](#importar-banned_usercfg)

## Encender el módulo

El módulo viene apagado en un sitio nuevo. Enciende **Baneos** en **Administración → Módulos** e instala el plugin `l4d2_bans` en cada servidor (ver [Conectar un servidor](../game-server.es.md)). Sin el plugin la lista existe en el sitio, pero los servidores no envían sus baneos ni revisan a los jugadores. Con el módulo apagado, **Administración → Baneos** sigue para lo que impiden los otros módulos, y la lista pública, la importación, las alertas y los servidores quedan apagados.

## Para jugadores

![La lista pública de baneos](../images/es/bans.webp)

**Más → Baneos** abre `/bans`, la lista de los jugadores baneados ahora, de los más recientes a los más antiguos. Cada baneo muestra el jugador, de dónde vino (fuego amigo, abandono de partida, solicitud de baneo, votación, administración, etc.), el motivo, cuándo y dónde se dio, y cuándo termina y cuánto falta (o **Permanente**). La búsqueda encuentra un baneo por nombre, Steam ID o motivo. Con [Solicitudes de baneo](ban-requests.es.md) activado, la misma página tiene el botón **Pedir un baneo** arriba y las pestañas **En votación**, **Solicitudes cerradas** y **Mis solicitudes**. Los baneos terminados no están en esta lista. Un jugador conectado al sitio que está baneado ve sus propios baneos arriba.

![La lista pública de baneos en un teléfono](../images/es/phone-bans.webp)

### La página de un baneo

![La página de un baneo](../images/es/ban.webp)

**Ver el clip y los detalles**, o **Ver los detalles** cuando no hay video, abre la página del baneo (`/bans/{id}`), que cuenta lo que pasó. El sitio la escribe solo con lo que ya sabe:

- **Video**: el momento en la transmisión de la partida, con el módulo [Clips](clips.es.md) activado. **Transmisión en 2:54**, en la lista, abre el mismo momento en YouTube. Nadie necesita hacer un clip: un abandono o una incidencia se encuentra en la transmisión por su hora, y una solicitud de baneo muestra su propio clip, también cuando solo su autor podía verlo.
- **Por qué se dio este baneo**: en un [abandono de partida](rules.es.md), cómo salió el jugador; en el fuego amigo, el daño y a quién le dio; en una muerte a propósito, lo que registró el juego; en una [solicitud de baneo](ban-requests.es.md) que se publicó, lo que dice y el enlace a los votos. Un baneo dado a mano tiene solo el motivo escrito.
- **Detalles**: el día, el servidor, el mapa, el momento de la ronda, qué vez es esta, la experiencia perdida, el final y quién baneó.

Cuando la partida no se estaba transmitiendo, la página lo dice y no hay video. El chat de una incidencia queda solo con los administradores, igual que una solicitud que no se publicó.

Cualquiera abre la página de un baneo de los servidores mientras dura. Después de que termina, y en los baneos que impiden otras cosas, solo el jugador baneado y los administradores la abren.

La página de un jugador baneado empieza con un aviso rojo: "*Nombre* está baneado de los servidores hasta *fecha*", o "de forma permanente", con el motivo y un enlace a la página del baneo.

![El aviso en la página de un jugador baneado](../images/es/player-ban.webp)

Un jugador baneado que intenta entrar en un servidor es expulsado con un mensaje en el idioma del juego: hasta cuándo, el motivo y la dirección de la página del baneo. No hay forma de disputar un baneo en el sitio.

Un jugador conectado al sitio recibe aviso en la campana cuando es baneado y cuando se levanta el baneo (ver [Notificaciones](notifications.es.md)).

Las direcciones IP, las cuentas relacionadas y las alertas nunca se muestran al público: solo los administradores las ven.

## Qué impide un baneo

Un baneo dice qué ya no puede hacer el jugador. Elige uno o más:

| Opción | Qué impide | Aparece cuando |
|---|---|---|
| Entrar en los servidores de juego | Jugar en los servidores. Solo este es público. | Baneos está activado |
| Escribir en el chat del sitio | Escribir en el chat del juego desde la página en vivo. No silencia al jugador dentro del juego. | Chat del sitio está activado |
| Votar en el ranking de la comunidad | Votar quién juega mejor. También puedes eliminar los votos ya dados. | Ranking de la comunidad está activado |
| Pedir el baneo de un jugador | Abrir [solicitudes de baneo](ban-requests.es.md). También puedes rechazar las pendientes. | Solicitudes de baneo está activado |
| Votar en baneos | Votar en las solicitudes de baneo. | Solicitudes de baneo está activado |
| Pedir un nombre nuevo | Pedir otro nombre. | Siempre |
| Comprar skins | Comprar skins. El jugador conserva y equipa las que tiene. | Tienda de skins está activada |
| Pedir participar en los campeonatos | Pedir una plaza. La administración aún puede añadir al jugador. | Campeonatos está activado |
| Mostrar canales de streaming | Mostrar [canales de streaming](streaming-channels.es.md) y pedir nuevos. Ocultar y quitar siguen funcionando. Los canales del jugador desaparecen del sitio mientras dure el baneo, y vuelven cuando termina. | Canales de streaming está activado |

Un jugador tiene un baneo activo para cada una, así que una semana sin chat y un baneo permanente de los servidores son dos baneos, cada uno con su motivo y su final. Cada baneo guarda su historial. El jugador lee el motivo y el final en la página de lo que está impedido, y todos sus baneos arriba en la página de baneos.

## Para administradores

![Los baneos en el área de administración](../images/es/admin-bans.webp)

**Administración → Baneos** (`/admin/bans`) tiene estas pestañas:

| Pestaña | Qué muestra |
|---|---|
| Activos | Los baneos vigentes, con el jugador, qué impide, el motivo y el fin. **Detalles** abre una ventana con todo sobre el baneo: el día, quién baneó (un administrador, **Servidor** para un baneo dado desde la consola o por un plugin, **Votación**, **Regla automática** para un [abandono de partida](rules.es.md) o por fuego amigo, o **Importado**, con el comando y el servidor debajo) y los **Intentos** del jugador de entrar después del baneo. |
| Terminados | Los baneos que expiraron o fueron levantados. **Detalles** dice quién los levantó y por qué. Nada se borra: este es el historial. |
| Alertas | Cuentas que comparten una dirección IP con una cuenta baneada y no fueron baneadas. **Detalles** tiene los botones para banear e ignorar. Ver [Cuentas relacionadas y alertas](#cuentas-relacionadas-y-alertas). |

Las solicitudes de los jugadores tienen su propia página, **Solicitudes de baneo**, cuando [ese módulo](ban-requests.es.md) está activado.

La búsqueda de arriba filtra las pestañas Activos y Terminados por nombre, Steam ID o motivo, y la lista de al lado muestra solo los baneos que impiden una cosa.

| Botón | Qué hace |
|---|---|
| **Añadir** | Abre la ventana **Banear a un jugador**: el jugador (un Steam ID, un enlace de perfil o **Buscar jugador**), [qué impide](#qué-impide-un-baneo), la duración y el motivo. La duración es **Permanente**, 1 hora, 1 día, 3 días, 1 semana, 2 semanas, 1 mes, 3 meses, 1 año, todas contadas desde ahora, o **Hasta una fecha**, un día y hora en la zona horaria del sitio. Un jugador ya baneado de una de las opciones no puede ser baneado de ella otra vez: edita ese baneo. |
| **Detalles** → **Editar** | Cambia qué impide un baneo activo, su fin y su motivo. |
| **Detalles** → **Desbanear** | Levanta el baneo al instante. El motivo que escribas queda en el historial y solo lo ven los administradores. |
| **Importar** | Lee un archivo `banned_user.cfg`. Ver [Importar banned_user.cfg](#importar-banned_usercfg). |

![Banear a un jugador](../images/es/admin-bans-add.webp)

Cada cambio pide confirmación. Con el [módulo del servidor en vivo](live-server.es.md) encendido, un baneo, un cambio o un desbaneo hecho en el sitio llega a los servidores en pocos segundos: un jugador baneado que está jugando es expulsado, y un jugador desbaneado sale de la lista de baneos del servidor. Sin ese módulo, el cambio se aplica la próxima vez que el jugador se conecte.

## Baneos dados en el juego

El plugin `l4d2_bans` no añade comandos. Escucha los baneos de SourceMod, así que todo lo que banea a un jugador llega al sitio:

| En el juego | En el sitio |
|---|---|
| `sm_ban <jugador> <minutos> [motivo]`, o el baneo del menú de admin | Un baneo de esa duración (0 es permanente), con el administrador que lo dio. |
| `sm_addban <minutos> <steamid> [motivo]` | Lo mismo, para un jugador que no está en el servidor. |
| Una votación de baneo (`sm_voteban`) | Un baneo mostrado como **Votación**. |
| Un plugin que banea, como `l4d2_mix` cuando un jugador abandona el mix | Un baneo mostrado como **Servidor**, con el comando del plugin. Es un baneo normal, listado como los demás. |
| `sm_unban <steamid>` | Libera el acceso a los servidores. Lo demás que impide el baneo sigue impedido. |

Un baneo dado por un [abandono de partida](rules.es.md) aparece como **Regla automática**. Quitarlo aquí deja el abandono contado y la experiencia perdida: para devolver la experiencia y quitar el baneo juntos, deshaz el abandono en **Administración > Abandonos de partida**. Lo mismo vale para un baneo de **Administración > Incidencias**: descarta la incidencia allí.

Banear otra vez a un jugador que ya está baneado de los servidores reemplaza el fin y el motivo de ese baneo. Cuando el baneo también impide otras cosas, siguen en un baneo propio, con el motivo y el fin que tenían. Solo se guardan los baneos por Steam ID; un baneo por dirección IP (`sm_banip`) lo aplica el servidor, pero no llega al sitio.

El servidor sigue aplicando sus propios baneos como antes, así que un baneo dado con el sitio caído sigue valiendo en ese servidor. El plugin guarda los baneos que el sitio no recibió y los envía de nuevo cada minuto.

## Cómo los servidores aplican los baneos

Cuando un jugador se conecta, el plugin consulta al sitio sobre ese jugador, una vez. El sitio responde por un índice, así que el tamaño de la lista no importa, y el servidor no espera la respuesta: la consulta corre en segundo plano. Cuando el jugador está baneado, el plugin lo expulsa con el motivo y también añade el baneo al propio servidor por el tiempo que falta, así que un jugador que se reconecta es rechazado por el servidor sin consultar al sitio otra vez. Ese rechazo es un mensaje del propio juego, sin el motivo: el mensaje con el motivo, el final y la dirección de la página aparece solo en el primer intento. Cada uno de estos intentos se cuenta en la pestaña **Activos**.

El servidor guarda estos baneos en memoria hasta que se reinicia. Desde la versión 1.0.1 el plugin no los escribe en `cfg/banned_user.cfg`, que varios servidores de juego que comparten una instalación sobrescribirían entre sí; después de un reinicio, se consulta al sitio de nuevo cuando el jugador se conecta.

Si el sitio no responde, el jugador entra, salvo por los baneos que el propio servidor guarda: los dados en ese servidor y los que aprendió del sitio desde que se inició.

## Cuentas relacionadas y alertas

![Las alertas de cuentas relacionadas](../images/es/admin-bans-alerts.webp)

El sitio sabe qué cuentas de Steam se conectaron desde la misma dirección IP (ver [Conexiones de jugadores](moderation.es.md)).

Cuando baneas a un jugador desde el sitio y ese jugador tiene cuentas relacionadas, una ventana las lista y pregunta si también deben ser baneadas, con las mismas opciones, la misma duración y el mismo motivo. Desmarca una cuenta para dejarla fuera; las cuentas que ya están baneadas aparecen marcadas y no se pueden elegir.

Solo los baneos de los servidores generan alertas. Se crea una alerta, y los administradores reciben aviso en la campana, cuando:

- una cuenta se conecta desde la dirección de una cuenta baneada después del baneo, o el jugador baneado se conecta desde una dirección nueva donde jugaron otras cuentas;
- un baneo llega de un servidor, o se importa, y el jugador ya comparte una dirección con otras cuentas.

La pestaña **Alertas** lista la cuenta, la cuenta baneada con la que está relacionada y el motivo de ese baneo. **Banear** abre la ventana **Banear a un jugador** con la cuenta, el motivo "Cuenta relacionada de *nombre*" y el fin del baneo original. **Ignorar** cierra la alerta, y no vuelve a aparecer para ese baneo. Una alerta también sale de la lista cuando la cuenta es baneada o cuando termina el baneo original.

## Importar banned_user.cfg

**Importar** recibe el contenido del archivo `cfg/banned_user.cfg` de un servidor. Cada línea `banid` se convierte en un baneo. Los comentarios escritos encima de ella se leen cuando siguen este formato:

```text
// Name: Jugador
// Ban date: 2026-08-24
// Expire in: never
// Ban reason: Trampas
banid 0 STEAM_0:1:12345678
banid 0 STEAM_1:1:12345678
```

Las dos líneas del mismo jugador se convierten en un solo baneo. Una línea en blanco separa a los jugadores. Los jugadores que ya están baneados, y los baneos cuyo fin ya pasó, se quedan como están; las líneas que no se pueden leer se cuentan y se omiten. Los baneos importados se muestran como **Importado**.
