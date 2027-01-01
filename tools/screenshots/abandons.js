const { call } = require('./game-api');

const text = {
    en: {
        rules: '# Respect the other players\n- No insults and no harassment, in the chat or by voice.\n- Do not shoot or block your own team on purpose.\n\n# Play fair\n- Cheats, scripts and exploits of the maps lead to a **permanent ban**.\n- One account for each player.\n\n# Saw something wrong?\nAsk for a ban on the site and say what happened. A clip of the moment helps.',
        reason: 'Power cut in the whole neighbourhood'
    },
    pt: {
        rules: '# Respeite os outros jogadores\n- Sem ofensas e sem assédio, no chat ou por voz.\n- Não atire no seu time nem o bloqueie de propósito.\n\n# Jogue limpo\n- Cheats, scripts e exploits dos mapas levam a **banimento permanente**.\n- Uma conta para cada jogador.\n\n# Viu algo errado?\nPeça um banimento no site e conte o que aconteceu. Um clipe do momento ajuda.',
        reason: 'Faltou luz no bairro inteiro'
    },
    es: {
        rules: '# Respeta a los otros jugadores\n- Sin insultos y sin acoso, en el chat o por voz.\n- No dispares a tu equipo ni lo bloquees a propósito.\n\n# Juega limpio\n- Los cheats, los scripts y los exploits de los mapas llevan a un **baneo permanente**.\n- Una cuenta para cada jugador.\n\n# ¿Viste algo mal?\nPide un baneo en el sitio y cuenta qué pasó. Un clip del momento ayuda.',
        reason: 'Corte de luz en todo el barrio'
    }
};

const firstPlayer = 28;
const map = 'c2m3_coaster';
const abandons = [['Quit', 3300], ['ConnectionLost', 2400], ['Spectators', 1500], ['Quit', 600]];
const undone = 1;

function report(runner, [communityId, name], [kind, secondsAgo]) {
    return call(runner, '/api/abandons', { communityId, name, map, kind, secondsAgo });
}

async function fillAbandons(runner, players) {
    const [recorded, ...punished] = abandons.map((abandon, index) => [players[index], abandon]);

    await runner.signIn(runner.context.admin);
    await runner.page.goto(runner.url('/admin/rules'), 300);
    await runner.act(`$('#RulesPortuguese').val(${JSON.stringify(text.pt.rules)}); $('#Rules').val(${JSON.stringify(text.en.rules)}); $('#RulesSpanish').val(${JSON.stringify(text.es.rules)}).closest('form').submit()`, { navigates: true });

    // The first abandon arrives while the site only records them, as it does until an administrator turns the punishments on.
    await report(runner, ...recorded);
    await runner.page.goto(runner.url('/admin/abandons?tab=settings'), 300);
    await runner.act(`$('#Mode').val('Apply').closest('form').submit()`, { navigates: true });

    for (const [player, abandon] of punished)
        await report(runner, player, abandon);

    await runner.page.goto(runner.url('/admin/abandons'), 300);
    await runner.page.act(`$('tr[data-abandon-id]:has(a[href$="${players[undone][0]}"]) [data-details]').click()`);
    await runner.act(`$('#details-modal input[name="reason"]').val(${JSON.stringify(text[runner.context.lang].reason)}).closest('form').submit()`, { navigates: true });
}

module.exports = {
    fillAbandons,
    abandoningPlayers: players => players.slice(firstPlayer, firstPlayer + abandons.length)
};
