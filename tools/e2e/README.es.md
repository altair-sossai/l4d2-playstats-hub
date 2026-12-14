# Pruebas en el navegador

Verifican las páginas principales del sitio en un Chrome o Edge headless, para encontrar una regresión de diseño o de JavaScript. Tardan demasiado para ejecutarse en cada push, así que por ahora [Browser tests](../../.github/workflows/browser-tests.yml) solo se ejecuta cuando se inicia a mano desde la pestaña Actions: ejecútalas ahí o en tu máquina antes de una release que cambie las páginas. Necesitan Node 22 o más reciente, sin dependencias. Controlan el navegador con el [cdp.js](../screenshots/cdp.js) de la herramienta de capturas de pantalla.

## Qué hacen

[run.js](run.js) inicia el sitio publicado con una carpeta de datos nueva y vacía, en el entorno Development con el inicio de sesión de desarrollo (`/dev/sign-in/<SteamID64>`), y lo llena como una comunidad real:

- completa el asistente de configuración con el código de `setup-code.txt`, activa todos los módulos y crea un servidor de juego;
- sube 14 archivos de estadísticas, cinco partidas de 16 jugadores ficticios, hechos a partir de la muestra en [tests/L4D2PlayStats.Hub.Tests/Samples](../../tests/L4D2PlayStats.Hub.Tests/Samples) con el token del servidor ([statistics.js](statistics.js), jugadores en [fixtures.js](fixtures.js));
- configura el ranking de la comunidad con 4 votos por día, envía una partida en vivo y registra votos de la comunidad con seis jugadores.

Después ejecuta las verificaciones de [checks.js](checks.js): el ranking de la página de inicio (también en 390 px, sin desplazamiento lateral), la página del jugador y sus pestañas, la página de un SteamID desconocido, las partidas, la lista de jugadores (la vista general, el orden por una columna, una estadística y la antigua dirección del historial), todas las páginas públicas en 390 px, la página de comandos (búsqueda, enlaces de las secciones y los comandos de administrador plegados), el ranking de la comunidad (invitación, "cómo funciona", ventanas de detalles del jugador y de las columnas), la votación con las flechas y un clic en la foto hasta el límite del día, los filtros de los últimos votos y la ventana de búsqueda de jugador, todas las páginas de la administración y sus íconos de ayuda, la ventana de búsqueda de jugador, el constructor de comandos remotos, los formularios de límites del chat y de ajustes en vivo, la ventana de cuentas relacionadas al banear del chat, el cambio de un jugador de una mitad con el lápiz en la página del mapa y la ventana de búsqueda de jugadores (y el cambio de vuelta), la página en vivo recibiendo datos nuevos, portugués y español, el tema claro y los campeonatos ([championships.js](championships.js)): seis campeonatos de ejemplo creados desde la administración (una liga con partidas del servidor vinculadas a sus juegos, una eliminatoria formada por un draft en serpiente en la que los capitanes eligen jugadores mientras un banner invita a los visitantes y la página pública del draft muestra cada elección sola, vetan, eligen las campañas y acuerdan una fecha en el área del capitán, una final en la que los capitanes eligen a sus jugadores, envían un nombre y una bandera que la administración aprueba o rechaza, eligen al vicecapitán y acuerdan la fecha, y cuya partida se vincula sola cuando llegan sus estadísticas y termina después del último mapa, grupos formados por una ruleta seguidos de una eliminatoria, una liga formada por bombos seguida de una eliminatoria con pases directos, uno cancelado y un borrador), con banner, logotipo e imágenes de galería dibujados en el navegador y subidos en la configuración, sus páginas públicas en un ordenador y en un teléfono, la página de cada uno sección por sección (portada, dónde ver, el próximo juego con su cuenta regresiva, equipos, participantes, formato, podio y galería) en 1280 y 390 px, en los tres idiomas y en el tema claro, y los baneos ([bans.js](bans.js)): un baneo añadido, editado y levantado en la administración, un baneo con la cuenta relacionada elegida en la ventana, un baneo enviado por el servidor cuyas cuentas relacionadas generan alertas (una baneada desde la alerta, otra ignorada, y la campana de los administradores), un banned_user.cfg importado, y la lista pública, su búsqueda y el aviso en la página del jugador en un ordenador y un teléfono, en los tres idiomas y en el tema claro. Después, las solicitudes de baneo y las pausas ([ban-requests.js](ban-requests.js)): una solicitud escrita desde la página de un jugador y desde la lista, quién la ve, el límite, el rechazo, la votación abierta, cambiada, anulada, pausada y cerrada, el baneo aplicado, el bloqueo de quien pide, un baneo que impide varias cosas, y cada pausa con su aviso. Por último, los castigos ([punishments.js](punishments.js)): un castigo dado desde el enlace **Castigar** de la página del jugador con el jugador elegido desde una partida, editado a un motivo predefinido y revocado en la administración, el motivo de la revocación en la pestaña Quitados y la pestaña pública Castigos de la página del jugador, en un teléfono. Después los canales de streaming ([streams.js](streams.js)): un canal de Twitch y uno de Kick enviados por un jugador a la vez, el de Twitch aprobado y el de Kick rechazado con un motivo en la administración, el canal aprobado en la página del jugador, el icono y el panel **Sigue en vivo** a la derecha del chat en un ordenador y debajo de él en un teléfono, con botones del tamaño de un dedo, y el canal ocultado, que sale de las dos páginas de inmediato. Un error de JavaScript o del servidor en cualquier página también hace fallar la verificación.

Todo se ejecuta en ese sitio desechable; la carpeta de datos se borra al final. Nunca lo apuntes a una carpeta de datos real.

## Ejecución

```bash
dotnet publish src/L4D2PlayStats.Hub.Web -c Release -o ./e2e-site
node tools/e2e/run.js --site ./e2e-site
```

Tarda unos seis minutos, cuatro de ellos para los campeonatos. Una verificación que falla muestra el motivo y guarda una captura de pantalla, la página y el log del sitio en `e2e-output/`, que el workflow publica como el artefacto `browser-test-failures`.

| Opción | Significado |
|---|---|
| `--site` | Carpeta del sitio publicado. |
| `--port` | Puerto del sitio. Predeterminado: `5199`. |
| `--only` | Nombres de las verificaciones a ejecutar, separados por comas, como `community-vote,languages`. Los datos siempre se crean. |
| `--browser` | Ruta de Chrome o Edge, si no se encuentra solo. |
| `--out` | Carpeta de las fallas. Predeterminado: `e2e-output`. |
| `--data` | Una carpeta vacía para usar como carpeta de datos, que se conserva al final. |
| `--keep` | Conserva la carpeta de datos temporal. |
| `--serve` | Crea los datos y deja el sitio en ejecución para revisarlo en el navegador, hasta Ctrl+C. |
| `--shots` | Una carpeta para capturas de pantalla de las páginas de campeonatos, para verlas después de la ejecución. |
