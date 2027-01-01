const fixtures = require('./fixtures');
const { openDetails } = require('./phone');
const { as, desktop, expect, noHorizontalScroll, ok, phone } = require('./admin');

const author = fixtures.players[4];
const watched = fixtures.players[5];
const edited = `E2E edited while waiting ${'long'.repeat(60)}`;
const secondsAfter = 5;
const secondsOnTheAir = 300;
// The site refuses a moment of more than 48 hours ago, so this broadcast is as long as it accepts and takes the last matches.
const secondsOnTheAirWithTheLastMatches = 47 * 3600;
const videoPosition = 100;
const readyTimeout = 120000;
const checkTimeout = 240000;

// No video has this identifier, so the page shows what a visitor sees after a broadcast is removed from YouTube, with no need of a real one.
const video = 'e2eNoVideo0';

async function call(context, method, path, token, body) {
    const response = await fetch(context.base + path, {
        method,
        headers: { Authorization: token, 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
    });

    expect(response.ok, `${method} ${path} answered ${response.status}`);

    const text = await response.text();

    return text ? JSON.parse(text) : null;
}

async function broadcastToken(browser) {
    await browser.open('/admin/servers');

    const page = await browser.eval(`Array.from(document.querySelectorAll('a[href^="/admin/servers/"]')).map(link => link.getAttribute('href')).find(href => /^\\/admin\\/servers\\/\\d+$/.test(href.split('?')[0])).split('?')[0]`);

    await browser.open(`${page}?tab=broadcast-key`);
    await browser.submit(`form[action="${page}/broadcast-key"] [type=submit]`);

    return browser.eval(`document.getElementById('BroadcastToken').innerText.trim()`);
}

async function putOnAir(context, token, videoId, position = videoPosition, seconds = secondsOnTheAir) {
    await call(context, 'PUT', '/api/broadcast/on-air', token, { videoId, capturedAt: new Date(Date.now() - seconds * 1000).toISOString(), positionInSeconds: position });
}

async function play(context) {
    const survivor = { isAdmin: false, latency: 0.04, character: 1, permanentHealth: 100, temporaryHealth: 0, incapacitated: false, isPlayerAlive: true, blackAndWhite: false, primaryWeapon: 2, secondaryWeapon: 1, meleeWeapon: 0, progress: 0.5 };

    await call(context, 'PUT', '/api/game-info/players', context.token, {
        survivors: [{ ...survivor, communityId: author.id, name: author.name }, { ...survivor, communityId: watched.id, name: watched.name }],
        infecteds: [],
        spectators: []
    });
}

function clip(context, description) {
    return call(context, 'POST', '/api/clips', context.token, { communityId: author.id, name: author.name, team: 2, description });
}

async function setUp(browser) {
    await as(browser, fixtures.admin, desktop, '/admin/clips?tab=settings');
    await ok(browser, 'The settings of the clips');
    expect(await browser.eval(`!!document.querySelector('.admin-menu a[href="/admin/clips"]')`), 'The administration menu has no Clips item');
    await browser.fill({ '#SecondsAfter': secondsAfter, '#MaximumSecondsAfter': secondsAfter, '#AvailabilityMarginInSeconds': 0 });
    await browser.submit('#SecondsAfter');
    await ok(browser, 'Saving the settings of the clips');
    expect(await browser.eval(`document.getElementById('SecondsAfter').value`) === String(secondsAfter), 'The settings of the clips were not saved');
}

async function banRequest(browser, created) {
    await as(browser, author.id, desktop, `/clips/${created.id}`);
    await browser.click('.clip-author-side .dropdown-toggle', { settle: 200 });
    expect(await browser.eval(`!document.querySelector('.clip-accusable a[href*="${author.id}"]')`), 'The author can ask for their own ban on the page of the clip');
    await browser.click(`.clip-accusable a[href*="${watched.id}"]`, { navigates: true });
    await browser.modalShown('#ban-report-modal');
    await browser.until(`document.querySelector('#ban-report-clips [name=clipId]:checked')`, 'the clips of the player');
    expect(await browser.eval(`$('#ban-report-player').val() === '${watched.id}' && $('[name=clipId]:checked').val() === '${created.id}'`), 'The window does not bring the player and the clip');
    await browser.fill({ '#ban-report-reason': 'E2E reason' });
    await browser.submit('#ban-report-modal [type=submit]');
    await ok(browser, 'Asking for a ban with a clip');

    const id = await browser.eval(`document.querySelector('#tab-mine .ban-report-row a[href="/clips/${created.id}"]').closest('tr').getAttribute('data-report-id')`);

    for (const width of [desktop, phone]) {
        await as(browser, author.id, width, `/bans/requests/${id}`);
        expect(await browser.eval(`!!document.getElementById('clip-video') || !!document.querySelector('.clip-player iframe')`), `The request does not show the video of the clip at ${width}px`);
        await noHorizontalScroll(browser, `A request with a clip at ${width}px`);
    }

    await browser.open(`/clips/${created.id}`);
    expect(await browser.eval(`!document.getElementById('SecondsBefore') && !!document.querySelector('a[href="/bans/requests/${id}"]')`), 'The clip of an open request can be changed');
    await browser.open(`/bans/requests/${id}`);
    await browser.submit(`form[action="/bans/requests/${id}/cancel"] [type=submit]`);
    await ok(browser, 'Cancelling the request');
}

async function matchVideos(browser) {
    const buttons = `Array.from(document.querySelectorAll('.match .match-video')).map(link => link.href)`;

    await as(browser, fixtures.admin, desktop, '/admin/settings?tab=broadcasts');
    await browser.fill({ '#Broadcast_MatchVideoLeadInSeconds': 7 });
    await browser.submit('#Broadcast_MatchVideoLeadInSeconds');
    await ok(browser, 'Saving the settings of the broadcasts');
    expect(await browser.eval(`document.getElementById('Broadcast_MatchVideoLeadInSeconds').value`) === '7', 'The settings of the broadcasts were not saved');

    for (const width of [desktop, phone]) {
        await as(browser, null, width, '/matches');
        await ok(browser, 'The last matches');

        const links = await browser.eval(buttons);

        expect(links.length > 0 && links.every(link => new RegExp(`watch\\?v=${video}&t=\\d+s$`).test(link)), `The matches open the videos ${JSON.stringify(links)}`);
        expect(new Set(links).size === links.length, 'Two matches open the video at the same moment');
        await noHorizontalScroll(browser, `The last matches at ${width}px`);
    }
}

function clipChecks(context) {
    return [
        {
            name: 'clips',
            timeout: checkTimeout,
            run: async browser => {
                const playerPage = `/player/${author.id}`;
                const description = 'E2E <b>best</b> moment';

                await setUp(browser);

                const before = await clip(context, description);

                expect(before.status === 'NoBroadcast' && before.id === 0, `A clip without a broadcast answered ${JSON.stringify(before)}`);

                const token = await broadcastToken(browser);

                await putOnAir(context, token, video);
                await play(context);

                const created = await clip(context, description);
                const early = await clip(context, null);
                const page = `/clips/${created.id}`;

                expect(created.status === 'Created' && created.secondsAfter === secondsAfter, `The clip answered ${JSON.stringify(created)}`);
                expect(early.status === 'Cooldown' && early.waitInSeconds > 0, `A second clip at once answered ${JSON.stringify(early)}`);
                await call(context, 'PUT', `/api/clips/${created.id}/camera`, context.token, { stretches: [{ communityId: watched.id, from: -40, to: 5 }] });

                await as(browser, author.id, desktop, page);
                await ok(browser, 'The page of the clip');
                expect(await browser.eval(`!document.getElementById('clip-waiting').classList.contains('hidden') && document.getElementById('clip-footer').classList.contains('hidden')`), 'A new clip does not say that the video is still to come');
                expect(await browser.eval(`document.querySelector('.admin-header h3').innerText`) === description, 'The description of the clip is not shown as it was written');
                expect((await browser.eval(`document.querySelector('.clip-facts').innerText`)).includes(watched.name), 'The clip does not show who was playing and on camera');

                await browser.fill({ '#Description': edited });
                await browser.until(`!document.getElementById('clip-unavailable').classList.contains('hidden')`, 'the clip to open by itself', readyTimeout);
                expect(await browser.eval(`document.getElementById('clip-waiting').classList.contains('hidden') && document.getElementById('Description').value`) === edited, 'What the author was writing was lost when the clip opened');

                await browser.fill({ '#SecondsBefore': 30, '#Published': 'true' });
                await browser.submit('#Description');
                await ok(browser, 'Saving the clip');
                expect(await browser.eval(`document.getElementById('SecondsBefore').value + document.getElementById('Published').value`) === '30true', 'The clip was not saved');

                await banRequest(browser, created);

                await browser.open('/notifications');
                expect(await browser.eval(`!!document.querySelector('a[href*="${page}"]') || document.body.innerText.includes('is ready')`), 'The author was not told that the clip is ready');

                for (const width of [desktop, phone]) {
                    for (const [address, label] of [['/clips', 'The clips'], [page, 'The page of a clip']]) {
                        await as(browser, null, width, address);
                        await ok(browser, label);
                        expect((await browser.eval('document.body.innerText')).includes(edited), `${label} does not show the clip at ${width}px`);
                        await noHorizontalScroll(browser, `${label} at ${width}px`);
                    }

                    await browser.open(`${playerPage}#clips`);
                    await browser.until(`document.querySelector('#clips .clip-card') && document.querySelector('#clips .clip-card').getBoundingClientRect().width > 0`, `the Clips tab of the player at ${width}px`);
                    await noHorizontalScroll(browser, `The Clips tab of the player at ${width}px`);

                    await as(browser, author.id, width, '/clips/mine');
                    expect(await browser.eval(`document.querySelectorAll('.clip-card').length`) === 1, `My clips does not list the clip at ${width}px`);
                    await noHorizontalScroll(browser, `My clips at ${width}px`);

                    await as(browser, fixtures.admin, width, '/admin/clips');
                    await noHorizontalScroll(browser, `The clips of the administration at ${width}px`);
                    await browser.open('/admin/clips?tab=settings');
                    await noHorizontalScroll(browser, `The settings of the clips at ${width}px`);
                }

                await as(browser, fixtures.admin, desktop, '/admin/clips');

                const details = await openDetails(browser, `tr[data-clip-id="${created.id}"]`);

                expect(details.includes(edited) && details.includes(author.name), `The details of the clip show ${details}`);
                await browser.fill({ '#details-modal input[name="reason"]': 'E2E reason' });
                await browser.submit('#details-modal .clip-decision [type=submit]');
                await ok(browser, 'Removing the clip');

                await as(browser, null, desktop, '/clips');
                expect(await browser.eval(`!document.querySelector('.clip-card')`), 'The removed clip is still on the site');

                await putOnAir(context, token, video, 0, secondsOnTheAirWithTheLastMatches);
                await matchVideos(browser);
            }
        }
    ];
}

module.exports = { author, broadcastToken, call, clip, clipChecks, play, putOnAir, setUp, watched };
