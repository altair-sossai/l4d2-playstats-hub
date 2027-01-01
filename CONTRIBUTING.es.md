# Contribuir

🌐 [English](CONTRIBUTING.md) | [Português](CONTRIBUTING.pt.md) | **Español**

Cómo está organizado el código de este repositorio y las reglas que sigue cada cambio.

## Contenido

- [Proyectos](#proyectos)
- [Cómo ejecutarlo](#cómo-ejecutarlo)
- [Reglas de código](#reglas-de-código)
- [Dónde va cada archivo](#dónde-va-cada-archivo)
- [Módulos](#módulos)
- [Base de datos](#base-de-datos)
- [Páginas web](#páginas-web)
- [API del servidor de juego](#api-del-servidor-de-juego)
- [API pública](#api-pública)
- [Pruebas](#pruebas)

## Proyectos

| Carpeta | Contenido |
|---|---|
| `src/L4D2PlayStats.Hub.Core` | Las entidades, el contexto de la base de datos y los servicios con las reglas de negocio. |
| `src/L4D2PlayStats.Hub.Web` | La aplicación ASP.NET Core: las páginas, la API que usa el servidor de juego, el área de administración y las tareas en segundo plano. |
| `src/L4D2PlayStats.Hub.Migrations.*` | Migraciones de Entity Framework Core, un proyecto por base de datos: `Sqlite`, `SqlServer`, `PostgreSql`, `MySql`. |
| `tests/L4D2PlayStats.Hub.Tests` | Pruebas con MSTest para el núcleo y para la aplicación web. |
| `plugins/` | Los plugins de SourceMod. Tienen su propia [guía](plugins/README.es.md) y su propia licencia. |
| `deploy/` | El instalador para Linux, el archivo de Docker Compose y el entrypoint del contenedor, y el despliegue de l4d2.com.br con Azure Pipelines. |
| `docs/` | Guías, en inglés, portugués y español. |

## Cómo ejecutarlo

```bash
dotnet test
```

```bash
dotnet run --project src/L4D2PlayStats.Hub.Web --launch-profile http
```

El sitio se abre en `http://localhost:5080`. En la primera ejecución muestra un código de configuración en el log. En el entorno Development, la página de configuración permite iniciar sesión sin Steam, con cualquier SteamID64.

## Reglas de código

- **Comentarios solo para el porqué.** Los nombres y los métodos pequeños dicen lo que hace el código; el comentario es para el motivo que no muestra. La documentación `///` de la [API pública](#api-pública) es la excepción: se convierte en su referencia.
- **Reutiliza antes de escribir.** Busca la pieza que ya lo hace y, cuando un bloque haga falta por segunda vez, llévalo a un solo lugar en vez de copiarlo. Las [piezas comunes de las páginas](#páginas-web) están en la lista de abajo.
- **Las constantes viven en `AppConsts`**, en la raíz del proyecto que las usa. Nada de números mágicos ni de cadenas repetidas en el código.
- **Un tipo por archivo.** Cada clase, record, interfaz y enum tiene su propio archivo, con su mismo nombre.
- **No modifiques el resultado de una llamada en la misma línea.** Escribe `var player = Find(id); player.Wins++;` en lugar de `Find(id).Wins++`.
- **Inglés en todas partes**: identificadores, mensajes de log, textos de la interfaz.
- Namespaces con alcance de archivo, constructores primarios y tipos de referencia anulables, como en los archivos existentes. Los namespaces siguen las carpetas.
- El paquete NuGet `L4D2PlayStats` comparte el namespace raíz con este código. Sus tipos `Statistics` y `Player` están en alcance en todas partes, así que no nombres un tipo ni un segmento de namespace `Statistics` o `Player`. Usa un alias como `using ParsedStatistics = L4D2PlayStats.Statistics;` cuando necesites el archivo analizado.

## Dónde va cada archivo

Cada funcionalidad es un módulo: una carpeta dentro de `Modules/` en el núcleo. Dentro de un módulo, los archivos se agrupan en subcarpetas por tipo.

| Subcarpeta | Qué va en ella |
|---|---|
| La raíz del módulo | Las entidades que se guardan en la base de datos. |
| `Configurations/` | Clases `IEntityTypeConfiguration<T>`. |
| `Enums/` | Enums. |
| `Exceptions/` | Excepciones. |
| `Extensions/` | Clases estáticas con métodos de extensión. |
| `Helpers/` | Clases estáticas con lógica pura, como las calculadoras. |
| `Models/` | Records y clases que no se guardan: resultados, filtros, valores que se mantienen en memoria. |
| `Queries/` | Consultas de solo lectura compartidas por las páginas y la API pública: `I<Nombre>Query` en `Queries/Contracts/` y `<Nombre>Query` a su lado. |
| `Services/` | Interfaces de servicio y sus implementaciones, cada una en su propio archivo. |
| `Settings/` | Clases de ajustes que se guardan mediante `ISettingsService`. |

El proyecto web sigue la misma idea: un controlador por archivo dentro de `Controllers/`, los view models dentro de `Models/` y las piezas transversales dentro de `Infrastructure/`, agrupadas por tipo.

## Módulos

- Una clase cuyo nombre termina en `Service` se registra automáticamente, como scoped, para las interfaces que implementa. Esto vale para el núcleo y para el proyecto web.
- Una clase del núcleo cuyo nombre termina en `Query` y que está en una carpeta `Queries` se registra de la misma forma. Una query lee datos para una página y para la API pública, así que la lógica existe una sola vez: devuelve clases `*Result` simples (ids, números, enums, fechas en UTC, direcciones relativas) o `Page<T>`, nunca entidades, textos traducidos, HTML, zonas horarias ni indicadores sobre el usuario conectado. Los view services y los controladores llaman a la query y convierten sus resultados a sus view models, añadiendo lo que depende del visitante.
- Cuando una query necesita algo que solo el proyecto web sabe, como si una imagen existe en `wwwroot`, el núcleo declara un contrato pequeño en la carpeta `Services/Contracts/` del módulo (`ICampaignImages`, `ISkinThumbnails`) y el proyecto web lo implementa. Una query que lee entidades que las páginas también muestran, como los baneos, comparte sus reglas con la página mediante extensiones y helpers del módulo (`BanLists.Public`, `Ban.Origin()`, `BanReport.ListsVoters()`), para que la página y la API nunca decidan de forma distinta.
- Todo lo demás, como un singleton que mantiene estado en memoria, se registra a mano en `CoreInjection` o en `Program.cs`.
- Los ajustes son clases simples que se guardan mediante `ISettingsService`. Cada clase es una fila, cuya clave es el nombre de la clase, así que una clase de ajustes nueva no necesita ningún cambio de esquema.
- Una funcionalidad que el administrador puede desactivar es un valor de `HubModule`. Pon `[RequireModule(HubModule.X)]` en sus controladores; cuando el módulo está desactivado, responden 404.
- Los datos que cambian los rankings de estadísticas llaman a `HubState.DataChanged()`, que invalida los rankings en caché.
- Guardar una entidad de los módulos de campeonatos, baneos, solicitudes de baneo o skins llama a `HubState.ContentChanged()` por sí solo, desde `HubDbContext`: saca de la caché las respuestas de la API pública y la página del jugador, así que una edición de la administración se ve al instante.
- Las escrituras que no deben intercalarse, como una subida de estadísticas o una compra, toman `HubState.WriteLock`.
- El estado de la partida en curso se queda en memoria, uno por servidor de juego. Nunca se escribe en la base de datos.

## Base de datos

- El contexto es `HubDbContext`. Accede a una tabla con `dbContext.Set<T>()`, o agrega una propiedad `DbSet`.
- Configura una entidad con una clase `IEntityTypeConfiguration<T>`. El contexto toma todas las configuraciones del ensamblado del núcleo.
- Usa solo LINQ que todos los proveedores relacionales puedan traducir. Nada de SQL directo ni de funciones específicas de un proveedor.
- Cuando el modelo cambia, agrega una migración a **cada uno** de los cuatro proyectos. Reemplaza `Sqlite` por `SqlServer`, `PostgreSql` y `MySql`:

```bash
dotnet ef migrations add <Name> --project src/L4D2PlayStats.Hub.Migrations.Sqlite --startup-project src/L4D2PlayStats.Hub.Migrations.Sqlite
```

Una prueba falla cuando el modelo y las migraciones de la base de datos en uso no coinciden. Las verificaciones habituales solo se ejecutan en SQLite: después de agregar una migración, inicia a mano el workflow **Databases** desde la pestaña Actions, que ejecuta las pruebas en PostgreSQL, MySQL y SQL Server.

## Páginas web

- Las páginas son vistas Razor renderizadas en el servidor que mantienen el aspecto del sitio que este proyecto reemplaza: Bootstrap 3 con sus temas oscuro y claro, jQuery, Chart.js, diffDOM y lity, todos en `wwwroot`. Algunas páginas de administración también cargan htmx desde `wwwroot/lib`, y la página del servidor en vivo carga desde ahí el cliente de SignalR. No hay ningún paso de compilación con Node. Una página que existía en el sitio antiguo es una adaptación de ella: lee [docs/site-parity](docs/site-parity/README.es.md) antes de cambiar una.
- Los estilos y los scripts están en archivos estáticos que el navegador guarda en caché: `wwwroot/css/admin.css`, `administration.css` y `pagination.css` para los estilos compartidos de la administración y de las listas (cargados por las partials `_AdminStyles`, `_AdministrationStyles` y `_PaginationStyles`), `wwwroot/css/pages` para los estilos de cada página y partial, y `wwwroot/js/pages` para el script de cada página y partial. Solo las reglas que dependen del tema quedan en un pequeño `<style>` inline. Ninguna vista o partial tiene script inline, salvo el snippet de Google Analytics del layout: cada una tiene su archivo en `wwwroot/js/pages`, que lee sus textos traducidos y los valores del servidor en `var <nombre>Config` desde un bloque `<script type="application/json" id="<nombre>-config">` que la vista escribe justo antes, con claves legibles como `refreshInterval` (una prueba comprueba que toda clave que lee un script existe en su vista). Todo estilo y script local se referencia con `asp-append-version`, que agrega un hash del archivo a su dirección: un archivo versionado queda en caché un año, y un estilo o script sin versión se vuelve a comprobar en cada carga, así que un despliegue nunca deja al navegador con un archivo viejo. `wwwroot/js/hub.js`, cargado por el layout, tiene los helpers compartidos: `Hub.escapeHtml`, `Hub.format`, `Hub.alert`, `Hub.errorText`. Un formulario o botón con `data-confirm="…"` pregunta antes de seguir, y `PlayerPicker.open` y `PlayerPicker.swap` (de `_PlayerPickerModal`) eligen un jugador, el segundo desde dentro de otra ventana.
- Todo texto que se muestra a un visitante pasa por el localizador: `@L["Text in English"]`. El texto en inglés es la clave. Las traducciones están en `Resources/pt-BR*.json` y `Resources/es-ES*.json`: el archivo principal y un archivo por área, como `pt-BR.players.json`. Cuando una palabra en inglés necesita dos traducciones, usa una clave con un prefijo de contexto, como `Rarity.Common`, y pon su texto en inglés en `Resources/en-US.json`.
- Un formulario que hace POST necesita `asp-antiforgery="true"`, y su controlador necesita `[AutoValidateAntiforgeryToken]`. Un checkbox enlazado a un booleano va seguido de un input oculto con el mismo nombre y el valor `false`.
- Las páginas usan estas piezas comunes; úsalas en vez de escribir el HTML otra vez:

  | Necesidad | Pieza |
  |---|---|
  | Una lista con páginas | `Page<T>` (`Page<T>.Of` corta una lista que ya está en memoria, `ToPageAsync` una consulta), `PaginationModel.Of` y la partial `_Pagination` |
  | Un cuadro de búsqueda | `_SearchForm`, con el botón que limpia la búsqueda, o `_SearchBox` dentro de un formulario con otros filtros |
  | Una regla que quita experiencia y banea por pasos | `PenaltySettings`, `PenaltyLadder` e `IPenaltyService` en el core; `_PenaltySteps` para los campos, `_PenaltyStatus` para la etiqueta y `Rules/_PenaltyCost` para la página Reglas |
  | Una ventana | `_ModalClose` en el encabezado y `_ModalFooter` para Cancelar y el botón que guarda; `_DetailsButton` y `_DetailsModal` para los detalles de una fila |
  | Una dirección del sitio | Los helpers `*Urls`, armados con `QueryUrl`, que deja fuera los valores vacíos y la página 1; `Request.SiteUrl(site)` para la dirección completa |
  | El nombre de un jugador | `DisplayNames.Apply`, o `DisplayNames.NameOrId` cuando el jugador sin nombre muestra el SteamID64 |
  | Enlaces de videos y demos | `RecordingLinks` para las reglas, `_RecordingLinkList` con `recording-links.js` para editarlos y `_RecordingLinkIcon` para un botón |
  | El video de un clip | `IClipViewService.VideoAsync`, la partial `_ClipPlayer` y, en los scripts de la página, `_ClipPlayerScripts` |
  | Una acción del jugador conectado | `RunSignedInAsync` de `HubControllerBase`, que muestra el mensaje de la excepción del módulo |
- Las páginas de administración usan `[Authorize(Policy = AppConsts.AdministratorPolicy)]` y viven bajo `/admin`.
- La página de inicio y la página Comandos también se abren dentro del juego (`!ranking`, `!comandos`, `!commands`), en un navegador de 2012. Consulta en [docs/in-game-browser.es.md](docs/in-game-browser.es.md) lo que admite.

## API del servidor de juego

- Los endpoints que llaman los plugins del servidor de juego viven bajo `/api`.
- Cada llamada de un plugin lleva el encabezado `Authorization: <identifier>:<key>`. Pon `[GameServerAuthorize]` en la acción y lee quién llama con `HttpContext.GameServer()`.
- Los identificadores que son valores SteamID64 viajan como cadenas en el JSON, porque no caben en un número de JavaScript.
- Los plugins se actualizan en los servidores de juego por separado del sitio, así que un endpoint que ellos llaman conserva su ruta y la forma de su JSON. Una prueba cubre cada uno.

## API pública

Una API pública de solo lectura vive bajo `/api/v1`, con su documento OpenAPI en `/api/v1/openapi.json` y la referencia de Scalar en `/api/docs`. Las páginas siguen renderizándose en el servidor y nunca la llaman: páginas y API leen los mismos datos mediante las queries.

- Un controlador por área en `Controllers/Api/V1/`, con el nombre `<Área>V1Controller` y derivado de `V1ControllerBase`, que da la ruta `api/v1`, `[ApiController]`, la política de CORS, el límite de peticiones, la caché de salida y la respuesta 429. Pon en él `[Tags(...)]` y el mismo `[RequireModule(...)]` de la página correspondiente. Las acciones son solo `GET` y anónimas, y nada en una respuesta puede depender de quién ha iniciado sesión.
- Una acción llama a una query y devuelve su `*Result`. Un contrato web aparte solo se escribe cuando la forma tiene que ser distinta. Las listas se paginan con `PageResult<T>` (`items`, `page`, `pageSize`, `total`, `totalPages`).
- Los parámetros de query son clases en `Models/Api/V1/`, como `PeriodParameters` y `PageParameters`, enlazadas con `[FromQuery(Name = AppConsts.PublicApiRootPrefix)]` y validadas con data annotations o `IValidatableObject`, con mensajes claros en inglés. Un parámetro inválido es un 400 `ValidationProblemDetails`; un elemento que no existe es un 404 `ProblemDetails` (`NotFoundProblem`), igual que un módulo desactivado.
- Los jugadores se identifican por su SteamID64 como cadena (`communityId`), las fechas van en UTC, los enums viajan por su nombre y los nulos se omiten.
- Aplica las mismas reglas de privacidad que las páginas: nada reservado a los administradores, ningún secreto, ningún borrador.
- Todo controlador, acción, parámetro, resultado, propiedad, enum y valor de enum de la API pública, y las interfaces de las queries, tienen documentación `///` en inglés escrita para alguien de fuera del proyecto: qué es, la unidad, los valores posibles y cuándo falta. `[ProducesResponseType]` enumera cada código de estado con su tipo real. Una prueba falla cuando el documento tiene una operación, parámetro, esquema o propiedad sin descripción, o una ruta fuera de `/api/v1`.

## Pruebas

- El comportamiento del back-end está cubierto por pruebas. Un cambio sin una prueba para lo que cambia no está terminado.
- Las pruebas del núcleo usan `TestHub`, que ofrece una base de datos real y un reloj que la prueba controla.
- Las pruebas web usan `HubWebFactory`, que aloja la aplicación completa. `Client(user)` inicia sesión como ese SteamID64, `ServerClient(credentials)` llama a la API como un servidor de juego, y `PostFormAsync` envía un formulario con su token antiforgery.
- `StatisticsBuilder` crea archivos de estadísticas para cualquier mapa, fecha y puntuación a partir del ejemplo que está en `Samples/`.
- Los nombres de las pruebas dicen qué se espera en palabras simples, como `ASingleMapDoesNotCountForTheRanking`.

De forma predeterminada, las pruebas usan SQLite en memoria. Para ejecutarlas en otra base de datos, define dos variables de entorno. `{database}` se reemplaza por un nombre nuevo en cada prueba, y la base de datos se elimina al final:

```bash
export HUB_TEST_DATABASE_PROVIDER=PostgreSql
export HUB_TEST_DATABASE_CONNECTION="Host=localhost;Database={database};Username=postgres;Password=YOUR-PASSWORD"
dotnet test
```

Las pruebas de la categoría `Parity` comparan los rankings con una copia de datos reales y se omiten a menos que `HUB_PARITY_DUMP` apunte a esa copia.

Las [pruebas en el navegador](tools/e2e/README.es.md) verifican las páginas principales en un Chrome o Edge headless, en un sitio desechable con datos generados. Ejecútalas después de cambiar una vista, un estilo o un script.
