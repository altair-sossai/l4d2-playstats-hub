# Dúvidas e problemas

🌐 [English](faq.md) | **Português** | [Español](faq.es.md)

Dúvidas comuns de jogadores e administradores, e o que fazer quando algo não funciona. Os problemas da instalação em si também estão listados no fim de cada guia de instalação: [Linux](../install-linux.pt.md#se-algo-der-errado), [Docker](../install-docker.pt.md), e os do servidor de jogo em [Conectando um servidor de jogo](../game-server.pt.md).

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Para jogadores](#para-jogadores)
- [Para administradores](#para-administradores)
- [Resolvendo problemas](#resolvendo-problemas)

## Para jogadores

**Joguei uma partida e ela não está no ranking.**
Só as partidas ranqueadas contam. Uma partida é ranqueada quando a configuração e o tamanho do time dela se encaixam em uma regra de modo de jogo que conta, e ela tem mapas suficientes: com a regra padrão, 4v4 e pelo menos 2 mapas da mesma campanha em sequência, cada um de 3 minutos ou mais. Mapas avulsos, 1v1 e outros modos aparecem como **Casual**. A partida também só aparece depois que o último mapa dela é enviado, alguns segundos depois de o mapa terminar.

**Minha vitória contou como rage quit.**
Um jogador que estava no primeiro mapa da partida e não está no último mapa é contado como rage quit, mesmo que tenha voltado depois ou perdido a conexão. Veja [Ranking > Vitórias, derrotas, empates e rage quits](ranking.pt.md#vitórias-derrotas-empates-e-rage-quits). Quando um substituto entrou no lugar, um administrador pode [trocar o jogador](matches.pt.md#trocando-um-jogador).

**Entrei no meio de uma partida e não recebi a vitória.**
Vitórias e derrotas vão para os jogadores que estavam no primeiro mapa. Quem entrou depois ganha só os pontos de MVP e de tank wipe.

**Minha experiência não mudou depois de um empate.**
Um empate não dá vitória nem derrota, só os pontos de MVP e de tank wipe.

**Por que a minha experiência zerou?**
Começou uma nova temporada. A temporada passada fica no seletor de período do ranking e de **Mais > Jogadores** enquanto ela for do ano atual; para um ano anterior, escolha esse ano, ou abra a temporada pelo endereço dela.

**Meu nome está antigo ou errado.**
O site mostra um só nome em todo lugar: o nome que um administrador forçou; se não houver, o nome que você mais usou em todas as suas partidas, de todas as temporadas; se não houver, o seu nome Steam. Os seus outros nomes ficam em **Nomes anteriores**, na sua página. Para usar outro nome, peça em **Meu nome**, no menu de configurações: ele muda quando um administrador aprova o pedido. Veja [Jogadores > O nome do jogador](players.pt.md#o-nome-do-jogador).

**Como eu mostro o meu canal da Twitch, YouTube, Kick ou TikTok?**
Abra **Meus canais** no menu de configurações e envie o endereço do seu canal. Ele aparece na sua página e na página ao vivo enquanto você joga, depois que um administrador o aprova. Veja [Canais de live](streaming-channels.pt.md).

**Como eu ganho estrelas?**
Uma estrela para cada prêmio de MVP de SI e de MVP de CI em uma partida ranqueada. Veja [Loja de skins de armas > Estrelas](skin-shop.pt.md#estrelas).

**Minhas skins sumiram.**
Se o site faz o reembolso das skins no fim da temporada, as skins compradas são recolhidas quando começa uma nova temporada, e as estrelas voltam para você. Compre-as de novo. Presentes nunca são recolhidos.

**Comprei uma skin e não a vejo no jogo.**
Ela aparece a partir da próxima troca de mapa. No jogo, `!skin status` mostra o que você tem.

**O site diz que preciso de mais partidas para votar.**
O ranking da comunidade pede um número mínimo de partidas, contadas em todas as temporadas: 10 por padrão.

**A página do servidor ao vivo está atrasada em relação ao jogo.**
Ela fica cerca de 15 segundos atrás, de propósito. Um administrador muda o atraso em **Administração > Servidores de jogo > Página do servidor ao vivo**.

**Não vejo o sino das notificações.**
O sino aparece só depois que você entra. Veja [Notificações](notifications.pt.md).

**O número do sino não some.**
Ele conta as notificações que você ainda não abriu. Abra-as ou use **Marcar todas como lidas** no fim do sino. Notificações com mais de 90 dias são apagadas.

**Fui expulso do servidor com uma mensagem dizendo que estou banido.**
A mensagem diz o motivo, quando o banimento termina e o endereço da página dele no site, que explica o que aconteceu e mostra o momento quando a partida estava sendo transmitida. Ela aparece na primeira tentativa; você também acha o seu banimento em **Mais > Banimentos**. Banimentos não podem ser contestados pelo site; fale com os administradores da comunidade. Veja [Banimentos](bans.pt.md#para-jogadores).

**Fui expulso com "Este servidor está reservado para o jogo do campeonato".**
Um jogo do campeonato está sendo disputado nesse servidor, e só os jogadores das duas equipes e a equipe do campeonato podem entrar até o jogo terminar. Tente outro servidor do site. Veja [Como as regras funcionam](championships.pt.md#como-as-regras-funcionam).

**Não consigo enviar mensagem do site para o servidor durante um jogo do campeonato.**
O campeonato fecha o chat do site no servidor do jogo perto do horário de cada série, e a página ao vivo avisa. O chat do jogo continua aparecendo na página, e o chat do site abre de novo quando a série acaba, ou algumas horas depois da data dela. Veja [A página de uma série](championships.pt.md#a-página-de-uma-série).

**Como peço o banimento de um jogador?**
Na página do jogador, **Pedir banimento**. Você precisa estar logado e ter jogado com ou contra ele. Veja [Pedidos de banimento](ban-requests.pt.md#pedindo-um-banimento).

**O botão de pedir banimento está desativado.**
Passe o mouse sobre ele para ler o motivo: já existe um pedido aberto, você chegou ao limite de pedidos abertos, vocês nunca jogaram juntos, ou o jogador já está banido. Veja [Pedindo um banimento](ban-requests.pt.md#pedindo-um-banimento).

**Não consigo votar, comprar ou pedir algo, e a página diz que está pausado.**
A administração pausou para todos. O aviso diz quando reabre, se houver uma data.

## Para administradores

**Quero parar os votos do ranking da comunidade e manter o ranking no site.**
Use uma [pausa](pauses.pt.md) em vez de desligar o módulo. O mesmo vale para compras, pedidos de nome, pedidos de banimento, o chat e os comandos remotos.

**Para onde foram os banimentos do chat e os votantes bloqueados?**
Para **Administração > Banimentos**, com os outros banimentos. Escolha **Chat do site** ou **Votos da comunidade** na lista ao lado da busca. Veja [O que um banimento impede](bans.pt.md#o-que-um-banimento-impede).

**Como eu puno um jogador em um ranking que já terminou?**
Em [Moderação > Punições](moderation.pt.md#punições), adicione a punição com uma **Data da punição** dentro daquela temporada. Ela vale nessa temporada, no ano dela e em todo o período, e todos a veem na página do jogador. Revogue-a para devolver os pontos e mantê-la pública, ou oculte-a para que só os administradores a vejam.

**Como eu adiciono outro administrador?**
Em [Administração > Administradores](administration.pt.md#administradores), com o SteamID64 dele, um Steam ID como `STEAM_1:0:123` ou o link do perfil Steam, e o acesso: administrador do site, dos servidores de jogo ou dos dois. Se você não conseguir mais fazer login, use `playstats-hub add-admin <SteamID64>` no Linux.

**Como deixo alguém admin só dos servidores de jogo?**
Em [Administração > Administradores](administration.pt.md#administradores-dos-servidores-de-jogo), marque **Administrador dos servidores de jogo**, escolha as flags e deixe **Administrador do site** desmarcado. Esse jogador recebe as flags em todos os servidores e não vê a administração do site. O módulo **Administradores dos servidores** precisa estar ligado e os servidores precisam do plugin `l4d2_admins`.

**Como eu organizo um campeonato?**
Ligue **Campeonatos** em [Administração > Módulos](administration.pt.md#módulos) e crie o campeonato em **Administração > Campeonatos**: escolha o formato, adicione os participantes e as equipes e monte a primeira fase. Veja [Campeonatos > Para administradores](championships.pt.md#para-administradores).

**Os jogadores podem se inscrever sozinhos em um campeonato?**
Sim, quando você liga **Jogadores podem pedir para participar** na aba Formato do campeonato. Enquanto o status é Participantes e há vagas, a página dele tem um botão para os jogadores conectados pedirem uma vaga; cada pedido espera na aba Participantes até você aprovar ou recusar. Veja [Pedindo para participar](championships.pt.md#pedindo-para-participar).

**Onde um capitão administra a equipe?**
Na área do capitão do campeonato: entre com a Steam e clique no ícone de torre ao lado da sua foto no topo, ou em **Abrir a área do capitão** na página do campeonato. Lá o capitão e o vice-capitão escolhem os jogadores de um draft quando é a vez deles, enviam um novo nome, sigla ou bandeira para a aprovação da administração, escolhem o vice-capitão, propõem e aceitam datas, vetam e escolhem campanhas. Veja [A área do capitão](championships.pt.md#a-área-do-capitão).

**O que acontece quando um capitão não veta ou não escolhe a campanha?**
Com **Sortear os vetos e as campanhas que os capitães não escolherem a tempo** ligado, no painel Prazos dos capitães da aba Formato (ligado por padrão), o site sorteia os vetos que faltarem 72 horas antes da data da série e as campanhas que faltarem 24 horas antes dela; os dois prazos podem ser mudados. A área do capitão mostra a cada equipe até quando ela pode escolher. Veja [Como as regras funcionam](championships.pt.md#como-as-regras-funcionam).

**Um jogo do campeonato foi disputado fora do nosso servidor.**
Na aba Jogos do campeonato, em **Administração > Campeonatos**, clique no botão do jogo e escolha **Digitar o resultado**. O jogo conta na classificação e na chave, mas não tem estatísticas.

**Como termina um jogo sem o finale?**
Quando chegam as estatísticas do mapa anterior ao finale, como o quarto mapa de Dark Carnival. Só uma campanha de cinco mapas ou mais perde o finale: uma campanha de quatro mapas ou menos, como Dead Center ou The Passing, é jogada inteira. Desmarque **Os jogos são disputados com o finale** no painel Jogos da aba Formato para o campeonato inteiro, ou escolha **Com o finale** ou **Sem o finale** para uma série na janela dela, na aba Jogos. Veja [Jogos e resultados](championships.pt.md#jogos-e-resultados).

**Um administrador foi expulso do servidor de um jogo do campeonato.**
Com **Só os participantes podem entrar no servidor** ligado, só os jogadores das duas equipes e a equipe da aba Equipe do campeonato podem entrar; ser administrador do site não basta. Adicione a pessoa à equipe na aba [Servidor](championships.pt.md#servidor).

**Como eu adiciono um segundo servidor de jogo?**
Em [Administração > Servidores de jogo](administration.pt.md#servidores-de-jogo). Cada servidor recebe o próprio token. Os resultados dos jogadores se somam entre todos os servidores.

**Perdi o token de um servidor de jogo.**
O site não guarda a chave. Abra a página do servidor e clique em **Gerar uma nova chave**, depois coloque o novo token na configuração do servidor de jogo.

**Mudei os modos de jogo e as partidas antigas não mudaram.**
As regras valem para os arquivos novos. Use **Reprocessar todas as partidas** na [visão geral](administration.pt.md#visão-geral).

**Mudei os pontos e todas as temporadas mudaram.**
É o esperado: os rankings são calculados a partir das partidas com os pontos atuais. As temporadas não têm uma cópia congelada.

**Posso mudar a duração da temporada no meio de uma temporada?**
Sim. A temporada atual mantém as datas dela; a nova duração vale a partir da próxima.

**Tem como remover uma partida?**
Sim. Na página da partida, **Excluir a partida** exclui todos os mapas dela; na página de um mapa, o menu **Excluir** exclui só aquele mapa ou a partida inteira. O ranking e os jogadores são recalculados, e não dá para desfazer. Uma partida que é o resultado de um jogo de campeonato precisa sair do jogo antes. Veja [Excluindo um mapa ou uma partida](matches.pt.md#excluindo-um-mapa-ou-uma-partida). Para corrigir um resultado errado, [edite o placar do mapa](matches.pt.md#editando-o-placar-de-um-mapa).

**Um substituto entrou e o jogador que saiu levou rage quit. Dá para corrigir?**
Sim. Na página de cada mapa que o jogador que saiu jogou, use o lápis ao lado do nome dele para colocar o substituto no lugar. A partida e o ranking são recalculados. Veja [Trocando um jogador](matches.pt.md#trocando-um-jogador).

**Como eu importo os dados do meu site antigo?**
A migração de dados é um programa separado, fora deste repositório, que envia os arquivos de estatísticas antigos pelo mesmo caminho que os plugins usam. Veja [o roadmap](../roadmap.pt.md#migração-de-dados) e, para os comandos usados no l4d2.com.br, [Traga os dados do site antigo](../switch-from-old-site.pt.md#traga-os-dados-do-site-antigo).

**Posso rodar duas cópias do site atrás de um balanceador de carga?**
Não. A partida ao vivo fica na memória de um processo só. Rode uma cópia.

**Quem vê as contas relacionadas de um jogador?**
Todo mundo, por padrão, como no site antigo. [Configurações > Privacidade](administration.pt.md#privacidade) pode restringi-las aos administradores. O aviso no chat do jogo é uma configuração separada do plugin, `gameinfo_related_accounts_chat`.

**Os visitantes ainda veem a página antiga por um momento.**
As páginas de quem não entrou com a Steam (ranking, jogadores, partidas, ranking da comunidade e o painel do jogo) ficam guardadas por até 60 segundos, para que muitos visitantes e buscadores custem pouco. Novos arquivos de estatísticas, configurações, punições e o reprocessamento as atualizam na hora; outras mudanças, como votos da comunidade, avatares ou nomes de jogadores, aparecem em até um minuto. Jogadores logados e administradores sempre veem a página atual.

**Um banimento dado com sm_ban não aparece na página de Banimentos.**
O servidor precisa do plugin `l4d2_bans` e o módulo Banimentos precisa estar ligado. Banimentos por endereço IP (`sm_banip`) não são guardados. Um banimento enviado com o site fora do ar é enviado de novo a cada minuto enquanto o servidor roda. Veja [Banimentos > Banimentos dados no jogo](bans.pt.md#banimentos-dados-no-jogo).

**Um administrador escolhido no site não tem direitos no servidor.**
O servidor precisa do plugin `l4d2_admins` e o módulo **Administradores dos servidores** precisa estar ligado. Uma mudança chega aos servidores na hora com o módulo do servidor ao vivo, ou em até cinco minutos sem ele. Rode `sm_playstats_admins_sync` no console do servidor para ler a lista agora, e `sm_who` para ver as flags dos jogadores no servidor. Veja [Administradores dos servidores de jogo](administration.pt.md#administradores-dos-servidores-de-jogo).

**Desbani um jogador no site e o servidor ainda o recusa.**
O desbanimento chega aos servidores pelo módulo do servidor ao vivo. Com ele desligado, rode `sm_playstats_ban_sync <SteamID64>` no console do servidor, ou `removeid` com o Steam ID. Desde a versão 1.0.1, o `l4d2_bans` guarda os banimentos na memória e não grava mais o `cfg/banned_user.cfg`, então o `writeid` não é necessário.

## Resolvendo problemas

| O que você vê | O que fazer |
|---|---|
| Toda página leva para a página de configuração | A configuração não foi concluída. Faça login com a conta de administrador e conclua. Veja [Configuração inicial](first-run.pt.md). |
| O código de configuração é recusado | Copie de novo: `playstats-hub setup-code`, ou `docker compose logs hub \| grep "setup code"`. Ele só funciona até o primeiro administrador fazer login. |
| O servidor de jogo fica em **Aguardando a primeira conexão** | Confira as duas linhas no `cfg/playstats.cfg` e a linha `exec playstats.cfg` no `cfg/server.cfg` (ou as duas linhas no `cfg/server.cfg`), se o `l4d2_playstats_sync.smx` está em `addons/sourcemod/plugins/optional/` e é carregado no `cfg/server.cfg` e no `cfg/sharedplugins.cfg` e se o servidor de jogo consegue alcançar o endereço do site. Rode `sm_playstats_test` no console do servidor. |
| O servidor de jogo mostra **Chave inválida** | O token na configuração do servidor de jogo não é o atual. Copie o token completo de novo, ou gere uma nova chave. |
| Conectado, mas nenhum arquivo de estatísticas chega | Confira **Gravação de estatísticas ativada** na lista de verificação (`sm_stats_writestats 1`), e se um mapa foi jogado até o fim. Com `l4d2_server_id` definido, o servidor de jogo precisa do `l4d2_playstats` do l4d2-zone-server, que grava na pasta desse servidor. |
| Um alerta vermelho diz que o servidor de jogo informa outro identificador em `l4d2_server_id` | O `l4d2_server_id` não é o identificador do token desse servidor de jogo. Corrija o arquivo de configuração dele: dois servidores de jogo que dividem uma instalação podem estar com os arquivos trocados, o que mistura as estatísticas. Veja [Vários servidores de jogo em uma instalação](../game-server.pt.md#vários-servidores-de-jogo-em-uma-instalação). |
| As partidas chegam, mas são todas **Casual** | Nenhuma regra de modo de jogo as conta. A visão geral avisa sobre configurações sem regra. Veja [Modos de jogo](game-modes-and-campaigns.pt.md#modos-de-jogo). |
| Uma campanha personalizada gera uma partida por mapa | A campanha não está na lista, e mapas desconhecidos só são juntados quando vêm um depois do outro em até 2 horas. [Adicione a campanha](game-modes-and-campaigns.pt.md#campanhas) e depois reprocesse. |
| A página do servidor ao vivo está vazia | O módulo do servidor ao vivo precisa estar ligado, o `l4d2_gameinfo_sync` precisa estar carregado e precisa haver uma partida em andamento. Depois de reiniciar o site, espere a próxima atualização do servidor de jogo. |
| O `!ranking` abre um painel vazio | O jogo não consegue abrir o endereço HTTPS. Defina `playstats_ingame_url` com um endereço HTTP simples do site. Veja [O ranking dentro do jogo](../game-server.pt.md#o-ranking-dentro-do-jogo). |
| Os avatares não carregam | Eles são baixados em segundo plano. Espere alguns minutos, ou defina uma chave da Steam Web API em [Configurações](administration.pt.md#site). |
| Os jogadores foram deslogados depois de mudar o site de lugar | A pasta `keys` não foi copiada. Eles só precisam fazer login de novo. |
| As imagens das skins não carregam | As miniaturas das skins que vêm com o hub são servidas pelo site. Para as fotos, e para as miniaturas de skins adicionadas depois, confira **Endereço dos assets** nas [configurações da loja](skin-shop.pt.md#configurações-da-loja); em branco, o site usa o endereço do servidor atual. |
| Uma página mostra **Página não encontrada** | O endereço está errado, ou o módulo dela está desligado. Veja [Módulos](administration.pt.md#módulos). |
| Uma página mostra **Algo deu errado** | O site encontrou um erro inesperado. Os detalhes estão no log: `playstats-hub logs`, ou `docker compose logs hub`. |
| Atrás de um proxy reverso, o site vê `http` em vez de `https`, ou o endereço do proxy em vez do visitante | O proxy não está na mesma máquina, então o site ignora os cabeçalhos que ele repassa. Adicione o endereço ou a rede dele em `Hub__TrustedProxies`. Veja [Instalando com Docker > Configuração](../install-docker.pt.md#configuração). |
| O `docker compose ps` mostra o contêiner como `unhealthy` | O site não responde `/api/ping` na própria porta. Leia `docker compose logs hub` e confira se `ASPNETCORE_URLS` ainda tem um endereço `http`. |
