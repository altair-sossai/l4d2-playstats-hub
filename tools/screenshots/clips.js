const live = require('./live');
const { call } = require('./game-api');
const { sleep } = require('./cdp');

const text = {
    en: ['double boom at the door', 'skeet in the air', 'the tank falls on the ramp', 'last second in the saferoom'],
    pt: ['boomer duplo na porta', 'skeet no ar', 'o tank cai na rampa', 'último segundo no abrigo'],
    es: ['boomer doble en la puerta', 'skeet en el aire', 'el tank cae en la rampa', 'último segundo en el refugio']
};

// No video has this identifier, so a clip shows nothing of a real broadcast: its page says that YouTube does not play the video.
const video = 'shotNoVideo';
const secondsOnTheAir = 1800;
const pauseBeforeTheClips = 8000;
const survivors = 2;
const otherAuthors = 4;
const camera = [[0, -45, -14], [7, -14, 15]];
const firstClip = `location.href = document.querySelector('.clip-card').getAttribute('href')`;

// The panels below the video move until the page gives up on it.
const videoGivenUp = '#clip-unavailable:not(.hidden)';

async function fillClips(runner, server, player) {
    const { base, tokens, lang, livePlayers, admin } = runner.context;
    const others = livePlayers.filter(([id]) => id !== player).slice(0, otherAuthors);
    const authors = [livePlayers.find(([id]) => id === player) || [player, 'Player'], ...others];

    await runner.signIn(admin);
    await runner.page.goto(runner.url(`${server}?tab=broadcast-key`), 300);
    await runner.act(`$('form[action="${server}/broadcast-key"]').submit()`, { navigates: true });

    const broadcastToken = await runner.page.evaluate(`document.getElementById('BroadcastToken').innerText.trim()`);

    await live.call(base, broadcastToken, 'PUT', '/api/broadcast/on-air', { videoId: video, capturedAt: new Date(Date.now() - secondsOnTheAir * 1000).toISOString(), positionInSeconds: secondsOnTheAir });
    await live.feed(base, tokens[0], 0, true, livePlayers);
    await sleep(pauseBeforeTheClips);

    for (const [index, [communityId, name]] of authors.entries())
        await call(runner, '/api/clips', { communityId, name, team: survivors, description: text[lang][index] });

    // The last author shows the clip to nobody, as a new clip is until its author chooses.
    for (const [communityId] of authors.slice(0, -1)) {
        await runner.signIn(communityId);
        await runner.page.goto(runner.url('/clips/mine'), 300);
        await runner.act(firstClip, { navigates: true });

        if (communityId === player) {
            const clip = await runner.page.evaluate('location.pathname');
            const stretches = camera.map(([slot, from, to]) => ({ communityId: livePlayers[slot][0], from, to }));

            await live.call(base, tokens[0], 'PUT', `/api${clip}/camera`, { stretches });
        }

        await runner.act(`$('#Published').val('true').closest('form').submit()`, { navigates: true });
    }

    // A clip is listed only when its video is ready, after the delay of the broadcast.
    const ready = await runner.page.evaluate(`JSON.parse(document.getElementById('clip-player-config').textContent).values`);

    await sleep((ready.readyInSeconds + ready.prepareIntervalInSeconds + 1) * 1000);
}

module.exports = { fillClips, firstClip, videoGivenUp };
