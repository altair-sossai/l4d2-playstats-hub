# Modos de jogo e campanhas

🌐 [English](game-modes-and-campaigns.md) | **Português** | [Español](game-modes-and-campaigns.es.md)

Duas páginas da administração decidem como os arquivos de estatísticas viram partidas ranqueadas:

- **Modos de jogo** decidem quais partidas contam para o ranking.
- **Campanhas** decidem quais mapas, jogados um depois do outro, formam uma partida.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Modos de jogo](#modos-de-jogo)
- [Escrevendo regras](#escrevendo-regras)
- [Exemplos](#exemplos)
- [Campanhas](#campanhas)
- [Aplicando mudanças às partidas antigas](#aplicando-mudanças-às-partidas-antigas)

## Modos de jogo

Todo arquivo de estatísticas traz o nome da configuração que o servidor estava rodando, como `ZoneMod v2.9.2b`, e o tamanho do time. O site registra todas as configurações que recebe e as lista na aba **Configurações vistas nos seus servidores**, 20 por página, com a regra que vale para cada uma.

![A página de modos de jogo](../images/pt/admin-game-modes.webp)

A aba **Regras** lista as regras, 20 por página, por ordem de prioridade. O botão **Adicionar**, acima da lista, à direita, abre uma janela com os campos de uma nova regra; **Editar**, em cada linha, abre a mesma janela preenchida com aquela regra, e **Salvar** grava as mudanças. **Excluir** remove uma regra depois de uma confirmação. Uma regra tem:

| Campo | Significado |
|---|---|
| Nome | Um rótulo para você, como `4v4` ou `1v1 practice`. |
| Padrão de configuração | Os nomes de configuração que a regra cobre. `*` representa qualquer texto e `?` um caractere. Maiúsculas e minúsculas não importam. `*` sozinho cobre todas as configurações. |
| Tamanho do time | O número de jogadores por time que a regra cobre, ou **Qualquer**. |
| Mínimo de mapas | Quantos mapas uma partida precisa ter para contar. No mínimo 1. |
| Mínimo de minutos por mapa | Quanto tempo um mapa precisa durar para contar no mínimo de mapas, do início da primeira metade da rodada ao fim da segunda, com as pausas. De 0 a 60; com 0, todo mapa conta. |
| Prioridade | A ordem em que as regras são verificadas, da menor para a maior. |
| Conta para o ranking | Se as partidas cobertas pela regra são ranqueadas. |

![Editando uma regra](../images/pt/admin-game-modes-rule.webp)

Para cada partida, o site pega a **primeira regra que se encaixa** na configuração e no tamanho do time dela, por ordem de prioridade:

- se essa regra conta para o ranking e a partida tem pelo menos o mínimo de mapas dela, cada um com o mínimo de minutos ou mais, a partida é **Competitiva** e conta;
- se essa regra não conta, ou a partida é curta demais, a partida é **Casual**;
- se nenhuma regra se encaixa, a partida é **Casual**, e a visão geral da área de administração avisa sobre essa configuração.

O mínimo de minutos impede que um time faça a partida contar desistindo do segundo mapa assim que ele começa. O mapa curto continua na partida, com o placar e as estatísticas: ele só não conta no mínimo de mapas. Uma partida com outros mapas suficientes continua competitiva. Um mapa cujo arquivo não registrou os horários conta.

Um site novo tem uma regra: **4v4**, padrão `*`, tamanho do time 4, mínimo de 2 mapas de 3 minutos ou mais, conta para o ranking, prioridade 100. Ela ranqueia toda partida 4v4 com dois desses mapas ou mais, seja qual for a configuração.

## Escrevendo regras

- Coloque as regras específicas primeiro (número de prioridade baixo) e as gerais por último.
- Uma regra que **não** conta serve para excluir algo que uma regra geral cobriria, como uma configuração de treino.
- A lista **Configurações vistas nos seus servidores** mostra, para cada nome de configuração e tamanho de time, quando ela foi vista por último e qual regra vale, ou **Sem regra: fora do ranking**. Use-a para conferir as suas regras depois de uma mudança.

![A aba Configurações vistas nos seus servidores](../images/pt/admin-game-modes-seen.webp)

## Exemplos

| Objetivo | Regras, por ordem de prioridade |
|---|---|
| Ranquear toda partida 4v4 de 2 mapas ou mais (o padrão). | `4v4`: padrão `*`, tamanho do time 4, mínimo 2, conta. |
| Ranquear só o ZoneMod, de qualquer versão. | `ZoneMod`: padrão `ZoneMod*`, tamanho do time 4, mínimo 2, conta. Remova ou desligue a regra padrão. |
| Ranquear 4v4, menos uma configuração de treino. | 1. `Practice`: padrão `*Practice*`, qualquer tamanho de time, não conta. 2. `4v4`: padrão `*`, tamanho do time 4, mínimo 2, conta. |
| Ranquear também 3v3, com uma campanha inteira. | Adicione `3v3`: padrão `*`, tamanho do time 3, mínimo 4, conta. |

## Campanhas

![A página de campanhas](../images/pt/admin-campaigns.webp)

A lista de campanhas dá, para cada campanha, os mapas dela na ordem em que são jogados. Mapas da mesma campanha jogados nessa ordem formam uma partida; veja [Partidas > Como os arquivos viram partidas](matches.pt.md#como-os-arquivos-viram-partidas).

A lista mostra cada campanha, 20 por página, com o número de mapas e o primeiro e o último deles. Um site novo vem com 35 campanhas: as oficiais e campanhas personalizadas conhecidas, como Open Road, Detour Ahead e Suicide Blitz 2. Para adicionar uma campanha personalizada:

1. Clique em **Adicionar**, acima da lista, à direita. Uma janela se abre.
2. Escreva o nome da campanha como os jogadores a conhecem.
3. Clique em **Adicionar um mapa** para cada mapa e escreva-o com o nome que o servidor usa (como `c1m1_hotel`). As setas sobem ou descem um mapa, para a lista seguir a ordem de jogo, e o botão da lixeira o remove.
4. Clique em **Salvar**.

![Editando uma campanha e os mapas dela](../images/pt/admin-campaigns-edit.webp)

**Editar**, em cada linha, abre a mesma janela com o nome e os mapas daquela campanha. **Excluir** a remove depois de uma confirmação. O nome da campanha é o que a lista de partidas e as páginas dos jogadores mostram.

Mapas que não estão em nenhuma campanha são mantidos como mapas desconhecidos por padrão. A opção fica em [Configurações > Pontos do ranking](administration.pt.md#pontos-do-ranking).

## Aplicando mudanças às partidas antigas

Uma mudança nos modos de jogo ou nas campanhas vale para os arquivos que chegarem a partir de então. Para aplicá-la a todas as partidas já montadas, use **Reprocessar todas as partidas** em [Administração > Visão geral](administration.pt.md#visão-geral).
