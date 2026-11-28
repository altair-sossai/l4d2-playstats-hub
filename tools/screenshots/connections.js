const { connect } = require('./game-api');

const sharedAddress = '198.51.100.41';
const firstRelated = 17;
const relatedConnections = [2, 3];
const playerConnections = 5;

async function connectTimes(runner, account, times) {
    for (let count = 0; count < times; count++)
        await connect(runner, sharedAddress, account);
}

async function fillConnections(runner, player) {
    const players = runner.context.livePlayers;
    const related = players.slice(firstRelated).filter(([id]) => id !== player);

    for (const [index, account] of related.slice(0, relatedConnections.length).entries())
        await connectTimes(runner, account, relatedConnections[index]);

    await connectTimes(runner, players.find(([id]) => id === player) || [player, 'Player'], playerConnections);
}

module.exports = { fillConnections };
