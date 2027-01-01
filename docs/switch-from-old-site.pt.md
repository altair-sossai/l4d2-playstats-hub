# Trocando o site antigo

🌐 [English](switch-from-old-site.md) | **Português** | [Español](switch-from-old-site.es.md)

Como substituir uma cópia em funcionamento do site anterior (`l4d2-playstats-web` com `l4d2-playstats-api`) por este, na mesma máquina, sem mudar os endereços que os jogadores já usam. O exemplo é a instalação do l4d2.com.br: uma VPS Ubuntu em `124.198.128.43` onde o nginx serve `https://l4d2.com.br` e repassa para o site antigo na porta `5000`, o jogo abre `http://124.198.128.43:5000`, e o servidor de jogo é baseado no [l4d2-zone-server](https://github.com/altair-sossai/l4d2-zone-server). Troque os nomes e endereços pelos seus.

## Conteúdo

- [O plano](#o-plano)
- [Parte 1: instale o site novo ao lado do antigo](#parte-1-instale-o-site-novo-ao-lado-do-antigo)
- [Parte 2: teste com um servidor de jogo](#parte-2-teste-com-um-servidor-de-jogo)
- [Parte 3: a troca](#parte-3-a-troca)
- [Deploy automático](#deploy-automático)
- [Parte 4: voltando atrás](#parte-4-voltando-atrás)

## O plano

| Parte | O que muda | O que os jogadores percebem |
|---|---|---|
| 1 | O site novo roda na porta `5090`, ao lado do antigo. O nginx e o site antigo não são alterados. | Nada. |
| 2 | Um servidor de jogo envia as partidas dele para o site novo. | As partidas desse servidor deixam de chegar ao site antigo. |
| 3 | O site antigo para e o novo assume a porta dele, a `5000`. O nginx continua repassando `https://l4d2.com.br` para ela. | As páginas novas, nos mesmos endereços. |
| 4 | Só se algo der errado: o site antigo volta. | As páginas antigas de novo. |

Mantenha `/home/l4d2-playstats-web`, a pasta do site antigo, como está até ter certeza: voltar atrás precisa dela.

## Parte 1: instale o site novo ao lado do antigo

No l4d2.com.br esta parte foi feita em 19 de novembro de 2026. O site novo roda em `http://124.198.128.43:5090` com o ranking do site antigo, e nada do que os jogadores usam mudou.

### Rode o instalador

1. Conecte-se à VPS por SSH como `root`, ou com um usuário que possa usar `sudo`.
2. Rode o instalador sem domínio. Sem `HUB_DOMAIN` ele não instala o Caddy, então o nginx e as portas 80 e 443 ficam como estão. `HUB_PORT=5090` não é a `5080` padrão do instalador porque, nesta VPS, essa porta já é usada pela API do anti-cheat (`127.0.0.1:5080`):

   ```bash
   curl -fsSL https://raw.githubusercontent.com/altair-sossai/l4d2-playstats-hub/main/deploy/install.sh | sudo HUB_PORT=5090 bash
   ```

   ![O instalador na VPS do l4d2.com.br](images/pt/switch-installer.webp)

3. Abra a porta `5090`. Com o UFW ativo, o instalador já fez isso; senão rode `sudo ufw allow 5090/tcp`. Nesta VPS o UFW está desligado. Se o seu provedor de hospedagem tem um firewall próprio, abra a porta nele também.

O instalador só acrescenta a aplicação: `/opt/l4d2-playstats-hub`, os dados em `/var/lib/l4d2-playstats-hub`, a configuração em `/etc/l4d2-playstats-hub/hub.env`, o serviço `l4d2-playstats-hub` e o comando `playstats-hub`. O site antigo, a API do anti-cheat e o nginx continuam nas portas deles:

![O site antigo na 5000, a API do anti-cheat na 5080, o nginx na 80 e na 443, e o site novo na 5090](images/pt/switch-ports.webp)

[Instalando em uma VPS Linux](install-linux.pt.md) explica cada passo do instalador e os comandos `playstats-hub`.

### O assistente de configuração

Abra `http://124.198.128.43:5090`. O assistente é explicado em [Configuração inicial](manual/first-run.pt.md); estes são os valores usados no l4d2.com.br.

1. Cole o código de configuração que o instalador mostrou e entre com a Steam. Essa conta vira o primeiro administrador.

   ![O código de configuração](images/pt/switch-setup-code.webp)

2. O site:

   | Campo | Valor | De onde vem |
   |---|---|---|
   | Nome do site | `L4D2 Competitive` | O nome no título das páginas antigas. |
   | Logo do site | `logo.png` | O logo do site antigo, `wwwroot/imgs/logo.png` no `l4d2-playstats-web`. |
   | Idioma padrão | Português | |
   | Fuso horário | `America/Sao_Paulo` | |
   | Duração da temporada, em meses | `2` | O site antigo começava um ranking novo a cada dois meses. |
   | Chave da Steam Web API | A primeira chave de `SteamApiKey` | `/home/l4d2-playstats-web/appsettings.json`. O site antigo guarda duas chaves separadas por `;`; o site novo usa uma. |

   ![O passo do site](images/pt/switch-site.webp)

3. Os módulos: tudo o que o site antigo tinha. O ranking da comunidade fica desligado, porque o site antigo não tinha.

   ![O passo dos módulos](images/pt/switch-modules.webp)

4. O servidor de jogo: o nome `l4d2.com.br | Competitive`, o mesmo do site antigo, e o endereço `124.198.128.93:27015`, o IP de `server.l4d2.com.br` e a porta do servidor de jogo.

   ![O passo do servidor de jogo](images/pt/switch-server.webp)

5. **Criar** mostra as duas linhas para o servidor de jogo. Copie o token agora: ele aparece só uma vez. No l4d2.com.br ele foi guardado na VPS em `/root/l4d2-playstats-hub-server-token.txt`, que só o `root` pode ler. Ele é usado para trazer os dados antigos, logo abaixo, e na [Parte 2](#parte-2-teste-com-um-servidor-de-jogo).

   ![As linhas para o servidor de jogo](images/pt/switch-server-token.webp)

6. **Continuar** e **Concluir**. O site abre a área de administração.

   ![A área de administração logo depois do assistente](images/pt/switch-done.webp)

### O resto da administração

| Página | O que foi definido | De onde vem |
|---|---|---|
| **Configurações → Aparência** | Os três links do rodapé do site antigo (Server repository, GitHub, Steam), as palavras-chave para buscadores e o ID do Google Analytics `G-4QMNBJLQST`. | O `_Layout.cshtml` antigo. Com o mesmo ID do Google Analytics, as visitas continuam no mesmo relatório. |
| **Configurações → Site** | O **Endereço público do site** fica vazio até a [Parte 3](#parte-3-a-troca). | |
| **Configurações → Privacidade** | Contas relacionadas vistas por todos, o padrão. | O site antigo mostrava para todos. |
| **Administradores** | As três contas de `ServerAdmins`. | `/home/l4d2-playstats-web/appsettings.json`. |
| **Servidores de jogo → l4d2.com.br \| Competitive** | Endereço alternativo `server.l4d2.com.br`. | O `ServerDns` do site antigo. A página do servidor ao vivo mostra os dois endereços, como a antiga. |
| **Modos de jogo** | Uma regra para cada um de `ZoneMod v*`, `NeoMod Tourney *` e `VanillaMod *`: 4 jogadores por time, pelo menos 2 mapas, contando para o ranking. A regra `*` de um site novo fica como **Outras configurações**, sem contar. | O `ConfigurationName` do servidor antigo, `^(NeoMod Tourney\|ZoneMod\|VanillaMod) v?\d+\.\d+(?:\.\d+)?[a-z]?$`: só essas três configurações entravam no ranking. |
| **Configurações do Anti-Cheat** | Serviço `https://aac.l4d2.com.br` e download `https://l4d2playstats.blob.core.windows.net/anti-cheat/L4D2AntiCheat.exe`. | Os endereços que o site antigo usava. |
| **Catálogo** da loja de skins | Nada a fazer: as 196 skins do site antigo foram importadas quando a loja foi ligada. | |

![Configurações](images/pt/switch-settings.webp)

![A página do servidor de jogo, com os dois endereços](images/pt/switch-server-page.webp)

![As regras de modo de jogo](images/pt/switch-game-modes.webp)

![As configurações do Anti-Cheat](images/pt/switch-anti-cheat-settings.webp)

### Traga os dados do site antigo

O ranking, as partidas e o histórico são montados a partir dos arquivos de estatísticas que a API antiga guardava na tabela `Statistics` do armazenamento do Azure. Um programa à parte, o `l4d2-playstats-importer` (fora deste repositório), lê essa tabela sem alterá-la e envia cada arquivo para `POST /api/statistics` com o token do servidor de jogo, o mesmo caminho que os plugins usam:

```bash
dotnet run -c Release -- dump ./dump --settings local.settings.json
dotnet run -c Release -- upload ./dump http://124.198.128.43:5090 "<token do servidor de jogo>"
```

O `dump` pega a string de conexão do armazenamento em `Values:AzureWebJobsStorage` do `local.settings.json` do `l4d2-playstats-api`. Em 19 de novembro de 2026 ele gravou 6.648 arquivos, até as partidas de 17 de novembro, e todos foram aceitos: 1.835 partidas, 1.769 delas ranqueadas, 859 jogadores e 15 temporadas. O ranking da temporada atual mostrou os mesmos jogadores, na mesma ordem, que o site antigo.

![A visão geral depois da importação](images/pt/switch-overview.webp)

Rode os dois comandos de novo logo antes da [Parte 3](#parte-3-a-troca). Um arquivo que o site já tem é substituído, não entra duas vezes, então só as partidas jogadas desde o último envio são novas.

Nada mais do site antigo é copiado: as compras de skins, os presentes e as skins equipadas, os banimentos do chat e as listas do Anti-Cheat começam vazios. Cadastre de novo os banimentos do chat e os jogadores do Anti-Cheat no site novo.

### Confira

```bash
playstats-hub status
```

![O serviço rodando](images/pt/switch-status.webp)

## Parte 2: teste com um servidor de jogo

Um servidor de jogo envia as partidas para um site só. Enquanto ele aponta para o site novo, as partidas dele não chegam mais ao antigo, e não vão para lá depois. Teste com um segundo servidor de jogo se você tiver um, ou num horário tranquilo com o principal.

### Faça backup do que os plugins substituem

No servidor de jogo, guarde uma cópia dos arquivos que os novos plugins substituem, para a [Parte 4](#parte-4-voltando-atrás):

```bash
cd /path/to/the/server/left4dead2
tar -czf ~/playstats-plugins-backup.tar.gz addons/sourcemod/plugins addons/sourcemod/translations addons/sourcemod/configs/weapon_skins.cfg cfg
```

Se o servidor de jogo é instalado a partir de um repositório, como o `l4d2-zone-server`, faça as mudanças abaixo no repositório também, senão a próxima instalação traz de volta os plugins e as configurações antigas.

### Copie os plugins

Copie tudo o que está dentro da pasta `left4dead2` dos plugins (no zip da release `l4d2-playstats-hub-plugins.zip`, ou em [plugins/left4dead2](../plugins/left4dead2) neste repositório) por cima da pasta `left4dead2` do servidor:

| Arquivo | O que ele substitui |
|---|---|
| `addons/sourcemod/plugins/l4d2_gameinfo_sync.smx` e `l4d2_weapon_skins.smx` | Os antigos no mesmo lugar. |
| `addons/sourcemod/plugins/optional/l4d2_playstats_sync.smx`, `l4d2_ranking.smx` e `l4d2_show_patent_icon.smx` | Os antigos no mesmo lugar, que o `shared_plugins.cfg` dos modos de partida já carrega. |
| `addons/sourcemod/plugins/l4d2_bans.smx` e `l4d2_admins.smx` | Nada: eles são novos. Servem aos módulos [Banimentos](modules.pt.md#banimentos) e [Administradores dos servidores](modules.pt.md#administradores-dos-servidores). |
| `addons/sourcemod/plugins/optional/l4d2_server_redirect.smx` | Nada: ele é novo. Serve ao módulo [Servidor ao vivo](modules.pt.md#servidor-ao-vivo). |
| `addons/sourcemod/plugins/optional/l4d2_shared_queue.smx` | Nada: ele é novo. Serve ao módulo [Fila compartilhada](modules.pt.md#fila-compartilhada), e substitui o `l4d2_queue` só quando os modos de partida o carregam no lugar dele (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/plugins/optional/l4d2_championship_access.smx` | Nada: ele é novo. Serve ao módulo [Campeonatos](modules.pt.md#campeonatos), só quando um campeonato reserva o servidor dos seus jogos aos seus jogadores (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/plugins/optional/l4d2_broadcast_accounts.smx` | Nada: ele é novo. Serve só a um servidor que tem uma conta de transmissão, a conta Steam que transmite as partidas dele de dentro do jogo (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/plugins/optional/l4d2_clip.smx` | Nada: ele é novo. Serve ao módulo [Clipes](modules.pt.md#clipes), só num servidor com as partidas transmitidas no YouTube (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/plugins/optional/l4d2_abandon.smx` | Nada: ele é novo. Serve ao módulo [Abandonos de partida](modules.pt.md#abandonos-de-partida) (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/plugins/optional/l4d2_incidents.smx` | Nada: ele é novo. Serve ao módulo [Ocorrências](modules.pt.md#ocorrências) (veja [Conectando um servidor de jogo](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida)). |
| `addons/sourcemod/translations/**` | Os textos das versões antigas. Copie junto com os arquivos `.smx`: os textos do ranking mudaram. |
| `addons/sourcemod/configs/weapon_skins.cfg` | As mesmas armas e skins. |
| `addons/sourcemod/scripting/**` | Os fontes, usados só para compilar. |
| `cfg/playstats.cfg` | Nada: ele é novo. |

Precisa existir só uma cópia de cada plugin. Nenhum deles pode ficar em outra pasta, como um `l4d2_playstats_sync.smx` antigo na própria `addons/sourcemod/plugins/`.

### Mude as configurações

| Arquivo | Mudança |
|---|---|
| `cfg/cfgogl/zonemod/shared_cvars.cfg` e `cfg/cfgogl/neomod/shared_cvars.cfg` | Apague `confogl_addcvar playstats_url ...`, a API antiga, que faria os plugins apontarem de volta para ela em toda partida, e `confogl_addcvar ranking_url ...`, que não existe mais. Mantenha as outras linhas: `patent_icon_enabled`, `weapon_skins_*`, `gameinfo_*` e `anti_cheat_*` funcionam como antes. |
| `cfg/server_secrets.cfg` | Apague `playstats_access_token`. Adicione `playstats_url` e `playstats_token` (abaixo). |
| `cfg/server.cfg` | Defina `l4d2_web_url` com o endereço do site novo. Se quiser, adicione `sm plugins load optional/l4d2_playstats_sync.smx` no fim, para que o site veja o servidor enquanto nenhum modo de partida está carregado. |
| `cfg/sharedplugins.cfg` | Opcional: as linhas `sm plugins load` do [Passo 5](game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida), para os modos de partida que ainda não carregam estes plugins (no `l4d2-zone-server`, todos os modos menos ZoneMod e NeoMod). |

As linhas para o `cfg/server_secrets.cfg`, com o token do servidor de jogo (no l4d2.com.br, em `/root/l4d2-playstats-hub-server-token.txt` na VPS) no lugar do exemplo:

```text
playstats_url "http://124.198.128.43:5090"
playstats_token "l4d2-com-br-competitive:3f9c…"
```

E a linha para o `cfg/server.cfg`:

```text
sm_cvar l4d2_web_url "http://124.198.128.43:5090"
```

- `playstats_url` é um endereço HTTP simples, então o navegador dentro do jogo também o abre e o `playstats_ingame_url` pode ficar vazio.
- `l4d2_web_url` é lido só pelo plugin de anti-cheat (1.7.0 ou mais novo, que pega o token do `playstats_token`; as versões anteriores também precisavam de `l4d2_web_secret` com o mesmo token), para as listas de [Quem precisa usar o Anti-Cheat](manual/anti-cheat.pt.md#quem-precisa-usar-o-anti-cheat). As listas antigas não são copiadas: adicione os jogadores de novo no site novo antes de ligar o anti-cheat.
- Deixe o `playstats_public_url` desligado por enquanto. Ele é definido na Parte 3; antes disso, o chat mandaria os jogadores para a loja do site antigo.
- Com estas linhas no arquivo de segredos, você não precisa do `exec playstats.cfg`: o resto do `cfg/playstats.cfg` só mostra os padrões, e os modos de partida do `l4d2-zone-server` já definem o `sm_stats_writestats`.
- Nunca defina `playstats_token` com `confogl_addcvar`: o Confogl mostra no chat os valores que ele acompanha.

### Confira

1. Reinicie o servidor de jogo enquanto ele está vazio e carregue um modo de partida, por exemplo com `!match`.
2. No console do servidor, `sm plugins list` precisa mostrar os plugins que você copiou, nenhum com falha e nenhum duas vezes. Depois, `sm_playstats_test` precisa responder `Connected to the site`.
3. No site novo, abra **Administração → Servidores de jogo** e o servidor. Ele precisa dizer **Conectado**, com a lista de conferência do [Passo 6](game-server.pt.md#passo-6-verifique-a-conexão).
4. Jogue um mapa completo. A partida aparece em **Partidas**, a rodada em **Servidor**, e o chat do site chega ao jogo.
5. No jogo, `!ranking` abre o painel do ranking. Com `weapon_skins_enabled 1`, `!skin status` responde; com `patent_icon_enabled 1`, os ícones das patentes aparecem antes da partida.

## Parte 3: a troca

No l4d2.com.br a troca foi feita em 19 de novembro de 2026. Os pipelines `l4d2-playstats-web` e `l4d2-playstats-api` e a release `l4d2-playstats-api` foram apagados do Azure DevOps, então nada publica de novo o site antigo ou a API antiga.

Faça isso enquanto ninguém estiver jogando. Depois disso os dois sites escutam na porta `5000`, então o antigo para primeiro.

1. Traga as partidas jogadas desde a importação: rode de novo os dois comandos de [Traga os dados do site antigo](#traga-os-dados-do-site-antigo).
2. Pare o site antigo, mantendo os arquivos dele: `sudo screen -S l4d2-playstats-web -X quit`. Ele roda num `screen` do `root`, então `sudo screen -ls` o mostra ao lado do `l4d2-anticheat-api`, que continua.
3. Impeça que ele inicie no boot: rode `sudo crontab -e` e coloque `#` na frente de `@reboot /home/l4d2-playstats-web/bash/bootstrap.sh`. Mantenha a linha do `l4d2-anticheat-api`.
4. Desligue a publicação automática do site antigo, o pipeline do Azure Pipelines do `l4d2-playstats-web`. Senão um push o inicia de novo na porta `5000`.
5. Passe o site novo para a porta `5000`: no `/etc/l4d2-playstats-hub/hub.env`, troque `ASPNETCORE_URLS=http://0.0.0.0:5090` por `ASPNETCORE_URLS=http://0.0.0.0:5000`, depois rode `sudo playstats-hub restart` e `playstats-hub status`.
6. Confira: `curl -s http://127.0.0.1:5000/api/ping` responde, `https://l4d2.com.br` e `http://124.198.128.43:5000` mostram o site novo, e o login com a Steam funciona em `https://l4d2.com.br`.
7. Em **Administração → Configurações → Site**, defina o **Endereço público do site** como `https://l4d2.com.br`.
8. No servidor de jogo, aponte tudo para a porta `5000` e defina o endereço que os jogadores leem no chat: as duas primeiras linhas no `cfg/server_secrets.cfg`, a última no `cfg/server.cfg`. Depois troque o mapa ou reinicie o servidor, e rode o `sm_playstats_test` de novo:

   ```text
   playstats_url "http://124.198.128.43:5000"
   playstats_public_url "https://l4d2.com.br"
   sm_cvar l4d2_web_url "http://124.198.128.43:5000"
   ```

9. Feche a porta `5090`, que não é mais usada: `sudo ufw delete allow 5090/tcp` com o UFW ativo, e no firewall do provedor se você a abriu lá.

Os plugins também poderiam usar `https://l4d2.com.br`; o endereço simples os mantém funcionando aconteça o que acontecer com o certificado. O nginx não precisa de mudança: ele continua repassando `https://l4d2.com.br` para a porta `5000`, e o site novo confia nos cabeçalhos `X-Forwarded-*` de um proxy na mesma máquina. Se o login com a Steam voltar para um endereço `http://` ou para o endereço IP, o `location` do nginx precisa repassar estes cabeçalhos:

```nginx
proxy_set_header Host $host;
proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
proxy_set_header X-Forwarded-Proto $scheme;
```

A [página do servidor ao vivo](manual/live-server.pt.md) recebe as atualizações por um WebSocket em `/hubs/live`. O nginx só repassa WebSockets com estas linhas no mesmo `location`; as outras páginas continuam funcionando como antes com elas. Sem elas a página passa a usar Server-Sent Events ou long polling, que funcionam mas pesam mais:

```nginx
proxy_http_version 1.1;
proxy_set_header Upgrade $http_upgrade;
proxy_set_header Connection $connection_upgrade;
```

O `$connection_upgrade` vem deste `map`, escrito uma vez no bloco `http` (em `/etc/nginx/nginx.conf`, ou num arquivo em `/etc/nginx/conf.d/`) se ainda não existir. Depois confira e recarregue com `sudo nginx -t && sudo systemctl reload nginx`:

```nginx
map $http_upgrade $connection_upgrade {
    default upgrade;
    ''      close;
}
```

## Deploy automático

No l4d2.com.br uma release deste repositório atualiza o site e os plugins do servidor de jogo:

| O quê | Como |
|---|---|
| A release | Todo push na `main` que passa nas verificações (Build and test e Plugins, as que rodarem para ele; o Browser tests e o Databases só rodam à mão) vira release pelo workflow [Auto release](../.github/workflows/auto-release.yml) do GitHub: ele marca o commit com a próxima versão de correção (`v0.10.1` vira `v0.10.2`) e roda o workflow [Release](../.github/workflows/release.yml) para ele. Um push que só muda documentação não roda verificações e não vira release. Só o commit mais recente da `main` vira release, e uma tag criada à mão continua funcionando como antes, por exemplo para começar uma nova versão menor. |
| O site | O pipeline `l4d2-playstats-hub` do Azure Pipelines, do [deploy/azure-pipelines.yml](../deploy/azure-pipelines.yml), roda a cada tag `v*`. Pela conexão SSH da VPS, ele espera o pacote Linux da release e roda o instalador com essa versão. Os dados e o `/etc/l4d2-playstats-hub/hub.env` são mantidos, então o site continua na porta `5000`. |
| O Anubis | O mesmo pipeline, antes do nginx, roda o [deploy/anubis/install.sh](../deploy/anubis/install.sh). Veja [A verificação das comparações de jogadores](#a-verificação-das-comparações-de-jogadores). |
| O nginx | O mesmo pipeline, logo depois do instalador, roda o [deploy/nginx/install.sh](../deploy/nginx/install.sh), que coloca em `/etc/nginx` os arquivos de [deploy/nginx](../deploy/nginx) dessa release. Veja [A configuração do nginx](#a-configuração-do-nginx). |
| Os plugins | O pipeline do `l4d2-zone-server` roda depois dele, e a cada push no `master` dele. Ele baixa o `l4d2-playstats-hub-plugins.zip` da mesma release (a mais recente, num push), copia as pastas `plugins`, `translations` e `configs` por cima do `addons` do repositório, grava o `cfg/playstats_token.cfg` a partir da variável secreta `PLAYSTATS_TOKEN` do pipeline e publica. Os plugins deste repositório não ficam mais no `l4d2-zone-server`. |

O servidor de jogo lê o token no `cfg/playstats_token.cfg`, que o `cfg/server.cfg` roda logo depois do `server_secrets.cfg`, e os endereços no `cfg/server.cfg`:

```text
playstats_url "https://l4d2.com.br"
playstats_public_url "https://l4d2.com.br"
sm_cvar l4d2_web_url "https://l4d2.com.br"
```

O navegador do jogo não abre sites HTTPS atuais, por isso o ZoneMod e o NeoMod definem `playstats_ingame_url "http://unsafe.l4d2.com.br"` nos seus `shared_cvars.cfg`: um nome que serve o mesmo site por HTTP simples, através do nginx. O site escuta só em `127.0.0.1:5000`, então de fora ele só é alcançado pelo nginx e pelos seus limites.

### A configuração do nginx

A pasta [deploy/nginx](../deploy/nginx) espelha o `/etc/nginx` da VPS do l4d2.com.br, e cada release a grava lá. **Altere esses arquivos no repositório, não na VPS**: a próxima release substitui o que foi editado à mão.

| Arquivo | O que faz |
|---|---|
| `conf.d/websocket-upgrade.conf` | O `map` do `$connection_upgrade`, para o WebSocket da página ao vivo. |
| `conf.d/rate-limit.conf` | Os limites de pedidos por endereço IP. |
| `conf.d/crawlers.conf` | Os robôs da Meta, `meta-externalagent` e `meta-webindexer`, recusados com 403 nos endereços que o `robots.txt` pede para robôs não abrirem. |
| `conf.d/anubis.conf` | Para onde vai cada comparação de jogadores: para o site quando é aberta a partir de uma página dele, para o Anubis quando não é. |
| `sites-available/l4d2.com.br` | O site: o certificado do Certbot, o proxy para a porta `5000`, o limite de 32 MB para envios, igual ao do maior formulário do site, os endereços inválidos respondidos com 404, também o de uma partida com um Steam ID no lugar do mapa, os links de troca de tema atendidos só quando são abertos a partir do site, o ícone não enviado às comparações de jogadores, onde cada limite se aplica, o host do site enviado em `X-Forwarded-Host` no lugar do que o visitante manda e a versão do nginx escondida das respostas. |
| `sites-available/unsafe.l4d2.com.br` | O mesmo site por HTTP simples, para o navegador do jogo, com os mesmos limites, endereços inválidos e cabeçalhos do `l4d2.com.br` e sem certificado. |

O script baixa os arquivos da release e os compara com os que estão em uso. Se nada mudou, não faz nada. Senão, guarda os arquivos substituídos em `/var/backups/l4d2-playstats-hub-nginx`, testa os novos com `nginx -t` e recarrega o nginx sem derrubar conexões. Se o nginx os recusar, os arquivos anteriores voltam, o site continua no ar e o pipeline falha. Nesse momento o site já está na versão nova.

São dois limites. Quem passa de um limite recebe o erro 429 até diminuir o ritmo:

| Limite | Vale para | Ritmo por endereço | Situação |
|---|---|---|---|
| `player_comparison` | `/player/{id}/{id}` | 1 por segundo, com folga de 20 | Ligado |
| `general` | As demais páginas. A API, a página ao vivo, os avatares e os arquivos estáticos não contam | 5 por segundo, com folga de 200 | Só em teste: registra quem seria recusado e não recusa ninguém |

As comparações têm um limite próprio porque existem milhões de combinações de dois jogadores e um período. Em 19 de dezembro de 2026, um único endereço começou a pedir cerca de 25 delas por segundo, contra o `robots.txt`, e levou a CPU da VPS de 6% para 25%. Um limite por endereço não segura robôs que trocam de endereço a cada poucos pedidos.

Para ver quem o limite geral recusaria, procure `dry run` no log de erros:

```bash
sudo grep 'dry run' /var/log/nginx/error.log
```

Para ligá-lo, remova a linha `limit_req_dry_run on;` de `deploy/nginx/sites-available/l4d2.com.br` e do `unsafe.l4d2.com.br` e publique uma release.

Numa máquina nova, instale antes o nginx e obtenha o certificado com `certbot certonly`: o arquivo do site aponta para o certificado, o `options-ssl-nginx.conf` e o `ssl-dhparams.pem` em `/etc/letsencrypt`, e o nginx recusa a configuração enquanto faltar algum deles. O outro site da VPS, `aac.l4d2.com.br`, não está neste repositório e o script não mexe nele.

### A verificação das comparações de jogadores

Robôs abrem centenas de milhares de comparações por dia, cada uma de um endereço novo, então um limite por endereço não os percebe. O [Anubis](https://anubis.techaro.lol), um programa gratuito e de código aberto, verifica o navegador antes da página: pede um cálculo curto em JavaScript, que leva um ou dois segundos e nenhum clique, e guarda um cookie por 7 dias.

| Quem abre `/player/{id}/{id}` | O que acontece |
|---|---|
| Quem clica numa comparação dentro do site | Vai direto para a página. |
| Quem abre o endereço diretamente, ou a partir de outro site | É verificado uma vez e depois vê a página. |
| Discord, WhatsApp, Telegram, Facebook, X, Slack e LinkedIn, para a prévia de um link | Recebem a página sem a verificação. |
| O navegador do jogo, pelo `unsafe.l4d2.com.br` | Nunca é verificado. |

A pasta [deploy/anubis](../deploy/anubis) tem tudo o que é preciso para montar isso de novo em outra máquina:

| Arquivo | O que faz |
|---|---|
| `install.sh` | Instala a versão do Anubis escrita nele, depois de conferir o SHA-256, coloca os outros arquivos no lugar e inicia o serviço `anubis@l4d2`. Se ele não iniciar, os arquivos anteriores voltam. |
| `l4d2.yaml` | As regras: quem é verificado, quem não é e a dificuldade do cálculo. |
| `l4d2.env` | Os endereços, todos só dentro da máquina, e o cookie. |
| `override.conf` | Os limites de memória e de processador do serviço. |

A chave que assina os cookies é criada na máquina, em `/etc/anubis/l4d2.key.env`, e não fica no repositório. Perdê-la só faz todos serem verificados de novo. Se o Anubis parar, o nginx manda as comparações direto para o site. Para mudar a versão dele, altere `ANUBIS_VERSION` e `ANUBIS_SHA256` no `install.sh` e publique uma release.

## Parte 4: voltando atrás

Se algo não funcionar e não der para corrigir na hora:

1. Pare o site novo e impeça que ele inicie no boot: `sudo systemctl disable --now l4d2-playstats-hub`. Os dados dele ficam em `/var/lib/l4d2-playstats-hub`.
2. Inicie o site antigo como antes: `sudo /home/l4d2-playstats-web/bash/bootstrap.sh`. Tire o `#` da linha `@reboot` dele e ligue o pipeline dele de novo.
3. No servidor de jogo, extraia o backup na pasta `left4dead2` (`tar -xzf ~/playstats-plugins-backup.tar.gz`) e reinicie o servidor. Isso traz de volta os plugins antigos e todas as configurações em `cfg`.

As partidas jogadas enquanto o servidor de jogo apontava para o site novo ficam só nele; o site antigo não as recebe. Para tentar de novo depois, volte o `ASPNETCORE_URLS` para a porta `5090` no `/etc/l4d2-playstats-hub/hub.env` e rode `sudo systemctl enable --now l4d2-playstats-hub`.
