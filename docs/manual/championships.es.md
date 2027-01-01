# Campeonatos

🌐 [English](championships.md) | [Português](championships.pt.md) | **Español**

El módulo Campeonatos organiza campeonatos jugados en los servidores de juego de la comunidad: los participantes, los equipos y cómo se forman, las fases (liga, con grupos, y eliminatoria), las campañas de cada juego, las fechas, los resultados y las estadísticas. Viene desactivado; actívalo en [Administración > Módulos](administration.es.md#módulos).

[Volver al manual](README.es.md)

## Contenido

- [Para jugadores](#para-jugadores)
  - [La página de campeonatos](#la-página-de-campeonatos)
  - [La página de un campeonato](#la-página-de-un-campeonato)
  - [Pedir participar](#pedir-participar)
  - [La página de una serie](#la-página-de-una-serie)
  - [El área del capitán](#el-área-del-capitán)
- [Para administradores](#para-administradores)
  - [Crear un campeonato](#crear-un-campeonato)
  - [Configuración](#configuración)
  - [Reglas](#reglas)
  - [Transmisiones](#transmisiones)
  - [Servidor](#servidor)
  - [Participantes](#participantes)
  - [Equipos](#equipos)
  - [Draft](#draft)
  - [Fases](#fases)
  - [Juegos y resultados](#juegos-y-resultados)
  - [Historial](#historial)
- [Cómo funcionan las reglas](#cómo-funcionan-las-reglas)

## Para jugadores

### La página de campeonatos

![La página de campeonatos](../images/es/championships.webp)

**Campeonatos** en el menú muestra cada campeonato en una tarjeta con su banner, su logotipo, su estado, sus equipos, sus jugadores y su fecha de inicio: los en curso arriba, en tarjetas más grandes, y debajo el historial de los finalizados y cancelados, con el campeón de cada uno. Un campeonato en curso también muestra su fase actual con cuántas series se jugaron y su próximo juego con las banderas y la fecha. Un campeonato sin banner recibe una franja de color baja en lugar de una imagen alta. Un campeonato sin banner recibe un fondo de color, y uno sin logotipo muestra sus iniciales. Un campeonato en borrador no aparece: solo los administradores lo ven.

Cuando solo un campeonato está en curso (con inscripciones abiertas, formando sus equipos o en juego), **Campeonatos** en el menú abre ese campeonato directamente, y **Todos los campeonatos**, arriba a la derecha de sus páginas, vuelve a esta lista. Con dos o más en curso abre una lista de ellos con **Todos los campeonatos** debajo, y sin ninguno abre esta página.

### La página de un campeonato

![La página de un campeonato](../images/es/championship.webp)

Cada campeonato tiene su dirección, como `/championships/copa-2027`. Cada página del campeonato empieza con su banner, su logotipo, su nombre, su estado y sus fechas, seguidos de sus pestañas. En el celular las pestañas internas muestran un encabezado más corto, sin la ruta, y las pestañas quedan en una línea que se desplaza de lado y se fija arriba de la pantalla. El banner del próximo juego no aparece en ninguna página de su propio campeonato.

La primera pestaña, **Visión general**, es la página del campeonato en sí. Abre con el **próximo juego**, hecho para verse primero en el celular: los equipos con sus banderas, la fase, la ronda y el al mejor de, la fecha con una cuenta regresiva (o **Jugando ahora** y el marcador mientras se juega), y una tarjeta por juego con la imagen de su campaña, quién la eligió (**Elección de Equipo A**, **Sorteada por el sitio**, el desempate **Sorteada después de las dos elecciones** y luego **Sorteada por el sitio, jugada solo si hace falta**, o **Por definir**), el juego en curso o el siguiente, el ganador de cada juego jugado y las campañas vetadas. **Equipos y jugadores** abre la ventana de la serie, y **Página de la serie** y **Añadir al calendario** están al lado, y debajo **Transmisión** tiene un botón para cada canal donde se transmiten los juegos, cuando la administración añadió alguno. Desde unos minutos antes del juego hasta que termina (consulta [Transmisiones](#transmisiones)), los canales suben a una franja con **Empieza pronto**, o **En vivo ahora** cuando empieza el juego, y **Míralo en:** con un botón rojo para cada canal. Después vienen los otros juegos programados y los últimos resultados (**Todos los juegos** abre la pestaña Juegos), y el resto de la página, leída de arriba abajo:

1. **Acerca de**: la descripción y una lista corta con lo que el encabezado no muestra: las fechas (cuando están definidas), las plazas (cuando hay límite), el tamaño de cada juego, como 4 contra 4, la formación de equipos, el modo de juego, el horario sugerido y el Anti-Cheat.
2. **Inscripciones**, cuando el campeonato acepta solicitudes para participar: ver [Pedir participar](#pedir-participar).
3. **Dónde ver**: un botón para cada transmisión, con su título, el icono de YouTube, Twitch, Kick o TikTok (una cámara para cualquier otro sitio) y la dirección, en el orden elegido por la administración, y un botón a los vídeos cuando hay enlace.
4. **Equipos**: cada equipo en una tarjeta con su bandera al lado de sus jugadores, dos por fila en la computadora. El capitán tiene una estrella llena y el vicecapitán una estrella vacía, con su nombre al pasar el mouse y una leyenda debajo de los equipos. Un equipo eliminado va al final, con su bandera en gris y la etiqueta **Eliminado** al lado de su nombre. **Plantillas** abre la pestaña Equipos.
5. **Destacados**: en cuanto un juego se vincula a una partida del servidor, una tarjeta para cada categoría con el líder del campeonato (foto, nombre, equipo y número) y el segundo y el tercer puesto debajo: MVP SI, MVP CI, daño SI, SI muertos, comunes, skeets, levels, crowns, daño al Tank, daño como infectado, daño como Tank, daño de salto del Hunter y tank wipes. Una categoría en la que nadie sumó se omite, y **Ver todas las estadísticas** abre la pestaña Estadísticas.
6. **Participantes**: la foto y el nombre de cada jugador del campeonato, cada uno con el enlace a la página del jugador, mientras algún jugador todavía no tiene equipo.
7. **Formato**: cada fase en orden, con sus grupos, al mejor de y regla de campañas, si está finalizada, en curso, a continuación o después, y una línea de tiempo de sus jornadas: verde cuando terminó, naranja mientras se juega y gris después, cada una con cuántas series se jugaron y su plazo.
8. **Podio**: el campeón, el subcampeón y el tercer puesto, cuando el campeonato terminó.
9. **Galería**: las fotos y artes del campeonato; un clic abre cada una en tamaño grande.

Cuando se arma una fase de eliminatoria, el **Cuadro** viene justo después de los juegos, antes de Acerca de: cada ronda lado a lado (una debajo de la otra en el celular), cada serie con sus equipos, el marcador cuando empieza y su fecha, **Fecha por acordar** con el plazo, **Pase directo** o **Esperando a los equipos**, y una plaza todavía sin definir dice de dónde viene su equipo, como **Ganador de Equipo C × Equipo B**. Un clic en una serie abre una ventana con la ronda y la fecha, las dos banderas con el marcador de la serie, las mismas tarjetas de los juegos y, debajo, los jugadores de los dos equipos lado a lado, con **Página de la serie** y **Añadir al calendario**. Debajo vienen Dónde ver y Equipos, y Acerca de baja después de los equipos.

#### El banner del próximo juego

Unos días antes de una serie programada (3 por defecto, consulta [Configuración](#configuración)), cada página del sitio muestra un banner arriba, para todos, con sesión o sin ella: **Equipo A vs Equipo B** con sus banderas, **Hoy**, **Mañana** o **En 2 días**, la fecha y el campeonato. Solo aparece el juego más cercano de todos los campeonatos, nunca más de uno, y se queda hasta 3 horas después de la hora del juego. **Ver el juego** abre la página del campeonato con la ventana de esa serie ya abierta; lo mismo pasa con cualquier enlace a la página que termine en `?series=<número>`. El banner no aparece en la página de ese campeonato, y cada visitante puede cerrarlo con la ×: vuelve 12 horas después.

Cuando el campeonato tiene [transmisiones](#transmisiones), el banner se destaca desde unos minutos antes del juego (30 por defecto) hasta que termina: se vuelve naranja con **Empieza pronto** y luego rojo con **En vivo ahora**, y muestra **Míralo en:** con un botón para cada canal, para que cualquiera en cualquier página del sitio abra la transmisión con un clic. Quien cerró el banner antes lo vuelve a ver cuando empieza a destacarse.

Una sección sin nada que mostrar se omite. Las otras pestañas van más a fondo:

| Pestaña | Qué muestra |
|---|---|
| Reglas | **Cómo funciona**, escrito por el sitio a partir de la configuración: el tamaño de cada juego, la formación de equipos, el Anti-Cheat, si los juegos se juegan con el finale (**Se juegan todos los mapas de la campaña, incluido el finale.** o **Los partidos se juegan sin el finale: una campaña de cinco mapas o más termina en el mapa anterior al finale, como el cuarto mapa de Dark Carnival, y una campaña de cuatro mapas o menos, como Dead Center, se juega entera.**) y, para cada fase, su tipo, al mejor de, grupos, vetos, regla de campañas, partido por el tercer puesto y puntos. Debajo vienen las reglas escritas por la administración, en el idioma de la página cuando hay traducción. |
| Equipos | Cada equipo con su bandera, capitán y vicecapitán (las estrellas) y jugadores, con las horas de Left 4 Dead 2 de cada uno; **—** significa que las horas son privadas en Steam. Las tarjetas de una fila tienen la misma altura, incluso con un nombre de equipo largo. Un equipo eliminado va al final, con su bandera en gris y la etiqueta **Eliminado**. |
| Draft | El orden de los capitanes y cada elección, cuando los equipos se formaron por draft, ruleta o bombos. Durante un draft en serpiente o en línea es en vivo: una marca roja **Sucediendo en tiempo real**, el equipo que elige ahora y el siguiente con sus capitanes, las próximas elecciones, cada equipo con sus jugadores y plazas libres, los jugadores todavía libres y las elecciones hechas, todo actualizado solo con cada elección de un capitán, sin recargar. |
| Clasificación | La tabla de cada fase de liga y de cada grupo, con los equipos que pasan a la siguiente fase marcados en verde. |
| Cuadro | El cuadro de cada fase eliminatoria, ronda a ronda, con el partido por el tercer puesto cuando lo hay, en las mismas tarjetas de la visión general (una debajo de la otra en el celular). En la serie terminada el ganador aparece en negrita y el perdedor atenuado; el equipo eliminado allí también tiene el nombre tachado, mientras que el perdedor de una semifinal que todavía juega por el tercer puesto queda solo atenuado. Un clic en una serie abre su ventana con los equipos, los jugadores, la fecha y las campañas. |
| Juegos | Todas las series por fase y jornada, con su fecha, su plazo y su resultado, en las mismas tarjetas; un clic abre la ventana de la serie. |
| Estadísticas | Para cada equipo las series con victoria (V), empate (E, solo cuando hay empates) y derrota (D), los juegos ganados y perdidos y la diferencia de puntos, todo visible en el celular, y en la computadora también los puntos a favor y en contra, y los números de cada jugador en los juegos vinculados a partidas del servidor. **Como superviviente** muestra MVPs, daño SI, SI muertos, comunes, skeets, levels, crowns, daño al Tank y muertes; **Como infectado** muestra daño como infectado, daño como Tank, daño de salto del Hunter y tank wipes. **Total** o **Por juego** (el total dividido entre los juegos jugados), y un clic en una columna ordena por ella (un segundo clic invierte el orden); en el celular la columna ordenada sigue visible y **Detalles** lista todos los números. **Estadística** elige cualquier otro número de la página [Jugadores](players.es.md), como victorias, tasa de victoria, rage quits, incapacitaciones, rocas recibidas, skeets cuerpo a cuerpo o fuego amigo, en un ranking del campeonato con el total y el promedio por juego. |

Una pestaña solo aparece cuando tiene algo que mostrar.

![Los equipos de un campeonato](../images/es/championship-teams.webp)

![La clasificación de una fase de liga](../images/es/championship-standings.webp)

![El cuadro de una fase eliminatoria](../images/es/championship-bracket.webp)

### Pedir participar

![Un campeonato que acepta pedidos para participar](../images/es/championship-join.webp)

Cuando la administración deja que los jugadores pidan participar, la página del campeonato tiene una sección **Inscripciones**, y la parte de arriba de la página un botón **Pedir participar**, mientras el estado es Participantes y quedan plazas. Entra con Steam, escribe un mensaje para la administración si quieres (como tu experiencia o cuándo puedes jugar) y pulsa **Pedir participar**. La sección pasa a decir que tu solicitud está esperando; **Cancelar la solicitud** la retira, y puedes pedirlo de nuevo después.

La administración aprueba o rechaza cada solicitud. Una vez aprobada eres participante y la sección lo dice; una solicitud rechazada aparece como rechazada, y no puedes pedirlo de nuevo en ese campeonato. La sección también muestra cuántas plazas quedan, y avisa cuando no queda ninguna.

### La página de una serie

![La página de una serie, con su fecha y sus juegos](../images/es/championship-series.webp)

Una serie es el enfrentamiento de dos equipos: un juego (al mejor de 1) o más (al mejor de 3, al mejor de 5). Su página muestra el marcador en juegos, el estado, la fecha con los botones **Añadir a Google Calendar** y **Descargar .ics**, el plazo, los vetos y cada juego con su campaña, quién la eligió, el marcador y el enlace a la partida del servidor. Cuando la administración añadió videos o demos de un juego, su tarjeta tiene un botón para cada uno, con el ícono de YouTube, Twitch o Kick, o **Demo** para descargar la demo; se abren en una pestaña nueva y también aparecen en la ventana de la serie abierta desde la pestaña Juegos. Desde unos minutos antes del juego hasta que termina, una franja arriba muestra **Empieza pronto** o **En vivo ahora** con un botón para cada [transmisión](#transmisiones) del campeonato, y el evento añadido al calendario lista las transmisiones.

Un juego decidido por una penalización muestra los puntos descontados. En una eliminatoria, un juego que ya no hace falta, como el tercero después de un 2 a 0, aparece como **No necesario**. Un juego que se está jugando en el servidor aparece como **En curso**, con el marcador de los mapas jugados hasta el momento. Junto al mejor de, la página dice si la serie se juega **Con el finale** o **Sin el finale**: sin él, una campaña de cinco mapas o más termina en el mapa anterior al finale, como el cuarto mapa de Dark Carnival, y una campaña de cuatro mapas o menos, como Dead Center, se juega entera.

Cerca de la fecha de la serie, el servidor de juego donde se juega sigue las reglas del campeonato (ver [Cómo funcionan las reglas](#cómo-funcionan-las-reglas)). La página en vivo de ese servidor dice **Partido del campeonato en curso: el chat del sitio está cerrado en este servidor.**, con un enlace al campeonato, cuando el campeonato cierra el chat del sitio, y solo los jugadores de los dos equipos y el equipo del campeonato pueden entrar al servidor cuando el campeonato lo reserva para ellos.

### El área del capitán

![El área del capitán, con lo que el equipo tiene que hacer](../images/es/championship-captain.webp)

Las páginas de un campeonato solo muestran información. Lo que un capitán o un vicecapitán hace por su equipo está en una página aparte, el **área del capitán**, en `/championships/<dirección>/captain`. Inicia sesión con Steam: cuando lideras un equipo de un campeonato que no es un borrador ni terminó, aparece un icono de torre junto a tu foto arriba en todas las páginas, con un número rojo cuando tu equipo tiene algo que hacer, y las páginas del campeonato muestran **Abrir el área del capitán**.

La primera pestaña, **Tareas**, es la lista de tareas de tu equipo, con un número cuando algo te espera. Empieza diciendo si tu equipo tiene algo que hacer y después muestra un bloque para el equipo y un bloque para cada serie todavía abierta, cada uno con una barra de progreso y cuántos pasos están hechos. Cada paso, en el orden en que ocurre (elegir a los jugadores en un draft, el nombre, la etiqueta y la bandera, el vicecapitán, la fecha de la serie, el veto de cada equipo, la campaña de cada juego, el desempate y jugar la serie), muestra una de estas marcas:

- **Hecha**, con una marca verde y lo que se decidió, como la campaña vetada o la fecha confirmada.
- **Tu turno**, en naranja, con lo que hay que hacer y un botón en el propio paso, como **Haz clic aquí para vetar una campaña** o **Haz clic aquí para responder**, que abre la misma ventana que las otras pestañas.
- **Su turno**: **Ahora quien tiene que hacerlo es el equipo X**, con la foto y el nombre de su capitán y de su vicecapitán (**jugador A o jugador B**), y un recordatorio para pedirles a esos jugadores que hagan su parte, para que el turno vuelva a tu equipo.
- **Con la administración**, cuando el paso espera a los administradores, como un nombre enviado para aprobación; **Después**, cuando depende de un paso anterior, como elegir una campaña antes de los dos vetos; **Opcional**, como la bandera o el vicecapitán; y **Próximamente**, para lo que nadie tiene que hacer todavía.

Mientras tu equipo tiene algo que hacer, las otras páginas del sitio muestran un banner arriba con el número de tareas y la siguiente, y **Ver la lista de tareas** abre esta pestaña. Cada capitán o vicecapitán puede cerrarlo con la ×, y vuelve cuando algo nuevo esté esperando. Las otras pestañas son:

| Pestaña | Qué haces en ella |
|---|---|
| Equipo | **Cambiar nombre, sigla o bandera** envía un nuevo nombre, sigla o bandera (una imagen cuadrada, idealmente de 1024 × 1024 píxeles, PNG, JPG, WEBP o GIF de hasta 2 MB) para su aprobación. Hasta que la administración lo apruebe, la página indica que está en espera y los demás jugadores siguen viendo los actuales; **Retirar el cambio** lo deshace. Cuando la administración lo rechaza, el motivo aparece aquí. **Quitar la bandera** quita la bandera al instante. La tabla lista los jugadores del equipo, y el capitán hace vicecapitán a uno de ellos o quita al vicecapitán. |
| Draft | En un draft en serpiente o en línea, el orden de los capitanes, las elecciones hechas y los jugadores sin equipo. Cuando es el turno de tu equipo, **Elegir** pone al jugador en tu equipo y elige el siguiente equipo. No hay límite de tiempo: cada capitán elige cuando puede, el mismo día o el siguiente. La pestaña se actualiza sola cuando otro capitán elige, así que puede quedar abierta; cuando llega el turno de tu equipo con la pestaña en segundo plano, su título parpadea **¡Tu turno!**. |
| Series | Cada serie de tu equipo, con su fecha y su estado. **Fechas** lista las propuestas de los dos equipos: propón una fecha (tu propuesta ya sale aceptada por tu equipo) y acepta o rechaza las del otro equipo. Cuando los dos equipos aceptan la misma fecha, la serie queda programada. Los equipos no pueden eliminar una fecha confirmada. Cada equipo puede tener como máximo 5 fechas esperando respuesta, y una fecha que ya pasó solo se puede rechazar. **Vetar** (cuando la fase tiene vetos) veta una campaña antes del primer juego: no se elige ni se sortea en la serie, y no se puede cambiar. **Campañas** (cuando los equipos las eligen) elige la campaña de los juegos de tu turno: el mejor cabeza de serie el primer juego, el otro equipo el segundo, y así sucesivamente; el sitio sortea el desempate en cuanto los dos equipos eligen las suyas, y solo se juega si la serie lo necesita. Cuando el campeonato tiene [plazos para los capitanes](#cómo-funcionan-las-reglas), la pestaña Tareas, la pestaña Series y las ventanas del veto y de las campañas dicen hasta cuándo tu equipo puede vetar y elegir; después de eso el sitio sortea lo que falte y las campañas ya no se pueden cambiar. |

![La pestaña Equipo del área del capitán](../images/es/championship-captain-team.webp)

El vicecapitán puede hacer todo lo que hace el capitán, menos elegir al vicecapitán. Las horas están en la zona horaria del sitio, que se muestra en la pestaña Series. Los resultados siempre salen de las partidas del servidor: los capitanes no escriben ni cambian marcadores.

## Para administradores

**Administración > Campeonatos** lista todos los campeonatos, incluidos los borradores, en una tabla con su estado, equipos, participantes y campeón. **Añadir** abre una ventana para crear uno; **Editar** abre la página del campeonato y **Eliminar** lo borra con sus equipos, fases, juegos e historial (las partidas del servidor no se tocan).

![Los campeonatos en el área de administración](../images/es/admin-championships.webp)

La página de un campeonato muestra sus números arriba (participantes, equipos, fases armadas y series terminadas) y sus pestañas en cinco grupos. Un grupo con más de una pestaña las muestra en una segunda fila, debajo de los grupos:

| Grupo | Pestañas |
|---|---|
| **General** | Campeonato, Formato e Imágenes (la [configuración](#configuración)), y [Reglas](#reglas) |
| **Inscripciones** | [Participantes](#participantes), [Equipos](#equipos) y [Draft](#draft) (cuando la formación de equipos no es manual) |
| **Competición** | [Fases](#fases) y [Juegos](#juegos-y-resultados) |
| **Día de juego** | [Servidor, Anti-Cheat y Equipo](#servidor), y [Transmisiones](#transmisiones) |
| **Historial** | El [historial](#historial) de los cambios |

Cada pestaña empieza explicando para qué sirve y con los botones de sus acciones; todo cambio se hace en una ventana, y la dirección guarda la pestaña, así que la página recargada después de guardar abre en la misma pestaña. Las pestañas nunca se parten en una segunda línea: cuando una fila no cabe, como en el móvil, las últimas pasan a un menú **Más** al final de ella, que muestra el nombre de la pestaña abierta cuando es una de ellas. Las demás páginas de la administración con pestañas hacen lo mismo.

### Crear un campeonato

En la ventana **Añadir**, escribe el nombre y elige el formato. El formato solo crea las primeras fases; todo se puede cambiar en la pestaña Fases hasta que cada fase se arme.

| Formato | Fases |
|---|---|
| Liga | Todos los equipos se enfrentan una vez, al mejor de 1, con una campaña sorteada para cada jornada. |
| Liga + eliminatoria | Una liga, y los cuatro mejores juegan una eliminatoria al mejor de 3, eligiendo los equipos las campañas. |
| Eliminatoria | Solo una eliminatoria al mejor de 3, con el cuadro sorteado. |
| Grupos + eliminatoria | Dos grupos, y los dos mejores de cada grupo juegan una eliminatoria al mejor de 3. |

Un campeonato nuevo es un borrador, que solo ven los administradores, y su página abre en la pestaña Campeonato del grupo General.

### Configuración

![La configuración de un campeonato](../images/es/admin-championship-settings.webp)

La configuración está en tres pestañas del grupo General, todas en un único formulario: el botón **Guardar** al pie de cualquiera de ellas guarda las tres y vuelve a la misma pestaña.

En la pestaña **Campeonato**:

- **Campeonato**: nombre, dirección, descripción corta, fechas de inicio y fin, modo de juego (como ZoneMod v2.9.1b) y el enlace de los vídeos. Los canales en vivo están en la pestaña [Transmisiones](#transmisiones).
- **Estado**: Borrador, Participantes, Formación de equipos, En curso, Finalizado o Cancelado, con el motivo de la cancelación. Armar la primera fase pone el campeonato en curso. Márcalo como finalizado después de la final: el historial pasa a mostrar el campeón.

En la pestaña **Formato**:

- **Equipos y jugadores**: jugadores por juego, jugadores por equipo (el máximo de jugadores de un equipo, contando los suplentes), plazas (el máximo de participantes), la formación de equipos (manual, ruleta, bombos, draft en serpiente o draft en línea) si los equipos pueden tener suplentes y si los **jugadores pueden pedir participar** (ver [Solicitudes para participar](#participantes)).
- **Juegos**: el **día sugerido** y el **horario sugerido**, solo una sugerencia, mostrada en la página del campeonato y rellenada cuando un capitán propone una fecha (los capitanes pueden elegir otro día y otra hora), y **Los partidos se juegan con el finale**, activado por defecto. Sin el finale, el juego de una campaña de cinco mapas o más termina cuando llegan las estadísticas del mapa anterior al finale, como cuatro mapas de Dark Carnival, y una campaña de cuatro mapas o menos, como Dead Center, se juega entera, incluido el finale. Cada serie sigue esta configuración, salvo que se elija otra cosa en su ventana, en la pestaña Juegos, como una final jugada con el finale.
- **Banner del próximo juego (días antes)**: cuántos días antes de una serie programada aparece el [banner del próximo juego](#el-banner-del-próximo-juego) arriba de cada página, 3 por defecto, como máximo 30. Solo aparece el juego más cercano de todos los campeonatos. 0 lo apaga para este campeonato.
- **Destacar las transmisiones (minutos antes)**: cuántos minutos antes de la fecha de una serie sus [transmisiones](#transmisiones) se destacan en el banner del sitio, el próximo juego y la página de la serie, 30 por defecto, como máximo 720. Siguen destacadas mientras un juego de la serie está en curso, o hasta 3 horas después de la fecha. 0 las destaca solo desde la hora del juego.
- **Plazos de los capitanes**: activado por defecto. Los capitanes tienen hasta **Vetos hasta (horas antes)**, 72 por defecto, y **Campañas hasta (horas antes)**, 24 por defecto, antes de la fecha de cada serie para vetar y elegir sus campañas, como máximo 336 horas; los vetos nunca se cierran después de las campañas, para que los equipos todavía tengan tiempo de elegir después de un veto sorteado. Después de cada plazo el sitio sortea lo que todavía falte. Los plazos solo empiezan cuando la fecha de la serie está definida. Una fecha más cercana que un plazo no deja tiempo: el sitio sortea en un minuto lo que todavía falte. La ventana de las fechas en el área del capitán lo avisa y vuelve a avisar antes de que un capitán acepte una fecha así, y la fecha de la serie en la administración lleva la misma nota: los capitanes pueden vetar y elegir antes de acordar la fecha. Consulta [Cómo funcionan las reglas](#cómo-funcionan-las-reglas).
- **Campañas**: las campañas que pueden elegirse, vetarse o sortearse en este campeonato, por los capitanes o por la administración. **Solo las originales** marca las campañas que vienen con el juego. No marques ninguna para permitirlas todas. El mínimo de mapas de cada fase sigue valiendo, y una campaña ya elegida para un juego se queda en él.
- **Resultados**: si las partidas del servidor se vinculan solas a los juegos, las **Horas de tolerancia** (cuántas horas antes o después de la fecha de la serie puede empezar la partida, 6 por defecto) y **Terminar después de (minutos)** (cuánto espera un juego en curso por nuevas estadísticas antes de terminar, 60 por defecto). Consulta [Juegos y resultados](#juegos-y-resultados).

En la pestaña **Imágenes**:

- **Imágenes**: el **banner**, una imagen ancha como 1920 × 600 que se muestra arriba de cada página del campeonato y en su tarjeta; el **logotipo**, una imagen cuadrada como 512 × 512; y la **galería**, hasta 12 fotos y artes que se muestran al final de la página. Cada una es un archivo PNG, JPG, WEBP o GIF de hasta 2 MB. Elige un archivo solo para cambiarla: guardar sin archivo mantiene la imagen actual. **Quitar el banner**, **Quitar el logotipo** y **Quitar** debajo de cada imagen de la galería la borran al guardar. Un archivo que no es una de estas imágenes, un archivo por encima del límite o más de 12 imágenes en la galería se rechaza, y entonces no se guarda nada del formulario. Los archivos quedan en la carpeta de datos del hub, en `branding/championships`, así que van con las copias de seguridad, y cada cambio queda en el historial.

### Reglas

Las reglas en inglés, portugués y español, una debajo de la otra, guardadas con el botón **Guardar** al pie de la pestaña. Se escriben en Markdown: `#` títulos, `-` listas, `**negrita**`, `*cursiva*` y `[enlaces](https://...)`. La página muestra el texto del idioma del visitante, o el inglés.

### Transmisiones

Los canales donde los juegos se transmiten en vivo, como el canal oficial en Twitch y una narración en portugués en YouTube, hasta 10. **Añadir** abre una ventana con el **Título**, el nombre que se muestra en el botón, y el **Enlace**, la dirección del canal (debe empezar con http:// o https://). Los enlaces de YouTube, Twitch, Kick y TikTok muestran el icono de la plataforma; cualquier otro sitio muestra una cámara. En cada fila, las flechas cambian el orden, **Editar** cambia el título o el enlace y **Eliminar** quita la transmisión, cada uno después de una confirmación; cada cambio aparece en las páginas al instante y queda en el historial.

Las transmisiones aparecen en **Dónde ver** en la página del campeonato y debajo del próximo juego, en este orden. Un campeonato con una sola transmisión también la muestra en el encabezado de las pestañas internas; con más, el encabezado muestra cuántas hay y lleva a Dónde ver. Desde los minutos definidos en **Destacar las transmisiones** en la pestaña Formato antes de cada juego hasta que termina, se destacan en el [banner del próximo juego](#el-banner-del-próximo-juego), en el próximo juego de la página y en la página de la serie. La API pública las entrega en `broadcasts`, y `streamUrl` mantiene la primera para clientes antiguos.

### Servidor

Cerca de la fecha de cada serie, el servidor de juego de esa serie sigue las reglas del campeonato (ver [Cómo funcionan las reglas](#cómo-funcionan-las-reglas)); los demás servidores siguen sus reglas habituales. El grupo Día de juego tiene una pestaña para cada parte: Servidor, Anti-Cheat, Equipo y [Transmisiones](#transmisiones).

La pestaña **Servidor** es un único formulario, guardado con el botón **Guardar** al pie:

- **Servidor de los partidos**:
  - **Servidor**: el servidor de juego donde se juegan las series. Cada serie puede tener otro, elegido en su ventana, en la pestaña Juegos. Con **Identificar solo**, el sitio lo encuentra: el primer servidor donde al menos la mitad de los jugadores de cada equipo está conectada durante el período (ver [Juegos y resultados](#juegos-y-resultados)).
  - **Empieza (minutos antes)** de la fecha de la serie (30 por defecto, como máximo 720) y **Termina (horas después)** de ella (3 por defecto, como máximo 24), o cuando la serie termina. Un juego que sigue en curso mantiene las reglas hasta que termina.
- **Durante los juegos**:
  - **Cerrar el chat del sitio en el servidor**, activado por defecto: los visitantes de la página en vivo del servidor del partido no pueden enviar mensajes al juego. Los administradores del sitio sí pueden.
  - **Solo los participantes pueden entrar al servidor**, desactivado por defecto: quien no es jugador de los dos equipos de la serie ni está en el equipo, de la pestaña Equipo, es expulsado del servidor. Necesita el plugin `l4d2_championship_access` en el servidor de juego (ver [la guía de los plugins](../../plugins/README.es.md#los-plugins)).
- **Nombres en los servidores**: con **Poner la sigla del equipo delante de los nombres forzados**, los jugadores de los dos equipos de una serie que están en la lista de [nombres forzados](moderation.es.md#nombres-forzados) juegan en los servidores como `SIGLA | Nombre`, con la sigla aprobada del equipo. Empieza **Empieza (minutos antes)** de la fecha de la serie (30 por defecto, como máximo 720) y termina **Termina (horas después)** de ella (3 por defecto, como máximo 24); un juego que sigue en curso mantiene la sigla hasta que termina. Los servidores leen los nombres al comienzo de cada ronda, así que el nombre cambia en la ronda siguiente. El sitio sigue mostrando el nombre forzado sin la sigla, y un jugador sin nombre forzado mantiene su propio nombre: añade un nombre forzado al jugador que deba mostrar la sigla.

La pestaña **Anti-Cheat** tiene **El Anti-Cheat es obligatorio para todos**, guardado con su propio botón **Guardar**: en el servidor del partido, todos deben usar el Anti-Cheat, excepto los jugadores exentos de abajo, diga lo que diga la [configuración del Anti-Cheat](anti-cheat.es.md#quién-debe-usar-el-anti-cheat) del sitio. También se muestra en la página del campeonato, en la página de cada serie y a los capitanes. Debajo, los **Exentos del Anti-Cheat**: los jugadores que pueden jugar los juegos del campeonato sin el Anti-Cheat mientras es obligatorio; mientras está desactivado, la lista no se usa. **Añadir** abre una ventana con el **Jugador** (un Steam ID, un enlace de perfil o la ventana de búsqueda de jugadores). La lista, 20 por página, muestra cada jugador con la fecha en que se añadió, y **Quitar** saca al jugador después de una confirmación: el jugador deberá usar el Anti-Cheat en los próximos juegos. La lista tiene como máximo 100 jugadores.

La pestaña **Equipo** lista las personas que no son jugadores y pueden quedarse en el servidor del partido durante los juegos: la administración, quien transmite el partido, el arbitraje. Con **Solo los participantes pueden entrar al servidor** activado, solo los jugadores de los dos equipos y estas personas pueden entrar en él. Los administradores del sitio no entran por ser administradores: añádelos aquí también. **Añadir** abre una ventana con la **Persona** (un Steam ID, un enlace de perfil o la ventana de búsqueda de jugadores) y la **Función**: Administración, Transmisión, Arbitraje u Otro. La lista, 20 por página, muestra cada persona con su función; **Editar** cambia la función y **Quitar** saca a la persona, cada uno después de una confirmación. El equipo tiene como máximo 50 personas.

Cada cambio de estas pestañas queda en el historial.

### Participantes

![Los participantes, con los pedidos para participar](../images/es/admin-championship-requests.webp)

La administración añade los participantes, o aprueba las solicitudes de los jugadores. Con **Los jugadores pueden pedir participar** activado en la pestaña Formato, el panel **Solicitudes para participar** arriba de la pestaña Participantes lista cada solicitud que espera respuesta, con el jugador, el mensaje, la fecha y un contador de cuántas esperan. **Aprobar** hace al jugador participante, salvo que el campeonato esté lleno, y **Rechazar** responde que no; una solicitud rechazada sigue en la lista, así que todavía puede aprobarse después. Cada solicitud, aprobación y rechazo queda en el historial.

**Añadir** abre una ventana donde pegas IDs de Steam, uno por línea, o usas **Elegir de la lista** en la ventana de búsqueda de jugadores. La tabla, con 20 jugadores por página, muestra las horas de Left 4 Dead 2 de cada jugador, su equipo y su bombo; **Editar** cambia el bombo, usado en el sorteo por bombos, y **Quitar** saca al jugador del campeonato y de su equipo.

### Equipos

![Los equipos de un campeonato](../images/es/admin-championship-teams.webp)

**Añadir** crea un equipo, y **Añadir varios** crea Equipo A, Equipo B, Equipo C y así sucesivamente. La tabla muestra la cabeza de serie (1 es el mejor; ordena los equipos cuando una fase se arma por el orden de los equipos), el capitán, el vicecapitán y los jugadores de cada equipo. En cada fila:

- **Editar**: nombre, sigla, cabeza de serie, capitán, vicecapitán y bandera. Un capitán o vicecapitán sin equipo entra en este equipo, y así se eligen los capitanes de un draft. Un nombre, sigla o bandera cambiado aquí se muestra al instante. **Eliminado** muestra el equipo como fuera del campeonato en su página (la etiqueta también aparece en esta tabla). En la eliminatoria el sitio lo marca solo: cuando una serie termina, quien perdió queda marcado, salvo que la serie lo lleve a otra (la serie por el tercer lugar), y la final y la serie por el tercer lugar no marcan a nadie, porque el podio ya dice los puestos. Cambiar el resultado de la serie lo marca de nuevo, y reiniciar la fase borra la marca; cualquier otro caso, como un equipo descalificado en una fase de todos contra todos, se marca aquí.
- **Revisar**, cuando el capitán envió un nuevo nombre, sigla o bandera: la ventana muestra lo que el equipo tiene ahora junto a lo que se propuso. **Aprobar** lo pone en todas las páginas; **Rechazar**, con un motivo opcional, lo descarta y muestra el motivo al capitán. Aprueba solo nombres e imágenes que no sean ofensivos ni sensibles: nada de lo que envía un capitán aparece antes de aprobarse, y la imagen en espera de aprobación solo la ven los administradores y los líderes del equipo.
- **Jugadores**: los jugadores del equipo, con **Quitar**, y **Añadir jugador** con un ID de Steam o la ventana de búsqueda de jugadores.
- **Eliminar**, mientras el equipo no está en ninguna fase.

La pestaña avisa cuando hay equipos en espera de aprobación. Un jugador solo puede estar en un equipo, y un equipo no puede pasar del límite de jugadores.

### Draft

![El draft, con el equipo de turno](../images/es/admin-championship-draft.webp)

Los botones de arriba siguen el método elegido en la configuración, y **Deshacer la última elección** y **Reiniciar el draft** deshacen las elecciones. Cada elección aparece al momento en la página pública del Draft. Desde el sorteo del orden hasta que se llena la última plaza, todas las páginas del sitio muestran un banner, para todos, con sesión o sin ella, diciendo que los equipos se están formando e invitando a **Sigue en vivo** en la página del Draft; cada visitante puede cerrarlo con la ×.

| Método | Cómo funciona |
|---|---|
| Manual | No hay pestaña Draft: la administración pone cada jugador en un equipo en la pestaña Equipos. |
| Ruleta | **Girar la ruleta** sortea un equipo entre los que tienen menos jugadores y un jugador sin equipo. |
| Bombos | Fija el bombo de cada participante en la pestaña Participantes. **Sortear los bombos** da a cada equipo un jugador de cada bombo; el jugador del primer bombo pasa a ser el capitán de un equipo que aún no tiene. |
| Draft en serpiente | Da un capitán a cada equipo en la pestaña Equipos y **Sortear el orden de los capitanes**. Después cada capitán elige en el [área del capitán](#el-área-del-capitán) cuando es el turno de su equipo, sin límite de tiempo. El equipo de turno queda resaltado aquí, y **Elegir** elige por él, por ejemplo cuando un capitán lo pide en el chat. El orden es A, B, C, D y después D, C, B, A. |
| Draft en línea | Lo mismo, siempre en el orden A, B, C, D. |

### Fases

![Las fases de un campeonato](../images/es/admin-championship-stages.webp)

Las fases se juegan en orden. **Añadir** añade una al final, con nombre y tipo. La tabla muestra el formato, la regla de campañas y si cada fase está armada, y sus filas tienen:

- **Editar**: la ventana con todos los campos de la fase, abajo.
- **Armar**: una ventana con los equipos que entran, en su orden, y el botón que crea los grupos y jornadas, o el cuadro. La primera fase recibe todos los equipos; las siguientes reciben los que pasan de la fase anterior, que tiene que estar armada y terminada.
- **Penalizaciones** (fases de liga armadas): puntos descontados de la clasificación, con un motivo.
- **Deshacer** (fases armadas): borra las series y resultados de la fase para empezar de nuevo, siempre que la siguiente fase no se haya armado.
- **Eliminar** (fases no armadas).

| Campo | Significado |
|---|---|
| Tipo | Liga o eliminatoria. Una fase eliminatoria tiene que ser la última. |
| Orden de los equipos | Por el orden de los equipos (cabezas de serie), por sorteo o por la clasificación de la fase anterior. |
| Al mejor de | El número de juegos de cada serie. La eliminatoria tiene su **Final al mejor de**. |
| Grupos y Vueltas | Liga: cuántos grupos, y si cada equipo se enfrenta a los demás una o dos veces. |
| Clasificados por grupo | Cuántos equipos de cada grupo entran en la siguiente fase. 0 para todos. Solo cuando hay una siguiente fase. |
| Victoria, Empate, Derrota | Los puntos de una serie en la clasificación. |
| Desempates | Hasta tres, en orden: diferencia de puntos, puntos conseguidos, enfrentamiento directo, victorias. |
| Partido por el tercer puesto | Eliminatoria: los perdedores de las semifinales juegan por el tercer puesto. |
| Campañas | Una campaña sorteada para cada jornada, cada equipo elige una con el desempate sorteado en cuanto los dos eligen, o la administración elige. |
| Mínimo de mapas | Solo se pueden elegir o sortear campañas con al menos esta cantidad de mapas. |
| Vetos y una vez por equipo | Cada equipo veta una campaña por serie, y un equipo elige cada campaña una sola vez en el campeonato. |

En una eliminatoria con un número de equipos que no es potencia de dos, los mejores cabezas de serie pasan directo a la ronda siguiente. Con seis equipos, por ejemplo, el primero y el segundo esperan en las semifinales, el tercero juega contra el sexto y el cuarto contra el quinto. Después de armada, el tipo, los juegos, los grupos y la regla de campañas no cambian; los puntos, los desempates, el mínimo de mapas, los vetos y la regla de una vez por equipo sí se pueden cambiar.

### Juegos y resultados

![Los juegos de un campeonato](../images/es/admin-championship-games.webp)

La pestaña Juegos lista todas las series de las fases armadas, 20 por página, con filtro por fase. Arriba:

- **Plazos**: la fecha hasta la que se deben jugar todas las series de una jornada, que se muestra en las páginas de los juegos. Déjala vacía para quitarla.
- **Campañas**: sortear de nuevo, o borrar, las campañas de los juegos aún no jugados de una fase.

Cada serie muestra su jornada, los equipos, el resultado, la fecha y un botón numerado por juego: verde cuando se jugó, atenuado cuando no hace falta. El botón de un juego abre la ventana del juego:

- **Campaña**, elegida por la administración en cualquier momento entre las campañas del campeonato. En una fase en la que eligen los equipos, la elección de la administración cuenta como la elección del equipo de ese turno.
- **Resultado**: aún no jugado; **Partida del servidor**, entre las partidas de los últimos 60 días con jugadores de los dos equipos, de la más nueva a la más antigua, que da el marcador y descubre de qué lado jugó cada equipo (una partida solo se puede vincular a un juego, y las estadísticas del campeonato salen de las partidas vinculadas); o **Escribir el resultado**, para un juego que no tiene partida en el servidor.
- **Penalización** de cada equipo y observaciones: puntos descontados del marcador de un equipo en el juego. Pueden cambiar el ganador.

**Editar** en una serie abre su ventana: la fecha, el plazo, las observaciones, los vetos de cada equipo (cuando la fase tiene vetos), el W.O. (el equipo que gana sin jugar; los juegos no jugados se cancelan) y las propuestas de fecha de los equipos, que se pueden eliminar. La misma ventana tiene:

- **Servidor**: **Seguir el campeonato**, que usa el servidor elegido en la pestaña [Servidor](#servidor), mostrado entre paréntesis (o lo identifica solo cuando no hay ninguno), o un servidor de juego solo para esta serie.
- **Finale**: **Seguir el campeonato**, **Con el finale** o **Sin el finale**, como una final jugada con el finale mientras las demás series se juegan sin él. Un cambio termina al instante un juego en curso que ya tiene mapas suficientes.

**Ver** abre la página pública de la serie.

**Enlaces** abre la ventana **Enlaces de los juegos** de la serie, con los videos y las demos de cada juego: hasta 5 por juego, cada uno con su **Tipo** (YouTube, Twitch, Kick o Demo) y su dirección. **Añadir un enlace** crea una línea en el juego y la papelera la quita; todo se guarda de una vez, después de una confirmación, y queda en el historial. Un enlace de YouTube debe ser de youtube.com o youtu.be, uno de Twitch de twitch.tv y uno de Kick de kick.com; una demo acepta cualquier dirección que empiece con http:// o https://, como un archivo en Google Drive. Una línea sin dirección se ignora. El botón muestra cuántos enlaces tiene la serie, y los enlaces aparecen en la tarjeta de cada juego en las páginas públicas y en `links` en la API pública.

**El servidor identificado solo.** Cuando ni el campeonato ni la serie tienen servidor, el sitio busca, mientras valen las reglas de una serie, el primer servidor donde al menos la mitad de los jugadores de cada equipo en un juego está conectada, como 2 de cada equipo en un 4 contra 4. Sabe quién está conectado por los datos en vivo de `l4d2_gameinfo_sync`. El sitio guarda entonces ese servidor en la serie, cuya ventana muestra **Identificado solo:** con su nombre, lo anota en el historial y avisa a los administradores que la serie se está jugando en ese servidor, que ahora está reservado para ella. Elegir un servidor en la ventana lo reemplaza.

**Partidas vinculadas solas.** Los juegos se juegan en los servidores de la comunidad, así que los archivos de estadísticas llegan solos. Cuando la opción está activada en la configuración, cada partida que llega se vincula al juego que tiene:

- la misma campaña que la partida;
- al menos la mitad de los jugadores de cada equipo en la partida, en lados opuestos;
- una serie con fecha, y la partida empezó dentro de las horas de tolerancia antes o después de ella (un juego puede empezar tarde o temprano).

Mientras se juega la partida, el juego está **En curso**: su botón es amarillo, las páginas públicas muestran el marcador de los mapas jugados, y la clasificación y el cuadro no cambian, así que ningún equipo pasa antes de que termine el juego. El juego termina, y el ganador pasa, cuando:

- se juegan todos los mapas de la campaña, o, cuando la serie se juega sin el finale, todos los mapas antes del finale de una campaña de cinco mapas o más (una campaña de cuatro mapas o menos se juega entera);
- no llegan estadísticas de la partida durante los minutos fijados en la configuración, para un juego que termina antes, como en el tercer mapa;
- o un administrador hace clic en **Terminar el juego** en la ventana del juego.

Un archivo de estadísticas de la partida que llega después todavía actualiza el marcador. Para deshacer un vínculo equivocado, elige **Aún no jugado** en la ventana del juego: esa partida no se vuelve a vincular a ese juego. La administración siempre puede vincular una partida a mano o escribir un resultado.

El ganador de una serie eliminatoria pasa solo a la siguiente serie. Un resultado que cambiaría un ganador que ya empezó la siguiente serie se rechaza: borra antes los resultados de la siguiente serie.

### Historial

Todos los cambios del campeonato, con quién los hizo y cuándo, 20 por página.

## Cómo funcionan las reglas

- **Una serie** termina cuando un equipo gana la mayoría de sus juegos, como dos de tres. En una liga también termina después de todos sus juegos, y un número igual de victorias es empate.
- **Un juego** lo gana el equipo con más puntos después de su penalización. En una liga, un empate es empate. En una eliminatoria, un juego empatado no cuenta para nadie, y se añade un nuevo juego a la serie con una campaña sorteada.
- **La clasificación** da los puntos de victoria, empate y derrota, menos los puntos de penalización. La diferencia de puntos es lo conseguido menos lo recibido menos las penalizaciones de los juegos. Con los puntos iguales, se usan los desempates en orden, y después la cabeza de serie.
- **Los sorteos de campañas** evitan las campañas ya elegidas en la serie y los vetos, y solo usan las campañas del campeonato con el mínimo de mapas.
- **Los plazos de los capitanes**, cuando están activados, cierran los vetos y la elección de las campañas en las horas definidas en la pestaña Formato antes de la fecha de la serie. En menos de un minuto después de cada plazo, el sitio sortea lo que todavía falte entre las campañas que el equipo todavía podría vetar o elegir, así que un veto sorteado nunca es el veto del otro equipo y una campaña sorteada nunca es una que ya está en la serie. Un veto sorteado muestra **sorteado por el sitio**, una campaña sorteada **Sorteada por el sitio: Equipo A no eligió a tiempo**, los capitanes de los dos equipos reciben una notificación y el historial guarda cada sorteo. Después del plazo de las campañas, los equipos ya no pueden cambiarlas. El juego de desempate se sortea en cuanto las dos campañas están definidas, como antes. Una serie sin fecha, o un campeonato con las acciones de los capitanes pausadas, no tiene nada sorteado; la administración todavía puede cambiar cualquier veto o campaña en la ventana de la serie.
- **Los juegos de un campeonato** son partidas normales del servidor: cuentan para el ranking como cualquier otra. La página de la partida muestra el campeonato y lleva a su serie.
- **Un juego en curso** no cuenta para nadie hasta que termina: la clasificación, el cuadro y las siguientes series lo esperan.
- **Un juego sin el finale** termina cuando llegan las estadísticas del mapa anterior al finale, como el cuarto mapa de Dark Carnival. Solo una campaña de cinco mapas o más pierde el finale: una campaña de cuatro mapas o menos, como Dead Center o The Passing, se juega entera.
- **El servidor del partido** sigue las reglas del campeonato desde los minutos definidos en la pestaña [Servidor](#servidor) antes de la fecha de cada serie hasta que la serie termina, o hasta las horas definidas allí después de su fecha; un juego que sigue en curso las mantiene hasta que termina. Solo cuenta un campeonato en curso, y los demás servidores siguen sus reglas habituales. Mientras valen las reglas:
  - con **El Anti-Cheat es obligatorio para todos**, el servidor exige el Anti-Cheat a todos, excepto a los jugadores exentos en la pestaña [Servidor](#servidor), y activa la fiscalización incluso con `anti_cheat_enabled 0` y sin votación; el `!aac off` de un administrador del servidor todavía la apaga. El servidor recibe el cambio en menos de un minuto. Esto necesita el módulo Anti-Cheat y la versión 1.8.0 o más nueva del plugin del Anti-Cheat (ver [Conectar un servidor de juego](../game-server.es.md#opcional-el-plugin-del-anti-cheat));
  - con **Cerrar el chat del sitio en el servidor**, solo los administradores del sitio pueden enviar mensajes desde la página en vivo de ese servidor. Los mensajes ya enviados y el chat del juego siguen en la página. No es la [pausa](pauses.es.md) del chat del sitio, que vale para todos los servidores;
  - con **Solo los participantes pueden entrar al servidor**, el plugin `l4d2_championship_access` expulsa a quien no es jugador de los dos equipos ni está en el equipo de la pestaña [Servidor](#servidor), incluso a quien ya estaba en el servidor cuando empezaron las reglas, con el mensaje "Este servidor está reservado para el partido del campeonato." Los bots y SourceTV quedan fuera, y la [cuenta de transmisión](administration.es.md#la-página-de-un-servidor) del servidor también puede entrar. Cuando el sitio deja de responder durante el partido, el servidor sigue reservado hasta 10 minutos (versión 1.1.1 del plugin). Cuando el primer juego de la serie tiene la campaña elegida y ningún juego empezó, el plugin también cambia el servidor al primer mapa de esa campaña, una vez por serie, para que espere listo a los equipos (versión 1.1.0 o más nueva). Una partida de otras personas en curso termina por eso. Mientras tanto, el plugin `l4d2_shared_queue` (versión 1.1.0 o más nueva) no arma los equipos, así cada equipo elige quién juega.
