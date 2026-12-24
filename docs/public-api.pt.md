# API pública

🌐 [English](public-api.md) | **Português** | [Español](public-api.es.md)

Todo site do L4D2 PlayStats Hub tem uma API pública com os mesmos dados que as páginas dele mostram: o ranking, os jogadores, as partidas, os campeonatos, os servidores de jogo ao vivo, os banimentos e mais. Use-a para criar um bot de Discord, um widget para outro site, um overlay para uma transmissão ou as suas próprias estatísticas.

A API é somente leitura, pública e não precisa de chave. Ela só responde a requisições `GET` e devolve JSON.

## Conteúdo

- [Onde fica](#onde-fica)
- [Convenções](#convenções)
- [Erros](#erros)
- [Limites e cache](#limites-e-cache)
- [Privacidade](#privacidade)
- [Endpoints](#endpoints)
- [Exemplos](#exemplos)
- [A API dos servidores de jogo](#a-api-dos-servidores-de-jogo)

## Onde fica

| O quê | Endereço |
|---|---|
| Endereço base | `https://<site>/api/v1` |
| Referência interativa | `https://<site>/api/docs` |
| Documento OpenAPI | `https://<site>/api/v1/openapi.json` |

`<site>` é o endereço do site, como `l4d2.com.br`. A referência interativa descreve cada endpoint, parâmetro e propriedade, e permite testar cada um no navegador. O documento OpenAPI é a mesma descrição em JSON, pronta para gerar um cliente em qualquer linguagem. A referência e o documento estão em inglês.

## Convenções

- **JSON** com nomes de propriedades em camelCase.
- **Jogadores** são identificados pelo SteamID64 (`communityId`), sempre enviado como texto porque não cabe em um número de JavaScript, como `"76561198000000001"`. `steamId` tem a forma `STEAM_1:X:Y`.
- **Servidores de jogo** são identificados pelo `publicId` e **campeonatos** pelo `slug`, ambos texto. Partidas, mapas, séries e pedidos de banimento têm identificadores numéricos.
- **Datas** estão em UTC, no formato ISO 8601 com um `Z` no final, como `2026-11-19T22:15:00Z`.
- **Enums** vêm pelo nome, como `Season` ou `Win`. A referência lista os valores de cada enum com o significado.
- **Nulos ficam de fora.** Uma propriedade sem valor não aparece na resposta, em vez de vir como `null`.
- **Taxas e progresso**, como `winRate`, são números de 0 a 1.
- **Endereços** de imagens e páginas, como `avatarUrl`, são relativos ao site.
- **Textos** de `/skins` e `/commands` vêm no idioma de `culture`: `en` (o padrão), `pt-BR` ou `es`.
- **Listas** vêm em páginas, sempre com o mesmo envelope:

```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 25,
  "total": 312,
  "totalPages": 13
}
```

`page` vai de 1 a 100000; uma página depois da última volta sem itens e com o `page` pedido. `pageSize` vai de 1 a 100 e é 25 quando omitido.

## Erros

Os erros seguem a [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) (Problem Details), com o tipo de conteúdo `application/problem+json`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "The player is not ranked in the period.",
  "traceId": "00-..."
}
```

| Status | Quando |
|---|---|
| `400` | Um parâmetro é inválido. `errors` diz o que está errado em cada um. |
| `404` | O item não existe, ou o recurso a que ele pertence está desligado neste site. |
| `429` | Requisições demais. Veja [Limites e cache](#limites-e-cache). |
| `500` | Algo falhou no site. O problema traz só o `traceId`, que o administrador pode procurar nos logs. |

Cada site escolhe os recursos que usa. Quando um módulo está desligado, como os campeonatos, os endpoints dele respondem `404` como se não existissem. A [tabela de endpoints](#endpoints) diz de qual módulo cada um precisa.

## Limites e cache

- **Limite de requisições.** Cada endereço de cliente pode fazer até 120 requisições por minuto. Endereços IPv6 contam pela rede `/64`, então um cliente não escapa do limite trocando o final do endereço. Acima disso a resposta é `429`, com um cabeçalho `Retry-After` que diz quantos segundos esperar. O administrador de um site pode mudar o número com a configuração `Hub__PublicApiRequestsPerMinute`. Um site atrás de um proxy reverso precisa listar o proxy em `Hub__TrustedProxies` ([Docker](install-docker.pt.md), [Linux](install-linux.pt.md)); senão toda requisição parece vir do proxy e todos os clientes dividem um único limite.
- **Cache.** As respostas ficam em cache por cerca de 60 segundos e são renovadas assim que um servidor de jogo envia estatísticas novas ou um administrador muda as configurações, os campeonatos, os banimentos, os pedidos de banimento (e seus votos) ou as skins. Perguntar com mais frequência do que isso não traz nada novo. Uma resposta de sucesso diz isso no cabeçalho `Cache-Control` (`public, max-age=60`); os erros vêm com `Cache-Control: no-store`.
- **Dados ao vivo.** Os endpoints dos servidores de jogo (`/servers`, `/servers/{publicId}` e `/servers/{publicId}/feed`) ficam em cache por cerca de 5 segundos. Como a página ao vivo do site, eles mostram o jogo com alguns segundos de atraso.
- **CORS** está aberto para qualquer origem, então uma página de outro site pode chamar a API direto do navegador.

## Privacidade

A API mostra só o que qualquer visitante do site vê sem entrar, e segue as mesmas escolhas que o site faz: os votantes do ranking da comunidade e dos pedidos de banimento, e as contas relacionadas de um jogador, só aparecem quando o site os mostra. Nada reservado aos administradores, nenhum segredo, nenhum campeonato ainda em preparação e nada que dependa de quem chama. As estrelas e as skins de cada jogador não fazem parte dela.

## Endpoints

Todos os endereços abaixo começam com `/api/v1`. Parâmetros entre chaves fazem parte do caminho; os outros vão na query string.

### Ranking e períodos

Módulo: [Ranking e estatísticas](modules.pt.md#ranking-e-estatísticas).

| Endpoint | O que devolve |
|---|---|
| `GET /periods` | A temporada em andamento, os períodos do seletor de período (temporadas, anos, todo o período) e todas as temporadas que já começaram. |
| `GET /ranking` | Uma página do ranking de um período, posição 1 primeiro, com experiência, patente e totais. Aceita `season`, `year` ou `period=all-time`; sem eles, a temporada atual. |

### Jogadores e comparação

Módulo: [Ranking e estatísticas](modules.pt.md#ranking-e-estatísticas).

| Endpoint | O que devolve |
|---|---|
| `GET /players` | Uma página dos jogadores ranqueados de um período, ordenados por qualquer estatística com `orderBy` e `asc`. |
| `GET /players/{communityId}` | Os detalhes de um jogador em um período: posição, patente, estatísticas, nomes anteriores, resultados por partida e por campanha, companheiros e adversários, partidas recentes. |
| `GET /players/{communityId}/compare/{otherCommunityId}` | Dois jogadores lado a lado, com as partidas que jogaram juntos e um contra o outro. |

### Patentes

Módulo: [Ranking e estatísticas](modules.pt.md#ranking-e-estatísticas).

| Endpoint | O que devolve |
|---|---|
| `GET /patents` | As 15 patentes com a experiência que cada uma exige, os pontos de cada evento de uma partida e a duração de uma temporada. |

### Partidas e estatísticas dos mapas

Módulo: [Ranking e estatísticas](modules.pt.md#ranking-e-estatísticas).

| Endpoint | O que devolve |
|---|---|
| `GET /matches` | Uma página das partidas, a mais recente primeiro. Filtros: `season`, `year`, `server` (o `publicId` dele) e `player` (um SteamID64). |
| `GET /matches/{id}` | Uma partida: servidor, campanha, placar, as duas equipes com os totais de cada jogador, e todos os mapas. |
| `GET /matches/{id}/maps/{fileId}` | As estatísticas completas de um mapa de uma partida, metade de rodada por metade de rodada, de cada sobrevivente e infectado. |

### Ranking da comunidade e votos

Módulo: [Ranking da comunidade](modules.pt.md#ranking-da-comunidade).

| Endpoint | O que devolve |
|---|---|
| `GET /community/ranking` | Uma página do ranking votado pelos jogadores, com cada nota e a margem dela. |
| `GET /community/votes` | Uma página dos últimos votos, o mais recente primeiro. Filtros: `player` e, quando o site mostra quem votou, `voter`. |

### Campeonatos

Módulo: [Campeonatos](modules.pt.md#campeonatos).

| Endpoint | O que devolve |
|---|---|
| `GET /championships` | Os campeonatos em andamento e uma página dos encerrados e cancelados. |
| `GET /championships/{slug}` | Um campeonato: configurações, regras, pódio, fases, campanhas e participantes. |
| `GET /championships/{slug}/teams` | As equipes com os jogadores, e os participantes sem equipe. |
| `GET /championships/{slug}/standings` | A classificação de cada fase de liga, grupo por grupo. |
| `GET /championships/{slug}/bracket` | As chaves de cada fase eliminatória, rodada por rodada. |
| `GET /championships/{slug}/games` | Todas as séries com data, prazo, resultado e jogos. |
| `GET /championships/{slug}/series/{seriesId}` | Uma série com as equipes, resultado, data, vetos e jogos. |
| `GET /championships/{slug}/statistics` | As vitórias e derrotas de cada equipe e os totais de cada jogador. |

### Servidores e dados ao vivo

Módulo: [Servidor ao vivo](modules.pt.md#servidor-ao-vivo). Em cache por cerca de 5 segundos.

| Endpoint | O que devolve |
|---|---|
| `GET /servers` | Os servidores de jogo com endereço, estado da conexão, mapa, placar e número de jogadores. |
| `GET /servers/{publicId}` | O que um servidor está jogando agora: rodada, placar, sobreviventes, infectados e espectadores. Quando a administração definiu um atraso para a transmissão das partidas do servidor, `broadcast.delayInSeconds` o traz, para o programa que as transmite; sem um atraso, não há `broadcast`. |
| `GET /servers/{publicId}/feed` | As mensagens de chat e as jogadas de um servidor, a mais antiga primeiro. Use `after` com o maior `sequence` recebido para pegar só as novas. |

### Banimentos e pedidos de banimento

| Endpoint | Módulo | O que devolve |
|---|---|---|
| `GET /bans` | [Banimentos](modules.pt.md#banimentos) | Uma página dos banimentos ativos dos servidores de jogo, o mais recente primeiro. Busque com `q`: um nome, um Steam ID ou parte do motivo. |
| `GET /ban-requests/{id}` | [Pedidos de banimento](modules.pt.md#pedidos-de-banimento) | Um pedido de banimento depois que a administração abriu uma votação ou o encerrou: o jogador, o motivo, a votação e a resposta. |

### Catálogo de skins

Módulo: [Loja de skins de armas](modules.pt.md#loja-de-skins-de-armas).

| Endpoint | O que devolve |
|---|---|
| `GET /skins` | As skins à venda com arma, raridade, preço em estrelas, imagens e autor, e a temporada atual. Aceita `culture`. |

### Campanhas

Sempre disponível.

| Endpoint | O que devolve |
|---|---|
| `GET /campaigns` | Todas as campanhas que o site conhece, oficiais ou personalizadas, com os mapas em ordem e a imagem. |

### Comandos

Sempre disponível.

| Endpoint | O que devolve |
|---|---|
| `GET /commands` | Os comandos de chat dos servidores de jogo, em seções, sem os dos recursos desligados. Os comandos de administrador trazem as `flags` do SourceMod que os permitem. Aceita `culture`. |

## Exemplos

Troque `stats.example.com` pelo endereço do site.

A primeira página do ranking da temporada atual, 10 jogadores por vez:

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

Os detalhes de um jogador no ano de 2026:

```bash
curl "https://stats.example.com/api/v1/players/76561198000000001?year=2026"
```

As 5 últimas partidas de um servidor de jogo:

```bash
curl "https://stats.example.com/api/v1/matches?server=competitive-1&pageSize=5"
```

O que esse servidor está jogando agora:

```bash
curl "https://stats.example.com/api/v1/servers/competitive-1"
```

O `publicId` de cada servidor, como `competitive-1`, vem em `GET /api/v1/servers`.

## A API dos servidores de jogo

O site tem outros endpoints em `/api/...`, sem `v1`, como `/api/statistics` e `/api/servers`. Eles foram feitos para os plugins SourceMod dos servidores de jogo e para as páginas do site, muitos precisam da chave de um servidor de jogo, e não fazem parte da API pública: as convenções, os limites e a referência acima não valem para eles. Eles são separados e não mudaram, então os plugins continuam funcionando como antes. O [guia do servidor de jogo](game-server.pt.md) descreve os que o dono de um servidor precisa.
