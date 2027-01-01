# Plugins do servidor de jogo

🌐 [English](README.md) | **Português** | [Español](README.es.md)

Os quatorze plugins do SourceMod que conectam um servidor de Left 4 Dead 2 ao L4D2 PlayStats Hub. Para instalá-los, copie tudo o que está dentro da pasta `left4dead2` deste diretório (ou do zip da release) para a pasta `left4dead2` do seu servidor de jogo e depois defina dois valores em `cfg/playstats.cfg`. Para um passo a passo guiado, do cadastro do servidor no site até a primeira partida, veja [Conectando um servidor de jogo](../docs/game-server.pt.md).

## Conteúdo

- [O que há nesta pasta](#o-que-há-nesta-pasta)
- [Os plugins](#os-plugins)
- [Requisitos](#requisitos)
- [Instalação](#instalação)
- [Configurações](#configurações)
- [Modos de partida do L4D2 Competitive Rework](#modos-de-partida-do-l4d2-competitive-rework)
- [Atualização](#atualização)
- [Arquivos de skins de armas e de patentes](#arquivos-de-skins-de-armas-e-de-patentes)
- [Comandos](#comandos)
- [Verificando a instalação](#verificando-a-instalação)
- [Solução de problemas](#solução-de-problemas)
- [O que os plugins chamam](#o-que-os-plugins-chamam)
- [Compilação](#compilação)
- [Testado em um servidor de jogo](#testado-em-um-servidor-de-jogo)
- [Licença](#licença)

## O que há nesta pasta

A pasta `left4dead2` tem a mesma estrutura da pasta do jogo de um servidor, então cada arquivo cai no seu lugar quando você a copia:

```text
plugins/
├── left4dead2/                      copie o que está dentro para a pasta left4dead2 do servidor
│   ├── addons/sourcemod/
│   │   ├── plugins/                 l4d2_gameinfo_sync, l4d2_weapon_skins, l4d2_bans e l4d2_admins (.smx)
│   │   │   └── optional/            os outros nove (.smx), carregados pelos modos de partida
│   │   ├── scripting/               os fontes (.sp) e os arquivos include para compilá-los
│   │   ├── translations/            textos do chat: inglês, pt, es, chi e zho
│   │   └── configs/weapon_skins.cfg as armas e skins que o plugin de skins conhece
│   ├── materials/sprites/           os ícones das patentes (patent_<level>_v02.vmt e .vtf)
│   └── cfg/playstats.cfg            suas configurações: o único arquivo que você edita
├── build.ps1, build.sh              compilam os plugins em left4dead2/addons/sourcemod/plugins e na pasta optional dela
├── README.md, LICENSE, NOTICE.md    este guia e a licença (não vão para o servidor)
```

A pasta do jogo do servidor é a que tem `gameinfo.txt`, `addons/` e `cfg/` dentro, por exemplo `/home/steam/l4d2/left4dead2/` ou `C:\l4d2\left4dead2\`.

Os arquivos `.smx` do repositório são sempre o resultado da compilação dos fontes ao lado deles: todo push verifica isso (veja [Compilação](#compilação)).

## Os plugins

| Plugin | O que faz | Módulo do site | Precisa de |
|---|---|---|---|
| `l4d2_playstats_sync` | Avisa o site a cada 30 segundos que o servidor está no ar e envia os arquivos de estatísticas gravados pelo `l4d2_playstats`. Tem o comando `sm_playstats_test`. Todo servidor precisa dele. | Sempre ativo | REST in Pawn |
| `l4d2_gameinfo_sync` | Envia a partida ao vivo: configuração, rodada, placar, jogadores, eventos e chat. Traz o chat do site para o jogo e executa os comandos enviados pelo site. | Servidor ao vivo, Chat do site, Comandos remotos | REST in Pawn, left4dhooks |
| `l4d2_ranking` | Abre a página do ranking dentro do jogo com `!ranking` e a página de comandos com `!comandos` ou `!commands`, e o ranking sozinho para os jogadores que entram antes de uma partida começar. | Ranking | REST in Pawn, left4dhooks |
| `l4d2_show_patent_icon` | Mostra o ícone da patente de cada jogador acima da cabeça antes de uma partida começar. | Ranking | REST in Pawn, left4dhooks, os sprites das patentes |
| `l4d2_weapon_skins` | Aplica as skins de armas que os jogadores compraram na loja. | Loja de skins de armas | REST in Pawn, os modelos e materiais das skins |
| `l4d2_bans` | Envia ao site os banimentos dados no servidor (`sm_ban`, `sm_addban`, votações, outros plugins) e o `sm_unban`, consulta o site sobre cada jogador que se conecta e expulsa os banidos. Os banimentos que ele aplica ficam na memória do servidor: desde a 1.0.1 ele não roda mais o `writeid`, então não reescreve o `cfg/banned_user.cfg`. Em vários servidores de jogo que dividem uma instalação, deixe o `cfg/banned_user.cfg` vazio: os banimentos são conferidos no site toda vez que um jogador se conecta. | Banimentos | REST in Pawn |
| `l4d2_server_redirect` | Quando os dois times estão completos e jogadores suficientes esperam como espectadores, avisa os espectadores no chat sobre outro servidor do site com vagas, com o comando `connect` para entrar nele. | Servidor ao vivo | REST in Pawn |
| `l4d2_admins` | Lê do site os administradores dos servidores de jogo quando o mapa começa, a cada cinco minutos e no `sm_playstats_admins_sync`, e dá a cada um as flags do SourceMod e a imunidade, somadas às do `admins_simple.ini`. Guarda uma cópia em `addons/sourcemod/data/l4d2_admins_<porta>.txt` e a usa enquanto o site não responde. | Administradores dos servidores | REST in Pawn |
| `l4d2_shared_queue` | A fila de jogadores do `l4d2_queue` (do [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server)), com uma só fila guardada pelo site para todos os servidores de jogo: os jogadores entram no fim conforme conectam, os vencedores de um jogo voltam para o começo e os perdedores para o fim, os times são montados a partir da fila no início de um novo jogo, e `!fila` e `!vaga` funcionam como antes. Durante um jogo de campeonato ele não mexe nos times (desde a 1.1.0). Cada servidor mostra e usa só os próprios jogadores, na ordem da fila compartilhada. Substitui o `l4d2_queue`: nunca carregue os dois. | Fila compartilhada | REST in Pawn, left4dhooks, readyup |
| `l4d2_championship_access` | Reserva o servidor de um jogo de campeonato aos jogadores das duas equipes da série e à equipe do campeonato, enquanto o site diz isso: qualquer outra pessoa é expulsa com "Este servidor está reservado para o jogo do campeonato.", inclusive quem já estava no servidor. Só para um campeonato com **Só os participantes podem entrar no servidor** ligado. Quando o site para de responder durante o jogo, o servidor continua reservado por até 10 minutos (desde a 1.1.1). Também coloca o servidor no primeiro mapa do primeiro jogo da série (desde a 1.1.0). | Campeonatos | REST in Pawn, left4dhooks |
| `l4d2_broadcast_accounts` | Lê do site a conta de transmissão deste servidor, a conta Steam que transmite as partidas dele de dentro do jogo como espectadora (**Conta de transmissão (opcional)** na página do servidor, na administração), quando o mapa começa, quando o servidor sai da hibernação e a cada cinco minutos. Ele diz aos outros plugins qual cliente é essa conta, para que o `l4d2_shared_queue` (1.2.0) e o `l4d2_server_redirect` (1.3.0) a deixem de fora. Desde a 1.1.0 ele também protege a conta: dá a ela uma entrada entre os admins do SourceMod sem nenhuma permissão e com imunidade 101, acima da maior que o site dá a um administrador (100), de modo que `sm_kick`, `sm_ban`, `sm_votekick`, `sm_voteban` e todo comando que respeita a imunidade a recusam como alvo, e o `sm_kickspecs` dos modos de partida a deixa no servidor; e bloqueia a votação de kick do jogo (`callvote Kick`) contra ela. Um admin root e o console do servidor ainda conseguem removê-la. Desde a 1.2.0 ele mantém a conta entre os espectadores, devolvendo-a na hora quando um comando ou outro plugin a move para um time, e a desconecta depois que ela fica como único jogador no servidor por `l4d2_broadcast_alone_timeout` segundos, para o servidor ficar vazio. Guarda uma cópia em `addons/sourcemod/data/l4d2_broadcast_accounts_<porta>.txt` e a usa enquanto o site não responde. Só para um servidor com conta de transmissão. | Nenhum | REST in Pawn |
| `l4d2_clip` | O `!clip` guarda o momento da partida como um clipe do jogador no site: um trecho da transmissão ao vivo do servidor no YouTube. O texto depois do comando é a descrição, e o `/clip` não mostra o comando no chat. O site decide quem pode usar, a duração do clipe e os limites, e o jogador lê a resposta no chat. Com o `l4d2_broadcast_accounts` carregado, ele também diz ao site quem a transmissão estava mostrando. | [Clipes](../docs/modules.pt.md#clipes) | REST in Pawn |
| `l4d2_abandon` | Observa quem deixa uma partida em andamento. Quem não volta a tempo é enviado ao site, que tira a experiência e bane. Uma queda de conexão tem mais tempo, e expulsões, falhas do servidor, substitutos e partidas já desfalcadas ou encerradas não contam. O `!sub` pede um substituto, o `!accept` entra no lugar e o `!endmatch` vota para encerrar a partida. Ele deixa os jogos de campeonato de fora. | [Abandonos de partida](../docs/modules.pt.md#abandonos-de-partida) | REST in Pawn, left4dhooks, `readyup` |
| `l4d2_incidents` | Soma o dano de cada jogador no próprio time na rodada, também em quem está caído: avisa na tela e, no limite, os tiros dele param de ferir o time. Envia ao site cada um desses casos e cada morte ou queda sem ninguém por trás, com os tiros, os últimos contatos com os infectados, o caminho, os jogadores e o chat em torno do momento. | [Ocorrências](../docs/modules.pt.md#ocorrências) | REST in Pawn, left4dhooks, `readyup` |

Só o `l4d2_playstats_sync` é obrigatório. Cada um dos outros funciona sem os demais; apague o `.smx` de um plugin que você não quer antes de copiar a pasta, ou depois.

## Requisitos

| O quê | Usado por | Vem com o L4D2 Competitive Rework | Onde conseguir |
|---|---|---|---|
| Servidor dedicado de Left 4 Dead 2 | Todos | Não | SteamCMD, app 222860 |
| Metamod:Source e SourceMod 1.12 | Todos | Sim | <https://www.sourcemod.net/downloads.php?branch=stable> |
| Extensão REST in Pawn 1.3 (`rip.ext`) | Os quatorze | **Não, você adiciona** | <https://github.com/ErikMinekus/sm-ripext/releases> |
| Left 4 DHooks Direct (`left4dhooks`) | `l4d2_gameinfo_sync`, `l4d2_ranking`, `l4d2_show_patent_icon`, `l4d2_shared_queue`, `l4d2_championship_access`, `l4d2_abandon`, `l4d2_incidents` | Sim | <https://github.com/SilvDev/Left4DHooks/releases> |
| `l4d2_playstats` | Os arquivos de estatísticas que o `l4d2_playstats_sync` envia | Sim, em `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `readyup`, `pause`, `l4d_boss_percent`, `l4d2_hybrid_scoremod` ou `l4d2_hybrid_scoremod_zone`, `l4d2_skill_detect` | Opcionais: dados extras ao vivo no `l4d2_gameinfo_sync` (ready-up, pausas, porcentagens dos chefes, bônus, skeets e outros eventos) | Sim, em `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `l4d2_mix`, `l4d2_anti_cheat` | Opcionais: o evento "mix iniciado" e o status do anti-cheat no `l4d2_gameinfo_sync`; o `l4d2_mix` também impede o `l4d2_shared_queue` de montar os times durante um mix | Não | [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server) |
| `readyup` | `l4d2_shared_queue`, `l4d2_abandon`, `l4d2_incidents` | Sim, em `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| `lerpmonitor` | Opcional: o `l4d2_shared_queue` deixa fora dos times os jogadores com lerp fora de `sm_min_lerp` e `sm_max_lerp`, e o `l4d2_abandon` não os deixa entrar no lugar de alguém com `!accept` e conta como do próprio jogador a ida aos espectadores por um lerp recusado | Sim, em `plugins/optional/` | [L4D2 Competitive Rework](https://github.com/SirPlease/L4D2-Competitive-Rework) |
| Modelos e materiais das skins, e um FastDL para eles e para os sprites das patentes (os sprites vêm neste pacote) | `l4d2_show_patent_icon`, `l4d2_weapon_skins` | Não | [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets), veja [Arquivos de skins de armas e de patentes](#arquivos-de-skins-de-armas-e-de-patentes) |
| Um servidor de jogo cadastrado no site | Todos | Não | O site: **Administração → Servidores de jogo** |

Os plugins são compilados com o SourceMod 1.12.0.7260 e precisam do SourceMod 1.12 ou mais novo. Os plugins opcionais são procurados pelo nome enquanto o servidor roda: quando um deles não está carregado, o `l4d2_gameinfo_sync` continua funcionando e só deixa de fora aquela parte. Os arquivos include em `scripting/include` só são necessários para compilar; `l4d2util` e `colors` são compilados dentro dos plugins e não precisam de nada no servidor.

Para instalar o REST in Pawn, baixe `sm-ripext-<version>-linux.zip` ou `-windows.zip` e extraia na pasta `left4dead2` do servidor. Ele adiciona `addons/sourcemod/extensions/rip.ext.so` (ou `.dll`) e `addons/sourcemod/configs/ripext/ca-bundle.crt`, a lista de autoridades certificadoras em que ele confia para HTTPS. O SourceMod o carrega sozinho quando um plugin precisa dele.

## Instalação

1. Instale o que os [requisitos](#requisitos) listam. Em um servidor com o L4D2 Competitive Rework, isso é só o REST in Pawn.
2. Copie tudo o que está dentro de `left4dead2/` para a pasta `left4dead2` do servidor. Nada nessa pasta substitui um arquivo do SourceMod ou do L4D2 Competitive Rework, exceto arquivos include em `addons/sourcemod/scripting/include` (veja [Atualização](#atualização)).
3. No site, abra **Administração → Servidores de jogo**, crie o servidor e copie as duas linhas que o site mostra (`playstats_url` e `playstats_token`).
4. Abra `cfg/playstats.cfg` no servidor e cole as duas linhas onde o arquivo indica.
5. Adicione esta linha no fim de `cfg/server.cfg`: `exec playstats.cfg`.
6. Em um servidor com o L4D2 Competitive Rework, adicione os plugins a `cfg/sharedplugins.cfg` (veja [Modos de partida do L4D2 Competitive Rework](#modos-de-partida-do-l4d2-competitive-rework)).
7. Reinicie o servidor de jogo.
8. Rode `sm_playstats_test` no console do servidor (veja [Verificando a instalação](#verificando-a-instalação)).

Copie a pasta como está: `l4d2_gameinfo_sync`, `l4d2_weapon_skins`, `l4d2_bans` e `l4d2_admins` ficam em `addons/sourcemod/plugins/`, que o SourceMod carrega quando o servidor inicia, e os outros nove em `addons/sourcemod/plugins/optional/`, que só um modo de partida carrega (veja [Modos de partida do L4D2 Competitive Rework](#modos-de-partida-do-l4d2-competitive-rework)). É onde os servidores com o L4D2 Competitive Rework já os guardam, então um servidor que rodava as versões anteriores continua carregando os plugins com as linhas que já tem. Enquanto nenhum modo de partida está carregado, o `l4d2_playstats_sync` não roda e o site mostra o servidor como offline; para mantê-lo conectado, adicione `sm plugins load optional/l4d2_playstats_sync.smx` no fim do `cfg/server.cfg`.

## Configurações

Todas as configurações dos quatorze plugins estão em `cfg/playstats.cfg`, com uma explicação acima de cada linha. Só a primeira parte desse arquivo precisa mudar; o resto está desligado com `//` e mostra o valor padrão. O `l4d2_championship_access`, o `l4d2_clip`, o `l4d2_abandon` e o `l4d2_incidents` não têm configuração própria além de `playstats_url` e `playstats_token`.

Você precisa definir:

| Cvar | Plugin | Padrão | Valores | O que fazer |
|---|---|---|---|---|
| `playstats_url` | Os quatorze | vazio | Endereço do site com `https://` ou `http://`, sem barra no fim | Cole a linha que o site mostra |
| `playstats_token` | Os quatorze | vazio | `<identifier>:<key>`, como o site mostra | Cole a linha que o site mostra. Mantenha em segredo |
| `sm_stats_writestats` | `l4d2_playstats` (Competitive Rework) | `0` | `0` desligado, `1` grava os arquivos de estatísticas, `2` também grava tabelas legíveis | Mantenha o `1` que o `cfg/playstats.cfg` define, a não ser que um modo de partida já defina |

Você pode mudar (cada linha está desligada no arquivo, e o plugin usa o padrão):

| Cvar | Plugin | Padrão | Valores | Significado |
|---|---|---|---|---|
| `playstats_public_url` | `l4d2_ranking`, `l4d2_weapon_skins`, `l4d2_bans`, `l4d2_clip` | vazio | Um endereço, sem barra no fim | Endereço do site que os jogadores leem: a dica do ranking, o link da loja de skins e o endereço de um clipe no chat, e a lista de banimentos na mensagem que o jogador banido recebe. Vazio significa `playstats_url`. Defina quando os plugins chegam ao site por um endereço IP mas os jogadores o conhecem por um nome, por exemplo `https://stats.example.com`. |
| `playstats_ingame_url` | `l4d2_ranking` | vazio | Um endereço, sem barra no fim | Endereço que o navegador do jogo abre. Vazio significa `playstats_url`. Use um endereço `http://` simples quando o painel fica em branco (veja abaixo). |
| `l4d2_server_id` | `l4d2_playstats_sync` (2.0.3 ou mais novo); também o `l4d2_playstats` do l4d2-zone-server (1.1.5 ou mais novo) | vazio | O identificador deste servidor de jogo no site, a parte do token antes do `:`; só letras, números, `-` e `_` | Só para vários servidores de jogo que dividem uma instalação (a mesma pasta `addons/sourcemod`), cada um com o seu token. Os arquivos de estatísticas são lidos de `addons/sourcemod/logs/<identificador>/` em vez de `logs/`, e o site confere o valor com o token. Precisa do `l4d2_playstats` do [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server), que grava nessa pasta; o do L4D2 Competitive Rework sempre grava em `logs/`, então deixe vazio com ele. Desde a 2.0.4, um valor com outros caracteres é ignorado, `logs/` é usado, e o log de erros avisa uma vez. Veja [Vários servidores de jogo em uma instalação](../docs/game-server.pt.md#vários-servidores-de-jogo-em-uma-instalação). |
| `ranking_show_motd_panel` | `l4d2_ranking` | `1` | `0` ou `1` | `0` impede o plugin de abrir qualquer página, mesmo com `!ranking`, `!comandos` ou `!commands`. |
| `ranking_motd_path` | `l4d2_ranking` | `/` | Um caminho que começa com `/` | Página que o `!ranking` abre, a partir da raiz do site: `/` é o ranking da página inicial. |
| `ranking_commands_path` | `l4d2_ranking` | `/commands` | Um caminho que começa com `/` | Página que o `!comandos` e o `!commands` abrem, a partir da raiz do site: `/commands` é a página de comandos do site. |
| `patent_icon_enabled` | `l4d2_show_patent_icon` | `0` | `0` ou `1` | Liga os ícones das patentes. Com `0` o plugin não pede as patentes ao site e os jogadores não baixam os sprites. Ligue só depois que os sprites estiverem no FastDL. |
| `patent_icon_version` | `l4d2_show_patent_icon` | `2` | `1` ou mais | Versão nos nomes dos arquivos de sprite, `patent_<level>_v<version>`, os dois com dois dígitos. Os arquivos do repositório de assets são da versão `2`. |
| `patent_icon_max_level` | `l4d2_show_patent_icon` | `15` | `1` ou mais | Maior nível de patente que tem arquivo de sprite. |
| `l4d2_redirect_enabled` | `l4d2_server_redirect` | `1` | `0` ou `1` | `0` desliga o plugin: ele nunca pede os servidores ao site. |
| `l4d2_redirect_interval` | `l4d2_server_redirect` | `120` | `30` ou mais | Segundos entre duas verificações dos times e dos espectadores. |
| `l4d2_redirect_min_spectators` | `l4d2_server_redirect` | `4` | `1` ou mais | Espectadores humanos necessários, com os dois times completos, para mostrar outro servidor. |
| `l4d2_shared_queue_disconnect_timeout` | `l4d2_shared_queue` | `300` | `0` a `3600` | Segundos em que um jogador que saiu mantém o lugar na fila. Use o mesmo valor em todos os servidores. |
| `l4d2_shared_queue_endmap_delay` | `l4d2_shared_queue` | `8.0` | `0` ou mais | Segundos depois do fim da segunda rodada de um mapa até a fila ser mostrada a todos, para o MVP e as estatísticas aparecerem antes. |
| `l4d2_shared_queue_max_claims` | `l4d2_shared_queue` | `2` | `0` ou mais | Vezes que um jogador pode tomar a vaga do mesmo jogador com `!vaga` antes de o jogo ficar live. |
| `l4d2_shared_queue_sync_interval` | `l4d2_shared_queue` | `15` | `5` a `60` | Segundos entre duas atualizações da fila vindas do site, que trazem as mudanças feitas pelos outros servidores. |
| `l4d2_shared_queue_fill_afk_slot` | `l4d2_shared_queue` | `1` | `0` ou `1` | Com o `l4d2_afk_to_spec` do l4d2-zone-server (1.3.0 ou mais novo), o próximo jogador da fila entra na vaga de quem foi movido para os espectadores por ausência no ready-up de um jogo novo. `0` deixa a vaga aberta. |
| `l4d2_broadcast_alone_timeout` | `l4d2_broadcast_accounts` | `600` | `0` ou mais | Segundos que a conta de transmissão fica no servidor sem nenhum outro jogador antes de ser desconectada. `0` nunca a desconecta. |
| `gameinfo_related_accounts_chat` | `l4d2_gameinfo_sync` | `1` | `0` ou `1` | Avisa no chat quando um jogador se conecta do mesmo endereço IP de outra conta já vista. `0` mostra só no console. O site tem uma configuração própria para quem vê essas contas na página do jogador ([Configurações > Privacidade](../docs/manual/administration.pt.md#privacidade)). |
| `gameinfo_boomer_vomit_min_survivors` | `l4d2_gameinfo_sync` | `3` | `1` ou mais | Mínimo de sobreviventes que um boomer precisa vomitar para o evento chegar ao site. |
| `weapon_skins_enabled` | `l4d2_weapon_skins` | `0` | `0` ou `1` | Liga as skins. Com `0` os jogadores não baixam os arquivos das skins e o plugin não consulta a loja no site; o limite de armas largadas (`weapon_skins_pile_max`) continua valendo. Ligue só depois que os arquivos das skins estiverem no servidor e no FastDL. |
| `weapon_skins_kick_no_downloads` | `l4d2_weapon_skins` | `0` | `0` ou `1` | Expulsa os jogadores cujo jogo se recusa a baixar os arquivos do servidor (`cl_allowdownload 0`, ou `cl_downloadfilter` diferente de `all` ou `nosounds`). Com `0` eles jogam, e enquanto um deles está no servidor as skins ficam desligadas em terceira pessoa para todos. |
| `weapon_skins_pile_radius` | `l4d2_weapon_skins` | `120.0` | `0` ou mais | Raio, em unidades do jogo, usado para encontrar armas primárias largadas perto umas das outras. |
| `weapon_skins_pile_max` | `l4d2_weapon_skins` | `3` | `0` ou mais | Máximo de armas primárias largadas mantidas dentro desse raio; as mais antigas são removidas. `0` desliga. Vale também com as skins desligadas. |
| `weapon_skins_preview_all` | `l4d2_weapon_skins` | `0` | `0` ou `1` | Modo de teste: todas as skins são baixadas a partir do próximo mapa, e admins com a flag config (`i`) ou root podem usar qualquer uma sem comprar e fora do ready-up. Mantenha `0` em um servidor público. |

Onde defini-las:

- Em `cfg/playstats.cfg`, executado pelo `cfg/server.cfg` com `exec playstats.cfg`. O jogo roda o `server.cfg` toda vez que um mapa carrega, então os valores são aplicados de novo depois que um modo de partida recarrega os plugins. Este é o lugar de toda configuração que é igual em todos os modos de partida.
- Com `confogl_addcvar` na configuração de um modo de partida, por exemplo `cfg/cfgogl/zonemod/zonemod.cfg`, só para uma configuração que precisa ser diferente entre os modos. Depois apague essa linha de `cfg/playstats.cfg`: uma configuração nos dois lugares muda de um valor para o outro a cada mapa, e o Confogl mostra cada mudança no chat.
- Nunca coloque `playstats_url` ou `playstats_token` em um modo de partida nem com `confogl_addcvar`: o Confogl mostra no chat o valor antigo e o novo das configurações que ele acompanha, o que mostraria o token para os jogadores.

A cvar do token é protegida: o jogo nunca envia o valor dela para os jogadores, e o `sm_cvar` do SourceMod só a mostra para admins com a flag de senha. Os plugins nunca a mostram.

A página que o `l4d2_ranking` abre é `<address><ranking_motd_path>?steamid=<SteamID64 of the player>`: a página inicial por padrão. O `!comandos` e o `!commands` abrem `<address>/commands?steamid=...` (`ranking_commands_path`). O navegador dentro do jogo é o Chromium 18, de 2012, e não se espera que ele abra sites HTTPS atuais. Se o painel ficar em branco, sirva o site em HTTP simples em outro endereço ou porta e coloque esse endereço em `playstats_ingame_url`. Veja [docs/in-game-browser.pt.md](../docs/in-game-browser.pt.md).

O `l4d2_gameinfo_sync` envia ao site o endereço IP de cada jogador que se conecta, e o site o usa para encontrar contas que compartilham um endereço. Ele também executa, como comandos do servidor, os comandos que os administradores do site enviam pela página **Comandos remotos**: quem controla uma conta de administrador do site pode executar qualquer comando do servidor, como com RCON. Ele também executa os comandos que o site enfileira sozinho, mesmo com o módulo de comandos remotos desligado, desde que o módulo do servidor ao vivo esteja ligado: `sm_aac sync` depois de uma alteração nas configurações do Anti-Cheat, `sm_playstats_ban_sync` depois que um banimento é dado, alterado ou retirado, e `sm_playstats_admins_sync` depois de uma mudança em **Administração → Administradores**.

## Modos de partida do L4D2 Competitive Rework

Quando um modo de partida carrega, o gerenciador de plugins do Confogl descarrega todos os plugins e carrega só os listados nos arquivos indicados por `confogl_match_execcfg_plugins`. No L4D2 Competitive Rework essa cvar é definida em `cfg/server.cfg` como `generalfixes.cfg;confogl_plugins.cfg;sharedplugins.cfg`, e `cfg/sharedplugins.cfg` é o arquivo feito para os seus próprios plugins, carregado por todos os modos de partida.

Adicione estas linhas a `cfg/sharedplugins.cfg`, deixando de fora os plugins que você não usa:

```text
sm plugins load optional/l4d2_playstats_sync.smx
sm plugins load l4d2_gameinfo_sync.smx
sm plugins load optional/l4d2_ranking.smx
sm plugins load optional/l4d2_show_patent_icon.smx
sm plugins load l4d2_weapon_skins.smx
sm plugins load l4d2_bans.smx
sm plugins load optional/l4d2_server_redirect.smx
sm plugins load l4d2_admins.smx
sm plugins load optional/l4d2_broadcast_accounts.smx
sm plugins load optional/l4d2_clip.smx
sm plugins load optional/l4d2_abandon.smx
sm plugins load optional/l4d2_incidents.smx
sm plugins load optional/l4d2_shared_queue.smx
sm plugins load optional/l4d2_championship_access.smx
```

Carregue o `l4d2_shared_queue` só com o módulo **Fila compartilhada** ligado, e no lugar do `l4d2_queue`: se um modo de partida do l4d2-zone-server já tem `sm plugins load optional/l4d2_queue.smx`, troque essa linha, porque os dois respondem a `!fila` e `!vaga` e os dois moveriam os jogadores.

Carregue o `l4d2_championship_access` só com o módulo **Campeonatos** ligado, quando um campeonato reserva o servidor dos seus jogos aos seus jogadores (**Só os participantes podem entrar no servidor** na aba Servidor do campeonato, veja [Como as regras funcionam](../docs/manual/championships.pt.md#como-as-regras-funcionam)). Ele não está nas linhas que o site sugere para um servidor novo.

Carregue o `l4d2_broadcast_accounts` só num servidor com conta de transmissão, numa comunidade que transmite as partidas de dentro do jogo, e antes do `l4d2_shared_queue`. Ele também não está nas linhas sugeridas.

Carregue o `l4d2_clip` só com o módulo **Clipes** ligado, num servidor com as partidas transmitidas no YouTube, depois do `l4d2_broadcast_accounts`. Ele também não está nas linhas sugeridas.

Carregue o `l4d2_abandon` só com o módulo **Abandonos de partida** ligado, depois do `l4d2_broadcast_accounts`. Ele também não está nas linhas sugeridas. O `l4d2_afk_to_spec`, o `l4d2_early_victory` e o `l4d2_vote_kick` do l4d2-zone-server são opcionais para ele.

Carregue o `l4d2_incidents` só com o módulo **Ocorrências** ligado, depois do `l4d2_clip`, que conta ao site quem a transmissão mostrava no clipe de uma ocorrência. Ele também não está nas linhas sugeridas.

Sem essas linhas os nove plugins de `optional/` nunca carregam, e os quatro de `addons/sourcemod/plugins/` param quando um modo de partida carrega.

Os modos de partida do L4D2 Competitive Rework já carregam `optional/l4d2_playstats.smx` (em `confogl_plugins.cfg`) e os plugins opcionais que o `l4d2_gameinfo_sync` usa. Os modos ZoneMod não definem `sm_stats_writestats`, e é por isso que o `cfg/playstats.cfg` o define como `1`. Se os modos do seu servidor o definem com `confogl_addcvar`, apague essa linha de `cfg/playstats.cfg`.

No site, **Administração → Modos de jogo** decide quais modos de partida contam para o ranking. As estatísticas são enviadas de todos os modos.

## Atualização

Copie a nova pasta `left4dead2` por cima da antiga de novo, exceto `cfg/playstats.cfg`, que guarda o seu token. Depois reinicie o servidor enquanto ele está vazio, para que todos os plugins carreguem na versão nova.

| Arquivo | Pode ser substituído em uma atualização |
|---|---|
| `addons/sourcemod/plugins/*.smx` e `addons/sourcemod/plugins/optional/*.smx` | Sim. |
| `addons/sourcemod/translations/**` | Sim, a não ser que você tenha editado os textos. |
| `addons/sourcemod/configs/weapon_skins.cfg` | Sim, a não ser que você tenha adicionado armas ou skins próprias. |
| `addons/sourcemod/scripting/**` | Sim para o servidor: só é usado para compilar. Substitui arquivos include com o mesmo nome, como `left4dhooks.inc` ou `readyup.inc`; se você compila outros plugins no servidor, não copie esta pasta. |
| `cfg/playstats.cfg` | **Não.** Tem o seu endereço e o seu token. Pule este arquivo, ou copie de novo e cole as suas duas linhas de volta. |

No Windows, quando a cópia perguntar sobre arquivos que já existem, substitua-os e pule o `playstats.cfg`. No Linux:

```bash
rsync -a --exclude cfg/playstats.cfg left4dead2/ /path/to/server/left4dead2/
```

O plugin de skins guarda dois arquivos de cache em `addons/sourcemod/data/` (`weapon_skins_cache.json` e `weapon_skins_players_cache.json`), para poder aplicar as skins enquanto o site está fora do ar. A atualização não mexe neles.

## Arquivos de skins de armas e de patentes

O `l4d2_show_patent_icon` e o `l4d2_weapon_skins` mostram arquivos que não fazem parte do jogo, então os jogadores precisam baixá-los. Eles estão em [l4d2-zone-server-assets](https://github.com/altair-sossai/l4d2-zone-server-assets):

| Arquivos | No servidor de jogo | No FastDL |
|---|---|---|
| `models/l4d2br/weapons/<weapon>/` (um modelo combinado por arma) | Sim, na pasta do jogo | Sim |
| `materials/models/l4d2br/weapons/<weapon>_<id>/` (as texturas de cada skin) | Sim, na pasta do jogo | Sim |
| `materials/sprites/patent_<level>_v02.vmt` e `.vtf` (ícones das patentes), que também vêm neste pacote de plugins | Sim, na pasta do jogo | Sim |

1. Copie `models/` e `materials/` do repositório de assets para a pasta `left4dead2` do servidor. Todo caminho `view_model`, `world_model`, `models` e `materials` em `addons/sourcemod/configs/weapon_skins.cfg` precisa existir ali; quando um não existe, o plugin pula aquela arma ou skin e, com as skins ligadas, registra `models were not found on the server` ou `materials were not found on the server`.
2. Coloque `models/`, `materials/` e o conteúdo de `fastdl/` em um servidor web que os jogadores consigam acessar, em uma pasta com a mesma estrutura da pasta do jogo. Os arquivos são servidos como estão, sem `.bz2`.
3. Aponte o jogo para ela em `cfg/server.cfg`:

   ```text
   sm_cvar sv_allowdownload 1
   sm_cvar sv_downloadurl "https://files.example.com/fastdl"
   ```

4. Ligue as skins com `weapon_skins_enabled 1` em `cfg/playstats.cfg`, e reinicie o servidor enquanto ele está vazio, para que os jogadores baixem os arquivos ao se conectar e não durante uma troca de mapa.

Sem `sv_downloadurl`, o próprio jogo envia os arquivos, muito devagar; com modelos grandes, os jogadores podem desistir antes de terminar. Os plugins adicionam os arquivos à lista de downloads a cada mapa: os sprites das patentes com `patent_icon_enabled 1`, e com `weapon_skins_enabled 1`, os modelos de todas as armas e os materiais das skins que alguém comprou (todas elas com `weapon_skins_preview_all 1`).

Os jogadores precisam de `cl_allowdownload 1` e `cl_downloadfilter all` (ou `nosounds`) no jogo para baixar os arquivos. `weapon_skins_kick_no_downloads 1` expulsa quem se recusa, com uma mensagem que diz o que mudar.

As skins que um jogador pode escolher vêm do site: o `weapon_skins.cfg` liga o nome de cada skin à sua arma, à família do modelo e à pasta de materiais, e a loja do site vende as skins com os mesmos nomes.

## Comandos

| Comando | Quem | O que faz |
|---|---|---|
| `sm_playstats_test` | Console do servidor, ou admins com a flag root | Chama o site na hora e mostra o resultado (veja abaixo). |
| `sm_playstats_admins_sync` | Console do servidor; o site o envia depois de uma mudança em **Administração → Administradores** | Lê do site, na hora, os administradores dos servidores de jogo. |
| `sm_playstats_ban_sync <SteamID64>` | Console do servidor; o site o envia depois que um banimento é dado, alterado ou retirado | Pergunta ao site sobre o banimento desse jogador: expulsa o jogador quando ele está banido, tira o banimento do servidor quando não está. |
| `sm_shared_queue_status` | Console do servidor | Mostra a fila deste servidor como o plugin a vê, quem está conectado e quem sai da fila em quantos segundos, os times iniciais do jogo, o time vencedor e quantas mudanças esperam o site. |
| `sm_championship_access_status` | Console do servidor | Mostra se o servidor está reservado para um jogo de campeonato, com o nome do campeonato e quantos jogadores das equipes e da equipe do campeonato podem entrar, ou que ele está aberto a todos. |
| `sm_abandon_status` | Console do servidor | Mostra se a regra de abandono está ligada e se pune ou só registra, se há uma partida sendo acompanhada, cada jogador que precisa ficar nela ou está fora, com os segundos que restam para voltar, e quantos abandonos esperam o site. |
| `sm_fila`, `sm_queue` (`!fila`, `!queue`) | Todos | Mostra a fila dos jogadores conectados a este servidor, na ordem da fila compartilhada, sem os jogadores dos times iniciais. |
| `sm_vaga`, `sm_slot` (`!vaga`, `!slot`) | Todos | Antes de um novo jogo ficar live, um espectador à frente na fila toma a vaga do último da fila que está jogando; durante o jogo, um jogador dos times iniciais recupera a vaga. |
| `sm_sub`, `sm_substituto` (`!sub`, `!substituto`) | Jogadores de uma partida que o `l4d2_abandon` acompanha | Pede um substituto: todos são avisados, e os espectadores de novo a cada 3 minutos, até alguém aceitar. Cada jogador pode pedir uma vez a cada 30 segundos. |
| `sm_accept`, `sm_aceitar` (`!accept`, `!aceitar`) | Espectadores | Entra no lugar do jogador que pediu um substituto primeiro: esse jogador vai para os espectadores sem abandono, e a partida passa a contar para o substituto. Recusado com lerp fora de `sm_min_lerp` e `sm_max_lerp`, e enquanto esse jogador controla o tank. |
| `sm_endmatch`, `sm_encerrar` (`!endmatch`, `!encerrar`) | Jogadores nos times | Vota para encerrar a partida. Com a porcentagem dos jogadores nos times definida no site (60% por padrão), todos que estão no servidor ficam livres para sair; o mapa não muda. |
| `sm_clip [descrição]` (`!clip`) | Todos; o site decide quem pode usar | Guarda este momento da transmissão ao vivo do servidor como um clipe do jogador no site. O texto depois do comando é a descrição. |
| `sm_ranking` (`!ranking`) | Todos | Abre a página do ranking dentro do jogo. |
| `sm_comandos`, `sm_commands` (`!comandos`, `!commands`) | Todos | Abre a página com os comandos do servidor dentro do jogo. |
| `sm_skin`, `sm_skins` (`!skin`) | Todos | `!skin` mostra a ajuda; `!skin next`, `!skin prev`, `!skin <name>` e `!skin default` escolhem a skin da arma na mão, ou da arma indicada depois; `!skin status` mostra as moedas e as skins que você tem. Os sobreviventes trocam de skin durante o ready-up. |
| `sm_skin on`, `sm_skin off`, `sm_skin test <skin\|default> [weapon]` | Admins com a flag config (`i`) ou root; `on` e `off` também pelo console do servidor | `on` e `off` sobrepõem `weapon_skins_enabled` até o plugin ser carregado de novo (um reinício, ou um modo de partida que recarrega os plugins). Se forem ligadas quando as skins estavam desligadas desde o início do mapa, elas aparecem a partir do próximo mapa, quando os jogadores baixam os arquivos. `test` experimenta uma skin em você até o mapa mudar, sem comprar. O acesso pode ser mudado com o override `sm_weaponskins_admin` em `addons/sourcemod/configs/admin_overrides.cfg`. |

A página ao vivo do site marca como admin todo jogador com a flag generic (`b`) ou root. Para mudar, use o override `sm_playstats_live_admin` em `addons/sourcemod/configs/admin_overrides.cfg`.

## Verificando a instalação

1. No console do servidor, rode `sm exts list`. Uma das linhas precisa ser `REST in Pawn`. Se não estiver lá, o REST in Pawn não está instalado, ou não é a versão para o seu sistema.
2. Rode `sm plugins list`. Ele precisa mostrar `L4D2 - Player Statistics Sync` e os outros plugins que você copiou, nenhum marcado como falho. Quando um plugin não consegue carregar, o SourceMod o lista com o motivo, por exemplo uma extensão ou um plugin obrigatório que não está rodando.
3. Rode `sm_playstats_test`. Ele primeiro mostra o resultado da última chamada automática, depois chama o site e mostra uma das linhas abaixo.
4. No site, abra **Administração → Servidores de jogo** e o servidor. O status muda sozinho para **Conectado**, com uma lista: conexão com este site, plugin de envio de estatísticas carregado, gravação de estatísticas ativada, primeiro arquivo de estatísticas recebido (depois do primeiro mapa completo), dados da partida ao vivo chegando, o plugin de skins quando a loja está ligada, e se o `l4d2_server_id` confere com o token quando está definido.

| Resultado do `sm_playstats_test` | Significado |
|---|---|
| `Connected to the site "..." as the game server "..."` | Está tudo certo. As linhas seguintes listam os módulos ligados no site, os plugins carregados, se a gravação de estatísticas está ligada e quantos arquivos de estatísticas estão esperando, e em qual pasta. |
| `URL not set` | `playstats_url` está vazio. |
| `Token not set` | `playstats_token` está vazio. |
| `Cannot reach ...` | O endereço não respondeu. O texto entre parênteses é o erro da conexão. |
| `Unknown identifier` | O site não tem nenhum servidor de jogo com o identificador do token. |
| `Wrong key` | O identificador existe, mas a chave não confere. |
| `Token not accepted` | O token não está no formato `<identifier>:<key>`. |
| `This game server is disabled on the site` | Um administrador desativou o servidor no site. |
| `... answered HTTP ...` | Algo responde nesse endereço, mas não é o L4D2 PlayStats Hub. |

Pelo RCON só voltam as primeiras linhas, porque a resposta do site chega depois que o comando já terminou. Use o console do servidor, ou rode o comando dentro do jogo como admin root.

Os plugins gravam um problema uma vez no log de erros do SourceMod (`addons/sourcemod/logs/errors_<date>.log`) quando ele começa, e uma linha no log do SourceMod (`addons/sourcemod/logs/L<date>.log`) quando ele é resolvido, para que um site fora do ar não encha os logs. Os arquivos de estatísticas do `l4d2_playstats` ficam na mesma pasta `addons/sourcemod/logs/`, ou em `addons/sourcemod/logs/<l4d2_server_id>/` quando essa configuração está definida.

## Solução de problemas

| O que você vê | Causa e solução |
|---|---|
| `sm_playstats_test` é um comando desconhecido | O `l4d2_playstats_sync.smx` não está carregado. Confira se ele está em `addons/sourcemod/plugins/optional/`, e veja o erro dele em `sm plugins list`. Com o L4D2 Competitive Rework, confira `cfg/sharedplugins.cfg`. |
| `sm plugins list` diz que um plugin precisa da extensão REST in Pawn (`rip.ext`) | O REST in Pawn está faltando, ou é a versão de outro sistema. Instale o zip certo e reinicie o servidor. |
| `sm plugins list` diz que um plugin precisa do plugin `left4dhooks` | O `left4dhooks.smx` não está carregado. Instale o Left 4 DHooks Direct com os arquivos de gamedata dele. |
| `URL not set` ou `Token not set` | As linhas não rodaram. Confira se o `cfg/server.cfg` termina com `exec playstats.cfg`, se as duas linhas em `cfg/playstats.cfg` não começam com `//`, e reinicie o servidor. |
| `Unknown identifier`, `Wrong key` ou `Token not accepted` | Cole o token de novo a partir da página do servidor no site. Se a chave se perdeu, clique em **Gerar uma nova chave** ali e cole a linha nova. |
| `Cannot reach ...` com timeout ou "Couldn't resolve host" | O servidor de jogo não consegue abrir o site. Na máquina do servidor de jogo, rode `curl -I <playstats_url>`. Confira o endereço, o DNS, o firewall, e se o site está rodando. |
| `Cannot reach ...` com "SSL certificate problem" | O certificado do site não é confiável. Use um certificado de uma autoridade pública, como o Let's Encrypt; certificados autoassinados não funcionam. Se o certificado está certo, o `addons/sourcemod/configs/ripext/ca-bundle.crt` pode estar velho: troque pelo do REST in Pawn mais recente. |
| `... answered HTTP 301`, `302`, `404` ou `405` | O endereço não é o próprio site, ou ele redireciona. Use o endereço final, normalmente com `https://`: um redirecionamento pode transformar o POST do plugin em um GET. |
| Conectado, mas nenhum arquivo de estatísticas chega | Jogue um mapa completo em versus. Confira se o `l4d2_playstats` está carregado nesse modo de partida e se o `sm_playstats_test` diz que a gravação de estatísticas está ligada. Com `l4d2_server_id` definido, o `l4d2_playstats` precisa ser o do l4d2-zone-server. |
| As partidas chegam mas não contam para o ranking | No site, abra **Administração → Modos de jogo** e veja em qual regra a configuração se encaixa. |
| Os plugins funcionam fora das partidas mas param quando um modo de partida carrega | Eles não estão em `cfg/sharedplugins.cfg` (veja [Modos de partida do L4D2 Competitive Rework](#modos-de-partida-do-l4d2-competitive-rework)). |
| O Confogl mostra "Tracked Server CVar ... changed" a cada mapa | A mesma configuração está em `cfg/playstats.cfg` e com `confogl_addcvar`. Deixe em um lugar só. |
| `!ranking` abre um painel vazio | Defina `playstats_ingame_url` com um endereço HTTP simples do site. |
| O chat mostra o endereço IP do site em vez do nome | Defina `playstats_public_url` com o endereço que os jogadores conhecem, por exemplo `https://stats.example.com`. |
| Os ícones das patentes não aparecem | Confira `patent_icon_enabled 1`. Depois, os jogadores podem não ter os sprites: confira o `sv_downloadurl` e se o `patent_icon_version` bate com os nomes dos arquivos. |
| Jogadores são expulsos com "Este servidor está reservado para o jogo do campeonato." | Uma série de um campeonato com **Só os participantes podem entrar no servidor** está sendo disputada neste servidor agora, e só os jogadores das duas equipes e a equipe da aba Servidor do campeonato podem entrar; o `sm_championship_access_status` mostra isso. Adicione a pessoa à equipe no site ou, quando a série está no servidor errado, escolha o certo na janela da série, na aba Jogos. |
| As skins nunca aparecem | Confira `weapon_skins_enabled 1`, se o módulo está ligado em **Administração → Módulos**, se os arquivos estão no servidor (procure `not found on the server` no log de erros) e no FastDL, e se a skin foi comprada no site. |

## O que os plugins chamam

Toda requisição leva o cabeçalho `Authorization: <playstats_token>`. Os valores SteamID64 vão como texto.

| Plugin | Requisição |
|---|---|
| `l4d2_playstats_sync` | `POST /api/servers/heartbeat`, `POST /api/statistics` |
| `l4d2_gameinfo_sync` | `PUT /api/game-info/configuration`, `PUT /api/game-info/round`, `PUT /api/game-info/scoreboard`, `PUT /api/game-info/players`, `PUT /api/game-info/messages`, `POST /api/game-info/events`, `POST /api/game-info/player-connection-info`, `GET /api/game-info/server-command/dequeue`, `GET /api/external-chat` |
| `l4d2_ranking` | Nenhuma. Ele abre `ranking_motd_path` (`/` por padrão) e `ranking_commands_path` (`/commands`), cada um com `?steamid=...`, no jogo do jogador. |
| `l4d2_show_patent_icon` | `GET /api/players/patents` |
| `l4d2_weapon_skins` | `GET /api/skins`, `GET /api/players/skins`, `GET /api/players/{id}/wallet`, `POST /api/players/{id}/skins/equip` |
| `l4d2_bans` | `POST /api/bans/connections` quando um jogador se conecta, `POST /api/bans` e `POST /api/bans/lift` quando o servidor bane ou desbane, `GET /api/bans/{id}` para o `sm_playstats_ban_sync` |
| `l4d2_server_redirect` | `GET /api/servers`, só quando os dois times estão completos e jogadores suficientes esperam como espectadores |
| `l4d2_admins` | `GET /api/server-administrators` quando o mapa começa, a cada cinco minutos e no `sm_playstats_admins_sync` |
| `l4d2_shared_queue` | `POST /api/queue/connections` e `POST /api/queue/disconnections` para cada jogador, `PUT /api/queue/players` quando carrega e a cada `l4d2_shared_queue_sync_interval` segundos, `PUT /api/queue/teams` quando um novo jogo fica live, `PUT /api/queue/winner` no fim de cada mapa, `POST /api/queue/reorganize` no início de um novo jogo |
| `l4d2_championship_access` | `GET /api/championship-access` quando os arquivos de configuração rodam, a cada 30 segundos, e quando conecta um jogador que não está na lista enquanto o servidor está reservado |
| `l4d2_broadcast_accounts` | `GET /api/broadcast-accounts` quando os arquivos de configuração rodam, quando o servidor sai da hibernação e a cada cinco minutos |
| `l4d2_clip` | `POST /api/clips` quando um jogador escreve o comando, e `PUT /api/clips/{id}/camera` uma vez, depois do último segundo que o clipe pode ter |
| `l4d2_abandon` | `GET /api/abandons/settings` quando um mapa começa, e `POST /api/abandons` quando um jogador não voltou a tempo |
| `l4d2_incidents` | `GET /api/incidents/settings` quando um mapa começa e quando uma rodada começa, e `POST /api/incidents` 15 segundos depois de uma ocorrência |
| `l4d2-anti-cheat` (à parte, 1.7.0 ou mais novo, com `l4d2_web_url` e `playstats_token`; 1.8.0 ou mais novo para o `enforce` dos campeonatos) | `GET /api/anti-cheat-access/server`, `PUT /api/anti-cheat-access/server/mode`, `POST /api/anti-cheat-access/server/{list}`, `DELETE /api/anti-cheat-access/server/{list}?player=<steamid>` |

O heartbeat é enviado quando os arquivos de configuração terminam de rodar, depois a cada 30 segundos enquanto o servidor não está hibernando, e logo depois que `playstats_url` ou `playstats_token` muda. Só um heartbeat fica em andamento por vez, com os timeouts padrão do REST in Pawn (10 segundos para conectar, 30 no total). Ele leva o valor de `l4d2_server_id` como `serverId`, que o site compara com o identificador do token.

Os arquivos de estatísticas são lidos de `addons/sourcemod/logs/`, ou de `logs/<l4d2_server_id>/` quando essa configuração está definida, e enviados um de cada vez, dois segundos depois de cada fim de rodada, quando o `l4d2_playstats` já gravou o arquivo, e dez segundos depois de cada início de rodada. Quando o site não responde, os arquivos ficam no servidor e são tentados de novo no próximo início ou fim de rodada. Um arquivo para o qual o site respondeu "ainda não está pronto" só é enviado de novo depois que muda, ou depois de 30 minutos. Um arquivo só é apagado do servidor de jogo quando o site manda.

O `l4d2_gameinfo_sync` envia os dados ao vivo a cada 5 segundos, com timeout de 3 segundos para conectar e de 5 segundos no total. Uma requisição de configuração, rodada, placar, jogadores, chat do site ou comando não é enviada enquanto a anterior do mesmo tipo está esperando, para que um site lento não as acumule. Quando um módulo está desligado no site, as requisições dele recebem `404` e os plugins as ignoram; o plugin de skins registra isso uma vez.

O `l4d2_server_redirect` verifica os times a cada `l4d2_redirect_interval` segundos. Ele chama o site só quando os dois times estão completos com jogadores humanos (`survivor_limit` sobreviventes e `z_max_player_zombies` infectados) e pelo menos `l4d2_redirect_min_spectators` espectadores humanos esperam, uma requisição por vez, com timeout de 3 segundos para conectar e de 5 segundos no total. Da resposta ele pega os outros servidores do site que têm endereço e vagas, online ou offline (um servidor vazio hiberna e para o heartbeat, então aparece offline; um servidor que nunca se conectou fica de fora) (dois times do `teamSize` que o site informa, 4 quando não se sabe, menos os jogadores conectados lá) e mostra o que tem mais vagas, o primeiro da lista do site no empate, só para os espectadores: o nome e quantos jogadores ele tem numa linha curta e, na linha de baixo, só o `connect <endereço>` para digitar no console. Ele não abre a janela de conexão. Cada jogador vê o aviso uma vez só: o plugin guarda as contas Steam que já o receberam até ser carregado de novo ou o servidor reiniciar, e não chama o site enquanto todos os espectadores que esperam já o viram. O servidor se reconhece pelo `l4d2_server_id`, ou pelo identificador do `playstats_token` quando essa configuração está vazia, então nunca mostra a si mesmo. Quando o site não responde, ou o módulo do servidor ao vivo está desligado, ele não mostra nada. Desde a 1.3.0, com o `l4d2_broadcast_accounts` carregado, a conta de transmissão do servidor não conta entre os espectadores que esperam e não recebe o aviso de outro servidor.

O `l4d2_shared_queue` mantém as regras do `l4d2_queue` e leva a fila em si para o site. Ele envia cada mudança em ordem, uma requisição por vez, com 3 segundos de limite para conectar e 5 no total; cada resposta traz a fila deste servidor, os jogadores cujo último servidor é este, na ordem da fila compartilhada, com os segundos que faltam para os que saíram. O plugin também aplica cada mudança na hora na sua própria cópia, então `!fila`, `!vaga` e os times nunca esperam o site. Quando o site não responde, as mudanças esperam e são enviadas de novo a cada 10 segundos, até 256; quando o site responde um erro, como `404` com o módulo desligado, a mudança é descartada e o servidor mantém uma fila própria até o módulo ser ligado de novo. No início de um novo jogo, ele põe os vencedores no começo e os perdedores, embaralhados, no fim da própria cópia, como o `l4d2_queue` faz, e envia essa ordem ao site, então os vencedores vão para o começo da fila compartilhada e os perdedores para o fim. Quando o site volta depois de uma falha, o plugin envia primeiro os jogadores deste servidor na ordem da sua cópia, então uma fila que o site descartou volta na mesma ordem. Um jogador que vai de um servidor para o outro mantém o lugar: o site conta o jogador como conectado ao último servidor que disse isso, e uma desconexão do servidor anterior que chegue depois não começa o tempo de saída. Um jogador que nenhum servidor menciona por dois minutos, como quando um servidor para, conta como saído e deixa a fila depois de mais `l4d2_shared_queue_disconnect_timeout` segundos. Os jogadores são identificados pelo SteamID64. O plugin não guarda arquivo: sem o site, a fila começa vazia quando o servidor reinicia. Com o site, os times e o vencedor do último jogo voltam depois de um reinício, por uma hora.

Desde a 1.1.0 a fila fica desligada enquanto o `l4d2_championship_access` reserva o servidor para um jogo de campeonato (`l4d2_championship_game` vale `1`), e até esse jogo acabar no servidor: o plugin não move ninguém, nem no início de cada jogo nem com `!vaga`, então cada equipe escolhe quem joga e troca jogadores pelo menu de times; `!fila` e `!vaga` só avisam isso. O resultado de um jogo de campeonato também não muda a fila. Os jogadores continuam entrando e saindo da fila conforme conectam e desconectam.

Desde a 1.2.0, com o `l4d2_broadcast_accounts` carregado, a conta de transmissão do servidor nunca entra na fila: o `!fila` não a lista, o plugin não a move para um time e ela não conta como jogador para a dica do `!vaga`. Sem esse plugin, a fila funciona como antes.

O `l4d2_championship_access` pergunta ao site se este servidor está reservado para um jogo de campeonato. A resposta é `{"active":true,"championship":"<nome>","series":12,"firstMap":"c1m1_hotel","players":["7656...", ...]}`, com o SteamID64 dos jogadores das duas equipes da série e da equipe do campeonato, ou `{"active":false,"championship":null,"players":[]}`. O site diz `active` só enquanto as regras de uma série de um campeonato em andamento valem para este servidor e o campeonato tem **Só os participantes podem entrar no servidor** ligado; com o módulo Campeonatos desligado ele sempre diz `false`. Enquanto está ativo, o plugin expulsa todo jogador humano que não está na lista, inclusive os que já estavam no servidor, com o texto `ReservedServer` das suas traduções, e escreve cada expulsão e cada mudança de estado no log do SourceMod. Bots e o SourceTV ficam de fora, e um jogador cuja conta Steam ainda não foi confirmada é verificado assim que ela for. Quando o `playstats_url` está vazio, o site não responde ou responde um erro, como `401` para um token errado, o plugin deixa o servidor aberto a todos: ele nunca reserva o servidor sem uma resposta do site. Com o servidor já reservado, desde a versão 1.1.1, a última resposta continua valendo por até 10 minutos, para que uma falha curta ou uma atualização do site não abra o servidor no meio do jogo; ele abre quando o site diz que o jogo terminou, ou depois desses 10 minutos. Desde a 1.1.2 a requisição desiste depois de 3 segundos para conectar ou 5 no total, só uma fica a caminho por vez, e uma resposta sem `players` conta como falta de resposta. Os administradores do site não entram por serem administradores: só a equipe do campeonato entra.

`firstMap` é o primeiro mapa da campanha do primeiro jogo, e só vem enquanto nenhum jogo da série começou e essa campanha está escolhida. Desde a 1.1.0 o plugin troca para ele uma vez por série, 10 segundos depois de um aviso no chat: uma partida de outras pessoas que as regras do campeonato interromperam termina ali, e o servidor espera o jogo no ready-up. Ele não mexe no mapa quando já é o certo, nem quando só participantes estão jogando uma partida que já começou. A troca vem no mínimo 15 segundos depois que um mapa carrega, e precisa do modo de partida que carrega o plugin: num servidor vazio e sem modo de partida, ela acontece depois que alguém carrega o modo. Quando o mapa não está no servidor, o plugin escreve isso no log de erros e não troca nada.

Enquanto o servidor está reservado, a cvar `l4d2_championship_game` vale `1`, para outros plugins lerem, como o `l4d2_shared_queue`, que então não mexe nos times, e o `l4d2_connect_announce` do l4d2-zone-server, que então fica quieto; e o jogo não anuncia no chat a saída de um jogador expulso.

O `l4d2_broadcast_accounts` pergunta ao site qual é a conta de transmissão deste servidor. A resposta é `{"accounts":["7656..."]}`, com o SteamID64 da conta escolhida em **Conta de transmissão (opcional)** na página do servidor, ou `{"accounts":[]}` quando o servidor não tem nenhuma. Ele não precisa de nenhum módulo do site. O plugin guarda a resposta em `addons/sourcemod/data/l4d2_broadcast_accounts_<porta>.txt` e usa essa cópia enquanto o site não responde. Sozinho, ele não faz nada com os jogadores: os outros plugins perguntam a ele se um cliente é a conta de transmissão com a função nativa `L4D2Broadcast_IsBroadcastAccount(client)` do `scripting/include/l4d2_broadcast_accounts.inc`, que só é verdadeira depois que o Steam confirma a conta. Todos a usam de forma opcional e funcionam como antes sem ele: o `l4d2_shared_queue` 1.2.0 e o `l4d2_server_redirect` 1.3.0 daqui, o `l4d2_afk_to_spec` do l4d2-zone-server, que não a conta como alguém esperando uma vaga, e o `l4d2_stream_camera` do L4D2 Match Stream, que dirige a câmera dessa conta. O site também inclui a conta de transmissão do servidor nos `players` de `GET /api/championship-access`, então o `l4d2_championship_access` não a expulsa de um servidor reservado.

Desde a 1.2.0 o plugin também age sobre a própria conta. Quando a conta muda de time (`player_team`), ela volta para os espectadores no frame seguinte, seja quem for que a moveu: a própria conta, um comando como `sm_swapto` ou outro plugin. E a cada 5 segundos o plugin confere se há outro humano conectado: depois de `l4d2_broadcast_alone_timeout` segundos sem nenhum, ele desconecta a conta com o motivo `The server has no players` e registra isso no log do SourceMod. O programa que transmite sai sozinho quando a partida termina, então isto serve para uma conta que ficou para trás. Mantenha o valor acima do tempo que esse programa espera para sair (5 minutos no L4D2 Match Stream), ou a conta volta até o programa desistir.

O `l4d2_clip` envia `{"communityId":"7656...","name":"...","team":2,"description":"..."}`, uma requisição por vez para cada jogador; desde a 1.0.1 a próxima desse jogador espera 3 segundos depois de uma resposta, ou o `waitInSeconds` de um `Cooldown`, e até lá o próprio plugin responde. A resposta é `{"status":"Created","id":12,"secondsBefore":45,"secondsAfter":15,"cameraBefore":120,"cameraAfter":60}`, ou outro `status` com o motivo: `NoBroadcast`, `Cooldown` (com `waitInSeconds`), `LimitReached` (com `maximum`) ou `SpectatorsNotAllowed`; `404` quer dizer que o módulo está desligado. Com o `l4d2_broadcast_accounts` carregado, o plugin verifica a cada segundo quem a conta de transmissão está vendo e, depois do clipe, envia os trechos dos `cameraBefore` e `cameraAfter` segundos em volta do comando, em segundos a partir dele: `{"stretches":[{"communityId":"7656...","from":-40,"to":12.5}]}`.

O `l4d2_abandon` envia `{"communityId":"7656...","name":"...","map":"...","kind":"Quit","secondsAgo":300}`, em que `kind` é `Quit`, `Spectators`, `Away` ou `ConnectionLost`. A resposta é `{"outcome":"Applied","step":1,"points":150,"banInHours":48}`; o `outcome` também pode ser `Recorded` (o módulo só registra), `Repeated` (o mesmo abandono já foi enviado) ou `Excused` (o jogador já estava banido). Enquanto o site não responde, ele envia de novo a cada 30 segundos. O `sm_abandon_status`, no console do servidor, mostra quem precisa ficar na partida e quem está fora. Quando o último jogador sai, quem ainda precisava voltar fica guardado em `addons/sourcemod/data/l4d2_abandon_<porta>.txt`, para um servidor que reinicia quando esvazia.

Desde a 1.0.3 um lugar conta como ocupado depois de 3 segundos no time. Enquanto todos os lugares dos dois times estão ocupados, o jogador que está fora do time e no servidor não tem para onde voltar, seja qual for o motivo da saída: o plugin deixa de esperar, não pede que ele volte, e o tempo não volta se um lugar abrir depois. Quem entra num lugar de uma partida em andamento, com ou sem `!accept`, passa a ter de ficar, e quem entra de novo começa com o tempo inteiro. Ir para os espectadores por uma configuração do próprio jogo conta como `!s`: um lerp que o `lerpmonitor` recusou, taxas que o `ratemonitor` recusou (com `rm_countermeasure 2`), ambos reconhecidos porque o jogador é movido no mesmo instante em que as suas configurações chegam, e a terceira pessoa que o `l4d_thirdpersonshoulderblock` bloqueia, que o plugin pergunta ao jogo do jogador (`c_thirdpersonshoulder`). Os três são opcionais e lidos onde estão carregados; ser movido por um administrador ou por um mix continua não sendo abandono.

O `l4d2_incidents` envia `{"communityId":"7656...","name":"...","map":"...","kind":"TeamDamage","secondsAgo":15,"details":{...}}`, em que `kind` é `TeamDamage`, `Death` ou `Fall`. Ele conta o dano que chegou à vida, desde que a rodada começa, e guarda a contagem pelo SteamID64. Os tiros são bloqueados antes de virar dano, porque o `l4d2_godframes_control_merge` aplica o dano das espingardas de um jeito que nenhum plugin consegue bloquear. Uma morte conta quando nenhum jogador e nenhum infectado a causou: uma queda, um `trigger_hurt`, um comando kill ou dano próprio; quem já estava caído fica de fora. A resposta é `{"outcome":"Recorded","id":1,"clipId":0,...}`. Enquanto o site não responde, ele envia de novo a cada 30 segundos, e o que sobra quando o plugin é descarregado fica em `addons/sourcemod/data/l4d2_incidents_<porta>.json`.

O código compartilhado está em `scripting/include/l4d2_playstats_hub.inc`: as cvars compartilhadas, a requisição com o token (`PlayStatsHub_CreateShortRequest` desiste depois de 3 segundos para conectar ou 5 no total), o endereço do site como o chat o mostra e o heartbeat.

## Compilação

Você só precisa disto para mudar os plugins. O compilador é o `spcomp`, do pacote do SourceMod (`addons/sourcemod/scripting/`). Os plugins do repositório são compilados com o **SourceMod 1.12.0.7260**; baixe essa versão em <https://github.com/alliedmodders/sourcemod/releases/tag/1.12.0.7260> e descompacte em `plugins/.sourcemod/` (ignorada pelo Git), ou aponte para ela com `SPCOMP`.

Windows:

```powershell
./build.ps1
./build.ps1 -Spcomp "C:\sourcemod\addons\sourcemod\scripting\spcomp.exe"
```

Linux e macOS:

```bash
./build.sh
SPCOMP=~/sourcemod/addons/sourcemod/scripting/spcomp64 ./build.sh
```

Os dois compilam todo arquivo `.sp` de `left4dead2/addons/sourcemod/scripting/` direto em `left4dead2/addons/sourcemod/plugins/`, e o `l4d2_abandon`, o `l4d2_broadcast_accounts`, o `l4d2_championship_access`, o `l4d2_clip`, o `l4d2_incidents`, o `l4d2_playstats_sync`, o `l4d2_ranking`, o `l4d2_server_redirect`, o `l4d2_shared_queue` e o `l4d2_show_patent_icon` na pasta `optional/` dela. Faça commit dos arquivos `.smx` junto com os fontes. Os arquivos include padrão do SourceMod são lidos da pasta `include` ao lado do compilador; defina `SOURCEMOD_INCLUDE` se eles estiverem em outro lugar.

A compilação é reproduzível: os mesmos fontes e o mesmo compilador geram os mesmos bytes no Windows e no Linux. Para isso, os scripts compilam em uma pasta temporária com caminhos de include relativos, fixam a data e a hora de compilação que o SourceMod embute (`__DATE__` e `__TIME__`), gravam os plugins sem compressão (`-z0`, porque o zlib não comprime do mesmo jeito em todo sistema) e cada plugin define o tamanho da sua pilha com `#pragma dynamic` (senão a estimativa do compilador muda de uma execução para outra). Cada plugin também é compilado uma vez com `-E`, então qualquer aviso faz a compilação falhar.

`./build.sh --check` (ou `./build.ps1 -Check`) compila na pasta temporária e falha se um `.smx` do repositório está faltando, é diferente do resultado, não tem fonte, ou não está na sua pasta. O workflow `Plugins` roda essa verificação em todo push e pull request que mexe em `plugins/`, com o SourceMod 1.12.0.7260 conferido pelo SHA-256, e guarda a pasta `left4dead2` como artefato da execução. O workflow de release roda a mesma verificação e empacota a pasta `left4dead2` do repositório, este guia, a licença e o aviso em `l4d2-playstats-hub-plugins.zip`.

Regras de código: comentários só para o porquê que o código não mostra, constantes como `#define` no topo do arquivo, e os arquivos include de terceiros ficam exatamente como vieram.

## Testado em um servidor de jogo

Os plugins rodam nos servidores de jogo de [l4d2.com.br](https://l4d2.com.br/), servidores Linux baseados no L4D2 Competitive Rework. Alguns deles também foram testados em um servidor de jogo local no Windows com ZoneMod, com bots no lugar da maioria dos jogadores. A compilação é verificada no Windows e no Linux, e os plugins compilam sem avisos. Ainda não testado: um servidor sem o L4D2 Competitive Rework. O texto exato das mensagens do próprio SourceMod pode mudar com a versão dele, então este guia as descreve em vez de citar.

## Licença

Os plugins são distribuídos sob a [GNU General Public License, versão 3](LICENSE), como o SourceMod exige. O [NOTICE.md](NOTICE.md) lista os arquivos include de terceiros e de onde eles vêm.
