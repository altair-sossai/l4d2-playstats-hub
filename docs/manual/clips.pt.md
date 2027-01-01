# Clipes

🌐 [English](clips.md) | **Português** | [Español](clips.es.md)

Um jogador escreve `!clip` no chat do jogo, e o site guarda aquele momento da partida: um trecho da transmissão ao vivo do servidor no YouTube, com a campanha, o mapa, o placar, os jogadores, o chat e os eventos. O autor ajusta o começo e o fim, escreve uma descrição e escolhe quem pode assistir.

Esta página é do módulo **Clipes**, desligado por padrão. Um administrador o liga em **Administração > Módulos**. Ele precisa do módulo [servidor ao vivo](live-server.pt.md) e de um servidor com as partidas transmitidas no YouTube.

## Conteúdo

- [Fazendo um clipe](#fazendo-um-clipe)
- [A página de um clipe](#a-página-de-um-clipe)
- [Onde os clipes aparecem](#onde-os-clipes-aparecem)
- [Pedindo um banimento com um clipe](#pedindo-um-banimento-com-um-clipe)
- [Para administradores](#para-administradores)
- [Bom saber](#bom-saber)

## Fazendo um clipe

Escreva `!clip` no chat logo depois do que você quer guardar. Um clipe começa 45 segundos antes do comando e termina 15 segundos depois dele, a não ser que a administração tenha escolhido outros números.

- Escreva uma descrição junto, se quiser: `!clip boomer duplo na porta`.
- `/clip` faz o mesmo sem mostrar o comando aos outros jogadores.
- A resposta vem no chat, só para você, com o endereço do clipe.

O comando diz o motivo quando não pode guardar o momento: a partida não está ao vivo no YouTube, você precisa esperar alguns segundos desde o seu último clipe, você chegou ao limite de clipes na partida, ou só os jogadores da partida podem fazer clipes neste servidor.

## A página de um clipe

A transmissão tem atraso em relação à partida, por isso um clipe novo avisa que o vídeo ainda vai chegar. A página o abre sozinha, e você também recebe uma [notificação](notifications.pt.md).

O vídeo começa no início do clipe e para no fim dele. Aperte o play de novo para continuar vendo a transmissão, ou **Assistir do começo** para rever o clipe.

Em **Seu clipe**, só o autor muda:

- a descrição;
- quantos segundos o clipe tem antes e depois do momento do comando, e o vídeo recomeça com os novos números, para você conferir antes de salvar;
- **Quem pode assistir**: só você, ou todos;
- **Apagar o clipe**, que não dá para desfazer. A transmissão continua no YouTube.

Abaixo do vídeo, **O momento** mostra a partida e os jogadores de cada time, e **Na câmera** quem a transmissão estava mostrando, e por quanto tempo. **Chat e eventos** mostra o que foi escrito e o que aconteceu naqueles segundos.

![Seu clipe, o momento e o chat na página de um clipe](../images/pt/clip.webp)

## Onde os clipes aparecem

- **Mais > Clipes** (`/clips`): os clipes mostrados a todos, os mais novos primeiro, com uma busca por jogador, SteamID, mapa e descrição.
- **A página do jogador**: uma aba **Clipes** com os clipes que o jogador mostra a todos.
- **Meus clipes** (`/clips/mine`), no menu de configurações (a engrenagem): todos os seus, também os que só você vê.

![A lista pública de clipes](../images/pt/clips.webp)

Um clipe que só o autor pode assistir não abre para mais ninguém além dos administradores, a não ser que um [pedido de banimento](ban-requests.pt.md) o mostre.

## Pedindo um banimento com um clipe

Com o módulo **Pedidos de banimento** ligado, um jogador logado tem o botão **Pedir banimento** na página de um clipe. Escolha quem, entre os jogadores do clipe, e escreva o motivo: quem lê o pedido assiste ao clipe ali mesmo.

- O jogador precisa aparecer no clipe, e o clipe precisa ser seu ou mostrado a todos.
- Quando o pedido vai para votação, todos assistem ao clipe nele, mesmo um que só você via. Ele não entra na lista pública de clipes.
- Enquanto o pedido está aberto, o autor não muda nem apaga o clipe. Se outra pessoa pediu com o seu clipe, isso começa quando a votação abre.
- Quando o clipe é apagado ou removido, o pedido continua, sem ele.

## Para administradores

**Administração > Clipes** (`/admin/clips`) tem duas abas.

**Clipes** lista todos os clipes, também os que só os autores veem. Abra uma linha com o botão do olho para ver os detalhes, abrir o clipe ou removê-lo. O motivo da remoção é opcional, e o jogador o vê na notificação.

![Os clipes na área de administração](../images/pt/admin-clips.webp)

**Configurações**:

| Configuração | Padrão | O que faz |
|---|---|---|
| Segundos antes do comando | 45 | Quanto do que veio antes do comando um clipe novo guarda. |
| Segundos depois do comando | 15 | Quanto do que veio depois dele um clipe novo guarda. |
| Máximo de segundos antes, à escolha do autor | 120 | Até onde o autor pode recuar o começo. |
| Máximo de segundos depois, à escolha do autor | 60 | Até onde o autor pode avançar o fim. |
| Quem pode assistir a um clipe novo | Só o autor | Se um clipe novo espera o autor mostrá-lo a todos. |
| Segundos entre dois clipes de um jogador | 60 | `0` para não esperar. |
| Clipes de um jogador em uma partida | 10 | `0` para não ter limite. |
| Espectadores podem fazer clipes | Sim | Se o comando também atende quem só assiste. |
| Espera extra pelo vídeo, em segundos | 30 | Somada ao atraso da transmissão, pelo tempo que o YouTube leva para liberar o vídeo. |

Quando os clipes começam cedo ou tarde demais no vídeo, o **Ajuste da posição, em segundos** corrige todos de uma vez. Ele fica em **Configurações > Transmissões**, porque também serve ao botão do YouTube das partidas. Veja [Transmissões](administration.pt.md#transmissões).

Os servidores de jogo precisam do plugin `l4d2_clip`. Veja [Conectando um servidor de jogo](../game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida).

## Bom saber

- O site não guarda vídeo. Um clipe é um trecho de uma transmissão que está no YouTube: quando ela é apagada lá, a página avisa e mantém o resto do momento.
- Nos primeiros momentos de uma transmissão, enquanto o YouTube ainda não a toca, o comando responde que a partida não está ao vivo.
- Só o autor escolhe mostrar um clipe, por isso um clipe nunca leva sozinho o nome de um jogador à lista pública, a não ser que a administração tenha escolhido mostrar os clipes novos a todos na hora.
- Desligar o módulo esconde as páginas, e o comando responde que os clipes não estão disponíveis. Nada é apagado.
- Os clipes fazem parte do [backup](backups-and-updates.pt.md).
