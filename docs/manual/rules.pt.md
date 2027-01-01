# Regras e abandonos de partida

🌐 [English](rules.md) | **Português** | [Español](rules.es.md)

A página **Regras** (`/rules`), com link no menu, diz aos jogadores o que se espera deles nos servidores de jogo. Os **abandonos de partida** são a primeira regra que o site aplica sozinho: quem deixa uma partida e não volta perde experiência e fica banido por um tempo, sem ninguém decidir caso a caso.

São dois módulos, desligados por padrão: **Regras** e **Abandonos de partida**. Um administrador os liga em **Administração > Módulos**. Os abandonos precisam dos módulos de ranking e de [bans](bans.pt.md), e do plugin `l4d2_abandon` nos servidores de jogo.

## Conteúdo

- [A página Regras](#a-página-regras)
- [O que é um abandono](#o-que-é-um-abandono)
- [Sair sem abandonar](#sair-sem-abandonar)
- [Quanto custa um abandono](#quanto-custa-um-abandono)
- [Para administradores](#para-administradores)
- [Bom saber](#bom-saber)

## A página Regras

A administração escreve o texto em **Administração > Regras** (`/admin/rules`), em Markdown, um para cada idioma do site. O visitante lê o do seu idioma, ou o em inglês quando ele está vazio.

Com os abandonos de partida ligados, a página começa por essa regra, escrita pelo próprio site com os valores em vigor, e por isso nunca discorda das configurações.

![A página Regras](../images/pt/rules.webp)

## O que é um abandono

A regra começa quando o primeiro mapa entra em jogo com os dois times completos, e vai até o fim da partida.

| O que aconteceu | Resultado |
|---|---|
| Saiu do servidor, foi para os espectadores ou foi movido para lá por ausência ou pelo lerp, pelas taxas ou pela terceira pessoa do próprio jogo, e voltou em até 5 minutos | Nada |
| Não voltou em 5 minutos | Abandono |
| Perdeu a conexão: o jogo, a internet ou a energia | Abandono só depois de 10 minutos |
| Alguém entrou no lugar enquanto o jogador estava fora, com ou sem `!sub`, e os dois times estão completos | Não é abandono |
| Entrou no lugar de alguém numa partida em andamento, com ou sem `!accept` | Passa a ter de ficar, como quem começou a partida |
| Saiu de uma partida que já estava desfalcada por alguém que não voltou | Não é abandono |
| Foi expulso, ou movido para os espectadores por um administrador ou por um mix | Não é abandono |
| O servidor ficou cheio na maior parte do tempo, ou caiu | Não é abandono |
| A maioria dos jogadores saiu de uma vez, ou três ou mais perderam a conexão ao mesmo tempo | Não é abandono |
| A partida foi jogada até o fim, teve a desistência de um time ou foi encerrada por voto | Todos podem sair |
| O mapa antes do finale terminou, numa campanha de cinco mapas ou mais, e o finale ainda não começou | Todos podem sair, até ele entrar em jogo |
| Já tinha saído quando a partida acabou por desistência ou votação | Ainda precisa voltar ao servidor no prazo |

Voltar para um time que já está completo também conta como voltar: o jogador ficou sem lugar, e está livre. Quem reconecta tem ao menos 2 minutos para entrar num time.

Os jogos de campeonato ficam de fora.

## Sair sem abandonar

| Comando | O que faz |
|---|---|
| `!sub` | Pede um substituto. Os espectadores são avisados, a cada 3 minutos, até alguém aceitar. |
| `!accept` | Um espectador entra no lugar de quem pediu primeiro. A partir daí a partida vale para ele. |
| `!endmatch` | Vota para encerrar a partida. Com 60% dos jogadores nos times, todos podem sair. O mapa não muda. |

`!substituto`, `!aceitar` e `!encerrar` fazem o mesmo.

## Quanto custa um abandono

| Abandono | Experiência | Ban dos servidores |
|---|---|---|
| 1º | -150 | 1 dia |
| 2º | -300 | 2 dias |
| 3º em diante | -500 | 1 semana |

- Os abandonos de todos os servidores de jogo contam juntos.
- Depois de 30 dias sem abandono, o próximo volta a ser o primeiro.
- A experiência já inclui o [rage quit](ranking.pt.md): quando a partida mostra um para o mesmo jogador, ela não é descontada duas vezes.
- O ban aparece na lista pública de bans, e a experiência na página do jogador, os dois como dados pela regra automática.

## Para administradores

**Administração > Abandonos de partida** (`/admin/abandons`) tem duas abas.

**Abandonos de partida** lista cada abandono. Abra uma linha com o botão do olho para ver os detalhes ou desfazer: o jogador recebe a experiência de volta, o ban é retirado e o abandono deixa de contar.

![Os abandonos de partida na área de administração](../images/pt/admin-abandons.webp)

**Configurações**:

![As configurações dos abandonos de partida](../images/pt/admin-abandons-settings.webp)

| Configuração | Padrão | O que faz |
|---|---|---|
| O que fazer com um abandono | Só registrar | Enquanto só registra, ninguém é punido: use para conferir a lista antes. Os abandonos registrados assim nunca contam depois. |
| Minutos para voltar | 5 | Para quem saiu, foi para os espectadores ou estava ausente. |
| Minutos para voltar depois de perder a conexão | 10 | Nunca menor que o tempo acima. |
| Dias sem abandono para zerar a contagem | 30 | Quando a contagem volta ao primeiro. |
| Votos para encerrar a partida, em % | 60 | Dos jogadores nos times. De 51 a 100. |
| Experiência perdida e ban, em horas | 150 e 24, 300 e 48, 500 e 168 | Para o 1º, o 2º e o 3º abandono em diante. `0` pula aquela parte. |

Os servidores de jogo leem os tempos quando um mapa começa. A punição usa os valores do momento em que o abandono chega ao site.

Os servidores de jogo precisam do plugin `l4d2_abandon`. Veja [Conectando um servidor de jogo](../game-server.pt.md#passo-5-carregue-os-plugins-nos-seus-modos-de-partida).

## Bom saber

- O servidor de jogo só conta o que aconteceu; quem decide é o site. Quando o site não responde, o abandono espera no servidor e é enviado de novo.
- Um jogador que já estava banido não tinha como voltar, então o abandono não é contado.
- Quando o servidor reinicia porque todos saíram, quem saiu primeiro ainda precisa voltar a tempo.
- Desligar o módulo para a regra no mapa seguinte. As punições já dadas continuam.
