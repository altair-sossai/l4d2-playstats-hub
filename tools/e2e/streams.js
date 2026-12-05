const fixtures = require('./fixtures');
const { openDetails } = require('./phone');
const { as, desktop, expect, noHorizontalScroll, ok, phone, quote, successText } = require('./admin');

const streamer = fixtures.players[11];
const twitch = 'e2estreamer';
const kick = 'e2ekick';
const liveTimeout = 20000;

async function postLive(context, path, body) {
    const response = await fetch(context.base + path, {
        method: 'PUT',
        headers: { Authorization: context.token, 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
    });

    expect(response.ok, `PUT ${path} answered ${response.status}`);
}

function row(platform) {
    return `[data-stream-platform="${platform}"]`;
}

async function rowText(browser, platform) {
    return browser.eval(`document.querySelector(${quote(row(platform))}).innerText`);
}

async function ask(browser, platform, link) {
    const modal = `#stream-ask-${platform.toLowerCase()}`;

    await browser.click(`${row(platform)} [data-target="${modal}"]`, { settle: 100 });
    await browser.modalShown(modal);
    await browser.fill({ [`${modal}-link`]: link });
    await browser.submit(`${modal} [type=submit]`);
    await ok(browser, `Sending the ${platform} channel`);
    expect((await successText(browser)).length > 0, `Sending the ${platform} channel shows no confirmation`);
}

async function decide(browser, channel, decision, reason = null) {
    await browser.open('/admin/channels');

    const selector = await browser.eval(`(() => { const row = Array.from(document.querySelectorAll('#tab-requests tbody tr')).find(row => row.innerText.toLowerCase().includes(${quote(channel)})); return row ? '#tab-requests tbody tr[data-stream-channel-id="' + row.getAttribute('data-stream-channel-id') + '"]' : null; })()`);

    expect(selector, `The request for ${channel} is not in the Requests tab`);

    const details = await openDetails(browser, selector);

    expect(details.includes(streamer.name) && details.toLowerCase().includes(channel), `The details of the request do not show the player and the channel: ${details}`);

    if (reason)
        await browser.fill({ [`#details-modal form[action$="/${decision}"] input[name="reason"]`]: reason });

    await browser.submit(`#details-modal form[action$="/${decision}"] [type=submit]`);
    await ok(browser, `Answering the request for ${channel}`);
}

function streamChecks(context) {
    return [
        {
            name: 'stream-channels',
            run: async browser => {
                const playerPage = `/player/${streamer.id}`;
                const chip = `.stream-chip[href*="twitch.tv/${twitch}"]`;

                await as(browser, streamer.id, desktop, '/channels');
                await ok(browser, 'My channels');
                expect(await browser.eval(`!!document.querySelector('a[href="/channels"]')`), 'The settings menu has no My channels item');
                expect(await browser.eval(`document.querySelectorAll('[data-stream-platform]').length`) === 4, 'My channels does not list the four platforms');

                await ask(browser, 'Twitch', `https://www.twitch.tv/E2EStreamer?referrer=raid`);
                await ask(browser, 'Kick', `kick.com/${kick}`);
                expect((await rowText(browser, 'Twitch')).includes('Waiting for the administration') && (await rowText(browser, 'Kick')).includes('Waiting for the administration'), 'The channels sent do not wait for the administration');
                expect(await browser.eval(`!document.querySelector('${row('Twitch')} [data-toggle=modal], ${row('Kick')} [data-toggle=modal]') && !!document.querySelector('${row('Twitch')} form[action$="/remove"]')`), 'A channel waiting for the administration can be changed again, or its request cannot be cancelled');
                expect(await browser.eval(`!!document.querySelector('${row('YouTube')} [data-target="#stream-ask-youtube"]')`), 'Another platform cannot be added while one waits');

                await as(browser, fixtures.admin, desktop, '/admin/channels');
                await ok(browser, 'The streaming channels of the administration');
                expect(await browser.eval(`!!document.querySelector('.admin-menu a[href="/admin/channels"]')`), 'The administration menu has no Streaming channels item');
                await decide(browser, twitch, 'approve');
                await decide(browser, kick, 'refuse', 'E2E not your channel');
                expect(await browser.eval(`document.querySelectorAll('#tab-requests tbody tr[data-stream-channel-id]').length`) === 0, 'The answered requests are still waiting');

                await browser.page.viewport(phone, 844);
                await browser.open('/admin/channels?tab=channels');
                await noHorizontalScroll(browser, 'The streaming channels of the administration on a phone');

                await as(browser, null, desktop, playerPage);
                expect(await browser.eval(`!!document.querySelector(${quote(chip)}) && !document.querySelector('.stream-chip[href*="kick.com"]')`), 'The player page does not show only the approved channel');
                await browser.page.viewport(phone, 844);
                await browser.open(playerPage);
                await noHorizontalScroll(browser, 'The player page with a channel on a phone');

                await as(browser, streamer.id, desktop, '/channels');
                expect((await rowText(browser, 'Kick')).includes('E2E not your channel'), 'My channels does not show why the Kick channel was refused');
                expect(await browser.eval(`!!document.querySelector('${row('Kick')} [data-target="#stream-ask-kick"]')`), 'A refused channel cannot be sent again');

                const survivor = { isAdmin: false, latency: 0.04, character: 1, permanentHealth: 100, temporaryHealth: 0, incapacitated: false, isPlayerAlive: true, blackAndWhite: false, primaryWeapon: 2, secondaryWeapon: 1, meleeWeapon: 0, progress: 0.5 };

                await postLive(context, '/api/game-info/players', {
                    survivors: [{ ...survivor, communityId: streamer.id, name: streamer.name }],
                    infecteds: [],
                    spectators: []
                });

                for (const width of [desktop, phone]) {
                    await as(browser, null, width, '/servers');
                    await browser.until(`!!document.querySelector('#game-info-players .stream-live-icon[href*="twitch.tv/${twitch}"]') && !!document.querySelector('#streamer-${streamer.id} a[href*="twitch.tv/${twitch}"]')`, 'the channel of the player on the live page', liveTimeout);
                    expect(await browser.eval(`document.querySelector('#game-info-follow .stream-follow').innerText.includes(${quote(streamer.name)})`), 'The Follow live panel is not next to the chat, or does not name the player');
                    expect(await browser.eval(`document.querySelector('#game-info-follow .stream-follow-button').getBoundingClientRect().height >= 44`), 'The buttons of the Follow live panel are smaller than a finger');

                    const sides = await browser.eval(`(() => { const chat = document.querySelector('.live-chat-column').getBoundingClientRect(); const follow = document.querySelector('.live-follow-column').getBoundingClientRect(); return { beside: follow.left >= chat.right - 1 && Math.abs(follow.top - chat.top) < 2, below: follow.top >= chat.bottom - 1 }; })()`);

                    expect(width === desktop ? sides.beside : sides.below, `The Follow live panel is not ${width === desktop ? 'to the right of the chat' : 'below the chat'} at ${width}px`);
                    await noHorizontalScroll(browser, `The live page with a channel at ${width}px`);
                }

                await as(browser, streamer.id, desktop, '/channels');
                await browser.submit(`${row('Twitch')} form[action$="/hide"] [type=submit]`);
                await ok(browser, 'Hiding the Twitch channel');
                expect(!(await rowText(browser, 'Twitch')).includes('Waiting for the administration') && await browser.eval(`!!document.querySelector('${row('Twitch')} form[action$="/show"]')`), 'Hiding a channel waits for the administration');

                await as(browser, null, desktop, playerPage);
                expect(await browser.eval(`!document.querySelector('.stream-chip')`), 'The player page still shows the hidden channel');
                await browser.open('/servers');
                await browser.until(`!!document.querySelector('#game-info-players') && document.querySelector('#game-info-players').innerText.includes(${quote(streamer.name)})`, 'the player on the live page', liveTimeout);
                expect(await browser.eval(`!document.querySelector('.stream-live-icon, .stream-follow')`), 'The live page still shows the hidden channel');
            }
        }
    ];
}

module.exports = { streamChecks };
