# Reglas, abandonos de partida e incidencias

🌐 [English](rules.md) | [Português](rules.pt.md) | **Español**

La página **Reglas** (`/rules`), enlazada en el menú, les dice a los jugadores qué se espera de ellos en los servidores de juego. Los **abandonos de partida** son la primera regla que el sitio aplica por sí mismo: quien deja una partida y no vuelve pierde experiencia y queda baneado por un tiempo, sin que nadie decida caso por caso.

Son tres módulos, desactivados por defecto: **Reglas**, **Abandonos de partida** e [**Incidencias**](#fuego-amigo-e-incidencias). Un administrador los activa en **Administración > Módulos**. Los abandonos necesitan los módulos de ranking y de [bans](bans.es.md), y el plugin `l4d2_abandon` en los servidores de juego.

## Contenido

- [La página Reglas](#la-página-reglas)
- [Qué es un abandono](#qué-es-un-abandono)
- [Salir sin abandonar](#salir-sin-abandonar)
- [Cuánto cuesta un abandono](#cuánto-cuesta-un-abandono)
- [Para administradores](#para-administradores)
- [Fuego amigo e incidencias](#fuego-amigo-e-incidencias)
- [Conviene saber](#conviene-saber)

## La página Reglas

La administración escribe el texto en **Administración > Reglas** (`/admin/rules`), en Markdown, uno para cada idioma del sitio. El visitante lee el de su idioma, o el que está en inglés cuando está vacío.

Con los abandonos de partida activados, la página empieza por esa regla, escrita por el propio sitio con los valores en vigor, así que nunca contradice los ajustes.

![La página Reglas](../images/es/rules.webp)

## Qué es un abandono

La regla empieza cuando el primer mapa entra en juego con los dos equipos completos, y sigue hasta el final de la partida.

| Qué pasó | Resultado |
|---|---|
| Salió del servidor, fue a los espectadores o lo movieron allí por ausencia o por el lerp, las tasas o la tercera persona de su propio juego, y volvió en hasta 5 minutos | Nada |
| No volvió en 5 minutos | Abandono |
| Perdió la conexión: el juego, internet o la luz | Abandono solo después de 10 minutos |
| Alguien tomó el lugar mientras el jugador estaba fuera, con o sin `!sub`, y los dos equipos están completos | No es abandono |
| Tomó el lugar de alguien en una partida en curso, con o sin `!accept` | Tiene que quedarse desde entonces, como quien empezó la partida |
| Salió de una partida a la que ya le faltaba alguien que no volvió | No es abandono |
| Lo expulsaron, o lo movió a los espectadores un administrador o un mix | No es abandono |
| El servidor estuvo lleno la mayor parte del tiempo, o se cayó | No es abandono |
| La mayoría de los jugadores salió de golpe, o tres o más perdieron la conexión a la vez | No es abandono |
| La partida se jugó hasta el final, se rindió un equipo o se terminó por voto | Todos pueden salir |
| El mapa anterior al finale terminó, en una campaña de cinco mapas o más, y el finale todavía no empezó | Todos pueden salir, hasta que entre en juego |
| Ya había salido cuando la partida terminó por rendición o votación | Todavía tiene que volver al servidor a tiempo |

Volver a un equipo que ya está completo también cuenta como volver: el jugador se quedó sin lugar, y está libre. Quien se reconecta tiene al menos 2 minutos para entrar en un equipo.

Los juegos de campeonato quedan fuera.

## Salir sin abandonar

| Comando | Qué hace |
|---|---|
| `!sub` | Pide un sustituto. Se avisa a los espectadores, cada 3 minutos, hasta que alguien acepte. |
| `!accept` | Un espectador toma el lugar de quien pidió primero. Desde ese momento la partida cuenta para él. |
| `!endmatch` | Vota para terminar la partida. Con el 60 % de los jugadores en los equipos, todos pueden salir. El mapa no cambia. |

`!substituto`, `!aceitar` y `!encerrar` hacen lo mismo.

## Cuánto cuesta un abandono

| Abandono | Experiencia | Ban de los servidores |
|---|---|---|
| 1.º | -150 | 2 días |
| 2.º | -300 | 3 días |
| 3.º en adelante | -500 | 1 semana |

- Los abandonos de todos los servidores de juego cuentan juntos.
- Después de 30 días sin abandono, el siguiente vuelve a ser el primero.
- La experiencia ya incluye el [rage quit](ranking.es.md): cuando la partida muestra uno para el mismo jugador, no se descuenta dos veces.
- El ban aparece en la lista pública de bans, y la experiencia en la página del jugador, ambos como dados por la regla automática.

## Para administradores

**Administración > Abandonos de partida** (`/admin/abandons`) tiene dos pestañas.

**Abandonos de partida** lista cada abandono. Abre una fila con el botón del ojo para ver los detalles o deshacerlo: el jugador recupera la experiencia, se quita el ban y el abandono deja de contar.

![Los abandonos de partida en el área de administración](../images/es/admin-abandons.webp)

**Configuración**:

![Los ajustes de los abandonos de partida](../images/es/admin-abandons-settings.webp)

| Ajuste | Por defecto | Qué hace |
|---|---|---|
| Qué hacer con un abandono | Solo registrarlo | Mientras solo registra, nadie es castigado: úsalo para revisar la lista antes. Los abandonos registrados así nunca cuentan después. |
| Minutos para volver | 5 | Para quien salió, fue a los espectadores o estaba ausente. |
| Caída de conexión (min) | 10 | Nunca menor que el tiempo de arriba. |
| Días para reiniciar | 30 | Cuándo la cuenta vuelve al primero. |
| Votos para terminar (%) | 60 | De los jugadores en los equipos. De 51 a 100. |
| Experiencia perdida y ban, en horas | 150 y 48, 300 y 72, 500 y 168 | Para el 1.º, el 2.º y el 3.er abandono en adelante. `0` omite esa parte. |

Los servidores de juego leen los tiempos cuando empieza un mapa. El castigo usa los valores del momento en que el abandono llega al sitio.

Los servidores de juego necesitan el plugin `l4d2_abandon`. Consulta [Conectar un servidor de juego](../game-server.es.md#paso-5-carga-los-plugins-en-tus-modos-de-partida).

## Fuego amigo e incidencias

Con el módulo **Incidencias** activado, y el plugin `l4d2_incidents` en los servidores de juego, se vigilan dos cosas desde que una ronda empieza hasta que termina.

**Fuego amigo.** El daño de cada jugador a sus compañeros se suma durante toda la ronda, también a quien ya está caído o tiene poca vida, y salir y volver no lo borra. El fuego no cuenta, ni los disparos a quien está atrapado por un infectado.

| Daño en la ronda | Qué pasa |
|---|---|
| 20 | Un aviso en la pantalla del jugador, que nadie más ve |
| 30 | Los disparos del jugador ya no hieren al equipo hasta que termina la ronda, y el caso va al sitio |

**Muertes y caídas.** Un superviviente que muere sin que nadie lo cause queda registrado: una caída, un lugar mortal del mapa, el comando kill o daño propio. También una caída que solo derriba. Nada de esto se castiga solo, porque la mayoría son accidentes.

**Administración > Incidencias** (`/admin/incidents`) tiene tres pestañas: **Fuego amigo**, **Muertes y caídas** y **Configuración**.

![Las incidencias en el área de administración](../images/es/admin-incidents.webp)

El botón de una fila abre la incidencia, con:

- el clip del momento, cuando el servidor se estaba transmitiendo y el módulo **Clips** está activado. Solo lo ve la administración. Cuando el jugador es baneado, la [página del baneo](bans.es.md#la-página-de-un-baneo) muestra el momento a todos;
- quién fue alcanzado, con qué y cómo; o, en una muerte, las señales de un accidente o de algo hecho a propósito: un infectado empujando o atrapando al jugador, un salto, la vida, cuántos compañeros estaban de pie;
- el lugar, el camino de los últimos 10 segundos, quién estaba jugando, y los disparos y el chat segundo a segundo;
- la decisión: **Fue a propósito: castigar** quita la experiencia y banea según los pasos de la configuración, y **Fue un accidente: descartar** devuelve lo que se quitó.

![Una incidencia](../images/es/admin-incident.webp)

**Configuración**:

![La configuración de las incidencias](../images/es/admin-incidents-settings.webp)

| Ajuste | Por defecto | Qué hace |
|---|---|---|
| Qué hacer por encima del límite | Solo registrar | Vale para el fuego amigo. En ambos casos los disparos dejan de herir al equipo; lo que solo se registra nunca cuenta después. |
| Daño para avisar | 20 | `0` para no avisar. |
| Daño para detener | 30 | Desde aquí los disparos ya no hieren al equipo en la ronda. |
| Días para reiniciar | 30 | Cuándo la cuenta vuelve a la primera. |
| Muertes y caídas sin que nadie lo cause | Activado | Desactivado, solo se registra el fuego amigo. |
| Un clip de cada incidencia | Activado | Necesita el módulo **Clips** y una transmisión. |
| Experiencia perdida y baneo, en horas | 150 y 48, 300 y 72, 500 y 168 | Para la 1.ª, la 2.ª y la 3.ª vez en adelante. Cada tipo de incidencia tiene su propia cuenta. |

Los servidores de juego leen los ajustes cuando empieza un mapa y cuando empieza una ronda.

## Conviene saber

- El servidor de juego solo cuenta lo que pasó; quien decide es el sitio. Cuando el sitio no responde, el abandono espera en el servidor y se envía de nuevo.
- Un jugador que ya estaba baneado no podía volver, así que el abandono no se cuenta.
- Cuando el servidor se reinicia porque todos salieron, quien salió primero todavía tiene que volver a tiempo.
- Desactivar el módulo detiene la regla en el mapa siguiente. Los castigos ya dados siguen.
