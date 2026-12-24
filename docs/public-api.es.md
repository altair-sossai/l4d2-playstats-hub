# API pública

🌐 [English](public-api.md) | [Português](public-api.pt.md) | **Español**

Cada sitio de L4D2 PlayStats Hub tiene una API pública con los mismos datos que muestran sus páginas: el ranking, los jugadores, las partidas, los campeonatos, los servidores de juego en vivo, los baneos y más. Úsala para crear un bot de Discord, un widget para otro sitio, un overlay para una transmisión o tus propias estadísticas.

La API es de solo lectura, pública y no necesita clave. Solo responde a solicitudes `GET` y devuelve JSON.

## Contenido

- [Dónde está](#dónde-está)
- [Convenciones](#convenciones)
- [Errores](#errores)
- [Límites y caché](#límites-y-caché)
- [Privacidad](#privacidad)
- [Endpoints](#endpoints)
- [Ejemplos](#ejemplos)
- [La API de los servidores de juego](#la-api-de-los-servidores-de-juego)

## Dónde está

| Qué | Dirección |
|---|---|
| Dirección base | `https://<sitio>/api/v1` |
| Referencia interactiva | `https://<sitio>/api/docs` |
| Documento OpenAPI | `https://<sitio>/api/v1/openapi.json` |

`<sitio>` es la dirección del sitio, como `l4d2.com.br`. La referencia interactiva describe cada endpoint, parámetro y propiedad, y permite probar cada uno en el navegador. El documento OpenAPI es la misma descripción en JSON, lista para generar un cliente en cualquier lenguaje. La referencia y el documento están en inglés.

## Convenciones

- **JSON** con nombres de propiedades en camelCase.
- **Los jugadores** se identifican por su SteamID64 (`communityId`), siempre enviado como texto porque no cabe en un número de JavaScript, como `"76561198000000001"`. `steamId` tiene la forma `STEAM_1:X:Y`.
- **Los servidores de juego** se identifican por su `publicId` y **los campeonatos** por su `slug`, ambos texto. Las partidas, los mapas, las series y las solicitudes de baneo tienen identificadores numéricos.
- **Las fechas** están en UTC, en el formato ISO 8601 con una `Z` al final, como `2026-11-19T22:15:00Z`.
- **Los enums** viajan por su nombre, como `Season` o `Win`. La referencia lista los valores de cada enum con su significado.
- **Los nulos se omiten.** Una propiedad sin valor no aparece en la respuesta, en lugar de venir como `null`.
- **Las tasas y el progreso**, como `winRate`, son números de 0 a 1.
- **Las direcciones** de imágenes y páginas, como `avatarUrl`, son relativas al sitio.
- **Los textos** de `/skins` y `/commands` vienen en el idioma de `culture`: `en` (el predeterminado), `pt-BR` o `es`.
- **Las listas** vienen en páginas, siempre con el mismo envoltorio:

```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 25,
  "total": 312,
  "totalPages": 13
}
```

`page` va de 1 a 100000; una página después de la última vuelve sin elementos y con el `page` pedido. `pageSize` va de 1 a 100 y es 25 cuando se omite.

## Errores

Los errores siguen la [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) (Problem Details), con el tipo de contenido `application/problem+json`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "The player is not ranked in the period.",
  "traceId": "00-..."
}
```

| Estado | Cuándo |
|---|---|
| `400` | Un parámetro no es válido. `errors` dice qué está mal en cada uno. |
| `404` | El elemento no existe, o la función a la que pertenece está desactivada en este sitio. |
| `429` | Demasiadas solicitudes. Mira [Límites y caché](#límites-y-caché). |
| `500` | Algo falló en el sitio. El problema trae solo el `traceId`, que el administrador puede buscar en los registros. |

Cada sitio elige las funciones que usa. Cuando un módulo está desactivado, como los campeonatos, sus endpoints responden `404` como si no existieran. La [tabla de endpoints](#endpoints) dice qué módulo necesita cada uno.

## Límites y caché

- **Límite de solicitudes.** Cada dirección de cliente puede hacer hasta 120 solicitudes por minuto. Las direcciones IPv6 cuentan por su red `/64`, así que un cliente no esquiva el límite cambiando el final de su dirección. Por encima de eso la respuesta es `429`, con una cabecera `Retry-After` que dice cuántos segundos esperar. El administrador de un sitio puede cambiar el número con el ajuste `Hub__PublicApiRequestsPerMinute`. Un sitio detrás de un proxy inverso debe poner el proxy en `Hub__TrustedProxies` ([Docker](install-docker.es.md), [Linux](install-linux.es.md)); si no, todas las solicitudes parecen venir del proxy y todos los clientes comparten un único límite.
- **Caché.** Las respuestas se guardan en caché unos 60 segundos y se renuevan en cuanto un servidor de juego envía estadísticas nuevas o un administrador cambia los ajustes, los campeonatos, los baneos, las solicitudes de baneo (y sus votos) o las skins. Preguntar más seguido no trae nada nuevo. Una respuesta correcta lo dice en su cabecera `Cache-Control` (`public, max-age=60`); los errores llevan `Cache-Control: no-store`.
- **Datos en vivo.** Los endpoints de los servidores de juego (`/servers`, `/servers/{publicId}` y `/servers/{publicId}/feed`) se guardan en caché unos 5 segundos. Como la página en vivo del sitio, muestran el juego con algunos segundos de retraso.
- **CORS** está abierto a cualquier origen, así que una página de otro sitio puede llamar a la API directamente desde el navegador.

## Privacidad

La API muestra solo lo que cualquier visitante del sitio ve sin iniciar sesión, y sigue las mismas decisiones que toma el sitio: los votantes del ranking de la comunidad y de las solicitudes de baneo, y las cuentas relacionadas de un jugador, aparecen solo cuando el sitio los muestra. Nada reservado a los administradores, ningún secreto, ningún campeonato todavía en preparación y nada que dependa de quién llama. Las estrellas y las skins de cada jugador no forman parte de ella.

## Endpoints

Todas las direcciones de abajo empiezan con `/api/v1`. Los parámetros entre llaves son parte de la ruta; los demás van en la query string.

### Ranking y periodos

Módulo: [Ranking y estadísticas](modules.es.md#ranking-y-estadísticas).

| Endpoint | Qué devuelve |
|---|---|
| `GET /periods` | La temporada en curso, los periodos del selector de periodo (temporadas, años, todo el tiempo) y todas las temporadas que ya empezaron. |
| `GET /ranking` | Una página del ranking de un periodo, posición 1 primero, con experiencia, patente y totales. Acepta `season`, `year` o `period=all-time`; sin ellos, la temporada actual. |

### Jugadores y comparación

Módulo: [Ranking y estadísticas](modules.es.md#ranking-y-estadísticas).

| Endpoint | Qué devuelve |
|---|---|
| `GET /players` | Una página de los jugadores clasificados de un periodo, ordenados por cualquier estadística con `orderBy` y `asc`. |
| `GET /players/{communityId}` | Los detalles de un jugador en un periodo: posición, patente, estadísticas, nombres anteriores, resultados por partida y por campaña, compañeros y rivales, partidas recientes. |
| `GET /players/{communityId}/compare/{otherCommunityId}` | Dos jugadores lado a lado, con las partidas que jugaron juntos y uno contra el otro. |

### Patentes

Módulo: [Ranking y estadísticas](modules.es.md#ranking-y-estadísticas).

| Endpoint | Qué devuelve |
|---|---|
| `GET /patents` | Las 15 patentes con la experiencia que necesita cada una, los puntos de cada evento de una partida y la duración de una temporada. |

### Partidas y estadísticas de los mapas

Módulo: [Ranking y estadísticas](modules.es.md#ranking-y-estadísticas).

| Endpoint | Qué devuelve |
|---|---|
| `GET /matches` | Una página de las partidas, la más reciente primero. Filtros: `season`, `year`, `server` (su `publicId`) y `player` (un SteamID64). |
| `GET /matches/{id}` | Una partida: servidor, campaña, marcador, los dos equipos con los totales de cada jugador, y todos los mapas. |
| `GET /matches/{id}/maps/{fileId}` | Las estadísticas completas de un mapa de una partida, mitad de ronda por mitad de ronda, de cada superviviente e infectado. |

### Ranking de la comunidad y votos

Módulo: [Ranking de la comunidad](modules.es.md#ranking-de-la-comunidad).

| Endpoint | Qué devuelve |
|---|---|
| `GET /community/ranking` | Una página del ranking votado por los jugadores, con cada puntuación y su margen. |
| `GET /community/votes` | Una página de los últimos votos, el más reciente primero. Filtros: `player` y, cuando el sitio muestra quién votó, `voter`. |

### Campeonatos

Módulo: [Campeonatos](modules.es.md#campeonatos).

| Endpoint | Qué devuelve |
|---|---|
| `GET /championships` | Los campeonatos en curso y una página de los terminados y cancelados. |
| `GET /championships/{slug}` | Un campeonato: ajustes, reglas, podio, fases, campañas y participantes. |
| `GET /championships/{slug}/teams` | Los equipos con sus jugadores, y los participantes sin equipo. |
| `GET /championships/{slug}/standings` | La clasificación de cada fase de liga, grupo por grupo. |
| `GET /championships/{slug}/bracket` | Los cuadros de cada fase eliminatoria, ronda por ronda. |
| `GET /championships/{slug}/games` | Todas las series con su fecha, plazo, resultado y juegos. |
| `GET /championships/{slug}/series/{seriesId}` | Una serie con sus equipos, resultado, fecha, vetos y juegos. |
| `GET /championships/{slug}/statistics` | Las victorias y derrotas de cada equipo y los totales de cada jugador. |

### Servidores y datos en vivo

Módulo: [Servidor en vivo](modules.es.md#servidor-en-vivo). En caché unos 5 segundos.

| Endpoint | Qué devuelve |
|---|---|
| `GET /servers` | Los servidores de juego con su dirección, estado de conexión, mapa, marcador y número de jugadores. |
| `GET /servers/{publicId}` | Lo que un servidor está jugando ahora: ronda, marcador, supervivientes, infectados y espectadores. Cuando la administración definió un retraso para la transmisión de las partidas del servidor, `broadcast.delayInSeconds` lo trae, para el programa que las transmite; sin un retraso, no hay `broadcast`. |
| `GET /servers/{publicId}/feed` | Los mensajes de chat y las jugadas de un servidor, el más antiguo primero. Usa `after` con el mayor `sequence` recibido para obtener solo los nuevos. |

### Baneos y solicitudes de baneo

| Endpoint | Módulo | Qué devuelve |
|---|---|---|
| `GET /bans` | [Baneos](modules.es.md#baneos) | Una página de los baneos activos de los servidores de juego, el más reciente primero. Busca con `q`: un nombre, un Steam ID o parte del motivo. |
| `GET /ban-requests/{id}` | [Solicitudes de baneo](modules.es.md#solicitudes-de-baneo) | Una solicitud de baneo después de que la administración abrió una votación o la cerró: el jugador, el motivo, la votación y la respuesta. |

### Catálogo de skins

Módulo: [Tienda de skins de armas](modules.es.md#tienda-de-skins-de-armas).

| Endpoint | Qué devuelve |
|---|---|
| `GET /skins` | Las skins a la venta con arma, rareza, precio en estrellas, imágenes y autor, y la temporada actual. Acepta `culture`. |

### Campañas

Siempre disponible.

| Endpoint | Qué devuelve |
|---|---|
| `GET /campaigns` | Todas las campañas que conoce el sitio, oficiales o personalizadas, con sus mapas en orden y su imagen. |

### Comandos

Siempre disponible.

| Endpoint | Qué devuelve |
|---|---|
| `GET /commands` | Los comandos de chat de los servidores de juego, en secciones, sin los de las funciones desactivadas. Los comandos de administrador traen las `flags` de SourceMod que los permiten. Acepta `culture`. |

## Ejemplos

Cambia `stats.example.com` por la dirección del sitio.

La primera página del ranking de la temporada actual, 10 jugadores a la vez:

```bash
curl "https://stats.example.com/api/v1/ranking?pageSize=10"
```

```json
{
  "items": [
    {
      "position": 1,
      "player": {
        "communityId": "76561198000000001",
        "steamId": "STEAM_1:1:19867136",
        "name": "Player",
        "avatarUrl": "/avatar/76561198000000001",
        "profileUrl": "https://steamcommunity.com/profiles/76561198000000001"
      },
      "experience": 1520,
      "patent": { "current": { ... }, "next": { ... }, "progress": 0.42, "maxLevel": false, "levelUp": false, "levelDrop": false },
      "statistics": { ... }
    }
  ],
  "page": 1,
  "pageSize": 10,
  "total": 87,
  "totalPages": 9
}
```

Los detalles de un jugador en el año 2026:

```bash
curl "https://stats.example.com/api/v1/players/76561198000000001?year=2026"
```

Las 5 últimas partidas de un servidor de juego:

```bash
curl "https://stats.example.com/api/v1/matches?server=competitive-1&pageSize=5"
```

Lo que ese servidor está jugando ahora:

```bash
curl "https://stats.example.com/api/v1/servers/competitive-1"
```

El `publicId` de cada servidor, como `competitive-1`, viene en `GET /api/v1/servers`.

## La API de los servidores de juego

El sitio tiene otros endpoints en `/api/...`, sin `v1`, como `/api/statistics` y `/api/servers`. Están hechos para los plugins SourceMod de los servidores de juego y para las páginas del sitio, muchos necesitan la clave de un servidor de juego, y no forman parte de la API pública: las convenciones, los límites y la referencia de arriba no se aplican a ellos. Son aparte y no cambiaron, así que los plugins siguen funcionando como antes. La [guía del servidor de juego](game-server.es.md) describe los que necesita el dueño de un servidor.
