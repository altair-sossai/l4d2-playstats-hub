# Canais de live

🌐 [English](streaming-channels.md) | **Português** | [Español](streaming-channels.es.md)

Jogadores que transmitem suas partidas adicionam seus canais ao site. Depois que a administração aprova um canal, o site o mostra na página do jogador e, enquanto o jogador está conectado a um servidor de jogo, na [página ao vivo](live-server.pt.md), para que os visitantes acompanhem o jogador ao vivo.

Esta página pertence ao módulo **Canais de live**, desligado por padrão. Um administrador o liga em **Administração > Módulos**.

## Conteúdo

- [As plataformas](#as-plataformas)
- [Adicionando um canal](#adicionando-um-canal)
- [Trocando, ocultando e apagando um canal](#trocando-ocultando-e-apagando-um-canal)
- [Onde um canal aparece](#onde-um-canal-aparece)
- [Analisando os pedidos](#analisando-os-pedidos)
- [Bloqueando um jogador](#bloqueando-um-jogador)
- [Bom saber](#bom-saber)

## As plataformas

| Plataforma | Endereços aceitos | O link ao vivo abre |
|---|---|---|
| YouTube | `youtube.com/@handle`, `youtube.com/channel/UC…`, `youtube.com/c/nome`, `youtube.com/user/nome`, ou só `@handle` | `youtube.com/@handle/live`, a transmissão em andamento |
| Twitch | `twitch.tv/nome`, ou só `nome` | `twitch.tv/nome` |
| Kick | `kick.com/nome`, ou só `nome` | `kick.com/nome` |
| TikTok | `tiktok.com/@nome`, ou só `@nome` | `tiktok.com/@nome/live` |

Um jogador tem no máximo um canal em cada plataforma. O site guarda só o canal, nunca o endereço como foi digitado, então um link para um vídeo, para outro site ou com partes a mais é recusado ou reduzido ao canal.

## Adicionando um canal

1. Entre com a Steam e abra **Meus canais** no menu de configurações (a engrenagem), ou **Adicione seus canais** na sua própria página de jogador.
2. Clique em **Adicionar** ao lado da plataforma, cole o endereço do seu canal e clique em **Enviar para aprovação**.
3. A administração recebe uma notificação e confere o canal. Você recebe uma notificação com a resposta.

Enquanto um pedido aguarda, aquele canal não pode ser mudado de novo: peça uma vez e espere a resposta. As outras plataformas continuam livres, então você pode enviar um canal da Twitch e um do Kick ao mesmo tempo. **Remover** cancela um pedido que aguarda.

Um canal que outro jogador já usa, aprovado ou aguardando, é recusado.

## Trocando, ocultando e apagando um canal

Depois que um canal é aprovado, **Meus canais** mostra três botões:

- **Trocar**: envia um novo endereço. É um pedido que a administração aprova ou recusa, e o canal atual continua no site até o novo ser aprovado. Quando um pedido é recusado, **Meus canais** mostra o que foi recusado e o motivo, e o canal fica como estava.
- **Ocultar** e **Mostrar**: tiram o canal do site, ou o colocam de volta, na hora e sem perdê-lo. Não precisam de aprovação e funcionam a qualquer momento, mesmo com uma troca aguardando.
- **Remover**: exclui o canal na hora, junto com qualquer pedido sobre ele. Para mostrá-lo de novo, envie-o para aprovação outra vez.

## Onde um canal aparece

- **A página do jogador**: uma linha **Canais** na aba Geral, com um link para cada canal aprovado. Ela também aparece na página de um jogador sem estatísticas.
- **A página ao vivo**: enquanto o jogador está conectado, como sobrevivente, infectado ou espectador, o ícone e o @ de cada canal aparecem ao lado do nome, cortados depois de 14 caracteres, e um painel **Acompanhe ao vivo** à direita das mensagens do chat, abaixo delas no celular, convida os visitantes a acompanhar esses jogadores: uma linha para cada um, com a foto e o nome, e à direita um botão grande com o ícone de cada canal.

Um canal oculto, um canal aguardando a primeira aprovação e os canais de um jogador bloqueado não aparecem.

## Analisando os pedidos

**Administração > Canais de live** (`/admin/channels`) tem duas abas:

- **Pedidos**: o que aguarda resposta, os mais antigos primeiro, com a contagem na aba.
- **Canais**: todos os canais, os que aguardam primeiro.

Abra uma linha com o botão do olho. A janela mostra o jogador, o canal aprovado, o pedido com o novo endereço e a data, e a última recusa. Abra os links para conferir se o canal é do jogador e não tem nada impróprio, e clique em **Aprovar** ou **Recusar**. O motivo da recusa é opcional e o jogador o vê.

**Apagar o canal**, na mesma janela, tira um canal aprovado do site na hora, junto com qualquer pedido sobre ele, sem esperar pelo jogador. Use para um canal que passou a ter conteúdo impróprio. O jogador é avisado, com o motivo que você escrever.

Todo pedido novo envia uma notificação aos administradores, e toda resposta envia uma ao jogador.

## Bloqueando um jogador

Um jogador que fica enviando canais errados pode ser bloqueado: dê um [banimento](bans.pt.md) com **Mostrar canais de live** marcado. Enquanto o banimento durar:

- os canais do jogador somem da página do jogador e da página ao vivo;
- o jogador não pode enviar, trocar nem mostrar canais, e **Meus canais** mostra o motivo do banimento; ocultar e remover continuam funcionando;
- os administradores não recebem mais pedidos do jogador.

Os canais não são apagados: eles voltam quando o banimento termina ou é retirado.

## Bom saber

- O site não verifica se o canal está transmitindo naquele momento: ele mostra o canal enquanto o jogador está no servidor.
- Desligar o módulo esconde as páginas e os canais, e não apaga nada.
- Os canais fazem parte do [backup](backups-and-updates.pt.md).
