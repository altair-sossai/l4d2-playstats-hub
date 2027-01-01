# Administração

🌐 [English](administration.md) | **Português** | [Español](administration.es.md)

A área de administração é onde o site é configurado. Ela só é acessível para administradores: **Admin** no menu do topo, ou `/admin`. Todas as páginas da área têm o [menu da administração](#o-menu-da-administração) à esquerda.

Esta página cobre a visão geral, os servidores de jogo, os módulos, as configurações, os administradores e o backup. As outras páginas da administração são explicadas junto com o recurso delas:

| Item do menu | Explicado em |
|---|---|
| Patentes | [Patentes](patents.pt.md) |
| Modos de jogo, Campanhas | [Modos de jogo e campanhas](game-modes-and-campaigns.pt.md) |
| Compras, Preços, Catálogo, Configurações da loja | [Loja de skins de armas > Para administradores](skin-shop.pt.md#para-administradores) |
| Ranking da comunidade | [Ranking da comunidade > Para administradores](community-ranking.pt.md#para-administradores) |
| Chat do site, Comandos remotos, Conexões de jogadores, Nomes forçados | [Moderação](moderation.pt.md) |
| Configurações do Anti-Cheat | [Anti-Cheat > Para administradores](anti-cheat.pt.md#para-administradores) |
| Campeonatos | [Campeonatos > Para administradores](championships.pt.md#para-administradores) |
| Banimentos | [Banimentos > Para administradores](bans.pt.md#para-administradores) |
| Pedidos de banimento | [Pedidos de banimento > Para administradores](ban-requests.pt.md#para-administradores) |
| Punições | [Moderação > Punições](moderation.pt.md#punições) |
| Abandonos de partida | [Regras, abandonos de partida e ocorrências > Para administradores](rules.pt.md#para-administradores) |
| Ocorrências | [Regras, abandonos de partida e ocorrências > Fogo amigo e ocorrências](rules.pt.md#fogo-amigo-e-ocorrências) |
| Regras | [Regras, abandonos de partida e ocorrências > A página Regras](rules.pt.md#a-página-regras) |
| Clipes | [Clipes > Para administradores](clips.pt.md#para-administradores) |
| Canais de live | [Canais de live > Analisando os pedidos](streaming-channels.pt.md#analisando-os-pedidos) |

Um item cujo módulo está desligado não aparece no menu.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [O menu da administração](#o-menu-da-administração)
- [Visão geral](#visão-geral)
- [Servidores de jogo](#servidores-de-jogo)
- [Módulos](#módulos)
- [Configurações](#configurações)
- [Administradores](#administradores)
- [Backup](#backup)

## O menu da administração

Todas as páginas da administração têm o mesmo menu à esquerda, com a página em que você está destacada. A página de um servidor de jogo destaca **Servidores de jogo**. O menu agrupa as páginas:

| Grupo | Páginas |
|---|---|
| Site | Visão geral, Configurações, Módulos, Administradores, Backup, Regras |
| Servidores de jogo | Servidores de jogo, Comandos remotos, Conexões de jogadores |
| Moderação | Banimentos, Pedidos de banimento, Punições, Abandonos de partida, Ocorrências, Chat do site, Nomes forçados, Clipes, Canais de live |
| Ranking | Modos de jogo, Campanhas, Patentes, Ranking da comunidade |
| Campeonatos | Campeonatos |
| Loja de skins | Compras, Preços, Catálogo, Configurações da loja |
| Anti-Cheat | Configurações do Anti-Cheat |

Uma página cujo módulo está desligado não aparece no menu, e um grupo que fica sem páginas some. Em uma página comprida, o menu continua à vista enquanto você rola. O menu do topo do site continua como está, com **Admin** para voltar para cá de qualquer página.

No celular, o menu fica recolhido em uma barra acima da página, que mostra a página em que você está. Toque nela para abrir a lista completa:

![O menu da administração aberto no celular](../images/pt/admin-phone-menu.webp)

## Visão geral

![A visão geral da área de administração](../images/pt/admin-overview.webp)

- **Os contadores**: servidores de jogo, arquivos de estatísticas recebidos, partidas, partidas ranqueadas, jogadores e temporadas.
- **Um aviso** quando configurações de jogo vistas nos seus servidores não batem com nenhuma [regra de modo de jogo](game-modes-and-campaigns.pt.md#modos-de-jogo). As partidas delas não contam para o ranking até que uma regra as cubra. **Revisar os modos de jogo** abre a página.
- **Servidores de jogo**: cada servidor com o estado dele e o número de arquivos que enviou.
- **Manutenção > Reprocessar todas as partidas**: reconstrói todas as partidas a partir dos arquivos de estatísticas armazenados, com os modos de jogo e as campanhas atuais e a opção sobre mapas desconhecidos. Use depois de mudar essas regras, se as partidas antigas tiverem que segui-las. Ele pede confirmação e diz quantas partidas foram reconstruídas. Com muitos dados, demora um pouco.

## Servidores de jogo

![A lista de servidores de jogo](../images/pt/admin-servers.webp)

A aba **Servidores de jogo** lista os servidores, 20 por página, com o identificador, o estado e o número de arquivos de estatísticas. **Editar** numa linha abre a [página do servidor](#a-página-de-um-servidor), e **Excluir** o remove depois de uma confirmação; um servidor que já enviou arquivos de estatísticas só pode ser desativado. O botão **Adicionar**, acima da lista, à direita, abre a janela **Adicionar um servidor de jogo**, que pede:

| Campo | Para que serve |
|---|---|
| Nome do servidor | O nome mostrado no site. |
| Endereço em que os jogadores se conectam (opcional) | Mostrado na página do servidor ao vivo com um botão de copiar, e usado pelo botão `connect`. Por exemplo `play.example.com:27015` ou um IP e porta. |
| Endereço alternativo, como um nome DNS (opcional) | Mostrado ao lado do endereço, como uma segunda forma de conectar. Cada um dos dois endereços é um nome DNS ou um IP, com ou sem porta; qualquer outro texto é recusado. |
| Descrição (opcional) | Um texto simples e curto, de até 300 caracteres, mostrado abaixo do nome na página do servidor ao vivo para ajudar os jogadores a escolher, como "para quem quer jogar sério" e "para quem quer jogar tranquilo". Não muda como o servidor conta para o ranking. |

![Adicionando um servidor de jogo](../images/pt/admin-servers-add.webp)

A aba **Página do servidor ao vivo** define para todos os servidores, com **Salvar** no fim: o atraso da página ao vivo (15 segundos), de quanto em quanto tempo uma página ao vivo aberta se atualiza (2600 ms), os segundos sem sinal até o servidor aparecer offline (90) e os minutos que um comando remoto espera o servidor (5).

![A aba Página do servidor ao vivo](../images/pt/admin-servers-live.webp)

Depois de **Salvar**, a página do novo servidor mostra o token uma única vez, com as instruções. Copie-o nessa hora: veja [Configuração inicial > Passo 4](first-run.pt.md#passo-4-o-servidor-de-jogo).

### A página de um servidor

![A página de um servidor de jogo](../images/pt/admin-server.webp)

| Aba | O que tem |
|---|---|
| Conexão | **Como conectar este servidor**: o download dos plugins, as duas linhas para o `cfg/playstats.cfg` (com `exec playstats.cfg` no `cfg/server.cfg`), as linhas `sm plugins load` para o `cfg/sharedplugins.cfg` e o que fazer em seguida. Depois da primeira vez, a parte da chave do token aparece como `SUA-CHAVE`, porque o site não a guarda. Abaixo dele, **Status**: o [status da conexão](first-run.pt.md#o-status-da-conexão) e a lista de verificação, atualizados a cada 3 segundos, e o último hostname, mapa, configuração e versão do SourceMod que o servidor informou. |
| Detalhes | O nome, os dois endereços, a descrição, **Ativado** e o identificador, com **Salvar** abaixo do painel. Um servidor desativado não aparece na página do servidor ao vivo, e o site recusa o que ele envia. |
| Transmissão | A conta de transmissão do servidor e o que o programa que transmite as partidas dele faz, com o próprio **Salvar**. Veja abaixo. |
| Chave de transmissão | **Gerar uma chave de transmissão** cria o token do programa que transmite as partidas deste servidor e o mostra uma única vez, nesta aba. Veja abaixo. |
| Chave | **Gerar uma nova chave** cria um novo token e o mostra uma única vez, na aba Conexão. O servidor de jogo fica desconectado até que a configuração dele tenha o novo token. |
| Excluir | **Excluir** remove um servidor que nunca enviou um arquivo de estatísticas; um servidor com arquivos só pode ser desativado. |

O identificador é gerado a partir do nome quando o servidor é criado e nunca muda. Renomear um servidor não muda o token dele.

Na aba Transmissão, **Conta de transmissão (opcional)** recebe o SteamID ou o link do perfil da conta Steam que transmite as partidas deste servidor de dentro do jogo: uma conta espectadora usada só para isso, por exemplo com o projeto separado L4D2 Match Stream. Vazio significa que o servidor não tem conta de transmissão. Neste servidor, o site e os plugins tratam a conta como se ela não fosse um jogador: ela fica como espectadora, fica fora da fila, não aparece entre os espectadores da página do servidor ao vivo nem na resposta da [API pública](../public-api.pt.md) para o servidor, não conta entre os espectadores que esperam uma vaga e, durante um jogo de campeonato que reserva o servidor aos participantes, pode entrar, como a equipe do campeonato. O que acontece dentro do jogo (a fila e os espectadores que esperam) precisa do plugin `l4d2_broadcast_accounts` no servidor de jogo (veja [o guia dos plugins](../../plugins/README.pt.md#os-plugins)).

O resto da aba é para o programa que transmite as partidas deste servidor, como o L4D2 Match Stream. O site guarda esses valores e o programa os lê a cada minuto, então nenhum deles é configurado na máquina que transmite:

| Campo | Vazio usa | O que faz |
|---|---|---|
| Transmitir as partidas deste servidor | Desligado | Enquanto está ligado, o programa entra no servidor e vai ao ar quando uma partida começa. Desligar durante uma transmissão a encerra, como quando a partida termina. |
| Título da transmissão (opcional) | `{campaign} {score} \| {server}` | O título no YouTube: `{campaign}` vira o nome da campanha, `{score}` o placar, `{server}` o nome do servidor e `{date}` o dia e a hora em que a transmissão começou. Até 100 caracteres. |
| Quem pode assistir à transmissão | Pública | **Pública** mostra a transmissão no canal, **Não listada** a deixa para quem tem o link, e **Privada** para o dono do canal; o vídeo de uma transmissão privada não aparece na [página do servidor](live-server.pt.md). |
| Mínimo de jogadores | 4 | Quantos jogadores, sobreviventes e infectados juntos, o servidor precisa ter para uma transmissão começar. De 1 a 30. |
| Começa após (s) | 30 | Por quanto tempo o servidor precisa estar com esses jogadores antes de o programa entrar nele. De 0 a 600. |
| Termina após (s) | 300 | Por quanto tempo o servidor precisa ficar sem esses jogadores antes de a transmissão terminar, para que uma pausa ou uma troca de mapa não a encerre. De 30 a 3600. |
| Atraso (s) | 60 | Quanto tempo atrás do jogo a transmissão o mostra, para que ninguém que assiste consiga dizer a um time onde está o outro. De 60 a 900. Não é o atraso da página ao vivo, que a aba **Página do servidor ao vivo** dos servidores de jogo define para todos os servidores. |
| Qualidade do vídeo | 1080p | O tamanho do vídeo da transmissão: **720p** (1280x720) ou **1080p** (1920x1080). |
| Quadros por segundo | 60 | Quantos quadros o vídeo da transmissão tem por segundo: **30** ou **60**. |
| Taxa de bits (kbps) | Automática | Quantos dados o vídeo da transmissão usa por segundo. De 2000 a 20000. Vazio usa a taxa de bits da qualidade e dos quadros por segundo escolhidos: 4000 para 720p a 30, 6000 para 720p a 60, 8000 para 1080p a 30 e 12000 para 1080p a 60. Medido na máquina do projeto, o 1080p só fica melhor que o 720p a partir de uns 9000 kbps; abaixo disso, escolha 720p. |
| Máx. por partida | 3 | Quantas transmissões uma partida pode ter: a primeira e as abertas depois que o YouTube encerrou uma no meio da partida. Depois da última, o resto da partida não é transmitido. De 1 a 10. |

**Salvar** salva a conta e esses valores juntos: um texto que não é uma conta Steam, ou um valor fora da faixa, é recusado e nada é salvo. Nenhum desses valores está na [API pública](../public-api.pt.md).

O programa entra no site com a **chave de transmissão** do servidor, gerada na aba Chave de transmissão. O token é mostrado uma única vez e vai nas configurações do programa (`Stream__Hub__Key` no L4D2 Match Stream). Não é a chave do servidor de jogo: ela só lê os valores acima (`GET /api/broadcast/settings`) pede ao site o acesso ao canal do YouTube (`POST /api/broadcast/youtube-token`, veja [Transmissões](#transmissões)) e avisa ao site qual vídeo está no ar (`PUT /api/broadcast/on-air` a cada poucos segundos enquanto o YouTube exibe a transmissão, `DELETE` quando ela termina), e a chave do servidor de jogo não faz nenhuma dessas coisas. O site guarda o vídeo em memória e o mostra na [página ao vivo](live-server.pt.md#a-página-ao-vivo) do servidor; um vídeo sobre o qual o programa parou de avisar sai da página depois de 90 segundos. Uma nova chave de transmissão para o programa até que as configurações dele tenham o novo token. **Remover a chave de transmissão**, na mesma aba, deixa o servidor sem chave de transmissão: o programa é recusado até que uma nova chave seja gerada. A aba também mostra quando o programa fez a última requisição com a chave; o site guarda esse horário em memória, então ele começa vazio cada vez que o site reinicia.

## Módulos

![Os módulos](../images/pt/admin-modules.webp)

O núcleo está sempre ligado: cadastro de servidores de jogo, envio de estatísticas, login com o Steam e a área de administração. Todo o resto é um módulo. Um módulo desligado some do menu, e as páginas e a API dele respondem como não encontradas. Desligar um módulo não apaga nada; os dados dele voltam quando ele é ligado de novo. O [guia dos módulos](../modules.pt.md) mostra o que cada módulo faz, com capturas de tela.

| Módulo | O que contém | Requer | Padrão | Quando está desligado |
|---|---|---|---|---|
| Ranking e estatísticas | Ranking, partidas, jogadores, patentes e punições. | | Ligado | A primeira página mostra um texto curto de boas-vindas. As partidas continuam sendo montadas a partir dos arquivos, sem aparecer. Os links de jogador continuam abrindo a [página básica do jogador](players.pt.md#um-jogador-sem-estatísticas), com o perfil Steam, mas sem estatísticas. |
| Servidor ao vivo | A partida em andamento em cada servidor. | | Ligado | Sem o item **Servidor** no menu. Os dados ao vivo dos plugins são recusados. As contas relacionadas e as conexões de jogadores não aparecem, seja qual for a escolha em [Privacidade](#privacidade). |
| Chat do site | Escrever no chat do jogo pela página ao vivo, os limites e os banimentos do chat. | Servidor ao vivo | Desligado | Sem caixa de chat na página ao vivo e sem a página **Chat do site**. |
| Comandos remotos | Comandos enviados pelos administradores do site para um servidor de jogo. | Servidor ao vivo | Desligado | Sem a página **Comandos remotos** e sem terminal na página ao vivo. |
| Loja de skins de armas | Estrelas, compras, presentes e skins equipadas. | Ranking | Desligado | Sem o item **Skins** no menu, sem estrelas na barra do menu, sem a aba Skins na página do jogador. O servidor de jogo não recebe skins. |
| Ranking da comunidade | Votação em duplas e o ranking dela. | | Desligado | Sem o item **Comunidade** no menu. |
| Canais de live | Os [canais](streaming-channels.pt.md) onde os jogadores fazem live, aprovados pela administração e mostrados enquanto eles jogam. | | Desligado | Sem a página **Meus canais** e sem a página **Canais de live** na administração. Os canais não aparecem nas páginas dos jogadores nem na página ao vivo. |
| Fila compartilhada | Uma só fila de jogadores para todos os servidores de jogo, guardada pelo site para o plugin `l4d2_shared_queue`. | | Desligado | O site não responde ao plugin, e cada servidor de jogo mantém uma fila própria. |
| Clipes | [Clipes](clips.pt.md) das transmissões ao vivo, feitos pelos jogadores com `!clip`. | Servidor ao vivo | Desligado | Sem os itens **Clipes** e **Meus clipes** nos menus, sem a aba Clipes na página do jogador, e o comando responde que os clipes não estão disponíveis. |
| Abandonos de partida | Tira experiência e bane [quem deixa uma partida](rules.pt.md) e não volta. | Ranking, Bans | Desligado | Os servidores de jogo deixam de observar quem sai. As punições já dadas continuam. |
| Ocorrências | Contém e registra quem fere o próprio time, e registra quem morre sozinho. [Veja como](rules.pt.md#fogo-amigo-e-ocorrências). | Ranking, Bans | Desligado | Ninguém é contido e nada é registrado a partir da próxima rodada. O que foi registrado, os clipes e as punições continuam. |
| Regras | A página [Regras](rules.pt.md), com link no menu. | | Desligado | Sem o item **Regras** no menu. O texto continua guardado. |
| Anti-Cheat | A página com o download e as instruções do Anti-Cheat, e quem precisa usar o Anti-Cheat nos servidores de jogo. | | Desligado | Sem o item **Anti-Cheat** no menu e sem a página **Configurações do Anti-Cheat**. O plugin de anti-cheat não recebe modo nem listas do site. |
| Campeonatos | Campeonatos com participantes, equipes, draft, fases, chaves, datas e resultados. | | Desligado | Sem o item **Campeonatos** no menu e sem a página **Campeonatos** na administração. Os servidores de jogo não seguem regras de campeonato, e o `l4d2_championship_access` não expulsa ninguém. |
| Banimentos | Os jogadores banidos dos servidores, os banimentos dados no jogo e os alertas de contas relacionadas. | | Desligado | Sem o item **Banimentos** no menu **Mais**, sem o aviso nas páginas dos jogadores, sem importação e sem alertas. A página **Banimentos** da administração continua para o que os outros módulos impedem. Os servidores deixam todos entrarem. |
| Pedidos de banimento | Os jogadores [pedem um banimento](ban-requests.pt.md), e a comunidade vota. | Banimentos | Desligado | Sem a página **Pedidos de banimento** e sem o botão nas páginas dos jogadores. O tempo das votações para. |
| Administradores dos servidores | Os administradores dos servidores de jogo, com as flags do SourceMod e a imunidade. | | Desligado | O site não passa a lista para os servidores, que ficam com a última lista que leram. |

Um módulo cujo requisito está desligado se comporta como desligado, mesmo com a própria caixa marcada.

Para parar uma ação e manter o módulo visível, use uma [pausa](pauses.pt.md). **Modo somente leitura**, abaixo dos módulos, pausa todas as ações dos jogadores.

## Configurações

![A página de configurações](../images/pt/admin-settings.webp)

### Site

| Configuração | O que faz |
|---|---|
| Nome do site | Mostrado no menu quando não há logo e no título de todas as páginas. |
| Endereço público do site | O endereço escrito nas instruções para os servidores de jogo (`playstats_url`). Deixe vazio para usar o endereço que você está usando agora. Preencha quando você abre a administração por um endereço diferente do que os servidores de jogo usam, por exemplo `https://stats.example.com`. |
| Idioma padrão | O idioma dos visitantes que não escolheram um. |
| Fuso horário | O relógio do site: as datas nas páginas, o dia para os limites de votos e o início e o fim de cada temporada. Use um nome como `America/Sao_Paulo` ou `Europe/Lisbon`. |
| Chave da Steam Web API (opcional) | Avatares e nomes carregam sem ela; com uma chave, carregam mais rápido. A chave também permite ao site ler os [dados da Steam](players.pt.md#dados-da-steam) dos jogadores: horas no Left 4 Dead 2, nível na Steam, data de criação da conta e bans, e o nome Steam usado no [nome do jogador](players.pt.md#o-nome-do-jogador). |

### Aparência

| Configuração | O que faz |
|---|---|
| Logo do site | PNG, JPG, WEBP ou GIF de até 1 MB, mostrado no menu no lugar do nome do site. **Remover a logo e mostrar o nome do site** volta para o nome. |
| Links do rodapé | Uma lista com descrição e endereço para cada link. **Adicionar um link** cria uma linha, as setas mudam a ordem e a lixeira remove. O endereço precisa começar com http:// ou https://. Sem links, o rodapé mostra só o link do projeto. |
| Palavras-chave para buscadores (opcional) | Separadas por vírgulas. Elas vão na tag de palavras-chave de todas as páginas. |
| ID do Google Analytics (opcional) | Com um ID como `G-XXXXXXXXXX`, todas as páginas carregam o script do Google Analytics. Vazio não carrega nada. |

![A aba Aparência, com os links do rodapé](../images/pt/admin-settings-appearance.webp)

### Temporadas

| Configuração | O que faz |
|---|---|
| Duração da temporada, em meses | De 1 a 24. Uma alteração vale a partir da próxima temporada; as temporadas que já existem mantêm as datas delas. Veja [Temporadas e histórico](seasons-and-history.pt.md). |

### Pontos do ranking

| Configuração | Padrão | O que faz |
|---|---|---|
| Vitória | 85 | Experiência por uma partida vencida. |
| Derrota | −80 | Experiência por uma partida perdida. |
| Rage quit | −150 | Experiência por sair de uma partida antes do fim. Substitui todo o resto daquela partida. |
| MVP de SI | 8 | Experiência por cada prêmio de MVP de SI. |
| MVP de CI | 6 | Experiência por cada prêmio de MVP de CI. |
| Tank wipe | 50 | Experiência por cada [tank wipe](ranking.pt.md#tank-wipes). 0 não dá nenhuma. |
| Mínimo de partidas | 0 | Jogos (vitórias mais derrotas) de que um jogador precisa para aparecer na lista. |
| Jogadores na lista | 100 | Quantos jogadores, no máximo, o ranking da página inicial e das temporadas anteriores lista, até 500. |
| Visíveis no início | 50 | Quantos deles aparecem antes de **Mostrar mais**. |
| Jogos para médias | 20 | Jogos que o jogador precisa ter na temporada para aparecer nos destaques medidos por jogo do [resultado de uma temporada](seasons-and-history.pt.md#o-resultado-de-uma-temporada), de 1 a 500. 1 inclui todos. |
| Partidas por página | 50 | De 10 a 200. |
| Partidas do jogador | 50 | De 10 a 200. |
| Punição padrão | 150 | O valor que já vem preenchido ao punir um jogador em [Moderação > Punições](moderation.pt.md#punições). |
| Horas entre partidas | 6 | Arquivos de um servidor de jogo mais distantes que isso pertencem a partidas diferentes. Vale para as novas partidas, ou para todas depois de **Reprocessar todas as partidas**. |
| Manter partidas jogadas em mapas que não estão na lista de campanhas | Ligado | Veja [Partidas > Como os arquivos viram partidas](matches.pt.md#como-os-arquivos-viram-partidas). |

![A aba Pontos do ranking](../images/pt/admin-settings-ranking.webp)

Os pontos valem para todas as temporadas na hora, inclusive as passadas, porque os rankings são calculados a partir das partidas. A opção sobre mapas desconhecidos vale para as novas partidas, ou para todas depois de **Reprocessar todas as partidas**.

O [Ranking](ranking.pt.md#como-a-experiência-é-calculada) explica como esses valores são usados.

### Privacidade

| Configuração | Padrão | O que faz |
|---|---|---|
| Quem pode ver as contas relacionadas | Todos | **Todos** mostra o painel [Contas relacionadas](players.pt.md#contas-relacionadas) para todo visitante, como o site antigo fazia. **Somente administradores** esconde o painel dos visitantes e dos jogadores que não são administradores, na página do jogador e na página de um jogador que não está no ranking. |
| Meses de conexões | 3 | Conexões que não aparecem há mais tempo que isso, com os endereços IP, são apagadas todo dia. De 1 a 60. |

Esta configuração vale só para o site. O plugin `l4d2_gameinfo_sync` continua anunciando as contas relacionadas no chat do jogo enquanto `gameinfo_related_accounts_chat` estiver em `1`; coloque `0` em `cfg/playstats.cfg` para tirá-las do chat também. Os administradores sempre veem as conexões em [Moderação > Conexões de jogadores](moderation.pt.md#conexões-de-jogadores).

### Transmissões

As chaves do canal do YouTube para onde as partidas são transmitidas, para o programa que as transmite (veja [A página de um servidor](#a-página-de-um-servidor)). Elas vêm de um projeto do Google Cloud; o [guia do L4D2 Match Stream](https://github.com/altair-sossai/l4d2-match-stream/blob/main/README.pt.md#3-youtube) mostra como criá-las. Um canal serve a todos os servidores de jogo.

| Configuração | O que faz |
|---|---|
| Endereço do canal | O endereço do canal do YouTube, começando com `https://`. Com ele, `/youtube` e `/yt` no site levam o visitante ao canal, o canal passa a ter um endereço curto para divulgar, e a página ao vivo de um servidor no ar convida o visitante a se inscrever nele; vazio, esses dois endereços respondem que a página não foi encontrada e o convite não aparece. Remover as chaves o mantém. |
| Client ID | O client ID do cliente OAuth do projeto do Google Cloud. Um campo vazio mantém o salvo. |
| Client secret | O client secret desse cliente. Nunca é escrito de volta na página: um campo vazio mantém o salvo. |
| Refresh token | O refresh token do canal. Nunca é escrito de volta na página: um campo vazio mantém o salvo. |
| Remover as chaves do YouTube salvas | Apaga os três valores. |
| Mostrar um botão do YouTube nas partidas que foram transmitidas | Ligado por padrão. O botão abre o vídeo onde a partida começa, em [Últimos jogos](matches.pt.md#a-lista-de-partidas), na página da partida e na página de um jogador. Só aparece nas transmissões feitas depois que o site passou a guardar a posição do vídeo, e um vídeo apagado do YouTube deixa o botão sem vídeo. |
| Segundos antes | Quanto do vídeo vem antes do começo da partida quando o botão o abre. De 0 a 300, 5 por padrão. |
| Ajuste (s) | Desloca o começo de todas as partidas e de todos os [clipes](clips.pt.md) no vídeo, também os já feitos: um número positivo quando começam cedo demais, um negativo quando começam tarde demais. De -60 a 60, 0 por padrão. |

O client secret e o refresh token são salvos criptografados, com a [chave de segredos](backups-and-updates.pt.md#a-chave-de-segredos). Eles nunca saem do site: quando o programa precisa criar, renomear ou encerrar uma transmissão, ele pede ao site, o site pede ao Google um acesso que dura cerca de uma hora, e só esse acesso vai para o programa. O site guarda esse acesso em memória e entrega o mesmo até cinco minutos antes de ele expirar, então o Google é consultado cerca de uma vez por hora; um acesso só é entregue com as chaves com que foi pedido, então depois que as chaves mudam o site consulta o Google de novo. Cada acesso entregue é escrito no log do site com o servidor e o endereço que pediu, nunca com o próprio acesso. Os programas de um mesmo endereço podem fazer 60 requisições por minuto ao todo, seja qual for o servidor; acima disso o site responde `429` com os segundos de espera em `Retry-After`.

## Administradores

![Os administradores](../images/pt/admin-administrators.webp)

O acesso ao site e o acesso aos servidores de jogo são separados. Um **administrador do site** tem acesso a toda a administração. Um **administrador dos servidores de jogo** recebe flags do SourceMod em todos os servidores. Um jogador pode ser um, o outro ou os dois. A lista mostra todos os administradores, 20 por página, com um sinal em **Site** e as flags em **Servidores de jogo** (**Root** em vermelho quando a flag é `z`); o filtro acima da lista mostra todos, só o site ou só os servidores de jogo. **Detalhes**, em cada linha, mostra o Steam ID, os acessos, a imunidade, desde quando e a última mudança. O botão **Adicionar**, acima da lista, à direita, abre uma janela que pede a conta, como um SteamID64, um Steam ID como `STEAM_1:0:123` ou `[U:1:123]` ou um link de perfil, um nome opcional e o acesso: **Administrador do site**, **Administrador dos servidores de jogo** ou os dois. O botão de busca ao lado do campo abre a [busca de jogadores](#a-busca-de-jogadores); o jogador escolhido também preenche o nome quando ele está vazio. **Editar**, em cada linha, abre a mesma janela. **Remover** tira todo o acesso depois de uma confirmação. Você não pode remover a si mesmo nem tirar o seu próprio acesso ao site, e o último administrador do site não pode ser removido. O jogador recebe uma [notificação](notifications.pt.md) quando ganha ou perde os servidores de jogo.

![Adicionando um administrador](../images/pt/admin-administrators-add.webp)

Se você perder o acesso a todas as contas de administrador, adicione uma pela máquina que roda o site:

- Linux: `playstats-hub add-admin <SteamID64>`
- Docker: `docker compose exec -u app hub dotnet L4D2PlayStats.Hub.Web.dll admin add <SteamID64>`

O SteamID64 é o número longo no endereço de um perfil do Steam, como `76561198000000000`.

### Administradores dos servidores de jogo

Os servidores de jogo leem os administradores do site pelo plugin `l4d2_admins`, em vez do `addons/sourcemod/configs/admins_simple.ini`. O [módulo](#módulos) **Administradores dos servidores** precisa estar ligado.

Em **Administrador dos servidores de jogo**, marque as flags do SourceMod do jogador. Cada flag mostra o que permite e os comandos do site que precisam dela, e a janela **Detalhes** de um administrador lista todos os comandos que ele pode usar. As mais usadas são:

| Flag | Nome | O que permite nos servidores do L4D2 Competitive Rework |
|---|---|---|
| `b` | Admin genérico | O menu de admin (`!admin`), `sm_who` e o que os plugins dão a qualquer admin; a página ao vivo mostra o jogador como admin |
| `c` | Expulsar | Expulsar jogadores, movê-los entre as equipes (`!swap`, `!swapto`, `!swapteams`) e `!slots` |
| `d` | Banir | Banir, forçar um início ou uma pausa, posicionar o Tank e a Witch e registrar casters |
| `f` | Matar | Matar jogadores, escolher o Tank (`!givetank`, `!tankshuffle`) e o `!fix` sem votação |
| `g` | Trocar mapa | Trocar o mapa (`!map`), os comandos do mix, as próximas campanhas e a lista de campanhas (`!listcampaigns`, `!refreshcampaigns`) |
| `i` | Configs | Executar arquivos de config, forçar ou descarregar um modo de partida (`!forcematch`, `!resetmatch`) e ligar ou desligar as skins de armas (`!skin`) |
| `j` | Chat | Mensagens de admin, mute de voz e bloqueio de chat |
| `k` | Votações | Iniciar votações |
| `z` | Root | Tudo, incluindo as flags que os plugins pedirem; `!aac` e `!crash` precisam dela |

As outras flags são `a` (vaga reservada), `e` (tirar banimento), `h` (variáveis do servidor), `l` (senha), `m` (RCON), `n` (cheats) e `o` a `t` (flags personalizadas, livres para os plugins que pedirem). **Root** marca só `z`, que já dá tudo; **Admin completo** marca todas as flags padrão de `a` a `n`; **Limpar** desmarca todas. A **Imunidade**, de 0 a 100, impede um admin de expulsar, banir ou matar um admin com imunidade maior; valores iguais seguem o `sm_immunity_mode` do servidor. Os grupos do SourceMod não são usados: cada administrador tem as suas próprias flags.

Uma mudança chega aos servidores na hora pelo módulo do [servidor ao vivo](live-server.pt.md), e o plugin também lê a lista quando um mapa começa e a cada cinco minutos. Cada servidor guarda uma cópia da lista em `addons/sourcemod/data`, usada quando o site não responde.

**Importar** lê o texto de um `admins_simple.ini`: cada linha com um Steam ID, como `"STEAM_0:1:12345678" "99:z"`, vira um administrador dos servidores de jogo com essas flags e essa imunidade, com o nome do comentário logo acima da linha; um comentário feito só de barras, ou que é uma linha de admin desligada com `//`, não dá nome. Linhas com grupo (`@nome`), endereço IP, nome ou senha, ou que não podem ser lidas, ficam de fora: a mensagem depois da importação conta essas linhas e lista as 20 primeiras. O acesso ao site não muda, e um jogador que já está na lista mantém o nome. Depois de importar, deixe no arquivo só as contas que você quer como emergência, porque o servidor soma as flags do arquivo às do site.

### A busca de jogadores

Todo campo da administração que recebe um jogador tem ao lado um botão que abre a mesma janela de busca: administradores, votantes do ranking da comunidade, conexões de jogadores, banimentos do chat, as listas do Anti-Cheat e os presentes de skins. Ela lista os jogadores que jogaram uma partida ou entraram num servidor de jogo, dos mais recentes para os mais antigos, com foto, nome, Steam ID, quando foram vistos por último e a posição no ranking atual. Digite parte de um nome ou um Steam ID em qualquer formato para filtrar, e **Carregar mais** mostra os próximos jogadores. Clicar num jogador preenche o campo. Um Steam ID que nunca jogou aqui também pode ser escolhido.

## Backup

![A página de backup](../images/pt/admin-backup.webp)

O site envia um zip dos dados dele para um contêiner do Azure Storage a cada poucas horas. [Backups e atualizações > Backup automático no Azure Storage](backups-and-updates.pt.md#backup-automático-no-azure-storage) explica o que o zip contém, como criar o contêiner e como restaurar um zip.

| Campo | O que faz |
|---|---|
| Fazer backup automaticamente | Liga o agendamento. **Fazer backup agora** funciona com ele desligado também. |
| Destino | **Endereço do contêiner com um token SAS**, o recomendado, ou **String de conexão da conta de armazenamento e um contêiner**. |
| Endereço do contêiner com um token SAS | `https://<conta>.blob.core.windows.net/<contêiner>?sv=...&sig=...`: um SAS desse contêiner com as permissões Read, Add, Create, Write, Delete e List. |
| String de conexão | A string de conexão da conta de armazenamento, em **Chaves de acesso** no portal do Azure. |
| Contêiner | Só com uma string de conexão. O contêiner é criado quando não existe. |
| A cada, em horas | De 1 a 168. 8 por padrão. |
| Backups a manter | De 1 a 1000. 30 por padrão. Depois de cada backup, os arquivos mais antigos além desse número são apagados. |
| Prefixo do arquivo | O começo do nome dos arquivos, `hub-backup` por padrão. Só os arquivos com esse prefixo são contados e apagados. |

![A aba Azure Storage](../images/pt/admin-backup-storage.webp)

O endereço e a string de conexão são segredos. Depois de salvos, a página só os mostra mascarados, como `https://<conta>.blob.core.windows.net/<contêiner>?••••••••`; deixe o campo vazio para manter o que está salvo, ou digite um novo para trocar. Eles também nunca vão para o log.

- **Status** mostra se o agendamento está ligado, o último backup que deu certo, quando roda o próximo e o resultado da última verificação.
- **Fazer backup agora** faz um backup na hora. **Testar conexão** envia um arquivo pequeno de teste, confere se o contêiner o lista e o apaga, sem fazer backup. **Verificar agora** baixa o zip mais recente do contêiner e confere se ele restaura: o zip e o manifesto, a verificação de integridade do SQLite no `hub.db` e o número de partidas, arquivos de estatísticas, jogadores e configurações. A mesma conferência roda depois de cada backup. Ela precisa do SQLite; com outros bancos o botão fica desativado.
- **Backups recentes** lista as últimas 20 execuções, agendadas ou manuais, com o arquivo, o tamanho, quanto tempo levou e, para um backup que falhou, o erro. Um backup que falhou é tentado de novo 30 minutos depois. A coluna **Verificado** mostra a conferência de cada zip: **Verificado** (passe o mouse no ícone de ajuda para ver as contagens), **Verificação falhou** com o motivo, ou **Não disponível** sem SQLite. [Conferindo que cada backup restaura](backups-and-updates.pt.md#conferindo-que-cada-backup-restaura) explica.
- Num site que não usa SQLite, a página avisa que o banco não está no zip.
- A página mostra onde está a [chave de segredos](backups-and-updates.pt.md#a-chave-de-segredos), a chave que criptografa esses segredos, a chave da API da Steam e as chaves do canal do YouTube no banco de dados, e avisa que ela não está no zip: guarde uma cópia dela à parte. Quando a chave não pode ser carregada, a página avisa em vermelho, e o log diz o motivo.
