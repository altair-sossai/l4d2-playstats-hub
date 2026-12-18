# Pausar acciones

🌐 [English](pauses.md) | [Português](pauses.pt.md) | **Español**

Una pausa detiene una acción de los jugadores y mantiene visible el resto del módulo. Por ejemplo, los votos del ranking de la comunidad pueden parar mientras el ranking sigue en el sitio.

[Volver al manual](README.es.md)

## Cómo funciona

Cada módulo tiene una pestaña **Pausa** en su página de administración, con un único botón **Guardar**. Desmarca la casilla, escribe un mensaje para los jugadores si quieres y elige una fecha de reapertura si debe volver por sí sola. La página del módulo muestra un aviso con el mensaje y la fecha, los botones de la acción desaparecen o quedan desactivados, y el servidor rechaza la acción incluso desde una página que ya estaba abierta. En un sitio nuevo todo está permitido.

## Las pausas

| Pausa | Dónde | Qué se detiene | Qué continúa |
|---|---|---|---|
| **Votos permitidos** | Ranking de la comunidad → Pausa | Votar | El ranking, los últimos votos y `!mix` |
| **Compras permitidas** | Ajustes de la tienda → Pausa | Comprar skins | La tienda, las estrellas, equipar, regalos y reembolsos |
| **Cambio de skins permitido** | Ajustes de la tienda → Pausa | Equipar y quitar skins en el sitio; un cambio hecho en el juego no se guarda | Lo que está equipado sigue equipado |
| **Solicitudes de nombre permitidas** | Nombres forzados → Pausa | Pedir un nombre | Responder y cancelar solicitudes |
| **Solicitudes de baneo permitidas** | Solicitudes de baneo → Pausa | Abrir solicitudes | Las solicitudes ya hechas y las votaciones |
| **Votos de baneos permitidos** | Solicitudes de baneo → Pausa | Votar en baneos, y el tiempo de cada votación | Leer las solicitudes |
| **Mensajes permitidos** | Chat del sitio → Pausa | Escribir en el chat del juego desde el sitio, salvo los administradores | El chat del juego en la página en vivo |
| **Envío de comandos permitido** | Comandos remotos → Pausa | Comandos escritos en el sitio | El registro, y lo que el sitio avisa a los servidores sobre baneos |
| **Pausar las acciones de los capitanes** | Configuración de cada campeonato | Draft, vetos, campañas, fechas e identidad del equipo, y el sorteo de un veto o campaña cuyo plazo se acabó | Todo lo que hace la administración |
| **Acciones de los jugadores permitidas** | Módulos → Modo de solo lectura | Todo lo anterior, salvo los comandos de la administración, y las solicitudes para participar en un campeonato | Leer el sitio y la administración |
