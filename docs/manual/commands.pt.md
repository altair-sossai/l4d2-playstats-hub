# Comandos do servidor de jogo

🌐 [English](commands.md) | **Português** | [Español](commands.es.md)

A página **Comandos** ensina aos jogadores todos os comandos do servidor de jogo, com exemplos. Ela é pública e está sempre disponível, quaisquer que sejam os módulos ligados.

[Voltar ao manual](README.pt.md)

## Conteúdo

- [A página de comandos](#a-página-de-comandos)
- [Onde fica o conteúdo](#onde-fica-o-conteúdo)

## A página de comandos

**Mais > Comandos** (`/commands`) começa com uma caixa de busca e uma linha de links, um por seção. A busca filtra os comandos enquanto você digita, pelo nome, pelo apelido ou por qualquer palavra da explicação, e ignora acentos. Cada link pula para a sua seção.

Cada comando é um cartão com os seus nomes e apelidos, como digitá-lo, quem pode usá-lo e quando, uma explicação, exemplos e observações. O Anti-Cheat vem primeiro, depois os plugins feitos para esta comunidade (a fila, o mix, campanhas e fim de jogo, ajustes durante o jogo (`!fix`), voz como espectador, o site e as skins, e as regras automáticas desses plugins), e então os plugins competitivos que o servidor usa: como digitar os comandos, configs e votações, ready-up e pausa, times e espectadores, informações, ajudas durante o jogo, os comandos de diversão e outras regras do servidor. Os comandos dos administradores vêm por último, recolhidos.

A página segue os [módulos](administration.pt.md#módulos): os comandos que precisam de um módulo desligado ficam ocultos. Por exemplo, o `!rmix` só aparece com o ranking da comunidade, o `!skin` só com a loja de skins, o `!ranking` só com o ranking, e a seção do Anti-Cheat só com o módulo Anti-Cheat.

![A página de comandos](../images/pt/commands.webp)

Os jogadores também podem ler os comandos dentro do jogo: `!comandos` ou `!commands` abrem a mesma lista, sem os comandos dos administradores, no painel do jogo (essa lista dentro do jogo precisa do módulo de ranking). Quando o servidor abre as páginas compactas do jogo (`ranking_motd_path "/ingame"`), o painel do `!ranking` também tem uma aba **Comandos**. Veja [Páginas dentro do jogo](in-game-pages.pt.md#as-quatro-páginas).

## Onde fica o conteúdo

O texto da página não está no HTML. Ele fica num catálogo por idioma, em `src/L4D2PlayStats.Hub.Web/Resources/Commands`:

| Arquivo | Idioma |
|---|---|
| `commands.en.json` | Inglês, usado também para qualquer outro idioma |
| `commands.pt-BR.json` | Português |
| `commands.es-ES.json` | Espanhol |

Cada catálogo tem uma lista de `sections` (`id`, `icon`, `title`, `intro`, e opcionalmente `module` e `admin`), e cada seção uma lista de `commands` com `id`, um `title` opcional, `names`, `syntax`, `who`, `when`, `module`, `description`, `examples` (`code` e um `text` opcional) e `notes`. O `icon` é o nome de um glyphicon do Bootstrap 3 sem o prefixo `glyphicon-`, e o `module` é o nome de um módulo, como `CommunityRanking`, `SkinShop`, `Ranking` ou `AntiCheat`. O texto entre crases aparece como código.

Uma comunidade com outros plugins pode editar esses arquivos para descrever o seu próprio servidor. Os três arquivos precisam manter as mesmas seções e os mesmos comandos, com os mesmos ids, na mesma ordem; um teste verifica isso para que uma tradução não se afaste das outras. Reinicie o site depois de alterá-los.

Os cartões dos comandos de administrador mostram a flag do SourceMod que cada um exige. Essas flags vêm da lista de comandos do jogo em `src/L4D2PlayStats.Hub.Core/Modules/Commands/Helpers/GameCommands.cs`, que dá o nome de cada comando, as flags, o que ele faz e os argumentos do terminal. A mesma lista monta o terminal dos comandos remotos e da página ao vivo, e mostra embaixo de cada flag dos [administradores dos servidores de jogo](administration.pt.md#administradores-dos-servidores-de-jogo) o que aquela flag permite; um teste confere que todo comando de administrador dos catálogos está nela. Um comando novo no servidor só precisa de uma linha ali para mostrar a flag.
