# Pausando ações

🌐 [English](pauses.md) | **Português** | [Español](pauses.es.md)

Uma pausa interrompe uma ação dos jogadores e mantém o resto do módulo visível. Por exemplo, os votos do ranking da comunidade podem parar enquanto o ranking continua no site.

[Voltar ao manual](README.pt.md)

## Como funciona

Cada módulo tem uma aba **Pausa** na página de administração dele, com um único botão **Salvar**. Desmarque a caixa, escreva uma mensagem para os jogadores se quiser e escolha uma data de reabertura se for para voltar sozinha. A página do módulo mostra um aviso com a mensagem e a data, os botões da ação somem ou ficam desativados, e o servidor recusa a ação mesmo de uma página que já estava aberta. Em um site novo, tudo está liberado.

## As pausas

| Pausa | Onde | O que para | O que continua |
|---|---|---|---|
| **Votos liberados** | Ranking da comunidade → Pausa | Votar | O ranking, os últimos votos e o `!mix` |
| **Compras liberadas** | Configurações da loja → Pausa | Comprar skins | A loja, as estrelas, equipar, presentes e reembolsos |
| **Troca de skins liberada** | Configurações da loja → Pausa | Equipar e tirar skins no site; uma troca feita no jogo não é salva | O que está equipado continua equipado |
| **Pedidos de nome liberados** | Nomes forçados → Pausa | Pedir um nome | Responder e cancelar pedidos |
| **Pedidos de banimento liberados** | Pedidos de banimento → Pausa | Abrir pedidos | Os pedidos já feitos e as votações |
| **Votos em banimentos liberados** | Pedidos de banimento → Pausa | Votar em banimentos, e o tempo de cada votação | Ler os pedidos |
| **Mensagens liberadas** | Chat do site → Pausa | Escrever no chat do jogo pelo site, exceto para administradores | O chat do jogo na página ao vivo |
| **Envio de comandos liberado** | Comandos remotos → Pausa | Comandos digitados no site | O registro, e o que o site avisa aos servidores sobre banimentos |
| **Pausar as ações dos capitães** | Configurações de cada campeonato | Draft, vetos, campanhas, datas e identidade da equipe, e o sorteio de um veto ou campanha cujo prazo acabou | Tudo o que a administração faz |
| **Ações dos jogadores liberadas** | Módulos → Modo somente leitura | Tudo acima, exceto os comandos da administração, e os pedidos para participar de um campeonato | Ler o site e a administração |
