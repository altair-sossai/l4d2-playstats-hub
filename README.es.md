# L4D2 PlayStats Hub

🌐 [English](README.md) | [Português](README.pt.md) | **Español**

Una sola aplicación web autoalojada para servidores competitivos de Left 4 Dead 2: ranking, estadísticas de partidas, vista del servidor en vivo, campeonatos, baneos, tienda de skins de armas y un ranking de la comunidad, junto con los plugins de SourceMod que la alimentan.

> **Estado: primera versión publicada, migración terminada.** La aplicación, los plugins, el instalador para Linux y la imagen de Docker están disponibles en las [versiones publicadas](https://github.com/altair-sossai/l4d2-playstats-hub/releases). El sitio de producción ([l4d2.com.br](https://l4d2.com.br/)) funciona con esta aplicación, y su servidor de juego con estos plugins, desde el 19 de noviembre de 2026, y los [repositorios que reemplazó](#repositorios-que-este-reemplazó) se archivaron el 22 de noviembre de 2026.

## Contenido

- [Por qué existe este proyecto](#por-qué-existe-este-proyecto)
- [Qué hace](#qué-hace)
- [Módulos](#módulos)
- [Un recorrido rápido](#un-recorrido-rápido)
- [Instalación](#instalación)
- [Cómo encaja todo](#cómo-encaja-todo)
- [Qué queda fuera de este repositorio](#qué-queda-fuera-de-este-repositorio)
- [Repositorios que este reemplazó](#repositorios-que-este-reemplazó)
- [Documentación](#documentación)
- [Licencia](#licencia)

## Por qué existe este proyecto

El sistema empezó pequeño y creció hasta repartirse en varios repositorios: un analizador de estadísticas, una API, un sitio web con una tienda de skins y un conjunto de plugins para el servidor de juego. Ponerlo en marcha requería recursos de Azure, filas de almacenamiento creadas a mano y secretos repartidos en tres proyectos.

Este repositorio reúne la lógica para que cualquier dueño de servidor pueda ejecutar el mismo sistema de ranking y estadísticas con una sola aplicación, un solo archivo de base de datos y un solo comando de instalación.

## Qué hace

- **Ranking y estadísticas.** Cada partida jugada en tus servidores se convierte en un ranking, con patentes, detalles de la partida y una página por jugador que muestra resultados, promedios y con quién y contra quién juega.
- **Temporadas que tú configuras.** Eliges cuántos meses dura una temporada. El ranking empieza de nuevo en cada temporada, y las temporadas pasadas se pueden seguir consultando: ranking, partidas y jugadores.
- **Varios servidores de juego, un solo sitio.** Cada servidor tiene su propia clave. Los resultados de un jugador se suman entre todos ellos.
- **Modos de juego que tú configuras.** Eliges qué modos cuentan para el ranking y cuántos mapas forman una partida clasificatoria.
- **Servidor en vivo.** Marcador, jugadores, eventos y chat de la partida en curso, para cada servidor. Los jugadores que iniciaron sesión pueden escribir en el chat del juego desde el sitio, y los administradores pueden enviar comandos al servidor.
- **Tienda de skins de armas.** Los jugadores ganan estrellas con los MVP y las gastan en skins.
- **Ranking de la comunidad.** Los jugadores votan sobre pares de jugadores, y los votos forman un segundo ranking.
- **Campeonatos.** Participantes que piden jugar, equipos formados por draft, ruleta o bombos, fases de liga y eliminatoria, un área del capitán para fechas, vetos y campañas, y resultados enlazados a las partidas del servidor.
- **Baneos.** Los baneos de todos los servidores de juego en una lista pública, con los dados en el juego llegando solos y alertas de cuentas relacionadas.
- **Anti-Cheat.** La página que ofrece el Anti-Cheat y quién debe usarlo en los servidores de juego.
- **Transmisiones y clips.** Mientras [l4d2-match-stream](https://github.com/altair-sossai/l4d2-match-stream) transmite una partida en YouTube, la página del servidor muestra el video, y `!clip` en el juego guarda un momento de ella con la partida, el chat y los eventos.
- **Reglas y abandonos de partida.** Una página pública con las reglas de los servidores, y una regla que quita experiencia y banea a quien deja una partida y no vuelve.
- **Incidencias.** Quien sigue hiriendo a su propio equipo en una ronda deja de herirlo, y el fuego amigo y las muertes sin nadie detrás van a la administración, con todo lo que el juego vio y un clip.
- **Canales de streaming.** Los jugadores muestran los canales donde transmiten en vivo, después de que la administración apruebe cada uno.
- **Notificaciones.** Una campana avisa a cada jugador de lo que le concierne: campeonatos, series, castigos, baneos, regalos.
- **Dentro del juego.** `!ranking` abre el ranking en el navegador del propio juego, y `!comandos` / `!commands` abren los comandos del servidor.
- **Módulos.** El administrador activa o desactiva el ranking, el servidor en vivo, el chat del sitio, los comandos remotos, la tienda de skins, el ranking de la comunidad, los campeonatos, los baneos, las solicitudes de baneo, los administradores de los servidores, los clips, los abandonos de partida, las incidencias, las reglas, los canales de streaming, la cola compartida y el Anti-Cheat. Consulta [Módulos](#módulos).
- **Configuración guiada.** Un asistente de primera ejecución y una página de estado que muestra si cada servidor de juego está conectado y qué falta.
- **API pública.** El ranking, los jugadores, las partidas, los campeonatos, los servidores en vivo y más en JSON, de solo lectura y sin clave, con una referencia interactiva en `/api/docs`. Mira la [guía de la API pública](docs/public-api.es.md).
- **Tres idiomas.** Inglés, portugués y español.
- **La base de datos que prefieras.** SQLite de forma predeterminada, sin ningún servidor que instalar. SQL Server, PostgreSQL y MySQL también son compatibles.

## Módulos

Cada función de abajo es un módulo que el administrador activa o desactiva. La [guía de los módulos](docs/modules.es.md) explica cada uno con capturas de pantalla: para qué sirve, quién lo usa y qué necesita.

| Módulo | Para qué sirve | Por defecto |
|---|---|---|
| [Ranking y estadísticas](docs/modules.es.md#ranking-y-estadísticas) | El ranking, las partidas, los jugadores y las temporadas. | Activado |
| [Servidor en vivo](docs/modules.es.md#servidor-en-vivo) | La partida en curso en cada servidor de juego. | Activado |
| [Chat del sitio](docs/modules.es.md#chat-del-sitio) | Escribir en el chat del juego desde el sitio. | Desactivado |
| [Comandos remotos](docs/modules.es.md#comandos-remotos) | Enviar comandos del sitio a un servidor de juego. | Desactivado |
| [Tienda de skins de armas](docs/modules.es.md#tienda-de-skins-de-armas) | Gastar las estrellas de los MVP en skins de armas. | Desactivado |
| [Ranking de la comunidad](docs/modules.es.md#ranking-de-la-comunidad) | Un segundo ranking, votado por los jugadores. | Desactivado |
| [Campeonatos](docs/modules.es.md#campeonatos) | Campeonatos con equipos, draft, fases y resultados. | Desactivado |
| [Baneos](docs/modules.es.md#baneos) | Los jugadores baneados de los servidores de juego. | Desactivado |
| [Solicitudes de baneo](docs/modules.es.md#solicitudes-de-baneo) | Los jugadores piden un baneo, y la comunidad vota. | Desactivado |
| [Administradores de los servidores](docs/modules.es.md#administradores-de-los-servidores) | Los administradores de los servidores de juego, con sus flags de SourceMod y su inmunidad. | Desactivado |
| [Clips](docs/modules.es.md#clips) | Momentos de las transmisiones en vivo, marcados por los jugadores con `!clip`. | Desactivado |
| [Abandonos de partida](docs/modules.es.md#abandonos-de-partida) | Castiga, por regla, a quien deja una partida y no vuelve. | Desactivado |
| [Incidencias](docs/modules.es.md#incidencias) | Detiene y registra a quien hiere a su propio equipo, y registra a quien muere solo. | Desactivado |
| [Reglas](docs/modules.es.md#reglas) | Una página pública con las reglas de los servidores. | Desactivado |
| [Canales de streaming](docs/modules.es.md#canales-de-streaming) | Los canales donde los jugadores transmiten en vivo, mostrados mientras juegan. | Desactivado |
| [Cola compartida](docs/modules.es.md#cola-compartida) | Una sola cola de jugadores para todos los servidores de juego. | Desactivado |
| [Anti-Cheat](docs/modules.es.md#anti-cheat) | La página del Anti-Cheat y quién debe usarlo. | Desactivado |

Las notificaciones, la página de comandos, los nombres forzados, la administración, la API pública y las copias de seguridad están [siempre activas](docs/modules.es.md#siempre-activo).

## Un recorrido rápido

El ranking de la temporada abre el sitio. Cada jugador tiene una página con sus resultados, estadísticas y relaciones, y cada partida tiene sus detalles.

![El ranking de la temporada actual](docs/images/es/ranking.webp)

La página del servidor en vivo sigue la partida en curso en cada servidor de juego.

![La página del servidor en vivo](docs/images/es/server-live.webp)

Los jugadores gastan en la tienda de skins de armas las estrellas que ganaron como MVP.

![La tienda de skins de armas](docs/images/es/skins.webp)

Los campeonatos tienen sus propias páginas, con los equipos, la clasificación, el cuadro y las fechas.

![La página de un campeonato](docs/images/es/championship.webp)

La [guía de los módulos](docs/modules.es.md) muestra todas las funciones, y el [manual de usuario](docs/manual/README.es.md) explica cada página, cómo se calculan los números y cada ajuste, con capturas de pantalla.

## Instalación

En un VPS Linux, un solo comando instala el sitio:

```bash
curl -fsSL https://raw.githubusercontent.com/altair-sossai/l4d2-playstats-hub/main/deploy/install.sh | sudo bash
```

El comando muestra la dirección del sitio y un código de configuración. Abre la dirección, pega el código, inicia sesión con Steam, y el sitio te guía por el resto.

Este comando descarga la última versión publicada. La aplicación también se puede [ejecutar desde el código fuente](CONTRIBUTING.es.md#cómo-ejecutarlo).

| Guía | Para |
|---|---|
| [Instalación en un VPS Linux](docs/install-linux.es.md) | La forma recomendada. |
| [Instalación con Docker](docs/install-docker.es.md) | Si ya usas contenedores. |
| [Instalación en Azure](docs/install-azure.es.md) | Una máquina virtual o App Service. |
| [Conectar un servidor de juego](docs/game-server.es.md) | Los plugins y sus ajustes. |
| [Cambiar desde el sitio antiguo](docs/switch-from-old-site.es.md) | Reemplazar una copia en funcionamiento del sitio anterior, paso a paso. |
| [Manual de usuario](docs/manual/README.es.md) | Todas las funciones del sitio, para administradores y jugadores. |

## Cómo encaja todo

```text
 servidor de juego 1 ─┐
 servidor de juego 2 ─┼─ plugins ──>    L4D2 PlayStats Hub    ──>  visitantes, en un navegador
 servidor de juego N ─┘               (sitio + API + tareas)  ──>  jugadores, dentro del juego
                                                │
                                        una base de datos
```

Los plugins envían al sitio el archivo de estadísticas de cada mapa y la partida en vivo. El sitio guarda los archivos, arma las partidas y los rankings a partir de ellos, y sirve las páginas.

## Qué queda fuera de este repositorio

| Repositorio | Por qué sigue separado |
|---|---|
| [l4d2-playstats](https://github.com/altair-sossai/l4d2-playstats) | Paquete NuGet que analiza los archivos de estadísticas. Es útil por sí solo y este proyecto lo usa como dependencia. |
| [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets) | Modelos, materiales y fotos de las skins de armas. Ocupan más de 500 MB, así que aquí solo vive la lógica de la tienda de skins. |

## Repositorios que este reemplazó

La migración se hizo paso a paso. l4d2-playstats-api y l4d2-playstats-web se archivaron el 22 de noviembre de 2026 y apuntan a este repositorio.

| Repositorio | Qué es | Qué pasa con él |
|---|---|---|
| [l4d2-playstats-api](https://github.com/altair-sossai/l4d2-playstats-api) | API en Azure Functions que guarda los archivos de estadísticas y calcula partidas, ranking y estrellas. | Se reemplazó por esta aplicación; se archivó el 22 de noviembre de 2026. |
| [l4d2-playstats-web](https://github.com/altair-sossai/l4d2-playstats-web) | Sitio web con ranking, estadísticas, página del servidor en vivo y tienda de skins de armas. | Se reemplazó por esta aplicación; se archivó el 22 de noviembre de 2026. |
| [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) | Configuración de servidor competitivo con plugins propios. | Sus plugins de PlayStats ahora viven en [plugins/](plugins/README.es.md). |

## Documentación

| Documento | Contenido |
|---|---|
| [docs/manual/](docs/manual/README.es.md) | El manual de usuario: cada página y ajuste del sitio, con capturas de pantalla. |
| [docs/modules.es.md](docs/modules.es.md) | Para qué sirve cada módulo, qué hace y qué necesita, con capturas de pantalla. |
| [docs/install-linux.es.md](docs/install-linux.es.md) | Instalar, actualizar y hacer copias de seguridad en un VPS Linux. |
| [docs/install-docker.es.md](docs/install-docker.es.md) | Ejecutar la imagen publicada. |
| [docs/install-azure.es.md](docs/install-azure.es.md) | Ejecutar en Azure. |
| [docs/game-server.es.md](docs/game-server.es.md) | Conectar un servidor de juego, paso a paso. |
| [docs/public-api.es.md](docs/public-api.es.md) | La API pública de solo lectura: endpoints, convenciones, límites y ejemplos. |
| [docs/switch-from-old-site.es.md](docs/switch-from-old-site.es.md) | El cambio del sitio anterior a este, y cómo volver atrás. |
| [docs/databases.es.md](docs/databases.es.md) | Usar SQL Server, PostgreSQL o MySQL. |
| [plugins/README.es.md](plugins/README.es.md) | Todos los plugins, ajustes y comandos. |
| [docs/roadmap.es.md](docs/roadmap.es.md) | Diseño, decisiones, qué está hecho y qué sigue abierto. |
| [docs/in-game-browser.es.md](docs/in-game-browser.es.md) | Qué admite el navegador que está dentro del juego. |
| [docs/site-parity](docs/site-parity/README.es.md) | Cada pantalla del sitio que se está reemplazando, elemento por elemento, y su estado aquí. |
| [CONTRIBUTING.es.md](CONTRIBUTING.es.md) | Cómo está organizado el código y las reglas para los cambios. |
| [tools/screenshots](tools/screenshots/README.es.md) | La herramienta que toma las capturas de pantalla de la documentación. |
| [tools/e2e](tools/e2e/README.es.md) | Las pruebas en el navegador de las páginas principales, ejecutadas a mano desde la pestaña Actions o en tu máquina. |

El inglés es el idioma predeterminado de este repositorio. Cada documento tiene también una versión en portugués (`.pt.md`) y otra en español (`.es.md`), salvo las propuestas de [docs/proposals](docs/proposals), que son borradores en portugués.

## Licencia

La aplicación se distribuye bajo la [Licencia MIT](LICENSE). Cualquier persona puede usarla, modificarla y compartirla, incluso con fines comerciales, siempre que se conserve el aviso de copyright.

Los plugins de SourceMod que están en [plugins/](plugins/) se distribuyen bajo [GPL-3.0](plugins/LICENSE), porque SourceMod lo exige a los plugins compilados con sus includes.
