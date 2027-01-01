const { call } = require('./game-api');

const text = {
    en: ['stop shooting me', 'my mouse is broken, sorry'],
    pt: ['para de atirar em mim', 'meu mouse está com defeito, foi mal'],
    es: ['deja de dispararme', 'mi ratón está roto, perdón']
};

const firstPlayer = 32;
const playersOfTeam = 4;
const map = 'c2m3_coaster';
const place = { x: -3722, y: 1408, z: 160 };

function team(players, lastHealth) {
    return players.map(([communityId, name], index) => ({ communityId, name, team: 'Survivor', state: 'Standing', health: lastHealth - index * 14, distance: 90 + index * 160 }));
}

function hit(seconds, [communityId, name], weapon, damage, health) {
    return { seconds, communityId, name, weapon, damage, health, distance: 140 };
}

function report(runner, [communityId, name], kind, secondsAgo, details) {
    return call(runner, '/api/incidents', { communityId, name, map, kind, secondsAgo, details: { ...place, health: 84, progress: 46, ...details } });
}

async function fillIncidents(runner, players) {
    const [shooter, victim, other, faller] = players;
    const [complaint, excuse] = text[runner.context.lang];

    await report(runner, other, 'Fall', 5400, { cause: 'Fall', secondsOfRound: 95, fallHeight: 410, secondsInTheAir: 1.1, contacts: [{ seconds: -1.2, action: 'Stagger', what: 'Charger' }], players: team([shooter, victim, faller], 90) });
    await report(runner, faller, 'Death', 3600, { cause: 'Fall', secondsOfRound: 132, fallHeight: 720, secondsInTheAir: 1.6, jumped: true, health: 92, players: team([shooter, victim, other], 88) });

    await report(runner, shooter, 'TeamDamage', 900, {
        secondsOfRound: 214,
        damage: 32,
        blockedHits: 6,
        hits: [hit(-48.5, victim, 'smg_silenced', 7, 90), hit(-31.2, victim, 'smg_silenced', 6, 83), hit(-12.4, other, 'pistol', 5, 76), hit(-3.1, victim, 'smg_silenced', 8, 77), hit(0, victim, 'smg_silenced', 6, 69)],
        players: team([victim, other, faller], 76),
        chat: [{ seconds: -9.5, name: victim[1], text: complaint }, { seconds: 6.3, name: shooter[1], text: excuse }]
    });
}

module.exports = {
    fillIncidents,
    incidentPlayers: players => players.slice(firstPlayer, firstPlayer + playersOfTeam)
};
