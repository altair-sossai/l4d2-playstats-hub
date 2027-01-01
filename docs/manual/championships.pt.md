# Campeonatos

🌐 [English](championships.md) | **Português** | [Español](championships.es.md)

O módulo Campeonatos organiza campeonatos disputados nos servidores de jogo da comunidade: os participantes, as equipes e como elas são formadas, as fases (pontos corridos, com grupos, e mata-mata), as campanhas de cada jogo, as datas, os resultados e as estatísticas. Ele vem desligado; ligue-o em [Administração > Módulos](administration.pt.md#módulos).

[Voltar ao manual](README.pt.md)

## Conteúdo

- [Para jogadores](#para-jogadores)
  - [A página de campeonatos](#a-página-de-campeonatos)
  - [A página de um campeonato](#a-página-de-um-campeonato)
  - [Pedindo para participar](#pedindo-para-participar)
  - [A página de uma série](#a-página-de-uma-série)
  - [A área do capitão](#a-área-do-capitão)
- [Para administradores](#para-administradores)
  - [Criando um campeonato](#criando-um-campeonato)
  - [Configurações](#configurações)
  - [Regras](#regras)
  - [Transmissões](#transmissões)
  - [Servidor](#servidor)
  - [Participantes](#participantes)
  - [Equipes](#equipes)
  - [Draft](#draft)
  - [Fases](#fases)
  - [Jogos e resultados](#jogos-e-resultados)
  - [Histórico](#histórico)
- [Como as regras funcionam](#como-as-regras-funcionam)

## Para jogadores

### A página de campeonatos

![A página de campeonatos](../images/pt/championships.webp)

**Campeonatos** no menu mostra cada campeonato em um cartão com o banner, o logo, o status, as equipes, os jogadores e a data de início: os em andamento no topo, em cartões maiores, e abaixo o histórico dos finalizados e cancelados, com o campeão de cada um. Um campeonato em andamento também mostra a fase atual com quantas séries foram jogadas e o próximo jogo com as bandeiras e a data. Um campeonato sem banner ganha uma faixa colorida baixa em vez de uma imagem alta. Um campeonato sem banner ganha um fundo colorido, e um sem logo mostra as iniciais. Um campeonato em rascunho não aparece: só os administradores o veem.

Quando só um campeonato está em andamento (com inscrições abertas, formando as equipes ou em jogo), **Campeonatos** no menu abre direto esse campeonato, e **Todos os campeonatos**, no topo das páginas dele, à direita, volta para esta lista. Com dois ou mais em andamento, abre uma lista com eles e **Todos os campeonatos** embaixo; sem nenhum, abre esta página.

### A página de um campeonato

![A página de um campeonato](../images/pt/championship.webp)

Cada campeonato tem seu endereço, como `/championships/copa-2027`. Toda página do campeonato começa com o banner, o logo, o nome, o status e as datas, seguidos das abas. No celular as abas internas mostram um cabeçalho mais curto, sem o caminho, e as abas ficam em uma linha que rola para o lado e gruda no topo da tela. O banner do próximo jogo não aparece em nenhuma página do próprio campeonato.

A primeira aba, **Visão geral**, é a página do campeonato em si. Ela abre com o **próximo jogo**, feito para ser visto primeiro no celular: as equipes com as bandeiras, a fase, a rodada e a melhor de, a data com uma contagem regressiva (ou **Jogando agora** e o placar enquanto é jogado), e um cartão por jogo com a imagem da campanha, quem a escolheu (**Escolha de Equipe A**, **Sorteada pelo site**, o desempate **Sorteada depois das duas escolhas** e depois **Sorteada pelo site, jogada só se precisar**, ou **A definir**), o jogo sendo jogado ou o próximo, o vencedor de cada jogo jogado e as campanhas vetadas. **Equipes e jogadores** abre a janela da série, e **Página da série** e **Adicionar à agenda** ficam ao lado, e embaixo deles **Transmissão** tem um botão para cada canal onde os jogos são transmitidos, quando a administração cadastrou algum. De alguns minutos antes do jogo até ele terminar (veja [Transmissões](#transmissões)), os canais sobem para uma faixa com **Começa em breve**, ou **Ao vivo agora** quando o jogo começa, e **Assista em:** com um botão vermelho para cada canal. Depois vêm os outros jogos marcados e os últimos resultados (**Todos os jogos** abre a aba Jogos), e o resto da página, lido de cima para baixo:

1. **Sobre**: a descrição e uma lista curta com o que o cabeçalho não mostra: as datas (quando definidas), as vagas (quando há limite), o tamanho de cada jogo, como 4 contra 4, a formação das equipes, o modo de jogo, o horário sugerido e o Anti-Cheat.
2. **Inscrições**, quando o campeonato aceita pedidos para participar: veja [Pedindo para participar](#pedindo-para-participar).
3. **Onde assistir**: um botão para cada transmissão, com o título, o ícone do YouTube, Twitch, Kick ou TikTok (uma câmera para qualquer outro site) e o endereço, na ordem escolhida pela administração, e um botão para os vídeos quando há link.
4. **Equipes**: cada equipe em um cartão com a bandeira ao lado dos jogadores, duas por linha no computador. O capitão tem uma estrela cheia e o vice uma estrela vazada, com o nome ao passar o mouse e uma legenda embaixo das equipes. Uma equipe eliminada vai para o fim, com a bandeira em cinza e a etiqueta **Eliminada** ao lado do nome. **Elencos** abre a aba Equipes.
5. **Destaques**: assim que um jogo é ligado a uma partida do servidor, um cartão para cada categoria com o líder do campeonato (foto, nome, equipe e número) e o segundo e o terceiro lugares embaixo: MVP SI, MVP CI, dano SI, SI mortos, comuns, skeets, levels, crowns, dano no Tank, dano como infectado, dano como Tank, dano de pulo do Hunter e tank wipes. Uma categoria em que ninguém pontuou fica de fora, e **Ver todas as estatísticas** abre a aba Estatísticas.
6. **Participantes**: a foto e o nome de cada jogador do campeonato, cada um com o link para a página do jogador, enquanto algum jogador ainda está sem equipe.
7. **Formato**: cada fase em ordem, com os grupos, a melhor de e a regra das campanhas, se está finalizada, em andamento, a seguir ou depois, e uma linha do tempo das rodadas: verde quando terminou, laranja enquanto é jogada e cinza depois, cada uma com quantas séries foram jogadas e o prazo.
8. **Pódio**: o campeão, o vice e o terceiro lugar, quando o campeonato terminou.
9. **Galeria**: as fotos e artes do campeonato; um clique abre cada uma em tamanho grande.

Depois que uma fase de mata-mata é montada, a **Chave** vem logo depois dos jogos, antes de Sobre: cada rodada lado a lado (uma embaixo da outra no celular), cada série com as equipes, o placar quando começa e a data, **Data a combinar** com o prazo, **Folga** ou **Aguardando as equipes**, e uma vaga ainda indefinida diz de onde vem a equipe, como **Vencedor de Equipe C × Equipe B**. Um clique em uma série abre uma janela com a rodada e a data, as duas bandeiras com o placar da série, os mesmos cartões dos jogos e, embaixo, os jogadores das duas equipes lado a lado, com **Página da série** e **Adicionar à agenda**. Abaixo vêm Onde assistir e Equipes, e Sobre desce para depois das equipes.

#### O banner do próximo jogo

Alguns dias antes de uma série marcada (3 por padrão, veja [Configurações](#configurações)), toda página do site mostra um banner no topo, para todos, logados ou não: **Equipe A vs Equipe B** com as bandeiras, **Hoje**, **Amanhã** ou **Em 2 dias**, a data e o campeonato. Só aparece o jogo mais próximo de todos os campeonatos, nunca mais de um, e ele fica até 3 horas depois do horário do jogo. **Ver o jogo** abre a página do campeonato com a janela daquela série já aberta; o mesmo acontece com qualquer link para a página que termine em `?series=<número>`. O banner não aparece na página daquele campeonato, e cada visitante pode fechá-lo no ×: ele volta 12 horas depois.

Quando o campeonato tem [transmissões](#transmissões), o banner ganha destaque de alguns minutos antes do jogo (30 por padrão) até ele terminar: fica laranja com **Começa em breve** e depois vermelho com **Ao vivo agora**, e mostra **Assista em:** com um botão para cada canal, para que qualquer pessoa em qualquer página do site abra a transmissão com um clique. Quem fechou o banner antes o vê de novo quando o destaque começa.

Uma seção sem nada para mostrar fica de fora. As outras abas vão mais a fundo:

| Aba | O que mostra |
|---|---|
| Regras | **Como funciona**, escrito pelo site a partir das configurações: o tamanho de cada jogo, a formação das equipes, o Anti-Cheat, se os jogos são disputados com o finale (**Todos os mapas da campanha são jogados, incluindo o finale.** ou **Os jogos são disputados sem o finale: uma campanha de cinco mapas ou mais termina no mapa anterior ao finale, como o quarto mapa de Dark Carnival, e uma campanha de quatro mapas ou menos, como Dead Center, é jogada inteira.**) e, para cada fase, o tipo, a melhor de, os grupos, os vetos, a regra das campanhas, a disputa de terceiro lugar e os pontos. Abaixo vêm as regras escritas pela administração, no idioma da página quando há tradução. |
| Equipes | Cada equipe com bandeira, capitão e vice (as estrelas) e jogadores, com as horas de Left 4 Dead 2 de cada um; **—** quer dizer que as horas são privadas na Steam. Os cartões de uma linha ficam com a mesma altura, mesmo com um nome de equipe longo. Uma equipe eliminada vem por último, com a bandeira em cinza e a etiqueta **Eliminada**. |
| Draft | A ordem dos capitães e cada escolha, quando as equipes foram formadas por draft, roleta ou potes. Durante um draft em serpentina ou em linha ela é ao vivo: uma marca vermelha **Acontecendo em tempo real**, a equipe escolhendo agora e a próxima com seus capitães, as próximas escolhas, cada equipe com seus jogadores e vagas abertas, os jogadores ainda livres e as escolhas feitas, tudo atualizado sozinho a cada escolha de um capitão, sem precisar recarregar. |
| Classificação | A tabela de cada fase de pontos corridos e de cada grupo, com as equipes que avançam para a próxima fase marcadas em verde. |
| Chave | A chave de cada fase de mata-mata, rodada a rodada, com a disputa de terceiro lugar quando existe, nos mesmos cartões da visão geral (um embaixo do outro no celular). Na série encerrada o vencedor fica em negrito e o perdedor apagado; a equipe eliminada ali também tem o nome riscado, enquanto o perdedor de uma semifinal que ainda disputa o terceiro lugar fica só apagado. Um clique em uma série abre a janela dela com as equipes, os jogadores, a data e as campanhas. |
| Jogos | Todas as séries por fase e rodada, com a data, o prazo e o resultado, nos mesmos cartões; um clique abre a janela da série. |
| Estatísticas | Para cada equipe as séries com vitória (V), empate (E, só quando há empates) e derrota (D), os jogos ganhos e perdidos e o saldo de pontos, tudo visível no celular, e no computador também os pontos feitos e sofridos, e os números de cada jogador nos jogos ligados a partidas do servidor. **Como sobrevivente** mostra MVPs, dano SI, SI mortos, comuns, skeets, levels, crowns, dano no Tank e mortes; **Como infectado** mostra dano como infectado, dano como Tank, dano de pulo do Hunter e tank wipes. **Total** ou **Por jogo** (o total dividido pelos jogos disputados), e um clique numa coluna ordena por ela (um segundo clique inverte a ordem); no celular a coluna ordenada continua visível e **Detalhes** lista todos os números. **Estatística** escolhe qualquer outro número da página [Jogadores](players.pt.md), como vitórias, taxa de vitória, rage quits, incapacitações, pedras recebidas, skeets de melee ou fogo amigo, num ranking do campeonato com o total e a média por jogo. |

Uma aba só aparece quando tem algo a mostrar.

![As equipes de um campeonato](../images/pt/championship-teams.webp)

![A classificação de uma fase de pontos corridos](../images/pt/championship-standings.webp)

![A chave de uma fase de mata-mata](../images/pt/championship-bracket.webp)

### Pedindo para participar

![Um campeonato que aceita pedidos para participar](../images/pt/championship-join.webp)

Quando a administração deixa os jogadores pedirem para participar, a página do campeonato tem uma seção **Inscrições**, e o topo da página um botão **Pedir para participar**, enquanto o status é Participantes e há vagas. Entre com a Steam, escreva uma mensagem para a administração se quiser (como a sua experiência ou quando você pode jogar) e clique em **Pedir para participar**. A seção passa a dizer que o seu pedido está aguardando; **Cancelar o pedido** o retira, e você pode pedir de novo depois.

A administração aprova ou recusa cada pedido. Depois de aprovado você é participante e a seção diz isso; um pedido recusado aparece como recusado, e você não pode pedir de novo naquele campeonato. A seção também mostra quantas vagas restam, e quando não há nenhuma ela avisa.

### A página de uma série

![A página de uma série, com a data e os jogos](../images/pt/championship-series.webp)

Uma série é o confronto de duas equipes: um jogo (melhor de 1) ou mais (melhor de 3, melhor de 5). A página mostra o placar em jogos, o status, a data com os botões **Adicionar ao Google Agenda** e **Baixar .ics**, o prazo, os vetos e cada jogo com a campanha, quem a escolheu, o placar e o link para a partida do servidor. Quando a administração cadastrou vídeos ou demos de um jogo, o cartão dele ganha um botão para cada um, com o ícone do YouTube, da Twitch ou do Kick, ou **Demo** para baixar a demo; eles abrem numa nova aba e aparecem também na janela da série aberta pela aba Jogos. De alguns minutos antes do jogo até ele terminar, uma faixa no topo mostra **Começa em breve** ou **Ao vivo agora** com um botão para cada [transmissão](#transmissões) do campeonato, e o evento adicionado à agenda lista as transmissões.

Um jogo decidido por penalidade mostra os pontos descontados. No mata-mata, um jogo que não é mais necessário, como o terceiro depois de um 2 a 0, aparece como **Não necessário**. Um jogo sendo disputado no servidor aparece como **Em andamento**, com o placar dos mapas jogados até agora. Ao lado da melhor de, a página diz se a série é disputada **Com o finale** ou **Sem o finale**: sem ele, uma campanha de cinco mapas ou mais termina no mapa anterior ao finale, como o quarto mapa de Dark Carnival, e uma campanha de quatro mapas ou menos, como Dead Center, é jogada inteira.

Perto da data da série, o servidor de jogo onde ela é disputada segue as regras do campeonato (veja [Como as regras funcionam](#como-as-regras-funcionam)). A página ao vivo desse servidor diz **Jogo do campeonato em andamento: o chat do site está fechado neste servidor.**, com um link para o campeonato, quando o campeonato fecha o chat do site, e só os jogadores das duas equipes e a equipe do campeonato podem entrar no servidor quando o campeonato o reserva para eles.

### A área do capitão

![A área do capitão, com o que a equipe tem a fazer](../images/pt/championship-captain.webp)

As páginas de um campeonato só mostram informações. O que um capitão ou um vice-capitão faz pela equipe fica numa página separada, a **área do capitão**, em `/championships/<endereço>/captain`. Entre com a Steam: quando você lidera uma equipe de um campeonato que não é rascunho nem terminou, um ícone de torre aparece ao lado da sua foto no topo de todas as páginas, com um número vermelho quando sua equipe tem algo a fazer, e as páginas do campeonato mostram **Abrir a área do capitão**.

A primeira aba, **Tarefas**, é a lista de tarefas da sua equipe, com um número quando algo espera por você. Ela começa dizendo se sua equipe tem algo a fazer e depois mostra um bloco para a equipe e um bloco para cada série ainda aberta, cada um com uma barra de progresso e quantas etapas foram feitas. Cada etapa, na ordem em que acontece (escolher os jogadores em um draft, o nome, a tag e a bandeira, o vice-capitão, a data da série, o veto de cada equipe, a campanha de cada jogo, o desempate e jogar a série), mostra uma destas marcas:

- **Feito**, com um visto verde e o que foi decidido, como a campanha vetada ou a data confirmada.
- **Sua vez**, em laranja, com o que fazer e um botão na própria etapa, como **Clique aqui para vetar uma campanha** ou **Clique aqui para responder**, que abre a mesma janela das outras abas.
- **Vez deles**: **Agora quem precisa fazer isso é a equipe X**, com a foto e o nome do capitão e do vice dela (**jogador A ou jogador B**), e um lembrete para cobrar esses jogadores, para que a vez volte para a sua equipe.
- **Com a administração**, quando a etapa espera pelos administradores, como um nome enviado para aprovação; **Depois**, quando depende de uma etapa anterior, como escolher uma campanha antes dos dois vetos; **Opcional**, como a bandeira ou o vice-capitão; e **Em breve**, para o que ninguém precisa fazer ainda.

Enquanto sua equipe tem algo a fazer, as outras páginas do site mostram um banner no topo com o número de tarefas e a próxima delas, e **Ver a lista de tarefas** abre esta aba. Cada capitão ou vice pode fechá-lo no ×, e ele volta quando algo novo estiver esperando. As outras abas são:

| Aba | O que você faz nela |
|---|---|
| Equipe | **Alterar nome, sigla ou bandeira** envia um novo nome, sigla ou bandeira (uma imagem quadrada, de preferência 1024 × 1024 pixels, PNG, JPG, WEBP ou GIF de até 2 MB) para aprovação. Até a administração aprovar, a página avisa que está aguardando e os outros jogadores continuam vendo os atuais; **Retirar a alteração** desfaz o envio. Quando a administração recusa, o motivo aparece aqui. **Remover a bandeira** tira a bandeira na hora. A tabela lista os jogadores da equipe, e o capitão torna um deles o vice-capitão ou tira o vice-capitão. |
| Draft | Num draft em serpentina ou em linha, a ordem dos capitães, as escolhas feitas e os jogadores sem equipe. Quando é a vez da sua equipe, **Escolher** coloca o jogador na sua equipe e a próxima equipe escolhe. Não há limite de tempo: cada capitão escolhe quando pode, no mesmo dia ou no seguinte. A aba se atualiza sozinha quando outro capitão escolhe, então pode ficar aberta; quando chega a vez da sua equipe com a aba em segundo plano, o título dela pisca **Sua vez!**. |
| Séries | Cada série da sua equipe, com a data e o status. **Datas** lista as propostas das duas equipes: proponha uma data (sua proposta já sai aceita pela sua equipe) e aceite ou recuse as da outra equipe. Quando as duas equipes aceitam a mesma data, a série fica marcada. Uma data confirmada não pode ser excluída pelas equipes. Cada equipe pode ter no máximo 5 datas esperando resposta, e uma data que já passou só pode ser recusada. **Vetar** (quando a fase tem vetos) veta uma campanha antes do primeiro jogo: ela não é escolhida nem sorteada na série, e o veto não pode ser mudado. **Campanhas** (quando as equipes escolhem) escolhe a campanha dos jogos da vez da sua equipe: a melhor cabeça de chave o primeiro jogo, a outra equipe o segundo, e assim por diante; o site sorteia o desempate assim que as duas equipes escolhem as delas, e ele só é jogado se a série precisar. Quando o campeonato tem [prazos para os capitães](#como-as-regras-funcionam), a aba Tarefas, a aba Séries e as janelas do veto e das campanhas dizem até quando a sua equipe pode vetar e escolher; depois disso o site sorteia o que faltar e as campanhas não podem mais ser trocadas. |

![A aba Equipe da área do capitão](../images/pt/championship-captain-team.webp)

O vice-capitão pode fazer tudo o que o capitão faz, menos escolher o vice-capitão. Os horários estão no fuso do site, mostrado na aba Séries. Os resultados sempre vêm das partidas do servidor: os capitães não digitam nem mudam placares.

## Para administradores

**Administração > Campeonatos** lista todos os campeonatos, inclusive os rascunhos, numa tabela com status, equipes, participantes e campeão. **Adicionar** abre uma janela para criar um; **Editar** abre a página do campeonato e **Excluir** apaga o campeonato com as equipes, fases, jogos e histórico (as partidas do servidor não são alteradas).

![Os campeonatos na área de administração](../images/pt/admin-championships.webp)

A página de um campeonato mostra os números no topo (participantes, equipes, fases montadas e séries terminadas) e as abas em cinco grupos. Um grupo com mais de uma aba as mostra numa segunda linha, embaixo dos grupos:

| Grupo | Abas |
|---|---|
| **Geral** | Campeonato, Formato e Imagens (as [configurações](#configurações)), e [Regras](#regras) |
| **Inscrições** | [Participantes](#participantes), [Equipes](#equipes) e [Draft](#draft) (quando a formação das equipes não é manual) |
| **Competição** | [Fases](#fases) e [Jogos](#jogos-e-resultados) |
| **Dia de jogo** | [Servidor, Anti-Cheat e Equipe](#servidor), e [Transmissões](#transmissões) |
| **Histórico** | O [histórico](#histórico) das mudanças |

Cada aba começa explicando para que serve e com os botões das suas ações; toda alteração é feita numa janela, e o endereço guarda a aba, então a página recarregada depois de salvar abre na mesma aba. As abas nunca quebram em uma segunda linha: quando uma linha não cabe, como no celular, as últimas vão para um menu **Mais** no fim dela, que mostra o nome da aba aberta quando ela é uma delas. As outras páginas da administração com abas fazem o mesmo.

### Criando um campeonato

Na janela **Adicionar**, digite o nome e escolha o formato. O formato só cria as primeiras fases; tudo pode ser mudado na aba Fases até cada fase ser montada.

| Formato | Fases |
|---|---|
| Pontos corridos | Todas as equipes se enfrentam uma vez, em melhor de 1, com uma campanha sorteada para cada rodada. |
| Pontos corridos + mata-mata | Pontos corridos, e os quatro melhores disputam um mata-mata em melhor de 3, com as equipes escolhendo as campanhas. |
| Mata-mata | Só um mata-mata em melhor de 3, com a chave sorteada. |
| Grupos + mata-mata | Dois grupos, e os dois melhores de cada grupo disputam um mata-mata em melhor de 3. |

Um campeonato novo é um rascunho, visto só pelos administradores, e a página dele abre na aba Campeonato do grupo Geral.

### Configurações

![As configurações de um campeonato](../images/pt/admin-championship-settings.webp)

As configurações ficam em três abas do grupo Geral, todas num único formulário: o botão **Salvar** no rodapé de qualquer uma delas salva as três e volta para a mesma aba.

Na aba **Campeonato**:

- **Campeonato**: nome, endereço, descrição curta, datas de início e fim, modo de jogo (como ZoneMod v2.9.1b) e o link dos vídeos. Os canais ao vivo ficam na aba [Transmissões](#transmissões).
- **Status**: Rascunho, Participantes, Formação das equipes, Em andamento, Finalizado ou Cancelado, com o motivo do cancelamento. Montar a primeira fase coloca o campeonato em andamento. Marque como finalizado depois da final: o histórico passa a mostrar o campeão.

Na aba **Formato**:

- **Equipes e jogadores**: jogadores por jogo, jogadores por equipe (o máximo de jogadores de uma equipe, contando os reservas), vagas (o máximo de participantes), a formação das equipes (manual, roleta, potes, draft em serpentina ou draft em linha) se as equipes podem ter reservas e se os **jogadores podem pedir para participar** (veja [Pedidos para participar](#participantes)).
- **Jogos**: o **dia sugerido** e o **horário sugerido**, só uma sugestão, mostrada na página do campeonato e preenchida quando um capitão propõe uma data (os capitães podem escolher outro dia e outra hora), e **Os jogos são disputados com o finale**, ligado por padrão. Sem o finale, o jogo de uma campanha de cinco mapas ou mais termina quando chegam as estatísticas do mapa anterior ao finale, como quatro mapas de Dark Carnival, e uma campanha de quatro mapas ou menos, como Dead Center, é jogada inteira, incluindo o finale. Cada série segue esta configuração, a menos que outra escolha seja feita na janela dela, na aba Jogos, como uma final disputada com o finale.
- **Banner do próximo jogo (dias antes)**: quantos dias antes de uma série marcada o [banner do próximo jogo](#o-banner-do-próximo-jogo) aparece no topo de toda página, 3 por padrão, no máximo 30. Só aparece o jogo mais próximo de todos os campeonatos. 0 desliga o banner para este campeonato.
- **Destacar as transmissões (minutos antes)**: quantos minutos antes da data de uma série as [transmissões](#transmissões) ganham destaque no banner do site, no próximo jogo e na página da série, 30 por padrão, no máximo 720. O destaque fica enquanto um jogo da série está em andamento, ou até 3 horas depois da data. 0 destaca só a partir do horário do jogo.
- **Prazos dos capitães**: ligado por padrão. Os capitães têm até **Vetos até (horas antes)**, 72 por padrão, e **Campanhas até (horas antes)**, 24 por padrão, antes da data de cada série para vetar e escolher as suas campanhas, no máximo 336 horas; os vetos nunca se encerram depois das campanhas, para que as equipes ainda tenham tempo de escolher depois de um veto sorteado. Depois de cada prazo o site sorteia o que ainda faltar. Os prazos só começam depois que a data da série é definida. Uma data mais próxima do que um prazo não deixa tempo: o site sorteia em até um minuto o que ainda faltar. A janela das datas na área do capitão avisa disso e avisa de novo antes de um capitão aceitar uma data assim, e a data da série na administração traz a mesma nota: os capitães podem vetar e escolher antes de combinar a data. Veja [Como as regras funcionam](#como-as-regras-funcionam).
- **Campanhas**: as campanhas que podem ser escolhidas, vetadas ou sorteadas neste campeonato, pelos capitães ou pela administração. **Só as originais** marca as campanhas que vêm com o jogo. Não marque nenhuma para permitir todas. O mínimo de mapas de cada fase continua valendo, e uma campanha já escolhida para um jogo continua nele.
- **Resultados**: se as partidas do servidor são ligadas sozinhas aos jogos, as **Horas de tolerância** (quantas horas antes ou depois da data da série a partida pode começar, 6 por padrão) e **Encerrar depois de (minutos)** (quanto tempo um jogo em andamento espera por novas estatísticas antes de terminar, 60 por padrão). Veja [Jogos e resultados](#jogos-e-resultados).

Na aba **Imagens**:

- **Imagens**: o **banner**, uma imagem larga como 1920 × 600 mostrada no topo de toda página do campeonato e no cartão dele; o **logo**, uma imagem quadrada como 512 × 512; e a **galeria**, até 12 fotos e artes mostradas no fim da página. Cada uma é um arquivo PNG, JPG, WEBP ou GIF de até 2 MB. Escolha um arquivo só para trocar: salvar sem arquivo mantém a imagem atual. **Remover o banner**, **Remover o logo** e **Remover** embaixo de cada imagem da galeria apagam a imagem ao salvar. Um arquivo que não é uma dessas imagens, um arquivo acima do limite ou mais de 12 imagens na galeria é recusado, e aí nada do formulário é salvo. Os arquivos ficam na pasta de dados do hub, em `branding/championships`, então vão junto com os backups, e cada mudança é registrada no histórico.

### Regras

As regras em inglês, português e espanhol, uma abaixo da outra, salvas com o botão **Salvar** no rodapé da aba. Elas são escritas em Markdown: `#` títulos, `-` listas, `**negrito**`, `*itálico*` e `[links](https://...)`. A página mostra o texto do idioma do visitante, ou o em inglês.

### Transmissões

Os canais onde os jogos são transmitidos ao vivo, como o canal oficial na Twitch e uma narração em português no YouTube, até 10. **Adicionar** abre uma janela com o **Título**, o nome mostrado no botão, e o **Link**, o endereço do canal (precisa começar com http:// ou https://). Links do YouTube, Twitch, Kick e TikTok mostram o ícone da plataforma; qualquer outro site mostra uma câmera. Em cada linha, as setas mudam a ordem, **Editar** muda o título ou o link e **Excluir** remove a transmissão, cada um depois de uma confirmação; toda mudança aparece nas páginas na hora e fica no histórico.

As transmissões aparecem em **Onde assistir** na página do campeonato e embaixo do próximo jogo, nesta ordem. Um campeonato com uma só transmissão também a mostra no cabeçalho das abas internas; com mais, o cabeçalho mostra quantas são e leva a Onde assistir. Dos minutos definidos em **Destacar as transmissões** na aba Formato antes de cada jogo até ele terminar, elas ganham destaque no [banner do próximo jogo](#o-banner-do-próximo-jogo), no próximo jogo da página e na página da série. A API pública as entrega em `broadcasts`, e `streamUrl` mantém a primeira para clientes antigos.

### Servidor

Perto da data de cada série, o servidor de jogo dessa série segue as regras do campeonato (veja [Como as regras funcionam](#como-as-regras-funcionam)); os outros servidores seguem suas regras de sempre. O grupo Dia de jogo tem uma aba para cada parte: Servidor, Anti-Cheat, Equipe e [Transmissões](#transmissões).

A aba **Servidor** é um único formulário, salvo com o botão **Salvar** no rodapé:

- **Servidor dos jogos**:
  - **Servidor**: o servidor de jogo onde as séries são disputadas. Cada série pode ter outro, escolhido na janela dela, na aba Jogos. Com **Identificar sozinho**, o site o encontra: o primeiro servidor onde pelo menos metade dos jogadores de cada equipe estiver conectada durante o período (veja [Jogos e resultados](#jogos-e-resultados)).
  - **Começa (minutos antes)** da data da série (30 por padrão, no máximo 720) e **Termina (horas depois)** dela (3 por padrão, no máximo 24), ou quando a série acaba. Um jogo ainda em andamento mantém as regras até terminar.
- **Durante os jogos**:
  - **Fechar o chat do site no servidor**, ligado por padrão: os visitantes da página ao vivo do servidor do jogo não conseguem enviar mensagens para o jogo. Os administradores do site continuam podendo.
  - **Só os participantes podem entrar no servidor**, desligado por padrão: quem não é jogador das duas equipes da série nem está na equipe, da aba Equipe, é expulso do servidor. Precisa do plugin `l4d2_championship_access` no servidor de jogo (veja [o guia dos plugins](../../plugins/README.pt.md#os-plugins)).
- **Nomes nos servidores**: com **Colocar a sigla da equipe na frente dos nomes forçados**, os jogadores das duas equipes de uma série que estão na lista de [nomes forçados](moderation.pt.md#nomes-forçados) jogam nos servidores como `SIGLA | Nome`, com a sigla aprovada da equipe. Começa **Começa (minutos antes)** da data da série (30 por padrão, no máximo 720) e termina **Termina (horas depois)** dela (3 por padrão, no máximo 24); um jogo ainda em andamento mantém a sigla até terminar. Os servidores leem os nomes no começo de cada round, então o nome muda no round seguinte. O site continua mostrando o nome forçado sem a sigla, e um jogador sem nome forçado mantém o próprio nome: adicione um nome forçado para o jogador que deve mostrar a sigla.

A aba **Anti-Cheat** tem **O Anti-Cheat é obrigatório para todos**, salvo com o seu próprio botão **Salvar**: no servidor do jogo, todos precisam usar o Anti-Cheat, exceto os jogadores dispensados abaixo, seja qual for a [configuração do Anti-Cheat](anti-cheat.pt.md#quem-precisa-usar-o-anti-cheat) do site. Isso também aparece na página do campeonato, na página de cada série e para os capitães. Embaixo, os **Dispensados do Anti-Cheat**: os jogadores que podem jogar os jogos do campeonato sem o Anti-Cheat enquanto ele é obrigatório; enquanto está desligado, a lista não é usada. **Adicionar** abre uma janela com o **Jogador** (um Steam ID, um link de perfil ou a janela de busca de jogadores). A lista, 20 por página, mostra cada jogador com a data em que foi adicionado, e **Remover** tira o jogador depois de uma confirmação: o jogador passa a precisar do Anti-Cheat nos próximos jogos. A lista tem no máximo 100 jogadores.

A aba **Equipe** lista as pessoas que não são jogadores e podem ficar no servidor do jogo durante os jogos: a administração, quem transmite o jogo, a arbitragem. Com **Só os participantes podem entrar no servidor** ligado, só os jogadores das duas equipes e estas pessoas podem entrar nele. Os administradores do site não entram por serem administradores: adicione-os aqui também. **Adicionar** abre uma janela com a **Pessoa** (um Steam ID, um link de perfil ou a janela de busca de jogadores) e a **Função**: Administração, Transmissão, Arbitragem ou Outro. A lista, 20 por página, mostra cada pessoa com a função; **Editar** muda a função e **Remover** tira a pessoa, cada um depois de uma confirmação. A equipe tem no máximo 50 pessoas.

Toda mudança destas abas fica no histórico.

### Participantes

![Os participantes, com os pedidos para participar](../images/pt/admin-championship-requests.webp)

A administração adiciona os participantes, ou aprova os pedidos dos jogadores. Com **Jogadores podem pedir para participar** ligado na aba Formato, o painel **Pedidos para participar** no topo da aba Participantes lista cada pedido aguardando resposta, com o jogador, a mensagem, a data e um contador de quantos estão aguardando. **Aprovar** torna o jogador participante, a não ser que o campeonato esteja cheio, e **Recusar** responde que não; um pedido recusado continua na lista, então ainda pode ser aprovado depois. Cada pedido, aprovação e recusa é registrado no histórico.

**Adicionar** abre uma janela onde você cola IDs da Steam, um por linha, ou usa **Escolher da lista** na janela de busca de jogadores. A tabela, com 20 jogadores por página, mostra as horas de Left 4 Dead 2 de cada jogador, a equipe e o pote; **Editar** muda o pote, usado no sorteio por potes, e **Remover** tira o jogador do campeonato e da equipe.

### Equipes

![As equipes de um campeonato](../images/pt/admin-championship-teams.webp)

**Adicionar** cria uma equipe, e **Adicionar várias** cria Equipe A, Equipe B, Equipe C e assim por diante. A tabela mostra o cabeça de chave (1 é a melhor; ordena as equipes quando uma fase é montada pela ordem das equipes), o capitão, o vice e os jogadores de cada equipe. Em cada linha:

- **Editar**: nome, sigla, cabeça de chave, capitão, vice e bandeira. Um capitão ou vice sem equipe entra nesta equipe, e é assim que se escolhem os capitães de um draft. Um nome, sigla ou bandeira alterado aqui aparece na hora. **Eliminada** mostra a equipe como fora do campeonato na página dele (a etiqueta também aparece nesta tabela). No mata-mata o site marca sozinho: quando um confronto termina, quem perdeu é marcado, a não ser que o confronto o leve a outro (a disputa de 3º lugar), e a final e a disputa de 3º lugar não marcam ninguém, porque o pódio já diz as posições. Mudar o resultado do confronto marca de novo, e zerar a fase limpa a marca; qualquer outro caso, como uma equipe desclassificada numa fase de pontos corridos, é marcado aqui.
- **Revisar**, quando o capitão enviou um novo nome, sigla ou bandeira: a janela mostra o que a equipe tem agora ao lado do que foi proposto. **Aprovar** coloca em todas as páginas; **Recusar**, com um motivo opcional, descarta e mostra o motivo ao capitão. Aprove só nomes e imagens que não sejam ofensivos nem sensíveis: nada enviado por um capitão aparece antes de ser aprovado, e a imagem aguardando aprovação só é vista pelos administradores e pelos líderes da equipe.
- **Jogadores**: os jogadores da equipe, com **Remover**, e **Adicionar jogador** com um ID da Steam ou a janela de busca de jogadores.
- **Excluir**, enquanto a equipe não está em nenhuma fase.

A aba avisa quando há equipes aguardando aprovação. Um jogador só pode estar em uma equipe, e uma equipe não pode passar do limite de jogadores.

### Draft

![O draft, com a equipe da vez](../images/pt/admin-championship-draft.webp)

Os botões no topo seguem o método escolhido nas configurações, e **Desfazer a última escolha** e **Recomeçar o draft** desfazem as escolhas. Cada escolha aparece na hora na página pública do Draft. Do sorteio da ordem até a última vaga ser preenchida, todas as páginas do site mostram um banner, para todos, logados ou não, dizendo que as equipes estão sendo montadas e convidando a **Acompanhe ao vivo** na página do Draft; cada visitante pode fechá-lo no ×.

| Método | Como funciona |
|---|---|
| Manual | Não há aba Draft: a administração coloca cada jogador em uma equipe na aba Equipes. |
| Roleta | **Girar a roleta** sorteia uma equipe entre as que têm menos jogadores e um jogador sem equipe. |
| Potes | Defina o pote de cada participante na aba Participantes. **Sortear os potes** dá a cada equipe um jogador de cada pote; o jogador do primeiro pote vira o capitão de uma equipe que ainda não tem. |
| Draft em serpentina | Dê um capitão a cada equipe na aba Equipes e **Sortear a ordem dos capitães**. Cada capitão então escolhe na [área do capitão](#a-área-do-capitão) quando é a vez da equipe, sem limite de tempo. A equipe da vez fica destacada aqui, e **Escolher** escolhe por ela, por exemplo quando um capitão pede no chat. A ordem é A, B, C, D e depois D, C, B, A. |
| Draft em linha | O mesmo, sempre na ordem A, B, C, D. |

### Fases

![As fases de um campeonato](../images/pt/admin-championship-stages.webp)

As fases são disputadas em ordem. **Adicionar** acrescenta uma no fim, com nome e tipo. A tabela mostra o formato, a regra das campanhas e se cada fase está montada, e as linhas têm:

- **Editar**: a janela com todos os campos da fase, abaixo.
- **Montar**: uma janela com as equipes que entram, na ordem delas, e o botão que cria os grupos e rodadas, ou a chave. A primeira fase recebe todas as equipes; as seguintes recebem as que avançam da fase anterior, que precisa estar montada e terminada.
- **Penalidades** (fases de pontos corridos montadas): pontos descontados da classificação, com motivo.
- **Desfazer** (fases montadas): apaga as séries e os resultados da fase para recomeçar, desde que a próxima fase não tenha sido montada.
- **Excluir** (fases não montadas).

| Campo | Significado |
|---|---|
| Tipo | Pontos corridos ou mata-mata. Uma fase de mata-mata precisa ser a última. |
| Ordem das equipes | Pela ordem das equipes (cabeças de chave), por sorteio ou pela classificação da fase anterior. |
| Melhor de | O número de jogos de cada série. O mata-mata tem a sua **Final melhor de**. |
| Grupos e Turnos | Pontos corridos: quantos grupos, e se cada equipe enfrenta as outras uma ou duas vezes. |
| Classificados por grupo | Quantas equipes de cada grupo entram na próxima fase. 0 para todas. Só quando há uma próxima fase. |
| Vitória, Empate, Derrota | Os pontos de uma série na classificação. |
| Desempates | Até três, em ordem: saldo de pontos, pontos conquistados, confronto direto, vitórias. |
| Disputa de terceiro lugar | Mata-mata: os perdedores das semifinais disputam o terceiro lugar. |
| Campanhas | Uma campanha sorteada para cada rodada, cada equipe escolhe uma com o desempate sorteado assim que as duas escolhem, ou a administração escolhe. |
| Mínimo de mapas | Só campanhas com pelo menos esta quantidade de mapas podem ser escolhidas ou sorteadas. |
| Vetos e uma vez por equipe | Cada equipe veta uma campanha por série, e uma equipe escolhe cada campanha uma única vez no campeonato. |

Num mata-mata com um número de equipes que não é potência de dois, os melhores cabeças de chave ganham folga para a rodada seguinte. Com seis equipes, por exemplo, o primeiro e o segundo esperam nas semifinais, o terceiro enfrenta o sexto e o quarto enfrenta o quinto. Depois de montada, o tipo, os jogos, os grupos e a regra das campanhas não mudam; os pontos, os desempates, o mínimo de mapas, os vetos e a regra de uma vez por equipe ainda podem mudar.

### Jogos e resultados

![Os jogos de um campeonato](../images/pt/admin-championship-games.webp)

A aba Jogos lista todas as séries das fases montadas, 20 por página, com filtro por fase. No topo:

- **Prazos**: a data até a qual todas as séries de uma rodada devem ser disputadas, mostrada nas páginas dos jogos. Deixe vazio para tirar.
- **Campanhas**: sortear de novo, ou limpar, as campanhas dos jogos ainda não disputados de uma fase.

Cada série mostra a rodada, as equipes, o resultado, a data e um botão numerado por jogo: verde quando disputado, apagado quando não é necessário. O botão de um jogo abre a janela do jogo:

- **Campanha**, escolhida pela administração a qualquer momento entre as campanhas do campeonato. Numa fase em que as equipes escolhem, a escolha da administração vale como a escolha da equipe daquela vez.
- **Resultado**: ainda não disputado; **Partida do servidor**, entre as partidas dos últimos 60 dias com jogadores das duas equipes, das mais novas para as mais antigas, que dá o placar e descobre de que lado jogou cada equipe (uma partida só pode ser ligada a um jogo, e as estatísticas do campeonato vêm das partidas ligadas); ou **Digitar o resultado**, para um jogo que não tem partida no servidor.
- **Penalidade** de cada equipe e observações: pontos descontados do placar de uma equipe no jogo. Podem mudar o vencedor.

**Editar** numa série abre a janela dela: a data, o prazo, as observações, os vetos de cada equipe (quando a fase tem vetos), o W.O. (a equipe que vence sem jogar; os jogos não disputados são cancelados) e as propostas de data das equipes, que podem ser excluídas. A mesma janela tem:

- **Servidor**: **Seguir o campeonato**, que usa o servidor escolhido na aba [Servidor](#servidor), mostrado entre parênteses (ou identifica sozinho quando não há nenhum), ou um servidor de jogo só para esta série.
- **Finale**: **Seguir o campeonato**, **Com o finale** ou **Sem o finale**, como uma final disputada com o finale enquanto as outras séries são disputadas sem ele. A mudança encerra na hora um jogo em andamento que já tem mapas suficientes.

**Ver** abre a página pública da série.

**Links** abre a janela **Links dos jogos** da série, com os vídeos e as demos de cada jogo: até 5 por jogo, cada um com o **Tipo** (YouTube, Twitch, Kick ou Demo) e o endereço. **Adicionar um link** cria uma linha no jogo e a lixeira a remove; tudo é salvo de uma vez, depois de uma confirmação, e fica no histórico. Um link do YouTube precisa ser do youtube.com ou do youtu.be, um da Twitch do twitch.tv e um do Kick do kick.com; uma demo aceita qualquer endereço que comece com http:// ou https://, como um arquivo no Google Drive. Uma linha sem endereço é ignorada. O botão mostra quantos links a série tem, e os links aparecem no cartão de cada jogo nas páginas públicas e em `links` na API pública.

**O servidor identificado sozinho.** Quando nem o campeonato nem a série têm servidor, o site procura, enquanto valem as regras de uma série, o primeiro servidor onde pelo menos metade dos jogadores de cada equipe num jogo estiver conectada, como 2 de cada equipe num 4 contra 4. Ele sabe quem está conectado pelos dados ao vivo do `l4d2_gameinfo_sync`. O site então salva esse servidor na série, cuja janela mostra **Identificado sozinho:** com o nome dele, registra no histórico e avisa os administradores que a série está sendo jogada nesse servidor, que agora está reservado para ela. Escolher um servidor na janela o substitui.

**Partidas ligadas sozinhas.** Os jogos são disputados nos servidores da comunidade, então os arquivos de estatísticas chegam sozinhos. Quando a opção está ligada nas configurações, cada partida que chega é ligada ao jogo que tem:

- a mesma campanha da partida;
- pelo menos metade dos jogadores de cada equipe na partida, em lados opostos;
- uma série com data, e a partida começou dentro das horas de tolerância antes ou depois dela (um jogo pode começar atrasado ou adiantado).

Enquanto a partida é jogada, o jogo fica **Em andamento**: o botão dele fica amarelo, as páginas públicas mostram o placar dos mapas jogados, e a classificação e a chave não mudam, então nenhuma equipe avança antes de o jogo terminar. O jogo termina, e o vencedor avança, quando:

- todos os mapas da campanha são jogados, ou, quando a série é disputada sem o finale, todos os mapas antes do finale de uma campanha de cinco mapas ou mais (uma campanha de quatro mapas ou menos é jogada inteira);
- nenhuma estatística da partida chega pelos minutos definidos nas configurações, para um jogo que acaba antes, como no terceiro mapa;
- ou um administrador clica em **Encerrar o jogo** na janela do jogo.

Um arquivo de estatísticas da partida que chega depois ainda atualiza o placar. Para desfazer uma ligação errada, escolha **Ainda não disputado** na janela do jogo: aquela partida não é ligada de novo àquele jogo. A administração sempre pode ligar uma partida manualmente ou digitar um resultado.

O vencedor de uma série de mata-mata avança sozinho para a próxima série. Um resultado que mudaria um vencedor que já começou a próxima série é recusado: limpe antes os resultados da próxima série.

### Histórico

Todas as alterações do campeonato, com quem as fez e quando, 20 por página.

## Como as regras funcionam

- **Uma série** termina quando uma equipe vence a maioria dos jogos, como dois de três. Nos pontos corridos ela também termina depois de todos os jogos, e um número igual de vitórias é empate.
- **Um jogo** é vencido pela equipe com mais pontos depois da penalidade. Nos pontos corridos, um empate é empate. No mata-mata, um jogo empatado não conta para ninguém, e um novo jogo é criado na série com uma campanha sorteada.
- **A classificação** dá os pontos de vitória, empate e derrota, menos os pontos de penalidade. O saldo de pontos é o total conquistado menos o sofrido menos as penalidades dos jogos. Com pontos iguais, os desempates são usados em ordem, e depois o cabeça de chave.
- **Os sorteios de campanhas** evitam as campanhas já escolhidas na série e os vetos, e só usam as campanhas do campeonato com o mínimo de mapas.
- **Os prazos dos capitães**, quando ligados, encerram os vetos e a escolha das campanhas nas horas definidas na aba Formato antes da data da série. Em até um minuto depois de cada prazo, o site sorteia o que ainda faltar entre as campanhas que a equipe ainda poderia vetar ou escolher, então um veto sorteado nunca é o veto da outra equipe e uma campanha sorteada nunca é uma que já está na série. Um veto sorteado mostra **sorteado pelo site**, uma campanha sorteada **Sorteada pelo site: Equipe A não escolheu a tempo**, os capitães das duas equipes recebem uma notificação e o histórico guarda cada sorteio. Depois do prazo das campanhas, as equipes não podem mais trocá-las. O jogo de desempate é sorteado assim que as duas campanhas estão definidas, como antes. Uma série sem data, ou um campeonato com as ações dos capitães pausadas, não tem nada sorteado; a administração ainda pode mudar qualquer veto ou campanha na janela da série.
- **Os jogos de um campeonato** são partidas normais do servidor: contam para o ranking como qualquer outra. A página da partida mostra o campeonato e leva à série.
- **Um jogo em andamento** não conta para ninguém até terminar: a classificação, a chave e as próximas séries esperam por ele.
- **Um jogo sem o finale** termina quando chegam as estatísticas do mapa anterior ao finale, como o quarto mapa de Dark Carnival. Só uma campanha de cinco mapas ou mais perde o finale: uma campanha de quatro mapas ou menos, como Dead Center ou The Passing, é jogada inteira.
- **O servidor do jogo** segue as regras do campeonato dos minutos definidos na aba [Servidor](#servidor) antes da data de cada série até a série acabar, ou até as horas definidas ali depois da data; um jogo ainda em andamento as mantém até terminar. Só conta um campeonato em andamento, e os outros servidores seguem suas regras de sempre. Enquanto as regras valem:
  - com **O Anti-Cheat é obrigatório para todos**, o servidor exige o Anti-Cheat de todos, exceto dos jogadores dispensados dele na aba [Servidor](#servidor), e liga a fiscalização mesmo com `anti_cheat_enabled 0` e sem votação; o `!aac off` de um administrador do servidor ainda a desliga. O servidor recebe a mudança em até um minuto. Isso precisa do módulo Anti-Cheat e da versão 1.8.0 ou mais nova do plugin do Anti-Cheat (veja [Conectando um servidor de jogo](../game-server.pt.md#opcional-o-plugin-do-anti-cheat));
  - com **Fechar o chat do site no servidor**, só os administradores do site conseguem enviar mensagens pela página ao vivo desse servidor. As mensagens já enviadas e o chat do jogo continuam na página. Não é a [pausa](pauses.pt.md) do chat do site, que vale para todos os servidores;
  - com **Só os participantes podem entrar no servidor**, o plugin `l4d2_championship_access` expulsa quem não é jogador das duas equipes nem está na equipe da aba [Servidor](#servidor), inclusive quem já estava no servidor quando as regras começaram, com a mensagem "Este servidor está reservado para o jogo do campeonato." Bots e o SourceTV ficam de fora, e a [conta de transmissão](administration.pt.md#a-página-de-um-servidor) do servidor também pode entrar. Quando o site para de responder durante o jogo, o servidor continua reservado por até 10 minutos (versão 1.1.1 do plugin). Quando o primeiro jogo da série tem a campanha escolhida e nenhum jogo começou, o plugin também troca o servidor para o primeiro mapa dessa campanha, uma vez por série, para ele esperar as equipes pronto (versão 1.1.0 ou mais nova). Uma partida de outras pessoas em andamento é encerrada por isso. Enquanto isso, o plugin `l4d2_shared_queue` (versão 1.1.0 ou mais nova) não monta os times, então cada equipe escolhe quem joga.
