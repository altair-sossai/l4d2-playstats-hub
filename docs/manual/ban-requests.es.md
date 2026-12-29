# Solicitudes de baneo

🌐 [English](ban-requests.md) | [Português](ban-requests.pt.md) | **Español**

Los jugadores con sesión de Steam piden el baneo de un jugador. La administración lee cada solicitud primero y la rechaza, banea al momento o abre una votación de sí o no para todos.

[Volver al manual](README.es.md)

## Contenido

- [Encender el módulo](#encender-el-módulo)
- [Pedir un baneo](#pedir-un-baneo)
- [Quién ve una solicitud](#quién-ve-una-solicitud)
- [Votación](#votación)
- [Para administradores](#para-administradores)
- [Configuración](#configuración)

## Encender el módulo

Enciende **Solicitudes de baneo** en **Administración → Módulos**. Necesita el módulo [Baneos](bans.es.md) y viene apagado en un sitio nuevo.

## Pedir un baneo

Abre la página del jugador y elige **Pedir un baneo**, o abre **Más → Baneos** y usa el mismo botón en la parte superior de la página. Un visitante entra primero con Steam y después encuentra la ventana abierta. Elige al jugador y escribe el motivo: es obligatorio, de hasta 2000 caracteres, y los enlaces se pueden abrir.

Con el módulo [Clips](clips.es.md) encendido, la ventana también ofrece los clips en los que aparece el jugador: los tuyos, y los mostrados a todos. Elige uno, y su video se reproduce en la página de la solicitud. El clip es opcional, y también puedes empezar por él: **Pedir un baneo**, en la página de un clip, lista quién está en él y abre la ventana con el jugador y el clip ya elegidos.

Puedes pedir un baneo cuando:

- tienes la sesión iniciada y jugaste al menos una partida con o contra ese jugador, en cualquier temporada;
- no hay una solicitud abierta sobre ese jugador: solo existe una a la vez;
- tienes menos solicitudes abiertas que el límite, 2 de forma predeterminada;
- el jugador no está baneado de los servidores de juego;
- ninguna solicitud sobre ese jugador se rechazó en los últimos días, 30 de forma predeterminada;
- la administración no te impidió pedir baneos.

**Mis solicitudes** lista las tuyas. Mientras una solicitud espera a la administración, puedes cancelarla.

## Quién ve una solicitud

| Situación | Quién la ve |
|---|---|
| Esperando revisión, o cancelada | Solo quien la hizo y los administradores. |
| Rechazada en la revisión | Solo quien la hizo y los administradores, con el motivo del rechazo. |
| En votación, esperando decisión, baneado, o no aprobada en la votación | Todos, con el jugador, quién la hizo, el motivo completo, las partidas de los dos, quién decidió, los totales, los votos y la respuesta de la administración. |

## Votación

Cuando se abre una votación, todos reciben una notificación. La página de la solicitud muestra el baneo propuesto (qué impide y por cuánto tiempo), y cada jugador responde **Sí, banear** o **No, no banear**, sin texto. La misma página enfrenta los votos a favor y en contra, con la foto y el nombre de quien votó de cada lado debajo del marcador, y tu foto con un marco amarillo. Cuando la solicitud tiene un clip, su video está en la página, encima de los votos, y **Abrir el clip** muestra los jugadores, el chat y los eventos del momento. Las listas también tienen un enlace a él. Hay un voto por jugador, que se puede cambiar hasta el final de la votación.

El jugador de la solicitud no vota. Un jugador baneado de los servidores de juego, impedido de votar en baneos, o con menos partidas que el mínimo tampoco vota.

La votación aprueba el baneo cuando tiene el mínimo de votos y el porcentaje a favor, ambos escritos en la página. Tu voto aparece relleno en las listas, y el botón de una votación en la que aún no votaste es verde. Las listas muestran, para cada votación en curso, los votos a favor y en contra, cuántos votos faltan, y **Siendo aprobado** o **Siendo rechazado**: lo que pasaría si la votación terminara ahora, con el tiempo restante y una barra con una marca en el porcentaje que necesita. Una votación aprobada no banea por sí sola: la administración aplica el baneo o lo rechaza.

## Para administradores

**Administración → Solicitudes de baneo** lista las solicitudes, primero las que te esperan. Abre una y usa el botón **Decidir**:

| Opción | Qué hace |
|---|---|
| **Abrir votación** | Pregunta cuántas horas, qué impide el baneo, por cuánto tiempo y el motivo, y publica la solicitud. |
| **Banear ahora** / **Aplicar el baneo** | Banea con lo que elijas, publica la solicitud y avisa a todos. El baneo lleva a la solicitud. |
| **Rechazar** | Pregunta por qué. Lo lee quien la hizo. |
| **Cerrar la votación ahora** | Cuenta los votos dados hasta aquí. |
| **Reabrir la votación** | Para una votación que terminó antes del plazo: mantiene los votos y continúa hasta el final del plazo, aunque las votaciones terminen al alcanzar el mínimo de votos. |
| **Impedir que … pida baneos** | Abre la ventana de banear con el jugador y **Pedir el baneo de un jugador** elegidos. También puedes rechazar sus solicitudes pendientes. |

Un administrador abre un voto por la foto, y lee la fecha y las **Cuentas relacionadas**: votantes, el jugador y quien lo pidió que comparten una dirección IP. **Anular**, en la misma ventana, quita un voto de la cuenta y lo lleva a **Votos anulados**, y **Contar otra vez** lo devuelve.

Un administrador no decide una solicitud sobre sí mismo. Una solicitud que espera a la administración se cierra sola cuando el jugador es baneado de otra forma. Una votación en curso no: continúa hasta el final del plazo, sean cuales sean los votos, salvo que un administrador la cierre o que las votaciones terminen al alcanzar el mínimo de votos (ver [Configuración](#configuración)).

## Configuración

La pestaña **Configuración** de **Administración → Solicitudes de baneo**:

| Ajuste | Predeterminado |
|---|---|
| Solicitudes abiertas por jugador | 2 |
| Mínimo de partidas para pedir un baneo | 0 (siempre hace falta una partida con o contra el jugador) |
| Días antes de volver a pedir sobre el mismo jugador | 30 |
| Horas de una votación | 72 |
| Cuándo termina una votación: al final del plazo, o al alcanzar el mínimo de votos (se comprueba cada minuto), cuando solo deciden los primeros votos | Al final del plazo |
| Mínimo de votos | 10 |
| Votos a favor para aprobar | 60% |
| Mínimo de partidas para votar | 1 |
| Mostrar quién votó y cómo | Activado |

Un nuevo término, mínimo de votos o porcentaje vale para las próximas votaciones. Marca **Cambiar también las votaciones en curso** antes de guardar para aplicarlo a ellas, salvo a una votación sobre ti.

La pestaña **Pausa** [pausa](pauses.es.md) las solicitudes o los votos. Con los votos en pausa, el tiempo que queda de cada votación se detiene.
