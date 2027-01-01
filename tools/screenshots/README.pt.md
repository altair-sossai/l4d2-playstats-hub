# Ferramenta de capturas de tela

Tira as capturas de tela usadas pela documentação e as salva em `docs/images/<lang>/`, uma pasta por idioma da interface (`en`, `pt`, `es`). Ela controla um Edge ou Chrome headless pelo protocolo DevTools. Precisa do Node 22 ou mais novo e não tem dependências.

## O que ela captura

| Comando | Capturas | Requer |
|---|---|---|
| `terminal` | O instalador e os comandos do Docker, desenhados como janelas de terminal a partir da saída gravada em [terminal/](terminal/). As mesmas imagens vão para a pasta de cada idioma. | Nada mais. |
| `wizard` | Cada passo do assistente de primeira configuração, do código de configuração até o site pronto. | Um site iniciado com uma pasta de dados vazia, e o código de configuração dele. |
| `switch` | A instalação do l4d2.com.br para [Trocando o site antigo](../../docs/switch-from-old-site.pt.md): o assistente e as páginas de administração com os valores desse site, e a visão geral depois da importação. | Um site iniciado com uma pasta de dados vazia, o código de configuração dele e o logo do site. Para a visão geral, a pasta de dados depois da importação. |
| `site` | Todas as páginas públicas, a loja de skins, o ranking da comunidade, os campeonatos, os banimentos, os clipes, as regras, as ocorrências, as notificações, o layout de celular, os dois temas e todas as páginas da administração. | Um site com dados, logado pelo login de desenvolvimento. |

As listas de capturas ficam em [site.js](site.js), [wizard.js](wizard.js) e [terminal-shots.json](terminal-shots.json). Cada captura tem um nome, uma página, uma largura (1280 para desktop, 390 para celular), as ações feitas antes da captura e o que guardar: a página inteira, a parte visível ou um elemento. As imagens são WebP com qualidade 80. Depois de abrir uma página, a ferramenta move o ponteiro uma vez, como um visitante faria, já que o site só busca os jogadores online, mostrados na barra do menu, depois da primeira interação.

## Rodando o site para ela

Os comandos `site` e `wizard` fazem login pelo login de desenvolvimento (`/dev/sign-in/<SteamID64>`), que só existe no ambiente Development com o login de teste permitido. Publique o site e rode-o com uma pasta de dados sua:

```bash
dotnet publish src/L4D2PlayStats.Hub.Web -c Release -o ./shots-run
```

```bash
cd shots-run
ASPNETCORE_ENVIRONMENT=Development Development__AllowTestSignIn=true Hub__DataDirectory=/path/to/data ./L4D2PlayStats.Hub.Web --urls http://localhost:5103
```

Nunca aponte para uma pasta de dados de produção: o comando `site` compra uma skin e o comando `wizard` conclui a configuração.

## O assistente

Inicie o site com uma pasta de dados vazia. Ele mostra o código de configuração e o grava em `setup-code.txt` na pasta de dados. Depois:

```bash
node tools/screenshots/capture.js wizard --base http://localhost:5103 --lang en --admin 76561198000000000 --setup-code <code>
```

O assistente roda só uma vez por pasta de dados. Para cada idioma, pare o site, esvazie a pasta, inicie de novo e use o novo código. A ferramenta esconde o campo do login de desenvolvimento antes de cada captura, já que um site de produção não mostra esse campo. Depois do último passo, ela abre a página do novo servidor na área de administração e envia um heartbeat como um servidor de jogo faria, para que o status da conexão fique verde.

## O roteiro de troca

O comando `switch` preenche o assistente e as páginas de administração com os valores do l4d2.com.br, listados no começo do [switch.js](switch.js), e captura cada passo como `switch-*.webp`. Inicie o site com uma pasta de dados vazia, como para o assistente, e depois:

```bash
node tools/screenshots/capture.js switch --base http://localhost:5103 --lang pt --admin 76561198000000000 --setup-code <código> --logo logo.png --site-address http://124.198.128.43:5090
```

`--site-address` troca o endereço local nas linhas mostradas para o servidor de jogo. O mesmo comando configura um site de verdade: `--admins` adiciona mais administradores, `--steam-key-file` lê a chave da Steam Web API de um arquivo e `--token-file` grava o token do servidor de jogo num arquivo, para que nenhum dos dois apareça na tela. Com `--step overview` ele só captura a visão geral da área de administração, depois que as estatísticas forem importadas.

## Dados fictícios

As capturas de tela da documentação mostram jogadores fictícios. Elas foram feitas com uma cópia dos dados de uma comunidade real em que cada pessoa foi trocada por uma inventada, então as partidas, os rankings e os números parecem reais, mas nenhum apelido, avatar, SteamID ou endereço pertence a alguém. O [fictional-data.js](fictional-data.js) faz essa cópia a partir de uma pasta de dados sua:

