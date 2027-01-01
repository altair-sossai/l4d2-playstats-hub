# Partidas

🌐 [English](matches.md) | **Português** | [Español](matches.es.md)

Toda partida jogada nos seus servidores de jogo tem uma página com as equipes, o placar de cada mapa e as estatísticas de cada jogador. Esta página explica a lista de partidas, os detalhes da partida, as estatísticas de um mapa e como o site monta as partidas a partir dos arquivos que os servidores de jogo enviam.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [A lista de partidas](#a-lista-de-partidas)
- [Detalhes da partida](#detalhes-da-partida)
- [Estatísticas do mapa](#estatísticas-do-mapa)
- [Links de uma partida](#links-de-uma-partida)
- [Editando o placar de um mapa](#editando-o-placar-de-um-mapa)
- [Trocando um jogador](#trocando-um-jogador)
- [Excluindo um mapa ou uma partida](#excluindo-um-mapa-ou-uma-partida)
- [Como os arquivos viram partidas](#como-os-arquivos-viram-partidas)
- [Partidas competitivas e casuais](#partidas-competitivas-e-casuais)
- [Reconstruindo as partidas](#reconstruindo-as-partidas)

## A lista de partidas

**Jogos** no menu abre **Últimos jogos**, a lista das partidas, das mais recentes para as mais antigas.

![A lista de partidas](../images/pt/matches.webp)

Cada cartão mostra:

- a campanha, a configuração (como `ZoneMod v2.9.2b`) e uma etiqueta **Competitiva** ou **Casual**;
- a data e a hora da partida, no fuso horário do site, e quanto tempo ela durou;
- qual equipe ganhou e por quantos pontos;
- as duas equipes com o placar final, e cada jogador com os seus prêmios de MVP e tank wipes: uma estrela amarela para cada MVP de SI, uma estrela azul para cada MVP de CI e um Tank para cada [tank wipe](ranking.pt.md#tank-wipes). Quem estava no primeiro mapa e não está no último vem depois dos outros, com uma etiqueta roxa **Rage quit**;
- um botão **Detalhes**;
- um botão **YouTube**, quando a partida foi [transmitida](administration.pt.md#transmissões), que abre o vídeo no momento em que a partida começa. A página da partida e as partidas de um jogador também o têm. Uma partida que já estava em andamento quando a transmissão começou abre no início do vídeo. Enquanto a transmissão ainda está no ar, o YouTube abre no ponto ao vivo; o começo da partida abre depois que a transmissão termina;
- um botão para cada [link da partida](#links-de-uma-partida) adicionado pela administração.

Os filtros no topo escolhem uma temporada, um ano ou todas as temporadas, e um servidor de jogo ou todos. As temporadas aparecem pelo primeiro e pelo último mês, como nos seletores de período: **De 01/2026 até 02/2026**. Com um único servidor de jogo cadastrado, o filtro de servidor tem só esse servidor.

## Detalhes da partida

![O topo dos detalhes da partida: equipes, gráficos e resultados por mapa](../images/pt/match.webp)

A página de detalhes tem:

- as equipes e o resultado, como na lista;
- **Placar**: um gráfico do placar de cada equipe depois de cada mapa;
- **Pontos ganhos por mapa**: um gráfico de barras com os pontos que cada equipe fez em cada mapa. Um Tank em cima de uma barra marca um mapa em que aquela equipe fez um [tank wipe](ranking.pt.md#tank-wipes); passe o mouse sobre a barra para ver quem fez;
- **Resultados por mapa**: uma linha por mapa com o início, o fim, o tempo que levou e o placar. Clique em um mapa para abrir as estatísticas dele;
- uma tabela por equipe e lado: equipe A e equipe B como sobreviventes, depois como infectados.

![Os resultados por mapa](../images/pt/match-map-results.webp)

![Estatísticas de uma equipe jogando como sobreviventes](../images/pt/match-team-statistics.webp)

As tabelas de sobreviventes mostram, para cada jogador, o valor e a parcela da equipe (% da equipe): MVPs de SI e de CI, LVPs de FF, mortes, vezes incapacitado, dano recebido de infectados especiais, comuns mortos, infectados especiais mortos, dano causado em infectados especiais, no Tank e na Bruxa, pedras do Tank recebidas, skeets, melee skeets, levels, crowns e fogo amigo. As tabelas de infectados mostram os tank wipes, o dano causado nos sobreviventes, o dano causado como Tank, o dano da spitter e o dano de pounce. Os ícones ⓘ explicam as colunas menos óbvias.

## Estatísticas do mapa

![As estatísticas de um mapa](../images/pt/match-map-statistics.webp)

A página de um mapa mostra o placar, a hora de início e de fim e uma aba por metade de rodada. Cada metade lista os sobreviventes e os infectados com os seus números, o MVP e o LVP da metade, um Tank ao lado do jogador infectado que encerrou a metade com um tank wipe, os tempos da rodada, das pausas e de cada Tank, e os jogadores que estavam conectados.

## Links de uma partida

Uma partida também pode ter sido transmitida ou gravada no canal de outra pessoa, ou num canal que o site não conhece. Um administrador a adiciona com o botão **Links** no topo da página da partida, que abre uma janela com até 5 links. Cada um tem:

- o **tipo**: YouTube, Twitch, Kick ou Demo;
- o **endereço** do vídeo. Um link do YouTube precisa ser do youtube.com ou do youtu.be, um da Twitch do twitch.tv e um do Kick do kick.com; uma demo aceita qualquer endereço que comece com http:// ou https://. Para abrir o vídeo onde a partida começa, copie o link com o tempo: `&t=600s` no YouTube, `?t=0h10m0s` na Twitch;
- o **nome do canal**, opcional. Ele é o texto do botão; sem ele o botão diz YouTube, Twitch, Kick ou Demo.

**Adicionar um link** cria uma linha, a lixeira a remove, e tudo é salvo de uma vez depois de uma confirmação. Os botões aparecem para todos embaixo da imagem da campanha, na lista de partidas, na página da partida e nas partidas de um jogador.

As partidas transmitidas pelo próprio site ganham o botão do YouTube sem nenhum link aqui. Um link para esse mesmo vídeo toma o lugar do botão, o que serve para corrigir o segundo em que ele abre. Os links ficam quando a partida é reconstruída e somem quando ela é excluída.

## Editando o placar de um mapa

Às vezes um mapa termina com o placar errado, por exemplo depois de um crash. Um administrador vê um link **Editar** ao lado de cada placar em **Resultados por mapa**. Ele pede o novo placar daquela equipe.

Depois da alteração, o site reconstrói as partidas em volta daquele mapa, então o vencedor, a experiência e as estrelas acompanham o novo placar. O arquivo original é mantido com o placar corrigido.

## Trocando um jogador

Quando um substituto entra no lugar de um jogador, os arquivos têm o jogador que saiu nos primeiros mapas, ou na primeira metade de um mapa, e o substituto no resto. O resultado de uma partida só conta para quem jogou o primeiro e o último mapa, então o jogador que saiu leva um rage quit e o substituto não leva nem a vitória nem a derrota.

Um administrador corrige isso na página do mapa. Cada sobrevivente e cada infectado de cada metade tem um lápis ao lado do nome: clique nele, escolha o novo jogador na janela de busca de jogadores e confirme. Aquela linha, com os números dela, passa para o novo jogador, e o site reconstrói a partida, então o vencedor, os rage quits, a experiência e o ranking acompanham a troca. O arquivo de estatísticas do mapa é gravado com a troca; para desfazer, use o lápis de novo e escolha o jogador anterior.

A troca é recusada quando o novo jogador já está naquela metade, no mesmo lado, ou jogou o mapa pela outra equipe.

Por exemplo, se A foi sobrevivente na primeira metade do primeiro mapa e B jogou o resto da partida, o lápis ao lado de A na primeira metade daquele mapa, escolhendo B, dá a B o resultado da partida e tira o rage quit de A. B também fica com os números que A fez naquela metade.

## Excluindo um mapa ou uma partida

Um administrador pode excluir o que não deve contar, como uma partida de teste ou um mapa jogado com bots. O botão vermelho no topo da página faz isso:

- na página de uma partida, **Excluir a partida** exclui todos os mapas da partida;
- na página de um mapa, o menu **Excluir** tem **Este mapa**, que exclui só aquele mapa, e **A partida inteira**.

Uma janela diz o que é excluído e pede confirmação. Os arquivos de estatísticas daqueles mapas são excluídos e o site reconstrói as partidas em volta deles, então o ranking, as páginas dos jogadores, a experiência e as estrelas deixam de contá-los. Quando não sobra nenhum mapa de uma partida, ela sai da lista. Excluir um mapa no meio de uma campanha divide a partida em duas, porque os mapas que sobram não estão mais em sequência (veja [Como os arquivos viram partidas](#como-os-arquivos-viram-partidas)).

Uma partida que é o resultado de um jogo de [campeonato](championships.pt.md) não pode ser excluída: o botão fica desativado e diz qual é o jogo. Na administração do campeonato, mude esse jogo para **Ainda não disputado** ou digite o resultado dele e depois exclua a partida.

Uma exclusão é tudo ou nada: se falhar ou for cortada no meio, nada é excluído. Depois de feita, não dá para desfazer; só um [backup](backups-and-updates.pt.md#restaurando) feito antes dela traz os arquivos de volta. Uma punição dada por uma partida excluída continua valendo, sem o link para a partida. As skins já compradas ficam com o jogador; as estrelas dele diminuem e nunca ficam abaixo de zero.

## Como os arquivos viram partidas

O servidor de jogo envia um arquivo de estatísticas por mapa. O site junta os arquivos em partidas com estas regras:

1. Os arquivos são separados por servidor de jogo, por temporada e por configuração e tamanho de equipe. Uma partida nunca mistura dois servidores, duas temporadas ou duas configurações. Arquivos de um servidor de jogo com mais de 6 horas de intervalo (a configuração **Horas sem arquivos que separam duas partidas**, em [Configurações](administration.pt.md#pontos-do-ranking)) também começam uma nova partida.
2. Mapas da mesma campanha jogados em ordem formam uma partida. `c2m1_highway` seguido de `c2m2_fairgrounds` é uma partida. Se o próximo arquivo for um mapa de outra campanha, ou da mesma campanha fora de ordem, começa uma nova partida.
3. Quais mapas pertencem a qual campanha, e em que ordem, vem da [lista de campanhas](game-modes-and-campaigns.pt.md#campanhas). Campanhas personalizadas podem ser adicionadas lá.
4. Um mapa que terminou 0 a 0 é ignorado. Um mapa que aparece duas vezes seguidas é contado uma vez.
5. Mapas que não estão em nenhuma campanha da lista são **mapas desconhecidos**. Por padrão eles são mantidos: mapas desconhecidos consecutivos são juntados em uma partida quando o número da rodada aumenta em um e passaram menos de 2 horas entre eles. Um administrador pode desligar isso em [Configurações](administration.pt.md#pontos-do-ranking); os mapas desconhecidos passam então a ser ignorados.

Cada arquivo é guardado como chegou, então as partidas podem ser reconstruídas a qualquer momento com novas regras.

## Partidas competitivas e casuais

Uma partida é **Competitiva** (ranqueada) quando a primeira [regra de modo de jogo](game-modes-and-campaigns.pt.md#modos-de-jogo) que se encaixa na configuração e no tamanho de equipe dela diz que ela conta para o ranking, e a partida tem pelo menos o número mínimo de mapas dessa regra, sem contar os mapas mais curtos que o mínimo de minutos dela. Caso contrário, ela é **Casual**.

A regra padrão conta partidas 4v4 de qualquer configuração com pelo menos 2 mapas de 3 minutos ou mais. Um mapa sozinho nunca é ranqueado com a regra padrão.

As partidas casuais aparecem na lista e têm as suas estatísticas, mas não dão experiência, vitórias, derrotas nem estrelas.

## Reconstruindo as partidas

As mudanças nos modos de jogo, na lista de campanhas ou na opção sobre mapas desconhecidos valem para os novos arquivos. Para aplicá-las às partidas já montadas, use **Reprocessar todas as partidas** em [Administração > Visão geral](administration.pt.md#visão-geral). Isso reconstrói todas as partidas a partir dos arquivos guardados.
