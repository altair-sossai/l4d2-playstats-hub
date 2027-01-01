# Banimentos

🌐 [English](bans.md) | **Português** | [Español](bans.es.md)

Os banimentos do site são uma lista só: cada um diz o que o jogador não pode mais fazer, como entrar nos servidores ou escrever no chat do site. O módulo Banimentos guarda os jogadores banidos dos servidores. Os banimentos dados no jogo com os comandos de sempre do SourceMod chegam sozinhos, os administradores também podem banir pelo site, e os servidores consultam o site sobre cada jogador que se conecta. Todos podem ver quem está banido, por quê e quando o banimento termina.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Ligando o módulo](#ligando-o-módulo)
- [Para jogadores](#para-jogadores)
- [O que um banimento impede](#o-que-um-banimento-impede)
- [Para administradores](#para-administradores)
- [Banimentos dados no jogo](#banimentos-dados-no-jogo)
- [Como os servidores aplicam os banimentos](#como-os-servidores-aplicam-os-banimentos)
- [Contas relacionadas e alertas](#contas-relacionadas-e-alertas)
- [Importando o banned_user.cfg](#importando-o-banned_usercfg)

## Ligando o módulo

O módulo vem desligado em um site novo. Ligue **Banimentos** em **Administração → Módulos** e instale o plugin `l4d2_bans` em cada servidor (veja [Conectando um servidor](../game-server.pt.md)). Sem o plugin a lista existe no site, mas os servidores não enviam os banimentos nem verificam os jogadores. Com o módulo desligado, **Administração → Banimentos** continua para o que os outros módulos impedem, e a lista pública, a importação, os alertas e os servidores ficam desligados.

## Para jogadores

![A lista pública de banimentos](../images/pt/bans.webp)

**Mais → Banimentos** abre `/bans`, a lista dos jogadores banidos agora, dos mais recentes para os mais antigos. Cada banimento mostra o jogador, de onde ele veio (fogo amigo, abandono de partida, pedido de banimento, votação, administração e assim por diante), o motivo, quando e onde foi dado, e quando termina e quanto falta (ou **Permanente**). A busca encontra um banimento por nome, Steam ID ou motivo. Com [Pedidos de banimento](ban-requests.pt.md) ligado, a mesma página tem o botão **Pedir banimento** no topo e as abas **Em votação**, **Pedidos encerrados** e **Meus pedidos**. Banimentos encerrados não aparecem nessa lista. Um jogador conectado ao site que está banido vê os próprios banimentos no topo.

![A lista pública de banimentos no celular](../images/pt/phone-bans.webp)

### A página de um banimento

![A página de um banimento](../images/pt/ban.webp)

**Ver o clipe e os detalhes**, ou **Ver os detalhes** quando não há vídeo, abre a página do banimento (`/bans/{id}`), que conta o que aconteceu. O site a escreve sozinho com o que já sabe:

- **Vídeo**: o momento na transmissão da partida, com o módulo [Clipes](clips.pt.md) ligado. **Live em 2:54**, na lista, abre o mesmo momento no YouTube. Ninguém precisa fazer um clipe: um abandono ou uma ocorrência é achado na transmissão pelo horário, e um pedido de banimento mostra o próprio clipe, mesmo quando só o autor podia assistir.
- **Por que este banimento foi dado**: em um [abandono de partida](rules.pt.md), como o jogador saiu; no fogo amigo, o dano e quem foi atingido; em uma morte de propósito, o que o jogo registrou; em um [pedido de banimento](ban-requests.pt.md) que foi publicado, o que ele diz e o link para os votos. Um banimento dado à mão tem só o motivo escrito.
- **Detalhes**: o dia, o servidor, o mapa, o momento da rodada, qual vez é esta, a experiência perdida, o fim e quem baniu.

Quando a partida não estava sendo transmitida, a página diz isso e não há vídeo. O chat de uma ocorrência fica só com os administradores, assim como um pedido que não foi publicado.

Qualquer pessoa abre a página de um banimento dos servidores enquanto ele vale. Depois que termina, e nos banimentos que impedem outras coisas, só o jogador banido e os administradores abrem.

A página de um jogador banido começa com um aviso vermelho: "*Nome* está banido dos servidores até *data*", ou "permanentemente", com o motivo e um link para a página do banimento.

![O aviso na página de um jogador banido](../images/pt/player-ban.webp)

Um jogador banido que tenta entrar em um servidor é expulso com uma mensagem no idioma do jogo: até quando, o motivo e o endereço da página do banimento. Não há como contestar um banimento pelo site.

Um jogador conectado ao site é avisado no sino quando é banido e quando o banimento é retirado (veja [Notificações](notifications.pt.md)).

Os endereços IP, as contas relacionadas e os alertas nunca aparecem para o público: só os administradores os veem.

## O que um banimento impede

Um banimento diz o que o jogador não pode mais fazer. Escolha um ou mais:

| Opção | O que impede | Aparece quando |
|---|---|---|
| Entrar nos servidores de jogo | Jogar nos servidores. Só este é público. | Banimentos está ligado |
| Escrever no chat do site | Escrever no chat do jogo pela página ao vivo. Não silencia o jogador dentro do jogo. | Chat do site está ligado |
| Votar no ranking da comunidade | Votar em quem joga melhor. Você também pode excluir os votos já dados. | Ranking da comunidade está ligado |
| Pedir o banimento de um jogador | Abrir [pedidos de banimento](ban-requests.pt.md). Você também pode recusar os pendentes. | Pedidos de banimento está ligado |
| Votar em banimentos | Votar nos pedidos de banimento. | Pedidos de banimento está ligado |
| Pedir um nome novo | Pedir outro nome. | Sempre |
| Comprar skins | Comprar skins. O jogador mantém e equipa as que tem. | Loja de skins está ligada |
| Pedir para participar dos campeonatos | Pedir uma vaga. A administração ainda pode adicionar o jogador. | Campeonatos está ligado |
| Mostrar canais de live | Mostrar [canais de live](streaming-channels.pt.md) e pedir novos. Ocultar e remover continuam funcionando. Os canais do jogador somem do site enquanto o banimento durar, e voltam quando ele termina. | Canais de live está ligado |

Um jogador tem um banimento ativo para cada uma delas, então uma semana sem chat e um banimento permanente dos servidores são dois banimentos, cada um com seu motivo e seu fim. Todo banimento guarda o histórico. O jogador lê o motivo e o fim na página do que está impedido, e todos os próprios banimentos no topo da página de banimentos.

## Para administradores

![Os banimentos na área de administração](../images/pt/admin-bans.webp)

**Administração → Banimentos** (`/admin/bans`) tem estas abas:

| Aba | O que mostra |
|---|---|
| Ativos | Os banimentos em vigor, com o jogador, o que impede, o motivo e o fim. **Detalhes** abre uma janela com tudo sobre o banimento: o dia, quem baniu (um administrador, **Servidor** para um banimento dado pelo console ou por um plugin, **Votação**, **Regra automática** para um [abandono de partida](rules.pt.md) ou por fogo amigo, ou **Importado**, com o comando e o servidor embaixo) e as **Tentativas** do jogador de entrar depois do banimento. |
| Encerrados | Os banimentos que expiraram ou foram retirados. **Detalhes** diz quem os retirou e por quê. Nada é apagado: este é o histórico. |
| Alertas | Contas que compartilham um endereço IP com uma conta banida e não foram banidas. **Detalhes** tem os botões de banir e ignorar. Veja [Contas relacionadas e alertas](#contas-relacionadas-e-alertas). |

Os pedidos dos jogadores têm uma página própria, **Pedidos de banimento**, quando [esse módulo](ban-requests.pt.md) está ligado.

A busca no topo filtra as abas Ativos e Encerrados por nome, Steam ID ou motivo, e a lista ao lado mostra só os banimentos que impedem uma coisa.

| Botão | O que faz |
|---|---|
| **Adicionar** | Abre a janela **Banir um jogador**: o jogador (um Steam ID, um link de perfil ou **Buscar jogador**), [o que impede](#o-que-um-banimento-impede), a duração e o motivo. A duração é **Permanente**, 1 hora, 1 dia, 3 dias, 1 semana, 2 semanas, 1 mês, 3 meses, 1 ano, todas contadas a partir de agora, ou **Até uma data**, um dia e horário no fuso do site. Um jogador já banido de uma das opções não pode ser banido dela de novo: edite esse banimento. |
| **Detalhes** → **Editar** | Muda o que um banimento ativo impede, o fim e o motivo. |
| **Detalhes** → **Desbanir** | Retira o banimento na hora. O motivo que você escrever fica no histórico e só os administradores o veem. |
| **Importar** | Lê um arquivo `banned_user.cfg`. Veja [Importando o banned_user.cfg](#importando-o-banned_usercfg). |

![Banindo um jogador](../images/pt/admin-bans-add.webp)

Toda alteração pede confirmação. Com o [módulo do servidor ao vivo](live-server.pt.md) ligado, um banimento, uma alteração ou um desbanimento feito no site chega aos servidores em poucos segundos: um jogador banido que está jogando é expulso, e um jogador desbanido sai da lista de banimentos do servidor. Sem esse módulo, a alteração vale na próxima vez que o jogador se conectar.

## Banimentos dados no jogo

O plugin `l4d2_bans` não acrescenta comandos. Ele escuta os banimentos do SourceMod, então tudo o que bane um jogador chega ao site:

| No jogo | No site |
|---|---|
| `sm_ban <jogador> <minutos> [motivo]`, ou o banimento do menu de admin | Um banimento com essa duração (0 é permanente), com o administrador que o deu. |
| `sm_addban <minutos> <steamid> [motivo]` | O mesmo, para um jogador que não está no servidor. |
| Uma votação de banimento (`sm_voteban`) | Um banimento mostrado como **Votação**. |
| Um plugin que bane, como o `l4d2_mix` quando um jogador abandona o mix | Um banimento mostrado como **Servidor**, com o comando do plugin. É um banimento normal, listado como os outros. |
| `sm_unban <steamid>` | Libera o acesso aos servidores. O que mais o banimento impede continua impedido. |

Um banimento dado por um [abandono de partida](rules.pt.md) aparece como **Regra automática**. Tirá-lo aqui deixa o abandono contado e a experiência perdida: para devolver a experiência e tirar o banimento juntos, desfaça o abandono em **Administração > Abandonos de partida**. O mesmo vale para um banimento de **Administração > Ocorrências**: descarte a ocorrência lá.

Banir de novo um jogador que já está banido dos servidores substitui o fim e o motivo desse banimento. Quando o banimento também impede outras coisas, elas seguem em um banimento próprio, com o motivo e o fim que tinham. Só os banimentos por Steam ID são guardados; um banimento por endereço IP (`sm_banip`) é aplicado pelo servidor, mas não chega ao site.

O servidor continua aplicando os próprios banimentos como antes, então um banimento dado com o site fora do ar continua valendo naquele servidor. O plugin guarda os banimentos que o site não recebeu e os envia de novo a cada minuto.

## Como os servidores aplicam os banimentos

Quando um jogador se conecta, o plugin consulta o site sobre aquele jogador, uma vez. O site responde por um índice, então o tamanho da lista não importa, e o servidor não espera a resposta: a consulta roda em segundo plano. Quando o jogador está banido, o plugin o expulsa com o motivo e também acrescenta o banimento ao próprio servidor pelo tempo que falta, então um jogador que reconecta é recusado pelo servidor sem consultar o site de novo. Essa recusa é uma mensagem do próprio jogo, sem o motivo: a mensagem com o motivo, o fim e o endereço da página aparece só na primeira tentativa. Cada uma dessas tentativas é contada na aba **Ativos**.

O servidor guarda esses banimentos na memória até reiniciar. Desde a versão 1.0.1 o plugin não os grava no `cfg/banned_user.cfg`, que vários servidores de jogo dividindo uma instalação sobrescreveriam um no outro; depois de um reinício, o site é consultado de novo quando o jogador se conecta.

Se o site não responder, o jogador entra, exceto pelos banimentos que o próprio servidor guarda: os dados naquele servidor e os que ele aprendeu com o site desde que foi iniciado.

## Contas relacionadas e alertas

![Os alertas de contas relacionadas](../images/pt/admin-bans-alerts.webp)

O site sabe quais contas Steam se conectaram do mesmo endereço IP (veja [Conexões de jogadores](moderation.pt.md)).

Quando você bane um jogador pelo site e ele tem contas relacionadas, uma janela as lista e pergunta se elas também devem ser banidas, com as mesmas opções, a mesma duração e o mesmo motivo. Desmarque uma conta para deixá-la de fora; contas que já estão banidas aparecem marcadas e não podem ser escolhidas.

Só os banimentos dos servidores geram alertas. Um alerta é criado, e os administradores são avisados no sino, quando:

- uma conta se conecta do endereço de uma conta banida depois do banimento, ou o jogador banido se conecta de um endereço novo onde outras contas jogaram;
- um banimento chega de um servidor, ou é importado, e o jogador já compartilha um endereço com outras contas.

A aba **Alertas** lista a conta, a conta banida a que ela está relacionada e o motivo desse banimento. **Banir** abre a janela **Banir um jogador** preenchida com a conta, o motivo "Conta relacionada de *nome*" e o fim do banimento original. **Ignorar** fecha o alerta, e ele não volta para aquele banimento. Um alerta também sai da lista quando a conta é banida ou quando o banimento original termina.

## Importando o banned_user.cfg

**Importar** recebe o conteúdo do arquivo `cfg/banned_user.cfg` de um servidor. Cada linha `banid` vira um banimento. Os comentários escritos acima dela são lidos quando seguem este formato:

```text
// Name: Jogador
// Ban date: 2026-08-24
// Expire in: never
// Ban reason: Trapaça
banid 0 STEAM_0:1:12345678
banid 0 STEAM_1:1:12345678
```

As duas linhas do mesmo jogador viram um banimento só. Uma linha em branco separa os jogadores. Jogadores que já estão banidos, e banimentos cujo fim já passou, ficam como estão; linhas que não podem ser lidas são contadas e ignoradas. Banimentos importados aparecem como **Importado**.
