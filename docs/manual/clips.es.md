# Clips

🌐 [English](clips.md) | [Português](clips.pt.md) | **Español**

Un jugador escribe `!clip` en el chat del juego, y el sitio guarda ese momento de la partida: un tramo de la transmisión en vivo del servidor en YouTube, con la campaña, el mapa, el marcador, los jugadores, el chat y los eventos. El autor ajusta el principio y el final, escribe una descripción y elige quién puede verlo.

Esta página es del módulo **Clips**, desactivado por defecto. Un administrador lo activa en **Administración > Módulos**. Necesita el módulo [servidor en vivo](live-server.es.md) y un servidor con las partidas transmitidas en YouTube.

## Contenido

- [Hacer un clip](#hacer-un-clip)
- [La página de un clip](#la-página-de-un-clip)
- [Dónde aparecen los clips](#dónde-aparecen-los-clips)
- [Pedir un baneo con un clip](#pedir-un-baneo-con-un-clip)
- [Para administradores](#para-administradores)
- [Bueno saber](#bueno-saber)

## Hacer un clip

Escribe `!clip` en el chat justo después de lo que quieres guardar. Un clip empieza 45 segundos antes del comando y termina 15 segundos después, salvo que la administración haya elegido otros números.

- Escribe una descripción junto, si quieres: `!clip boomer doble en la puerta`.
- `/clip` hace lo mismo sin mostrar el comando a los demás jugadores.
- La respuesta llega en el chat, solo a ti, con la dirección del clip.

El comando dice el motivo cuando no puede guardar el momento: la partida no está en vivo en YouTube, debes esperar algunos segundos desde tu último clip, llegaste al límite de clips en la partida, o solo los jugadores de la partida pueden hacer clips en este servidor.

## La página de un clip

La transmisión va con retraso respecto a la partida, por eso un clip nuevo avisa que el video todavía no llegó. La página lo abre sola, y también recibes una [notificación](notifications.es.md).

El video empieza al principio del clip y se detiene al final. Pulsa reproducir otra vez para seguir viendo la transmisión, o **Ver desde el principio** para volver a ver el clip.

En **Tu clip**, solo el autor cambia:

- la descripción;
- cuántos segundos tiene el clip antes y después del momento del comando, y el video vuelve a empezar con los nuevos números, para que compruebes antes de guardar;
- **Quién puede verlo**: solo tú, o todos;
- **Borrar el clip**, que no se puede deshacer. La transmisión sigue en YouTube.

Debajo del video, **El momento** muestra la partida y los jugadores de cada equipo, y **En cámara** a quién mostraba la transmisión, y por cuánto tiempo. **Chat y eventos** muestra lo que se escribió y lo que pasó en esos segundos.

![Tu clip, el momento y el chat en la página de un clip](../images/es/clip.webp)

## Dónde aparecen los clips

- **Más > Clips** (`/clips`): los clips mostrados a todos, los más nuevos primero, con una búsqueda por jugador, SteamID, mapa y descripción.
- **La página del jugador**: una pestaña **Clips** con los clips que el jugador muestra a todos.
- **Mis clips** (`/clips/mine`), en el menú de ajustes (el engranaje): todos los tuyos, también los que solo tú ves.

![La lista pública de clips](../images/es/clips.webp)

Un clip que solo su autor puede ver no se abre para nadie más, salvo los administradores, a no ser que una [solicitud de baneo](ban-requests.es.md) lo muestre.

## Pedir un baneo con un clip

Con el módulo **Solicitudes de baneo** encendido, un jugador con la sesión iniciada tiene el botón **Pedir un baneo** en la página de un clip. Elige a quién, entre los jugadores del clip, y escribe el motivo: quien lee la solicitud ve el clip allí mismo.

- El jugador tiene que aparecer en el clip, y el clip tiene que ser tuyo o estar mostrado a todos.
- Cuando la solicitud pasa a votación, todos ven el clip en ella, incluso uno que solo tú veías. No entra en la lista pública de clips.
- Mientras la solicitud está abierta, el autor no cambia ni borra el clip. Si otra persona pidió el baneo con tu clip, esto empieza cuando se abre la votación.
- Cuando el clip se borra o se quita, la solicitud sigue, sin él.

## Para administradores

**Administración > Clips** (`/admin/clips`) tiene dos pestañas.

**Clips** lista todos los clips, también los que solo ven sus autores. Abre una fila con el botón del ojo para ver los detalles, abrir el clip o quitarlo. El motivo es opcional, y el jugador lo ve en la notificación.

![Los clips en el área de administración](../images/es/admin-clips.webp)

**Configuración**:

| Ajuste | Por defecto | Qué hace |
|---|---|---|
| Segundos antes del comando | 45 | Cuánto de lo que pasó antes del comando guarda un clip nuevo. |
| Segundos después del comando | 15 | Cuánto de lo que pasó después guarda un clip nuevo. |
| Máximo de segundos antes, a elección del autor | 120 | Hasta dónde puede el autor adelantar el principio. |
| Máximo de segundos después, a elección del autor | 60 | Hasta dónde puede el autor llevar el final. |
| Quién puede ver un clip nuevo | Solo el autor | Si un clip nuevo espera a que su autor lo muestre a todos. |
| Segundos entre dos clips de un jugador | 60 | `0` para no esperar. |
| Clips de un jugador en una partida | 10 | `0` para no tener límite. |
| Los espectadores pueden hacer clips | Sí | Si el comando también atiende a quien solo mira. |
| Espera extra por el video, en segundos | 30 | Se suma al retraso de la transmisión, por el tiempo que YouTube tarda en dar el video. |

Cuando los clips empiezan demasiado pronto o demasiado tarde en el video, el **Ajuste de la posición, en segundos** los corrige todos a la vez. Está en **Configuración > Transmisiones**, porque también sirve al botón de YouTube de las partidas. Consulta [Transmisiones](administration.es.md#transmisiones).

Los servidores de juego necesitan el plugin `l4d2_clip`. Consulta [Conectar un servidor de juego](../game-server.es.md#paso-5-carga-los-plugins-en-tus-modos-de-partida).

## Bueno saber

- El sitio no guarda video. Un clip es un tramo de una transmisión que está en YouTube: cuando la eliminan allí, la página lo avisa y mantiene el resto del momento.
- En los primeros momentos de una transmisión, mientras YouTube todavía no la reproduce, el comando responde que la partida no está en vivo.
- Solo el autor elige mostrar un clip, por eso un clip nunca lleva por sí solo el nombre de un jugador a la lista pública, salvo que la administración haya elegido mostrar los clips nuevos a todos al instante.
- Desactivar el módulo oculta las páginas, y el comando responde que los clips no están disponibles. No borra nada.
- Los clips forman parte de la [copia de seguridad](backups-and-updates.es.md).