```bash
node tools/screenshots/fictional-data.js --from /path/to/real/data --to /path/to/fictional/data
```

- Ele só lê a pasta do `--from`, e para se outro programa, como o site, estiver com o banco de dados dela aberto (detectado no Windows e no Linux). Pare o site antes, ou passe uma cópia da pasta.
- A pasta do `--to` precisa ser nova ou estar vazia. Ela recebe o banco de dados, o logo e avatares novos; os avatares reais e as chaves não são copiados.
- Cada SteamID vira um cujo número de conta começa em 4.000.000.000, uma faixa que a Steam ainda não usa, então nenhum link de perfil leva a uma pessoa real. Os administradores vêm primeiro, então o primeiro é sempre `76561201960265728`. Os SteamIDs mudam em todas as tabelas, nas configurações e nos arquivos de estatísticas brutos, em todos os formatos em que aparecem (SteamID64, `STEAM_x:y:z` e `[U:1:n]`).
- Cada nome vira um apelido de jogador inventado, o mesmo para a mesma pessoa em todo lugar, incluindo os arquivos de estatísticas brutos, os nomes anteriores, os nomes Steam, exibido, mais usado e forçado dos perfis e todo nome guardado junto de um SteamID (como quem adicionou ou alterou um registro). Um jogador que usou vários nomes recebe vários nomes fictícios.
- Cada jogador que tinha avatar ganha um novo, um quadrado colorido com iniciais ou uma forma simples, desenhado no Edge ou no Chrome.
- Os endereços IP das conexões de jogadores viram endereços das faixas de documentação (`198.51.100.0/24` e `192.0.2.0/24`), e, passados os primeiros 500 endereços, da faixa de benchmark `198.18.0.0/15`, que também não é roteada na internet. Os servidores de jogo viram `L4D2 Competitive #1`, `#2`... em `203.0.113.10`, com os identificadores `l4d2-competitive-1`, `l4d2-competitive-2`...: os tokens deles mantêm a mesma chave com o novo identificador.
- As tabelas com texto livre escrito por pessoas, que não viram fictícias, são esvaziadas: campeonatos, banimentos, pedidos de banimento, punições, notificações, canais de live, pedidos de nome e a fila. O comando `site` cria os próprios campeonatos e banimentos fictícios. As imagens dos campeonatos não são copiadas.
- Os segredos das configurações são apagados: a chave da Steam Web API, o ID de analytics, a chave do serviço do Anti-Cheat e o destino do backup, e o backup automático é desligado. Os servidores de jogo guardam só um hash da chave; para enviar dados como um deles, gere uma chave nova na página dele.
- O catálogo de skins fica como está, já que ele dá o crédito aos autores das skins na Oficina Steam.

Os nomes, SteamIDs e avatares vêm de uma semente aleatória, que a ferramenta mostra; passe-a de novo com `--seed` para ter o mesmo resultado a partir dos mesmos dados. Ela precisa do Node 22.16 ou mais novo, sem flags. Quando ela terminar, inicie o site com a nova pasta, faça login com o SteamID64 que ela mostrou para o administrador e rode **Administração > Visão geral > Reprocessar todas as partidas**, para que cada partida seja montada de novo a partir dos arquivos fictícios.

## O resto do site

O comando `site` espera uma pasta de dados, como a cópia fictícia acima, com:

- todos os módulos ligados em **Administração > Módulos**;
- dois servidores de jogo, com os tokens deles;
- alguns votos da comunidade, um banimento do chat e um comando remoto, para que essas páginas não fiquem vazias;
- os dados da Steam dos jogadores (horas, nível, data de criação da conta e banimentos), senão a página do jogador mostra **Não disponível** e os campeonatos não mostram as horas. O site lê esses dados com uma chave da Steam Web API, que não encontra nada para SteamIDs fictícios, então, para jogadores fictícios, preencha as colunas da Steam de `PlayerProfiles` com valores inventados com o site parado. Inicie o site uma vez antes, para que o banco tenha essas colunas;
- alguns backups em **Administração > Backup**, um deles com falha, para que a lista de backups recentes não fique vazia. O Azurite, o emulador do Azure Storage, pode recebê-los na própria máquina: inicie-o com `npx azurite-blob --skipApiVersionCheck`, salve a string de conexão dele (`UseDevelopmentStorage=true` ou a completa, com `devstoreaccount1`) e um nome de contêiner, e clique em **Fazer backup agora**. A captura `admin-backup` então preenche o formulário com um endereço de contêiner de exemplo, que nunca é salvo.

```bash
node tools/screenshots/capture.js site --base http://localhost:5103 --lang en --admin <SteamID64 of an administrator> --player <SteamID64 of a player with matches and stars> --token <token of server 1> --token <token of server 2>
```

