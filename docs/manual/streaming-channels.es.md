# Canales de streaming

🌐 [English](streaming-channels.md) | [Português](streaming-channels.pt.md) | **Español**

Los jugadores que transmiten sus partidas añaden sus canales al sitio. Después de que la administración aprueba un canal, el sitio lo muestra en la página del jugador y, mientras el jugador está conectado a un servidor de juego, en la [página en vivo](live-server.es.md), para que los visitantes sigan al jugador en vivo.

Esta página pertenece al módulo **Canales de streaming**, apagado por defecto. Un administrador lo enciende en **Administración > Módulos**.

## Contenido

- [Las plataformas](#las-plataformas)
- [Añadir un canal](#añadir-un-canal)
- [Cambiar, ocultar y borrar un canal](#cambiar-ocultar-y-borrar-un-canal)
- [Dónde aparece un canal](#dónde-aparece-un-canal)
- [Revisar las solicitudes](#revisar-las-solicitudes)
- [Bloquear a un jugador](#bloquear-a-un-jugador)
- [Bueno saber](#bueno-saber)

## Las plataformas

| Plataforma | Direcciones aceptadas | El enlace en vivo abre |
|---|---|---|
| YouTube | `youtube.com/@handle`, `youtube.com/channel/UC…`, `youtube.com/c/nombre`, `youtube.com/user/nombre`, o solo `@handle` | `youtube.com/@handle/live`, la transmisión en curso |
| Twitch | `twitch.tv/nombre`, o solo `nombre` | `twitch.tv/nombre` |
| Kick | `kick.com/nombre`, o solo `nombre` | `kick.com/nombre` |
| TikTok | `tiktok.com/@nombre`, o solo `@nombre` | `tiktok.com/@nombre/live` |

Un jugador tiene como máximo un canal en cada plataforma. El sitio guarda solo el canal, nunca la dirección tal como se escribió, así que un enlace a un vídeo, a otro sitio o con partes de más se rechaza o se reduce al canal.

## Añadir un canal

1. Inicia sesión con Steam y abre **Mis canales** en el menú de ajustes (el engranaje), o **Añade tus canales** en tu propia página de jugador.
2. Haz clic en **Añadir** junto a la plataforma, pega la dirección de tu canal y haz clic en **Enviar para aprobación**.
3. La administración recibe una notificación y revisa el canal. Recibes una notificación con la respuesta.

Mientras una solicitud espera, ese canal no se puede cambiar de nuevo: pide una vez y espera la respuesta. Las demás plataformas siguen libres, así que puedes enviar un canal de Twitch y uno de Kick a la vez. **Quitar** cancela una solicitud que espera.

Un canal que otro jugador ya usa, aprobado o en espera, se rechaza.

## Cambiar, ocultar y borrar un canal

Cuando un canal está aprobado, **Mis canales** muestra tres botones:

- **Cambiar**: envía una nueva dirección. Es una solicitud que la administración aprueba o rechaza, y el canal actual sigue en el sitio hasta que se apruebe el nuevo. Cuando una solicitud se rechaza, **Mis canales** muestra lo que se rechazó y el motivo, y el canal queda como estaba.
- **Ocultar** y **Mostrar**: quitan el canal del sitio, o lo vuelven a poner, de inmediato y sin perderlo. No necesitan aprobación y funcionan en cualquier momento, incluso con un cambio en espera.
- **Quitar**: elimina el canal de inmediato, junto con cualquier solicitud sobre él. Para mostrarlo de nuevo, envíalo otra vez para aprobación.

## Dónde aparece un canal

- **La página del jugador**: una línea **Canales** en la pestaña General, con un enlace a cada canal aprobado. También aparece en la página de un jugador sin estadísticas.
- **La página en vivo**: mientras el jugador está conectado, como superviviente, infectado o espectador, el icono y la @ de cada canal aparecen junto al nombre, cortados después de 14 caracteres, y un panel **Sigue en vivo** a la derecha de los mensajes del chat, debajo de ellos en un teléfono, invita a los visitantes a seguir a esos jugadores: una línea para cada uno, con la foto y el nombre, y a la derecha un botón grande con el icono de cada canal.

Un canal oculto, un canal que espera su primera aprobación y los canales de un jugador bloqueado no aparecen.

## Revisar las solicitudes

**Administración > Canales de streaming** (`/admin/channels`) tiene dos pestañas:

- **Solicitudes**: lo que espera respuesta, las más antiguas primero, con la cuenta en la pestaña.
- **Canales**: todos los canales, los que esperan primero.

Abre una fila con el botón del ojo. La ventana muestra el jugador, el canal aprobado, la solicitud con la nueva dirección y su fecha, y el último rechazo. Abre los enlaces para comprobar que el canal es del jugador y no tiene nada inapropiado, y haz clic en **Aprobar** o **Rechazar**. El motivo del rechazo es opcional y el jugador lo ve.

**Borrar el canal**, en la misma ventana, quita un canal aprobado del sitio de inmediato, junto con cualquier solicitud sobre él, sin esperar al jugador. Úsalo para un canal que pasó a tener contenido inapropiado. Se avisa al jugador, con el motivo que escribas.

Cada solicitud nueva envía una notificación a los administradores, y cada respuesta envía una al jugador.

## Bloquear a un jugador

Un jugador que sigue enviando canales incorrectos puede ser bloqueado: da un [baneo](bans.es.md) con **Mostrar canales de streaming** marcado. Mientras dure el baneo:

- los canales del jugador desaparecen de la página del jugador y de la página en vivo;
- el jugador no puede enviar, cambiar ni mostrar canales, y **Mis canales** muestra el motivo del baneo; ocultar y quitar siguen funcionando;
- los administradores no reciben más solicitudes del jugador.

Los canales no se borran: vuelven cuando el baneo termina o se levanta.

## Bueno saber

- El sitio no comprueba si el canal está transmitiendo en ese momento: muestra el canal mientras el jugador está en el servidor.
- Apagar el módulo oculta las páginas y los canales, y no borra nada.
- Los canales forman parte de la [copia de seguridad](backups-and-updates.es.md).
