# Contribuindo

🌐 [English](CONTRIBUTING.md) | **Português** | [Español](CONTRIBUTING.es.md)

Como o código deste repositório está organizado e as regras que toda mudança segue.

## Conteúdo

- [Projetos](#projetos)
- [Como rodar](#como-rodar)
- [Regras de código](#regras-de-código)
- [Onde fica cada arquivo](#onde-fica-cada-arquivo)
- [Módulos](#módulos)
- [Banco de dados](#banco-de-dados)
- [Páginas web](#páginas-web)
- [API do servidor de jogo](#api-do-servidor-de-jogo)
- [API pública](#api-pública)
- [Testes](#testes)

## Projetos

| Pasta | Conteúdo |
|---|---|
| `src/L4D2PlayStats.Hub.Core` | As entidades, o contexto do banco de dados e os serviços com as regras de negócio. |
| `src/L4D2PlayStats.Hub.Web` | A aplicação ASP.NET Core: as páginas, a API usada pelo servidor de jogo, a área administrativa e os jobs em segundo plano. |
| `src/L4D2PlayStats.Hub.Migrations.*` | Migrations do Entity Framework Core, um projeto por banco de dados: `Sqlite`, `SqlServer`, `PostgreSql`, `MySql`. |
| `tests/L4D2PlayStats.Hub.Tests` | Testes em MSTest para o núcleo e para a aplicação web. |
| `plugins/` | Os plugins SourceMod. Eles têm o próprio [guia](plugins/README.pt.md) e a própria licença. |
| `deploy/` | O instalador Linux, o arquivo do Docker Compose e o entrypoint do contêiner, e o deploy do l4d2.com.br pelo Azure Pipelines. |
| `docs/` | Guias em inglês, português e espanhol. |

## Como rodar

```bash
dotnet test
```

```bash
dotnet run --project src/L4D2PlayStats.Hub.Web --launch-profile http
```

O site abre em `http://localhost:5080`. Na primeira execução, ele imprime um código de configuração no log. No ambiente Development, a página de configuração permite entrar sem a Steam, com qualquer SteamID64.

## Regras de código

- **Comentário só para o porquê.** Os nomes e os métodos pequenos dizem o que o código faz; o comentário é para o motivo que ele não mostra. A documentação `///` da [API pública](#api-pública) é a exceção: ela vira a referência dela.
- **Reaproveite antes de escrever.** Procure a peça que já faz aquilo e, quando um trecho for necessário pela segunda vez, leve-o para um lugar só em vez de copiar. As [peças comuns das páginas](#páginas-web) estão listadas abaixo.
- **As constantes ficam em `AppConsts`**, na raiz do projeto que as usa. Nada de números mágicos nem de strings repetidas no código.
- **Um tipo por arquivo.** Cada classe, record, interface e enum tem o próprio arquivo, com o nome do tipo.
- **Não altere o resultado de uma chamada inline.** Escreva `var player = Find(id); player.Wins++;` em vez de `Find(id).Wins++`.
- **Inglês em tudo**: identificadores, mensagens de log, textos da interface.
- File-scoped namespaces, primary constructors e nullable reference types, como nos arquivos existentes. Os namespaces seguem as pastas.
- O pacote NuGet `L4D2PlayStats` compartilha o namespace raiz com este código. Os tipos `Statistics` e `Player` dele estão no escopo em todo lugar, então não dê o nome `Statistics` ou `Player` a um tipo nem a um segmento de namespace. Use um alias como `using ParsedStatistics = L4D2PlayStats.Statistics;` quando precisar do arquivo parseado.

## Onde fica cada arquivo

Cada funcionalidade é um módulo: uma pasta dentro de `Modules/` no núcleo. Dentro de um módulo, os arquivos são agrupados em subpastas por categoria.

| Subpasta | O que vai nela |
|---|---|
| A raiz do módulo | As entidades armazenadas no banco de dados. |
| `Configurations/` | Classes `IEntityTypeConfiguration<T>`. |
| `Enums/` | Enums. |
| `Exceptions/` | Exceções. |
| `Extensions/` | Classes estáticas com métodos de extensão. |
| `Helpers/` | Classes estáticas com lógica pura, como calculadoras. |
| `Models/` | Records e classes que não são armazenados: resultados, filtros, valores mantidos em memória. |
| `Queries/` | Consultas somente leitura compartilhadas pelas páginas e pela API pública: `I<Nome>Query` em `Queries/Contracts/` e `<Nome>Query` ao lado. |
| `Services/` | Interfaces de serviço e suas implementações, cada uma no próprio arquivo. |
| `Settings/` | Classes de configuração salvas por meio do `ISettingsService`. |

O projeto web segue a mesma ideia: um controller por arquivo em `Controllers/`, view models em `Models/` e as peças transversais em `Infrastructure/`, agrupadas por categoria.

## Módulos

- Uma classe cujo nome termina em `Service` é registrada automaticamente, como scoped, para as interfaces que implementa. Isso vale para o núcleo e para o projeto web.
- Uma classe do núcleo cujo nome termina em `Query` e que fica em uma pasta `Queries` é registrada do mesmo jeito. Uma query lê dados para uma página e para a API pública, então a lógica existe uma vez só: ela devolve classes `*Result` simples (ids, números, enums, datas em UTC, endereços relativos) ou `Page<T>`, nunca entidades, textos traduzidos, HTML, fusos horários ou indicadores sobre o usuário conectado. Os view services e os controllers chamam a query e convertem os resultados para os seus view models, acrescentando o que depende do visitante.
- Quando uma query precisa de algo que só o projeto web sabe, como se uma imagem existe em `wwwroot`, o núcleo declara um contrato pequeno na pasta `Services/Contracts/` do módulo (`ICampaignImages`, `ISkinThumbnails`) e o projeto web o implementa. Uma query que lê entidades que as páginas também mostram, como os banimentos, compartilha as suas regras com a página por extensões e helpers do módulo (`BanLists.Public`, `Ban.Origin()`, `BanReport.ListsVoters()`), para que a página e a API nunca decidam de forma diferente.
- Todo o resto, como um singleton que mantém estado em memória, é registrado à mão em `CoreInjection` ou no `Program.cs`.
- As configurações são classes simples salvas por meio do `ISettingsService`. Cada classe é uma linha, cuja chave é o nome da classe, então uma nova classe de configuração não exige mudança de esquema.
- Uma funcionalidade que o administrador pode desligar é um valor de `HubModule`. Coloque `[RequireModule(HubModule.X)]` nos controllers dela; quando o módulo está desligado, eles respondem 404.
- Dados que alteram os rankings de estatísticas chamam `HubState.DataChanged()`, que invalida os rankings em cache.
- Salvar uma entidade dos módulos de campeonatos, banimentos, pedidos de banimento ou skins chama `HubState.ContentChanged()` sozinho, a partir do `HubDbContext`: isso tira do cache as respostas da API pública e a página do jogador, então uma edição da administração aparece na hora.
- Escritas que não podem se intercalar, como um envio de estatísticas ou uma compra, adquirem o `HubState.WriteLock`.
- O estado da partida em andamento fica em memória, um por servidor de jogo. Ele nunca é gravado no banco de dados.

## Banco de dados

- O contexto é o `HubDbContext`. Acesse uma tabela com `dbContext.Set<T>()` ou adicione uma propriedade `DbSet`.
- Configure uma entidade com uma classe `IEntityTypeConfiguration<T>`. O contexto carrega todas as configurações do assembly do núcleo.
- Use apenas LINQ que todo provider relacional consiga traduzir. Nada de SQL puro nem de funções específicas de um provider.
- Quando o modelo mudar, adicione uma migration a **cada um** dos quatro projetos. Substitua `Sqlite` por `SqlServer`, `PostgreSql` e `MySql`:

```bash
dotnet ef migrations add <Name> --project src/L4D2PlayStats.Hub.Migrations.Sqlite --startup-project src/L4D2PlayStats.Hub.Migrations.Sqlite
```

Um teste falha quando o modelo e as migrations do banco de dados em uso não batem. As verificações de sempre só rodam no SQLite: depois de adicionar uma migration, inicie à mão o workflow **Databases** pela aba Actions, que roda os testes no PostgreSQL, no MySQL e no SQL Server.

## Páginas web

- As páginas são views Razor renderizadas no servidor que mantêm o visual do site que este projeto substitui: Bootstrap 3 com os temas escuro e claro, jQuery, Chart.js, diffDOM e lity, todos em `wwwroot`. Algumas páginas administrativas também carregam o htmx de `wwwroot/lib`, e a página do servidor ao vivo carrega de lá o cliente do SignalR. Não há etapa de build com Node. Uma página que existia no site antigo é um porte dela: leia [docs/site-parity](docs/site-parity/README.pt.md) antes de alterar uma.
- Estilos e scripts ficam em arquivos estáticos que o navegador guarda em cache: `wwwroot/css/admin.css`, `administration.css` e `pagination.css` para os estilos compartilhados da administração e das listas (carregados pelas partials `_AdminStyles`, `_AdministrationStyles` e `_PaginationStyles`), `wwwroot/css/pages` para os estilos de cada página e partial, e `wwwroot/js/pages` para o script de cada página e partial. Só as regras que dependem do tema ficam num pequeno `<style>` inline. Nenhuma view ou partial tem script inline, exceto o snippet do Google Analytics do layout: cada uma tem o seu arquivo em `wwwroot/js/pages`, que lê os textos traduzidos e os valores do servidor em `var <nome>Config` a partir de um bloco `<script type="application/json" id="<nome>-config">` que a view escreve logo antes dele, com chaves legíveis como `refreshInterval` (um teste confere que toda chave lida por um script existe na view dele). Todo estilo e script local é referenciado com `asp-append-version`, que acrescenta um hash do arquivo ao endereço: um arquivo versionado fica em cache por um ano, e um estilo ou script sem versão é conferido de novo a cada carregamento, então um deploy nunca deixa o navegador com um arquivo antigo. O `wwwroot/js/hub.js`, carregado pelo layout, tem os helpers compartilhados: `Hub.escapeHtml`, `Hub.format`, `Hub.alert`, `Hub.errorText`. Um formulário ou botão com `data-confirm="…"` pergunta antes de continuar, e `PlayerPicker.open` e `PlayerPicker.swap` (do `_PlayerPickerModal`) escolhem um jogador, o segundo de dentro de outra janela.
- Todo texto exibido a um visitante passa pelo localizador: `@L["Text in English"]`. O texto em inglês é a chave. As traduções ficam em `Resources/pt-BR*.json` e `Resources/es-ES*.json`: o arquivo principal e um arquivo por área, como `pt-BR.players.json`. Quando uma palavra em inglês precisa de duas traduções, use uma chave com um prefixo de contexto, como `Rarity.Common`, e informe o texto em inglês dela em `Resources/en-US.json`.
- Um formulário que faz POST precisa de `asp-antiforgery="true"`, e o controller dele precisa de `[AutoValidateAntiforgeryToken]`. Um checkbox vinculado a um booleano é seguido por um input hidden com o mesmo nome e o valor `false`.
- As páginas usam estas peças comuns; use-as em vez de escrever o HTML de novo:

  | Necessidade | Peça |
  |---|---|
  | Uma lista com páginas | `Page<T>` (`Page<T>.Of` corta uma lista já em memória, `ToPageAsync` uma consulta), `PaginationModel.Of` e a partial `_Pagination` |
  | Uma caixa de busca | `_SearchForm`, com o botão que limpa a busca, ou `_SearchBox` dentro de um formulário com outros filtros |
  | Uma regra que tira experiência e bane por degraus | `PenaltySettings`, `PenaltyLadder` e `IPenaltyService` no core; `_PenaltySteps` para os campos, `_PenaltyStatus` para a etiqueta e `Rules/_PenaltyCost` para a página Regras |
  | Uma janela | `_ModalClose` no cabeçalho e `_ModalFooter` para Cancelar e o botão que salva; `_DetailsButton` e `_DetailsModal` para os detalhes de uma linha |
  | Um endereço do site | Os helpers `*Urls`, montados com `QueryUrl`, que deixa de fora valores vazios e a página 1; `Request.SiteUrl(site)` para o endereço completo |
  | O nome de um jogador | `DisplayNames.Apply`, ou `DisplayNames.NameOrId` quando o jogador sem nome mostra o SteamID64 |
  | Links de vídeos e demos | `RecordingLinks` para as regras, `_RecordingLinkList` com `recording-links.js` para editá-los e `_RecordingLinkIcon` para um botão |
  | O vídeo de um clipe | `IClipViewService.VideoAsync`, a partial `_ClipPlayer` e, nos scripts da página, `_ClipPlayerScripts` |
  | Uma ação do jogador conectado | `RunSignedInAsync` de `HubControllerBase`, que mostra a mensagem da exceção do módulo |
- As páginas administrativas usam `[Authorize(Policy = AppConsts.AdministratorPolicy)]` e ficam em `/admin`.
- A página inicial e a página Comandos também abrem dentro do jogo (`!ranking`, `!comandos`, `!commands`), em um navegador de 2012. Veja em [docs/in-game-browser.pt.md](docs/in-game-browser.pt.md) o que ele suporta.

## API do servidor de jogo

- Os endpoints chamados pelos plugins do servidor de jogo ficam em `/api`.
- Toda chamada de um plugin leva o header `Authorization: <identifier>:<key>`. Coloque `[GameServerAuthorize]` na action e leia quem chamou com `HttpContext.GameServer()`.
- Identificadores que são valores SteamID64 trafegam como strings no JSON, porque não cabem em um number do JavaScript.
- Os plugins são atualizados nos servidores de jogo separadamente do site, então um endpoint que eles chamam mantém o caminho e o formato do JSON. Um teste cobre cada um.

## API pública

Uma API pública somente leitura fica em `/api/v1`, com o documento OpenAPI em `/api/v1/openapi.json` e a referência do Scalar em `/api/docs`. As páginas continuam renderizadas no servidor e nunca a chamam: páginas e API leem os mesmos dados pelas queries.

- Um controller por área em `Controllers/Api/V1/`, com o nome `<Área>V1Controller` e derivado de `V1ControllerBase`, que dá a rota `api/v1`, `[ApiController]`, a política de CORS, o limite de requisições, o cache de saída e a resposta 429. Coloque nele `[Tags(...)]` e o mesmo `[RequireModule(...)]` da página correspondente. As actions são só `GET` e anônimas, e nada em uma resposta pode depender de quem está conectado.
- Uma action chama uma query e devolve o `*Result` dela. Um contrato web separado só é escrito quando o formato precisa ser diferente. Listas são paginadas com `PageResult<T>` (`items`, `page`, `pageSize`, `total`, `totalPages`).
- Os parâmetros de query são classes em `Models/Api/V1/`, como `PeriodParameters` e `PageParameters`, ligadas com `[FromQuery(Name = AppConsts.PublicApiRootPrefix)]` e validadas com data annotations ou `IValidatableObject`, com mensagens claras em inglês. Um parâmetro inválido é um 400 `ValidationProblemDetails`; um item que não existe é um 404 `ProblemDetails` (`NotFoundProblem`), assim como um módulo desligado.
- Os jogadores são identificados pelo SteamID64 como string (`communityId`), as datas são em UTC, os enums trafegam pelo nome e os nulos são omitidos.
- Aplique as mesmas regras de privacidade das páginas: nada reservado aos administradores, nenhum segredo, nenhum rascunho.
- Todo controller, action, parâmetro, resultado, propriedade, enum e valor de enum da API pública, e as interfaces das queries, têm documentação `///` em inglês escrita para quem é de fora do projeto: o que é, a unidade, os valores possíveis e quando fica ausente. `[ProducesResponseType]` lista cada código de status com o tipo real. Um teste falha quando o documento tem uma operação, parâmetro, schema ou propriedade sem descrição, ou um caminho fora de `/api/v1`.

## Testes

- O comportamento do back-end é coberto por testes. Uma mudança sem teste para aquilo que ela altera não está concluída.
- Os testes do núcleo usam o `TestHub`, que fornece um banco de dados real e um relógio controlado pelo teste.
- Os testes web usam o `HubWebFactory`, que hospeda a aplicação inteira. `Client(user)` entra como aquele SteamID64, `ServerClient(credentials)` chama a API como um servidor de jogo e `PostFormAsync` envia um formulário com o token antiforgery.
- O `StatisticsBuilder` cria arquivos de estatísticas para qualquer mapa, data e placar a partir da amostra em `Samples/`.
- Os nomes dos testes dizem o que se espera em palavras simples, como `ASingleMapDoesNotCountForTheRanking`.

Por padrão, os testes usam SQLite em memória. Para rodá-los em outro banco de dados, defina duas variáveis de ambiente. `{database}` é substituído por um nome novo a cada teste, e o banco de dados é apagado no final:

```bash
export HUB_TEST_DATABASE_PROVIDER=PostgreSql
export HUB_TEST_DATABASE_CONNECTION="Host=localhost;Database={database};Username=postgres;Password=YOUR-PASSWORD"
dotnet test
```

Os testes da categoria `Parity` comparam os rankings com uma cópia de dados reais e são ignorados, a menos que `HUB_PARITY_DUMP` aponte para essa cópia.

Os [testes no navegador](tools/e2e/README.pt.md) verificam as principais páginas num Chrome ou Edge headless, num site descartável com dados gerados. Rode-os depois de mudar uma view, um estilo ou um script.
