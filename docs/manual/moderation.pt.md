# Moderação

🌐 [English](moderation.md) | **Português** | [Español](moderation.es.md)

As ferramentas que um administrador tem para lidar com os jogadores: punições no ranking, banimentos do chat do site, comandos enviados a um servidor de jogo e as contas que compartilham um endereço.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Punições](#punições)
- [Chat do site](#chat-do-site)
- [Comandos remotos](#comandos-remotos)
- [Conexões de jogadores](#conexões-de-jogadores)
- [Nomes forçados](#nomes-forçados)

## Punições

Uma punição tira pontos de experiência de um jogador. Ela tem uma data e vale em todo ranking que contém essa data: a temporada, o ano e todo o período.

Abra **Administração > Punições** (`/admin/punishments`). A página mostra quantas punições estão em vigor e quanta experiência elas tiram, uma busca por nome, Steam ID ou motivo, e duas abas: **Em vigor** e **Removidas**.

Para punir um jogador:

1. Clique em **Adicionar**, ou em **Punir** ao lado de **Punição** na página do jogador, que abre o mesmo formulário com o jogador preenchido.
2. Escolha o jogador pelo Steam ID, pelo link do perfil ou pelo botão de busca. O botão de lista ao lado abre as partidas mais recentes: escolha uma e depois o jogador entre os que jogaram nela, e a **Partida** e a **Data da punição** também são preenchidas.
3. Digite a **Experiência perdida**, de 1 a 10000. O padrão vem de [Configurações > Pontos do ranking](administration.pt.md#pontos-do-ranking).
4. Escolha a **Data da punição**: quando ela aconteceu, que não pode estar no futuro. A punição conta só nos rankings que contêm essa data, então uma data passada pune em um ranking que já terminou.
5. Escolha o **Motivo**: **Rage quit (RQ): abandonou a partida**, **Jogador sendo tóxico**, ou **Outros** para escrever o seu, com até 300 caracteres. Todos o leem na página do jogador, no idioma do administrador que salvou.
6. Se quiser, digite o número da **Partida** em que aconteceu.

Os rankings são calculados de novo e o jogador recebe uma notificação.

- Várias punições se somam. A experiência de um jogador nunca fica abaixo de zero.
- **Detalhes** mostra quem aplicou a punição e quando, quem a alterou por último e a partida.
- **Editar** altera os pontos, a data, o motivo ou a partida de uma punição em vigor. Uma nova data leva a punição para os rankings que contêm essa data.

Uma punição pode sair dos rankings de três formas. Todas devolvem os pontos:

| Ação | O que acontece |
| --- | --- |
| **Revogar** | Ela continua na página do jogador, marcada como **Revogada**, com o motivo e quem a revogou. |
| **Ocultar** | Só os administradores a veem, na aba **Removidas** e na página do jogador. |
| **Excluir** | Ela é apagada de vez. Não dá para desfazer. |

Uma punição revogada ainda pode ser ocultada ou excluída, e uma oculta pode ser excluída.

As punições precisam do módulo de ranking.

## Chat do site

Com o módulo de chat do site ligado, os jogadores logados podem escrever no chat de um servidor de jogo pela [página do servidor ao vivo](live-server.pt.md#escrevendo-no-chat-pelo-site). **Administração > Chat do site** tem duas abas:

- **Últimas mensagens no chat** lista quem escreveu no chat do site na última hora, com a última mensagem. **Banir** abre a [janela de banir](bans.pt.md#o-que-um-banimento-impede) com o jogador e **Escrever no chat do site** escolhidos.
- **Limites** define os segundos entre duas mensagens quaisquer num servidor de jogo (15 por padrão), os segundos entre duas mensagens do mesmo jogador (30) e o máximo de caracteres por mensagem (200, que também é o máximo que o chat do jogo aceita). 0 desliga um limite, e os administradores não estão sujeitos a eles. A mesma aba [pausa](pauses.pt.md) as mensagens.

Os jogadores banidos do chat ficam na [página de banimentos](bans.pt.md#para-administradores), com os outros banimentos. O jogador banido vê o motivo e o fim no lugar da caixa de chat. Um banimento vale para o chat do site de todos os servidores de jogo e não silencia o jogador dentro do jogo; isso é feito com as ferramentas do servidor de jogo.

Um campeonato também pode fechar o chat do site no servidor do seu jogo perto da data de cada série, para todos menos os administradores, com **Fechar o chat do site no servidor** na aba [Servidor](championships.pt.md#servidor) dele. Isso fecha só aquele servidor, enquanto a [pausa](pauses.pt.md) das mensagens fecha todos.

## Comandos remotos

Com o módulo de comandos remotos ligado, os administradores podem enviar comandos do SourceMod pelo site a um servidor de jogo, sem RCON.

![Os comandos remotos e o registro de auditoria](../images/pt/admin-remote-commands.webp)

1. Clique em **Enviar um comando** e escolha o servidor.
2. Digite o comando: `sm_command`, `!command` ou `/command`, com os argumentos. `!forcestart` e `/forcestart` são enviados como `sm_forcestart`. Um comando não pode conter `;` e tem no máximo 256 caracteres.
   Ou clique no botão do terminal ao lado da caixa: ele lista os comandos do terminal da página ao vivo com o que cada um faz e pede cada argumento passo a passo (modo de jogo, campanha, time, duração, motivo; o nome do jogador é digitado, já que esta página não lista quem está conectado). O comando montado preenche a caixa, e você ainda pode editá-lo antes de enviar.
3. Clique em **Enviar**.

O comando entra em uma fila. O servidor de jogo pede ao site os comandos da fila na próxima verificação e executa o comando. Se nenhum servidor de jogo o pegar nos minutos definidos na aba **Página do servidor ao vivo** de [Administração > Servidores de jogo](administration.pt.md#servidores-de-jogo) (5 por padrão), ele é descartado.

Todo comando fica registrado no **Registro de auditoria**: o comando, o administrador, o servidor, quando foi enviado e se foi entregue ao servidor de jogo, e quando. O registro mostra 50 comandos por página, os mais recentes primeiro, e os contadores mostram quantos comandos foram enviados e quantos foram entregues no total. O registro também lista os comandos que o site envia sozinho a cada servidor de jogo: `sm_aac sync` depois de uma alteração nas [Configurações do Anti-Cheat](anti-cheat.pt.md#para-administradores), `sm_playstats_ban_sync` depois que um [banimento](bans.pt.md) dos servidores de jogo é dado, alterado ou retirado, e `sm_playstats_admins_sync` depois de uma alteração na página [Administradores](administration.pt.md#administradores). Esses são enviados mesmo com este módulo desligado, desde que o módulo do [servidor ao vivo](live-server.pt.md) esteja ligado.

Os administradores também podem enviar um comando pela caixa de chat da página do servidor ao vivo, e o botão **Terminal** de lá ajuda a montar um.

## Conexões de jogadores

Com o módulo do servidor ao vivo ligado, os servidores de jogo informam o endereço de onde cada jogador se conecta. **Administração > Conexões de jogadores** encontra as contas que se conectaram do mesmo endereço que um jogador, o que muitas vezes indica uma segunda conta.

![As contas que compartilham um endereço com um jogador](../images/pt/admin-player-connections.webp)

Digite o Steam ID ou o link do perfil do jogador e clique em **Buscar**, ou clique no botão de jogador ao lado do campo e escolha na [busca de jogadores](administration.pt.md#a-busca-de-jogadores); a busca é feita assim que você escolhe. A página mostra:

- quantas conexões o jogador tem e quantas outras contas usaram o mesmo endereço;
- cada conta, com o Steam ID dela (o SteamID64 aparece ao passar o mouse), quando foi vista pela primeira e pela última vez, e quantas conexões ela tem.

O endereço em si nunca aparece. Conexões com mais de três meses são excluídas.

As mesmas contas aparecem na página do jogador como [Contas relacionadas](players.pt.md#contas-relacionadas), para todo visitante ou só para administradores, conforme [Configurações > Privacidade](administration.pt.md#privacidade).

### Incluindo as contas relacionadas

Quando você adiciona um jogador a uma lista do site, o site verifica se a conta tem contas relacionadas: outras contas Steam que se conectaram pelo mesmo endereço, geralmente contas alternativas da mesma pessoa. Se alguma delas ainda não está nessa lista, a janela **Contas relacionadas** abre antes de salvar. Ela mostra cada conta com a foto, o nome, o Steam ID, quando foi vista por último e quantas conexões tem, e pergunta se deve incluí-las também:

- **Sim, incluir também** salva o jogador e as contas marcadas de uma vez só. Todas as contas começam marcadas; desmarque uma para deixá-la de fora.
- **Não, só esta conta** salva apenas o jogador que você escolheu.
- Fechar a janela volta para a janela anterior sem salvar nada.

As contas que já estão na lista aparecem esmaecidas, com uma etiqueta como **Já banido**, e não são alteradas. Sem contas relacionadas, ou com todas elas já na lista, nada é perguntado. A janela aparece ao:

- banir um jogador, seja o que for que o [banimento impede](bans.pt.md#o-que-um-banimento-impede): as contas relacionadas recebem as mesmas opções, o mesmo fim e o mesmo motivo;
- adicionar um [nome forçado](#nomes-forçados): elas recebem o mesmo nome (editar um nome que já está na lista não pergunta);
- bloquear um votante do [ranking da comunidade](community-ranking.pt.md#para-administradores), por qualquer botão **Bloquear**: com **Bloquear e excluir os votos**, os votos delas também são excluídos;
- adicionar um jogador a uma [lista do Anti-Cheat](anti-cheat.pt.md#para-administradores).

Depois de um bloqueio ou de um nome forçado, a mensagem na página diz quantas contas relacionadas foram incluídas. O site só inclui contas que realmente compartilham um endereço com o jogador. A lista de administradores não pergunta de propósito: compartilhar um endereço não prova que duas contas são da mesma pessoa, e um administrador é sempre escolhido um a um.

## Nomes forçados

**Administração > Nomes forçados** guarda uma lista de jogadores que sempre devem usar um nome fixo.

- No site, o nome forçado substitui o nome do jogador em todos os lugares: os rankings, a página do jogador, as partidas e suas estatísticas, o servidor ao vivo, o chat, o ranking da comunidade e a administração. A busca de jogadores também encontra o jogador pelo nome forçado. Os nomes usados antes continuam na lista de nomes anteriores.
- Nos servidores de jogo, o plugin `l4d2_forced_names` troca o nome do jogador quando ele entra e toda vez que ele muda de nome. Com `l4d2_forced_names_hub 1`, o plugin lê esta lista no começo de cada round e junta com o arquivo `configs/forced_names.cfg`; quando os dois têm o mesmo jogador, vale o nome do site.
- Durante um campeonato, a lista lida pelos servidores de jogo pode levar a sigla da equipe na frente do nome, como `SIGLA | Nome`, perto da data de cada série. Isso é ligado nas [configurações do campeonato](championships.pt.md#configurações) e só muda os nomes nos servidores de jogo.

![Os nomes forçados](../images/pt/admin-forced-names.webp)

A lista mostra 20 jogadores por página e tem busca por nome ou Steam ID. **Adicionar** abre uma janela com o jogador (em qualquer formato de Steam ID, ou escolhido na busca de jogadores) e o nome; **Editar** muda o nome de um jogador que já está na lista, e **Remover** tira o jogador depois de uma confirmação. Ao adicionar, se o jogador tem [contas relacionadas](#incluindo-as-contas-relacionadas), o site pergunta se deve dar o mesmo nome a elas. **Importar** recebe o conteúdo de um arquivo `forced_names.cfg`: cada linha com um Steam ID e um nome entre aspas é adicionada, ou atualiza o nome que já está na lista, e uma mensagem diz quantos foram adicionados, atualizados e ignorados.

![Adicionando um nome forçado](../images/pt/admin-forced-names-add.webp)

![Importando um arquivo forced_names.cfg](../images/pt/admin-forced-names-import.webp)

Os nomes forçados fazem parte do cadastro de jogadores do site: cada um fica guardado no perfil do jogador, com quem o definiu e quando, e adicionar, editar ou remover um muda o [nome do jogador](players.pt.md#o-nome-do-jogador) em todas as páginas na hora. A página, a importação e a lista lida pelos servidores de jogo funcionam como antes.

Os servidores de jogo leem a lista em `GET <site>/api/forced-names` com o token deles, como descrito em [Conectando um servidor de jogo](../game-server.pt.md).

### Pedidos de nome

Um jogador que entrou com a Steam pede um novo nome em **Meu nome**, no menu de configurações no topo, ou em **Trocar nome**, ao lado do nome na própria página. A página lista os pedidos do jogador com o status de cada um; **Pedir um novo nome** abre uma janela com o nome, e **Cancelar o pedido** retira um pedido que está aguardando. Um jogador tem um pedido aguardando por vez, e pode pedir de novo depois da resposta.

Os administradores são [avisados](notifications.pt.md) e respondem na aba **Pedidos de nome** de **Nomes forçados**, com 20 pedidos por página, os que estão aguardando primeiro e a mesma busca. **Aprovar** coloca o jogador na lista de nomes forçados com o nome pedido, e **Recusar** mantém o nome atual. Os dois pedem confirmação, e o jogador é avisado. O nome só muda depois da aprovação.

