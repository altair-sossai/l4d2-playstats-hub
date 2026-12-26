# Servidor ao vivo

🌐 [English](live-server.md) | **Português** | [Español](live-server.es.md)

A página **Servidor** mostra a partida em andamento em cada um dos seus servidores de jogo: o placar, os jogadores com a vida e o progresso deles, e os eventos e o chat da partida. Ela é alimentada pelo plugin `l4d2_gameinfo_sync`.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Escolhendo um servidor](#escolhendo-um-servidor)
- [A página ao vivo](#a-página-ao-vivo)
- [Eventos e chat](#eventos-e-chat)
- [Escrevendo no chat pelo site](#escrevendo-no-chat-pelo-site)
- [Conectando ao servidor](#conectando-ao-servidor)
- [No celular](#no-celular)
- [Bom saber](#bom-saber)

## Escolhendo um servidor

**Servidor** sempre abre a página ao vivo de um servidor. Com dois ou mais servidores de jogo, abre o que tem mais gente conectada, jogando ou assistindo; quando dois têm o mesmo número, o primeiro deles na ordem das abas dos servidores, e quando não há ninguém conectado, o primeiro servidor. As abas no topo da página ao vivo trocam para os outros.

Enquanto um servidor está online, a barra do menu mostra um pequeno selo verde com o número de jogadores ao lado do nome do site. Com jogadores em dois ou mais servidores, o mesmo selo mostra os jogadores e as vagas de cada servidor, na ordem das abas dos servidores, como `● 7/30 · 13/30`. Ele leva à página do servidor. Ele já vem preenchido com a página, então o visitante vê na hora que tem gente jogando (páginas guardadas no cache curto de páginas podem mostrar um número de até um minuto atrás). Depois do primeiro movimento do mouse, rolagem, toque ou tecla na página, ele é atualizado a cada poucos segundos, e não enquanto a aba está em segundo plano.

Um servidor que para de mandar dados aparece offline depois dos segundos definidos pelo administrador (90 por padrão), e a partir daí não mostra mais jogadores: a aba, o selo e a página ao vivo contam zero, mesmo quando o servidor de jogo caiu ou perdeu a conexão sem avisar que os jogadores saíram. O mapa, a configuração e o round continuam na página.

Só os servidores ativados aparecem. Um servidor é ativado ou desativado na página dele em [Administração > Servidores de jogo](administration.pt.md#servidores-de-jogo).

## A página ao vivo

![A página ao vivo de um servidor durante uma partida](../images/pt/server-live.webp)

De cima para baixo:

- **Abas dos servidores**, para trocar de servidor quando há vários. Cada aba com jogadores mostra quantos estão conectados e as vagas, como `7/30`, atualizada junto com o selo da barra do menu. No celular as abas ficam em uma linha, e um nome que não cabe termina em "…".
- **Transmissão ao vivo**, só enquanto uma partida do servidor é transmitida para o YouTube e o vídeo está no ar: o vídeo da transmissão na largura da página, acima de todo o resto. **Ocultar vídeo** deixa só a barra do painel e **Mostrar vídeo** traz o vídeo de volta; o navegador lembra a escolha, quando consegue guardá-la. O vídeo começa quando o visitante aperta o play. Num celular em pé, a tela cheia deita o vídeo sozinha onde o navegador deixa (Chrome no Android); num iPhone, o visitante vira o aparelho. Embaixo dele, um convite para se inscrever com **Inscrever-se no canal**, que abre o canal no YouTube pedindo para confirmar a inscrição, quando o administrador salvou o endereço do canal em [Transmissões](administration.pt.md#transmissões). Quando o YouTube não deixa o vídeo tocar no site, ou o player dele não carrega (um bloqueador de anúncios, por exemplo), o painel mostra uma imagem da transmissão com **Assistir no YouTube** no lugar, e tenta o vídeo de novo sozinho, até três vezes, com um minuto de intervalo. Uma transmissão **Privada** não aparece na página. O painel aparece quando a transmissão entra no ar e sai quando ela termina, sem recarregar a página.
- **O cabeçalho**: o nome do servidor, a configuração e o tamanho das equipes, e um selo **Anti-Cheat ligado** quando o servidor informa que o Anti-Cheat está ativo. Abaixo deles, a descrição do servidor, se o administrador escreveu uma.
- **IP do servidor**, com um botão de copiar. O ícone ⓘ abre o endereço e, se estiver definido, o endereço alternativo (como um nome DNS).
- **Jogadores**: jogadores conectados e vagas.
- **Mapa**: a campanha, o mapa e a rodada, com **Iniciado** ou **Pausado**.
- **Placar**: o placar dos sobreviventes e dos infectados e a diferença.
- **Pontos de progresso**, **Bônus** e **Progresso**: até onde os sobreviventes chegaram neste mapa e o bônus que resta.
- **Tank** e **Bruxa**: em que ponto do mapa eles aparecem, e se o Tank está vivo ou morto.
- **A barra de placar**: as duas equipes lado a lado.
- **Sobreviventes**: o personagem, o jogador, a vida (com a vida temporária em uma cor mais clara), as armas, o progresso e a qualidade da conexão. Jogadores incapacitados, em preto e branco e mortos são marcados.
- **Infectado**: a classe, o jogador, a vida e o dano causado nesta rodada. Os jogadores que ainda estão nascendo são marcados.
- **Espectadores**.
- **Mensagens do chat**: os eventos e o chat da partida.
- **Um botão `connect`** embaixo, que copia o comando para entrar no servidor.

A página se atualiza sozinha. O site a avisa assim que algo muda, e ela pergunta de novo por conta própria quando esse canal não pode ser aberto.

### Acompanhe ao vivo

Com o módulo [Canais de live](streaming-channels.pt.md), um jogador conectado ao servidor que tem um canal aprovado ganha o ícone e o @ de cada canal ao lado do nome. Um painel **Acompanhe ao vivo** à direita das mensagens do chat, abaixo delas no celular, lista esses jogadores, uma linha para cada um com a foto e o nome, e à direita um botão grande com o ícone de cada canal.

## Eventos e chat

O painel **Mensagens do chat** lista, com as mais recentes embaixo:

- eventos da partida, como a rodada começando ou terminando, pausas, o Tank aparecendo e morrendo, skeets, levels, crowns, high pounces, death charges, tongue cuts, pedras e alarmes de carro;
- o que os jogadores escrevem no chat do jogo;
- mensagens escritas no site.

O botão **Tudo / Eventos / Mensagens** filtra a lista. Mensagens curtas de bind usadas no jogo, como `gogogo` ou `tank tank`, ficam de fora. A lista guarda a última hora.

## Escrevendo no chat pelo site

Com o módulo do chat do site ligado, um jogador logado pode escrever na caixa embaixo do chat. A mensagem aparece no chat do jogo daquele servidor e no painel.

- Uma mensagem tem no máximo 200 caracteres.
- Depois de uma mensagem, o mesmo jogador espera 30 segundos para enviar outra. Depois de qualquer mensagem, todo mundo espera 15 segundos.
- Esses são os valores padrão; um administrador muda os três limites na [página do chat do site](moderation.pt.md#chat-do-site).
- Um jogador [banido do chat](moderation.pt.md#chat-do-site) vê o motivo e não pode escrever.
- Perto da data de uma série de campeonato, o campeonato pode fechar o chat do site no servidor onde a série é disputada: a caixa dá lugar a **Jogo do campeonato em andamento: o chat do site está fechado neste servidor.**, com um link para o campeonato. Os administradores continuam escrevendo. Veja [Como as regras funcionam](championships.pt.md#como-as-regras-funcionam).
- Os administradores não têm tempo de espera. Com o módulo de comandos remotos ligado, um administrador que escreve um comando do SourceMod como `!forcestart` ou `sm_kick name` o envia ao servidor de jogo como um [comando remoto](moderation.pt.md#comandos-remotos), e o botão **Terminal** ao lado da caixa ajuda a montar um.

## Conectando ao servidor

Quando o administrador preencheu o endereço em que os jogadores se conectam, a página o mostra com um botão de copiar, e o botão `connect` copia `connect <address>`. Cole no console do jogo para entrar. O ícone ⓘ explica quando é melhor usar o endereço IP e quando usar o endereço alternativo.

Durante um jogo de campeonato, o servidor do jogo pode deixar entrar só os jogadores das duas equipes e a equipe do campeonato; qualquer outra pessoa é expulsa com "Este servidor está reservado para o jogo do campeonato." Veja [Como as regras funcionam](championships.pt.md#como-as-regras-funcionam).

## No celular

![A página ao vivo no celular](../images/pt/phone-server-live.webp)

Em uma tela estreita, as equipes ficam uma embaixo da outra.

## Bom saber

- O vídeo de uma transmissão fica atrás do jogo pelo atraso da transmissão (60 segundos por padrão, veja [A página de um servidor](administration.pt.md#a-página-de-um-servidor)), mais do que o resto da página ao vivo: o placar e os jogadores embaixo do vídeo podem mostrar o que o vídeo ainda não mostrou.
- A página ao vivo fica uns 15 segundos atrás do jogo, de propósito, como no site que este projeto substitui. O atraso é definido em **Administração > Servidores de jogo > Página do servidor ao vivo**, de 0 a 600 segundos, e vale na hora; as mensagens enviadas pelo site não sofrem atraso.
- O site avisa cada página ao vivo aberta quando a partida mudou, nunca antes do atraso e no máximo uma vez por intervalo de atualização da **Página do servidor ao vivo**. Isso usa um WebSocket em `/hubs/live`; quando ele não pode ser aberto, como atrás de um proxy sem suporte a WebSocket, passa para Server-Sent Events ou long polling, e se isso também falhar a página pergunta a cada intervalo de atualização, como antes. Com o canal aberto, a página ainda confere a cada 30 segundos.
- A partida em andamento fica só na memória. Se o site reiniciar, a página fica vazia até o servidor de jogo enviar a próxima atualização.
- Cada servidor de jogo tem o seu próprio estado ao vivo, chat e fila de comandos.
- O módulo do servidor ao vivo pode ser desligado em [Módulos](administration.pt.md#módulos). O item **Servidor** do menu some, e somem também o chat do site e os comandos remotos, que dependem dele.