Antes das capturas do servidor ao vivo, ela envia a partida ao vivo de cada servidor, do jeito que os plugins fazem, com os jogadores do topo do ranking do site, e espera o atraso da página ao vivo. Reinicie o site antes de cada idioma, para que o chat ao vivo comece vazio. Antes das capturas da loja, ela faz o reembolso das compras do jogador e depois compra a primeira skin que o jogador consegue pagar. As capturas de banimento do chat adicionam um banimento para o `--banned`. Antes da captura das conexões de jogadores, ela envia conexões do jogador e de dois outros jogadores do ranking a partir do mesmo endereço. Antes da captura das configurações do Anti-Cheat, ela coloca os dois primeiros jogadores do ranking na whitelist e os seis seguintes na lista obrigatória, e salva o modo. Ela também muda os dados, então use uma cópia que possa ser descartada: bloqueia dois votantes do ranking da comunidade para a página de votação bloqueada, adiciona o sexto jogador do ranking como administrador e importa nomes forçados para os jogadores do 11º ao 16º e adiciona um para o 17º. Antes das capturas dos banimentos, ela envia banimentos e conexões como os plugins fazem, para jogadores do ranking, e antes das capturas dos campeonatos ela cria três campeonatos ([championships.js](championships.js)): uma liga encerrada, uma copa em andamento com draft, classificação e chave, e um que aceita pedidos para participar, com imagens desenhadas no navegador. Antes das capturas dos clipes, ela gera a chave de transmissão do primeiro servidor, coloca o servidor no ar com um identificador de vídeo que nenhum vídeo tem, para que a página de um clipe não mostre nada de uma transmissão real, e envia cinco clipes como o plugin faz, que os autores mostram para todos, menos o último; depois espera cerca de dois minutos até os clipes ficarem prontos. Antes das capturas das regras, ela escreve as regras nos três idiomas e envia quatro abandonos de partida para os jogadores do 29º ao 32º do ranking: o primeiro enquanto o site só registra, os outros depois de ligar as punições, e desfaz um. Antes das capturas das ocorrências, ela envia uma queda, uma morte e um caso de fogo amigo para os jogadores do 33º ao 36º. Um botão que pede confirmação é confirmado sozinho. Use uma cópia nova dos dados para cada idioma.

O login de desenvolvimento não tem nome da Steam, então ele usa o nome que o site conhece para esse jogador. O menu, as compras e os registros de auditoria só mostram `Player <SteamID64>` para um usuário que o site não conhece.

## As janelas de terminal

Os arquivos em [terminal/](terminal/) são a saída real dos comandos, gravada com cores em um contêiner descartável `jrei/systemd-ubuntu:24.04` (`docker exec -t`). A ferramenta reproduz essa saída em um pequeno emulador de terminal e tira uma captura do resultado. Para gravar de novo, rode o comando em um contêiner e salve a saída dele:

```bash
docker exec -t <container> bash -c "stty cols 96 rows 30; playstats-hub status" > tools/screenshots/terminal/linux-status.log
```

Para os comandos do Docker, instale o Docker dentro desse contêiner (`curl -fsSL https://get.docker.com | sh`) e dê ao `/var/lib/docker` e ao `/var/lib/containerd` dele volumes próprios (`-v <volume>:/var/lib/docker`), já que as imagens não se descompactam no sistema de arquivos do próprio contêiner.

Depois:

```bash
node tools/screenshots/capture.js terminal
```

## Opções

| Opção | Significado |
|---|---|
| `--base` | Endereço do site. |
| `--lang` | `en`, `pt` ou `es`. Define o idioma da interface antes da primeira captura. |
| `--admin` | SteamID64 de um administrador desse site. |
| `--player` | SteamID64 usado para a página do jogador, a loja e as conexões de jogadores. As compras dele são reembolsadas antes das capturas da loja, para que ele possa comprar de novo. Padrão: o primeiro jogador do ranking. |
| `--voter` | SteamID64 de um jogador que ainda pode votar hoje, para a página de votação. Padrão: `--player`. |
| `--banned` | SteamID64 usado nas capturas de banimento do chat. Padrão: `--player`. |
| `--token` | Token de um servidor de jogo, `identifier:key`. Repita para um segundo servidor. |
| `--setup-code` | O código de configuração, para o assistente. |
| `--only` | Nomes das capturas a tirar de novo, separados por vírgula. |
| `--out` | Pasta das imagens. Padrão: `docs/images`. |
| `--langs` | Para o `terminal`: as pastas de idioma a gravar. Padrão: `en,pt,es`. |
| `--browser` | Caminho do Edge ou do Chrome, se ele não for encontrado sozinho. |
