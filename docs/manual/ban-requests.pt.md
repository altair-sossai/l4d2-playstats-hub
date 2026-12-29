# Pedidos de banimento

🌐 [English](ban-requests.md) | **Português** | [Español](ban-requests.es.md)

Os jogadores logados com a Steam pedem o banimento de um jogador. A administração lê cada pedido primeiro e o recusa, bane na hora ou abre uma votação de sim ou não para todos.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Ligando o módulo](#ligando-o-módulo)
- [Pedindo um banimento](#pedindo-um-banimento)
- [Quem vê um pedido](#quem-vê-um-pedido)
- [Votação](#votação)
- [Para administradores](#para-administradores)
- [Configurações](#configurações)

## Ligando o módulo

Ligue **Pedidos de banimento** em **Administração → Módulos**. Ele precisa do módulo [Banimentos](bans.pt.md) e vem desligado em um site novo.

## Pedindo um banimento

Abra a página do jogador e escolha **Pedir banimento**, ou abra **Mais → Banimentos** e use o mesmo botão no topo da página. Um visitante entra com a Steam primeiro e depois encontra a janela aberta. Escolha o jogador e escreva o motivo: ele é obrigatório, com até 2000 caracteres, e os links ficam clicáveis.

Com o módulo [Clipes](clips.pt.md) ligado, a janela também oferece os clipes em que o jogador aparece: os seus, e os mostrados a todos. Escolha um, e o vídeo dele toca na página do pedido. O clipe é opcional, e você também pode começar por ele: **Pedir banimento**, na página de um clipe, lista quem está nele e abre a janela com o jogador e o clipe já escolhidos.

Você pode pedir um banimento quando:

- está logado e jogou ao menos uma partida com ou contra aquele jogador, em qualquer temporada;
- não há pedido aberto sobre aquele jogador: só existe um por vez;
- tem menos pedidos abertos do que o limite, 2 por padrão;
- o jogador não está banido dos servidores de jogo;
- nenhum pedido sobre aquele jogador foi recusado ou rejeitado nos últimos dias, 30 por padrão;
- a administração não impediu você de pedir.

**Meus pedidos** lista os seus. Enquanto um pedido aguarda a administração, você pode cancelá-lo.

## Quem vê um pedido

| Situação | Quem vê |
|---|---|
| Aguardando análise, ou cancelado | Só quem pediu e os administradores. |
| Recusado na análise | Só quem pediu e os administradores, com o motivo da recusa. |
| Em votação, aguardando decisão, banido, ou não aprovado na votação | Todos, com o jogador, quem pediu, o motivo completo, as partidas dos dois, quem decidiu, o placar, os votos e a resposta da administração. |

## Votação

Quando uma votação abre, todos recebem uma notificação. A página do pedido mostra o banimento proposto (o que ele impede e por quanto tempo), e cada jogador responde **Sim, banir** ou **Não, não banir**, sem texto. A mesma página coloca frente a frente os votos a favor e contra, com a foto e o nome de quem votou de cada lado embaixo do placar, e a sua foto com uma moldura amarela. Quando o pedido tem um clipe, o vídeo dele fica na página, acima dos votos, e **Abrir o clipe** mostra os jogadores, o chat e os eventos do momento. As listas também têm um link para ele. É um voto por jogador, que pode ser mudado até o fim da votação.

O jogador do pedido não vota. Um jogador banido dos servidores de jogo, impedido de votar em banimentos, ou com menos partidas do que o mínimo também não vota.

A votação aprova o banimento quando tem o mínimo de votos e a porcentagem a favor, ambos escritos na página. O seu voto aparece preenchido nas listas, e o botão de uma votação em que você ainda não votou é verde. As listas mostram, para cada votação em andamento, os votos a favor e contra, quantos votos faltam, e **Sendo aprovado** ou **Sendo recusado**: o que aconteceria se a votação terminasse agora, com o tempo restante e uma barra com uma marca na porcentagem de que precisa. Uma votação aprovada não bane sozinha: a administração aplica o banimento ou recusa.

## Para administradores

**Administração → Pedidos de banimento** lista os pedidos, primeiro os que esperam você. Abra um e use o botão **Decidir**:

| Opção | O que faz |
|---|---|
| **Abrir votação** | Pergunta quantas horas, o que o banimento impede, por quanto tempo e o motivo, e publica o pedido. |
| **Banir agora** / **Aplicar o banimento** | Bane com o que você escolher, publica o pedido e avisa todos. O banimento leva ao pedido. |
| **Recusar** | Pergunta por quê. Quem pediu lê. |
| **Encerrar a votação agora** | Conta os votos dados até aqui. |
| **Reabrir a votação** | Para uma votação que terminou antes do prazo: mantém os votos e continua até o fim do prazo, mesmo quando as votações terminam ao atingir o mínimo de votos. |
| **Impedir … de pedir banimentos** | Abre a janela de banir com o jogador e **Pedir o banimento de um jogador** escolhidos. Você também pode recusar os pedidos pendentes dele. |

Um administrador abre um voto pela foto, e lê a data e as **Contas relacionadas**: votantes, o jogador e quem pediu que compartilham um endereço IP. **Anular**, na mesma janela, tira um voto da conta e o leva para **Votos anulados**, e **Contar de novo** o devolve.

Um administrador não decide um pedido sobre si mesmo. Um pedido que espera a administração se encerra sozinho quando o jogador é banido de outra forma. Uma votação em andamento não: ela continua até o fim do prazo, quaisquer que sejam os votos, a não ser que um administrador a encerre ou que as votações terminem ao atingir o mínimo de votos (veja [Configurações](#configurações)).

## Configurações

A aba **Configurações** de **Administração → Pedidos de banimento**:

| Configuração | Padrão |
|---|---|
| Pedidos abertos por jogador | 2 |
| Mínimo de partidas para pedir um banimento | 0 (uma partida com ou contra o jogador é sempre necessária) |
| Dias antes de pedir de novo sobre o mesmo jogador | 30 |
| Horas de uma votação | 72 |
| Quando uma votação termina: no fim do prazo, ou ao atingir o mínimo de votos (conferido a cada minuto), quando só os primeiros votos decidem | No fim do prazo |
| Mínimo de votos | 10 |
| Votos a favor para aprovar | 60% |
| Mínimo de partidas para votar | 1 |
| Mostrar quem votou e como | Ligado |

Um novo término, mínimo de votos ou porcentagem vale para as próximas votações. Marque **Mudar também as votações em andamento** antes de salvar para aplicá-lo a elas, exceto a uma votação sobre você.

A aba **Pausa** [pausa](pauses.pt.md) os pedidos ou os votos. Com os votos pausados, o tempo que falta em cada votação para.
