# Testes no navegador

Verificam as principais páginas do site num Chrome ou Edge headless, para achar uma regressão de layout ou de JavaScript. Demoram demais para rodar em todo push, então por enquanto o [Browser tests](../../.github/workflows/browser-tests.yml) só roda quando iniciado à mão pela aba Actions: rode-os ali ou na sua máquina antes de uma release que muda as páginas. Eles precisam do Node 22 ou mais novo, sem dependências. Controlam o navegador com o [cdp.js](../screenshots/cdp.js) da ferramenta de capturas de tela.

## O que fazem

O [run.js](run.js) inicia o site publicado com uma pasta de dados nova e vazia, no ambiente Development com o login de desenvolvimento (`/dev/sign-in/<SteamID64>`), e o preenche como uma comunidade de verdade:

- conclui o assistente de configuração com o código de `setup-code.txt`, liga todos os módulos e cria um servidor de jogo;
- envia 14 arquivos de estatísticas, cinco partidas de 16 jogadores fictícios, feitos a partir da amostra em [tests/L4D2PlayStats.Hub.Tests/Samples](../../tests/L4D2PlayStats.Hub.Tests/Samples) com o token do servidor ([statistics.js](statistics.js), jogadores em [fixtures.js](fixtures.js));
- configura o ranking da comunidade com 4 votos por dia, envia uma partida ao vivo e registra votos da comunidade com seis jogadores.

Depois roda as verificações de [checks.js](checks.js): o ranking da página inicial (também em 390 px, sem rolagem lateral), a página do jogador e suas abas, a página de um SteamID desconhecido, as partidas, a lista de jogadores (a visão geral, a ordem por uma coluna, uma estatística e o antigo endereço do histórico), todas as páginas públicas em 390 px, a página de comandos (busca, links das seções e os comandos de administrador recolhidos), o ranking da comunidade (convite, "como funciona", janelas de detalhes do jogador e das colunas), a votação com as setas e um clique na foto até o limite do dia, os filtros dos últimos votos e a janela de busca de jogador, todas as páginas da administração e seus ícones de ajuda, a janela de busca de jogador, o montador de comandos remotos, os formulários de limites do chat e de configurações ao vivo, a janela de contas relacionadas ao banir do chat, a troca de um jogador de uma metade com o lápis na página do mapa e a janela de busca de jogadores (e a troca de volta), a página ao vivo recebendo dados novos, português e espanhol, o tema claro e os campeonatos ([championships.js](championships.js)): seis campeonatos de exemplo criados pela administração (pontos corridos com partidas do servidor ligadas aos jogos, um mata-mata formado por draft em serpentina em que os capitães escolhem jogadores enquanto um banner convida os visitantes e a página pública do draft mostra cada escolha sozinha, vetam, escolhem as campanhas e combinam uma data na área do capitão, uma final em que os capitães escolhem os jogadores, enviam um nome e uma bandeira que a administração aprova ou recusa, escolhem o vice e combinam a data, e cuja partida é ligada sozinha quando as estatísticas chegam e termina depois do último mapa, grupos formados por roleta seguidos de mata-mata, pontos corridos formados por potes seguidos de mata-mata com folgas, um cancelado e um rascunho), com banner, logo e imagens de galeria desenhados no navegador e enviados nas configurações, as páginas públicas no computador e no celular, a página de cada um seção por seção (topo, onde assistir, o próximo jogo com a contagem regressiva, equipes, participantes, formato, pódio e galeria) em 1280 e 390 px, nos três idiomas e no tema claro, e os banimentos ([bans.js](bans.js)): um banimento adicionado, editado e retirado na administração, um banimento com a conta relacionada escolhida na janela, um banimento enviado pelo servidor cujas contas relacionadas geram alertas (uma banida pelo alerta, outra ignorada, e o sino dos administradores), um banned_user.cfg importado, e a lista pública, a busca e o aviso na página do jogador no computador e no celular, nos três idiomas e no tema claro. Depois, os pedidos de banimento e as pausas ([ban-requests.js](ban-requests.js)): um pedido escrito pela página de um jogador e pela lista, quem o vê, o limite, a recusa, a votação aberta, mudada, anulada, pausada e encerrada, o banimento aplicado, o bloqueio de quem pede, um banimento que impede várias coisas, e cada pausa com o seu aviso. Por fim, as punições ([punishments.js](punishments.js)): uma punição dada pelo link **Punir** da página do jogador com o jogador escolhido por uma partida, editada para um motivo pré-cadastrado e revogada na administração, o motivo da revogação na aba Removidas e a aba pública Punições da página do jogador, no celular. Depois os canais de live ([streams.js](streams.js)): um canal da Twitch e um do Kick enviados por um jogador ao mesmo tempo, o da Twitch aprovado e o do Kick recusado com um motivo na administração, o canal aprovado na página do jogador, o ícone e o painel **Acompanhe ao vivo** à direita do chat no computador e abaixo dele no celular, com botões do tamanho de um dedo, e o canal ocultado, que sai das duas páginas na hora. Depois os clipes ([clips.js](clips.js)): o `!clip` sem uma transmissão, com uma e duas vezes seguidas, a página que espera o vídeo e o abre sozinha sem perder o que o autor escreve, um vídeo que já não está no YouTube, o clipe mostrado a todos, as listas no computador e no celular, e o clipe removido na administração; e o botão do YouTube das partidas que foram transmitidas. Por fim, as regras e os abandonos de partida ([abandons.js](abandons.js)): o texto das regras escrito na administração, os valores das configurações na página Regras, um abandono enviado pelo servidor de jogo e punido uma vez só mesmo quando enviado de novo, o ban e a punição dele nas páginas públicas no computador e no celular, e os dois retirados depois de desfazer o abandono. Um erro de JavaScript ou do servidor em qualquer página também reprova a verificação.

Tudo roda nesse site descartável; a pasta de dados é apagada no fim. Nunca aponte para uma pasta de dados real.

## Rodando

```bash
dotnet publish src/L4D2PlayStats.Hub.Web -c Release -o ./e2e-site
node tools/e2e/run.js --site ./e2e-site
```

Leva cerca de seis minutos, quatro deles para os campeonatos. Uma verificação que falha mostra o motivo e salva uma captura de tela, a página e o log do site em `e2e-output/`, que o workflow publica como o artefato `browser-test-failures`.

| Opção | Significado |
|---|---|
| `--site` | Pasta do site publicado. |
| `--port` | Porta do site. Padrão: `5199`. |
| `--only` | Nomes das verificações a rodar, separados por vírgula, como `community-vote,languages`. Os dados são sempre criados. |
| `--browser` | Caminho do Chrome ou Edge, se não for encontrado sozinho. |
| `--out` | Pasta das falhas. Padrão: `e2e-output`. |
| `--data` | Uma pasta vazia para usar como pasta de dados, mantida no fim. |
| `--keep` | Mantém a pasta de dados temporária. |
| `--serve` | Cria os dados e deixa o site rodando para dar uma olhada no navegador, até o Ctrl+C. |
| `--shots` | Uma pasta para capturas de tela das páginas de campeonatos, para ver depois da execução. |
