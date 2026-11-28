async function call(runner, path, body) {
    const response = await fetch(runner.context.base + path, {
        method: 'POST',
        headers: { Authorization: runner.context.tokens[0], 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
    });

    if (!response.ok)
        throw new Error(`POST ${path} answered ${response.status}`);
}

function connect(runner, ipAddress, [communityId, name]) {
    return call(runner, '/api/game-info/player-connection-info', { communityId, ipAddress, name });
}

module.exports = { call, connect };
