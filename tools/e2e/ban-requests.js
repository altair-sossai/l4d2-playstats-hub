const fs = require('fs');
const path = require('path');
const fixtures = require('./fixtures');
const { openDetails } = require('./phone');

const desktop = 1280;
const phone = 390;
const quote = value => JSON.stringify(value);
const requester = fixtures.players[0];
const accused = fixtures.players[4];
const second = fixtures.players[5];
const voters = [fixtures.players[1], fixtures.players[2], fixtures.players[3], fixtures.players[6]];
const scoped = fixtures.players[9];
const reason = 'He blocked the safe room door in the second map.\nClip: https://example.com/clip?a=1&b=2.';
const languages = [
    { culture: 'pt-BR', title: 'Banimentos' },
    { culture: 'es-ES', title: 'Baneos' },
    { culture: 'en-US', title: 'Bans' }
];
const pauses = [
    { action: 'CommunityVotes', admin: '/admin/community?tab=pause', page: '/community', text: 'The voting is paused right now.' },
    { action: 'SkinPurchases', admin: '/admin/skins/settings?tab=pause', page: '/skins', text: 'The purchases are paused right now.' },
    { action: 'SkinEquipment', admin: '/admin/skins/settings?tab=pause', page: '/skins', text: 'Changing skins is paused right now.' },
    { action: 'NameRequests', admin: '/admin/forced-names?tab=pause', page: '/name-requests', text: 'The name requests are paused right now.' },
    { action: 'BanRequests', admin: '/admin/bans/requests?tab=pause', page: '/bans', text: 'The requests for a ban are paused right now.' },
    { action: 'BanVotes', admin: '/admin/bans/requests?tab=pause', page: '/bans', text: 'The votes on bans are paused right now.' },
    { action: 'RemoteCommands', admin: '/admin/remote-commands?tab=pause', page: '/admin/remote-commands', text: 'Sending commands is paused right now.', user: fixtures.admin },
    { action: 'Everything', admin: '/admin/modules?tab=pause', page: '/commands', text: 'The site is read only right now.' }
];

function expect(condition, message) {
    if (!condition)
        throw new Error(message);
}

async function as(browser, user, address, width = desktop) {
    await browser.signIn(user);
    await browser.page.viewport(width, width < 700 ? 844 : 800);

    if (address)
        await browser.open(address);
}

function status(browser, address) {
    return browser.eval(`fetch(${quote(address)}).then(response => response.status)`);
}

async function ok(browser, label) {
    const state = await browser.eval(`(() => { const entry = performance.getEntriesByType('navigation')[0]; const alert = document.querySelector('.main-container > .alert-danger:not(.player-ban):not(.banned-from)'); return { status: entry ? entry.responseStatus : 200, error: alert ? alert.innerText.trim() : null }; })()`);

    expect(!state.status || state.status < 400, `${label} answered ${state.status}`);
    expect(!state.error, `${label} showed the error: ${state.error}`);
}

function says(browser, text) {
    return browser.eval(`document.body.innerText.includes(${quote(text)})`);
}

function contains(browser, text) {
    return browser.eval(`document.body.textContent.includes(${quote(text)})`);
}

async function noHorizontalScroll(browser, label) {
    const sizes = await browser.eval(`({ scroll: document.documentElement.scrollWidth, client: document.documentElement.clientWidth })`);

    expect(sizes.scroll <= sizes.client + 1, `${label} scrolls sideways at ${sizes.client}px: the page is ${sizes.scroll}px wide`);
}

async function shot(browser, context, name) {
    if (!context.out)
        return;

    fs.mkdirSync(context.out, { recursive: true });

    const metrics = await browser.page.send('Page.getLayoutMetrics');
    const height = Math.min(Math.ceil(metrics.cssContentSize ? metrics.cssContentSize.height : metrics.contentSize.height), 5000);
    const width = await browser.eval('document.documentElement.clientWidth');
    const image = await browser.page.send('Page.captureScreenshot', { format: 'png', captureBeyondViewport: true, clip: { x: 0, y: 0, width, height, scale: 1 } });

    fs.writeFileSync(path.join(context.out, `${name}.png`), Buffer.from(image.data, 'base64'));
}

async function ask(browser, player, against, text) {
    await as(browser, player.id, `/player/${against.id}`);
    await browser.click('a.ban-report-button', { navigates: true });
    await browser.modalShown('#ban-report-modal');
    expect(await browser.eval(`$('#ban-report-player').val()`) === against.id, 'The window does not bring the player of the page');
    await browser.fill({ '#ban-report-reason': text });
    await browser.submit('#ban-report-modal [type=submit]');
    await ok(browser, 'Asking for a ban');
}

async function reportOf(browser, player) {
    await as(browser, fixtures.admin, '/admin/bans/requests');

    return browser.eval(`(document.querySelector('.ban-request-row[data-community-id="${player.id}"]') || { getAttribute: () => null }).getAttribute('data-request-id')`);
}

async function vote(browser, player, id, inFavor) {
    await as(browser, player.id, `/bans/requests/${id}`);
    await browser.click(`.ban-report-ballot button[value="${inFavor}"]`, { navigates: true });
    await ok(browser, `The vote of ${player.name}`);
}

function tally(browser) {
    return browser.eval(`Array.from(document.querySelectorAll('.ban-report-voting .ban-report-versus strong')).map(item => Number(item.innerText)).join('-')`);
}

async function setPause(browser, pause, allowed, message = '') {
    await as(browser, fixtures.admin, pause.admin);

    const form = `#pause-${pause.action}`;

    if (await browser.eval(`document.querySelector('${form}-allowed').checked`) !== allowed)
        await browser.eval(`document.querySelector('${form}-allowed').click()`);

    await browser.fill({ [`${form}-message`]: message });
    expect(await browser.eval(`document.querySelectorAll('#pause-form [type=submit]').length === 1 && $('#pause-form').is(':visible') && document.querySelectorAll('.tab-pane.active form').length === 1`), `The tab of the pause ${pause.action} is not a single form with one button`);
    await browser.submit('#pause-form [type=submit]');
    await ok(browser, `The pause ${pause.action}`);
    expect(await browser.eval(`document.querySelector('${form}-allowed').checked`) === allowed && await browser.eval(`$('#pause-form').is(':visible')`), `The pause ${pause.action} was not saved, or left its tab`);
}


function banRequestChecks(context) {
    let voting = null;

    return [
        {
            name: 'ban-requests-settings',
            run: async browser => {
                await as(browser, fixtures.admin, '/admin/bans/requests?tab=settings');
                await browser.fill({ '#OpenPerPlayer': '2', '#MinimumVotes': '3', '#MinimumPercent': '60', '#DaysBetween': '0' });
                await browser.submit('#OpenPerPlayer');
                await ok(browser, 'Saving the settings of the requests');
                expect(await browser.eval(`$('#MinimumVotes').is(':visible') && $('#MinimumVotes').val() === '3' && $('#EndsAtMinimumVotes').val() === 'false'`), 'The settings did not come back on their tab with the saved values');
                await shot(browser, context, 'ban-requests-settings');
            }
        },
        {
            name: 'ban-requests-ask',
            run: async browser => {
                for (const width of [desktop, phone]) {
                    await as(browser, requester.id, '/', width);
                    await browser.open('/bans');
                    expect(await browser.eval(`(() => { const button = document.querySelector('.bans-ask [data-target="#ban-report-modal"]').getBoundingClientRect(); return button.width > 200 && button.bottom < window.innerHeight && button.right <= document.documentElement.clientWidth; })()`), `The button to ask for a ban is not on the first screen of the bans page at ${width}px`);
                }

                await as(browser, null, '/bans');
                expect(await browser.eval(`document.querySelector('.bans-ask a').getAttribute('href') === '/login?returnUrl=%2Fbans%3Fask%3Dtrue'`), 'A visitor has no button to ask for a ban');
                await as(browser, requester.id, '/bans?ask=true');
                await browser.modalShown('#ban-report-modal');
                await browser.click('#ban-report-modal .modal-footer [data-dismiss="modal"]', { settle: 100 });
                await browser.modalHidden('#ban-report-modal');
                expect(await browser.eval(`location.search === ''`), 'Closing the window keeps it open on a reload');
                await as(browser, requester.id, '/bans');
                await browser.click('[data-target="#ban-report-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-modal');
                await browser.click('#ban-report-modal [data-player-picker]', { settle: 100 });
                await browser.modalShown('#pp-modal');
                await browser.until(`document.querySelector('#pp-modal .pp-player')`, 'the players of the search');

                const offered = await browser.eval(`Array.from(document.querySelectorAll('#pp-modal .pp-player')).map(item => item.getAttribute('data-community-id'))`);

                expect(offered.includes(accused.id) && !offered.includes(requester.id), `The search offers ${JSON.stringify(offered)}`);
                expect(!offered.includes(fixtures.admin), 'The search offers someone who never played');
                await browser.click(`#pp-modal .pp-player[data-community-id="${accused.id}"]`, { settle: 100 });
                await browser.modalShown('#ban-report-modal');
                expect(await browser.eval(`$('#ban-report-player').val() === ${quote(accused.id)} && $('#ban-report-name').val().length > 0`), 'Choosing a player does not fill the window');
                await browser.fill({ '#ban-report-reason': reason });
                await browser.eval(`$('#ban-report-reason').trigger('input')`);
                expect(await browser.eval(`document.querySelector('.ban-report-length').innerText`) === String(reason.length), 'The window does not count the characters');
                await shot(browser, context, 'ban-requests-ask');
                await browser.submit('#ban-report-modal [type=submit]');
                await ok(browser, 'Asking for a ban');
                expect(await browser.eval(`$('#tab-mine').is(':visible') && !!document.querySelector('#tab-mine .ban-report-row[data-community-id="${accused.id}"]')`), 'The request is not on My requests');

                const id = await browser.eval(`document.querySelector('#tab-mine .ban-report-row').getAttribute('data-report-id')`);

                await browser.open(`/bans/requests/${id}`);
                expect(await browser.eval(`document.querySelector('.ban-report-reason a').href === 'https://example.com/clip?a=1&b=2'`), 'The link of the reason is not a link');
                await shot(browser, context, 'ban-requests-mine');

                for (const other of [second.id, accused.id, null]) {
                    await as(browser, other, '/bans');
                    expect(await status(browser, `/bans/requests/${id}`) === 404, `A pending request is open to ${other || 'a visitor'}`);
                    expect(await browser.eval(`!document.querySelector('[data-report-id="${id}"]')`), `A pending request is listed to ${other || 'a visitor'}`);
                }

                await as(browser, second.id, '/bans');
                await browser.click('[data-target="#ban-report-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-modal');
                await browser.click('#ban-report-modal [data-player-picker]', { settle: 100 });
                await browser.modalShown('#pp-modal');
                await browser.until(`document.querySelector('#pp-modal .pp-player[data-community-id="${accused.id}"]')`, 'the reported player in the search');
                await browser.click(`#pp-modal .pp-player[data-community-id="${accused.id}"]`, { settle: 100 });
                await browser.modalShown('#ban-report-modal');
                await browser.until(`$('.ban-report-obstacle').is(':visible')`, 'the warning that there is an open request');
                expect(await browser.eval(`document.querySelector('#ban-report-modal [type=submit]').disabled`) && await says(browser, 'There is already an open request about this player.'), 'A second request about the same player can be written');
                await as(browser, second.id, `/player/${accused.id}`);
                expect(await browser.eval(`!!document.querySelector('button.ban-report-button[disabled]')`), 'A second request about the same player is offered');
                await as(browser, null, `/player/${accused.id}`);
                expect(await browser.eval(`!document.querySelector('.ban-report-button')`), 'A visitor sees the button to ask for a ban');
                voting = id;
            }
        },
        {
            name: 'ban-requests-limit-and-refusal',
            run: async browser => {
                await ask(browser, requester, second, 'Second request');
                await browser.open('/bans');
                expect(await browser.eval(`document.querySelector('[data-target="#ban-report-modal"]').disabled`) && await says(browser, 'You already have the maximum number of open requests.'), 'A third open request is offered');

                const id = await reportOf(browser, second);

                await browser.open(`/bans/requests/${id}`);
                await browser.click('a[href="#ban-report-refuse-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-refuse-modal');
                await browser.fill({ '#ban-report-refusal': 'No proof of it' });
                await browser.submit('#ban-report-refuse-modal [type=submit]');
                await ok(browser, 'Refusing a request');
                await as(browser, requester.id, `/bans/requests/${id}`);
                expect(await says(browser, 'No proof of it'), 'The requester does not read why the request was refused');
                await browser.open('/notifications');
                expect(await says(browser, 'No proof of it'), 'The requester is not told about the refusal');
                await as(browser, null, '/bans?tab=closed');
                expect(await status(browser, `/bans/requests/${id}`) === 404, 'A refused request became public');
            }
        },
        {
            name: 'ban-requests-vote',
            timeout: 180000,
            run: async browser => {
                await as(browser, fixtures.admin, '/admin/bans/requests');
                expect(await browser.eval(`$('#tab-requests').is(':visible') && !!document.querySelector('.ban-request-row[data-request-id="${voting}"]')`), 'The request is not on the administration');
                await shot(browser, context, 'ban-requests-admin');
                await browser.open(`/bans/requests/${voting}`);
                await browser.click('a[href="#ban-report-open-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-open-modal');
                expect(await browser.eval(`document.querySelector('#ban-report-open-Servers').checked`), 'The vote does not propose the game servers');
                await browser.eval(`document.querySelector('#ban-report-open-Servers').click()`);
                expect(await browser.eval(`!document.querySelector('#ban-report-open-modal form').checkValidity()`), 'A vote can be opened without what to block');
                await browser.eval(`document.querySelector('#ban-report-open-Servers').click(); document.querySelector('#ban-report-open-SiteChat').click()`);
                await browser.fill({ '#ban-report-open-duration': '10080', '#ban-report-hours': '48', '#ban-report-open-reason': 'Griefing' });
                await shot(browser, context, 'ban-requests-open-vote');
                await browser.submit('#ban-report-open-modal [type=submit]');
                await ok(browser, 'Opening a vote');

                await as(browser, accused.id, `/bans/requests/${voting}`);
                expect(await says(browser, 'You cannot vote on a request about yourself.') && await browser.eval(`!document.querySelector('.ban-report-ballot')`), 'The accused player can vote');
                await as(browser, null, `/bans/requests/${voting}`);
                expect(await says(browser, 'Sign in with Steam to vote.') && await says(browser, '1 week'), 'A visitor does not read the vote and the proposed ban');
                await browser.open('/bans');
                expect(await browser.eval(`!!document.querySelector('#tab-open .ban-report-row[data-report-id="${voting}"]')`), 'The vote is not on the list of everyone');
                await as(browser, voters[3].id, '/notifications');
                expect(await says(browser, 'The community is voting on the ban of'), 'The players are not asked to vote');

                await vote(browser, voters[0], voting, true);
                await vote(browser, voters[1], voting, true);
                await vote(browser, voters[2], voting, false);
                expect(await tally(browser) === '2-1', `Two votes in favor and one against show ${await tally(browser)}`);
                await vote(browser, voters[2], voting, true);
                expect(await tally(browser) === '3-0' && await says(browser, 'You voted in favor.'), 'Changing the vote does not replace it');
                await vote(browser, voters[3], voting, false);
                await shot(browser, context, 'ban-requests-voting');

                for (const width of [desktop, phone]) {
                    await as(browser, voters[3].id, `/bans/requests/${voting}`, width);

                    const sides = await browser.eval(`(() => { const ids = side => Array.from(document.querySelectorAll('.ban-report-voters-' + side + ' .ban-report-voter')).map(item => item.getAttribute('data-voter-id')).sort().join(); const box = selector => document.querySelector(selector).getBoundingClientRect(); const yes = box('.ban-report-voters-yes'), no = box('.ban-report-voters-no'); const names = Array.from(document.querySelectorAll('.ban-report-voter-name')); return { tabs: !!document.querySelector('.ban-report-voting').closest('.tab-pane'), yes: ids('yes'), no: ids('no'), facing: yes.right <= no.left && Math.abs(yes.top - no.top) < 2, named: names.length === 4 && names.every(item => item.getBoundingClientRect().height > 0), mine: document.querySelectorAll('.ban-report-voters-no .ban-report-voter-me').length, ballot: Array.from(document.querySelectorAll('.ban-report-ballot button')).every(item => item.scrollWidth <= item.clientWidth + 1) }; })()`);

                    expect(!sides.tabs && sides.yes === voters.slice(0, 3).map(item => item.id).sort().join() && sides.no === voters[3].id && sides.facing && sides.named && sides.mine === 1 && sides.ballot, `The voters at ${width}px show ${JSON.stringify(sides)}`);
                    await noHorizontalScroll(browser, `The request at ${width}px`);
                    await shot(browser, context, `ban-requests-versus-${width}`);
                }

                await as(browser, voters[0].id, '/bans?tab=open', phone);
                expect(await browser.eval(`(() => { const row = document.querySelector('#tab-open .ban-report-row[data-report-id="${voting}"]'); const mine = Array.from(row.querySelectorAll('.ban-report-mine')).filter(item => item.getBoundingClientRect().width > 0); return mine.length === 1 && mine[0].classList.contains('text-danger') && !row.querySelector('.btn-eye').classList.contains('btn-success'); })()`), 'The list does not show the own vote');
                await noHorizontalScroll(browser, 'The list with the own vote');

                for (const width of [desktop, phone]) {
                    await as(browser, null, '/bans?tab=open', width);

                    const row = await browser.eval(`(() => { const row = document.querySelector('#tab-open .ban-report-row[data-report-id="${voting}"]'); const cells = Array.from(row.querySelectorAll('.ban-report-outcome, .ban-report-time, .ban-report-votes, .ban-report-bar, .ban-report-clamp')).filter(item => item.getBoundingClientRect().width > 0); const time = Array.from(row.querySelectorAll('.ban-report-time')).filter(item => item.getBoundingClientRect().width > 0); return { time: time.length === 1 && /[0-9]+[dhm]/.test(time[0].innerText), reason: Math.round(row.cells[2].getBoundingClientRect().width), table: Math.round(row.getBoundingClientRect().width), approved: row.querySelector('.ban-report-outcome').getAttribute('data-approved'), score: row.querySelector('.ban-report-score').innerText.replace(/\\s+/g, ' ').trim(), outside: cells.filter(item => item.getBoundingClientRect().right > row.getBoundingClientRect().right || item.scrollWidth > item.clientWidth + 1 && item.clientWidth > 0 && !item.classList.contains('ban-report-clamp')).length }; })()`);

                    expect(row.approved === 'true' && row.score === '3 1' && row.outside === 0 && row.time && row.reason <= row.table * .35, `The list at ${width}px shows ${JSON.stringify(row)}`);
                    await noHorizontalScroll(browser, `The votes at ${width}px`);
                }

                await setPause(browser, pauses.find(pause => pause.action === 'BanVotes'), false, 'Back tomorrow');
                await as(browser, voters[0].id, `/bans/requests/${voting}`);
                expect(await browser.eval(`!document.querySelector('.ban-report-ballot')`) && await says(browser, 'Back tomorrow') && await says(browser, 'Paused'), 'The paused votes still take votes, or do not say why');
                await setPause(browser, pauses.find(pause => pause.action === 'BanVotes'), true);

                await as(browser, fixtures.admin, `/bans/requests/${voting}`);
                await openDetails(browser, `.ban-report-voters-no [data-voter-id="${voters[3].id}"]`);
                await browser.submit('#details-modal form button');
                await ok(browser, 'Annulling a vote');
                expect(await tally(browser) === '3-0', `Annulling the vote against leaves ${await tally(browser)}`);
                await openDetails(browser, `.ban-report-voters-annulled [data-voter-id="${voters[3].id}"]`);
                await browser.submit('#details-modal form button');
                expect(await tally(browser) === '3-1', 'The annulled vote was not counted again');
                await shot(browser, context, 'ban-requests-votes-admin');
                await browser.open(`/bans/requests/${voting}`);
                await browser.click('a[href="#ban-report-close-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-close-modal');
                await browser.submit('#ban-report-close-modal [type=submit]');
                await ok(browser, 'Ending the vote');
                expect(await says(browser, 'Waiting for a decision'), 'The approved vote does not wait for the administration');
                await browser.click('a[href="#ban-report-reopen-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-reopen-modal');
                await browser.submit('#ban-report-reopen-modal [type=submit]');
                await ok(browser, 'Opening the vote again');
                expect(await browser.eval(`!!document.querySelector('a[href="#ban-report-close-modal"]')`) && await tally(browser) === '3-1', 'The vote was not opened again with its votes');
                await browser.click('a[href="#ban-report-close-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-close-modal');
                await browser.submit('#ban-report-close-modal [type=submit]');
                await ok(browser, 'Ending the vote again');
                expect(await browser.eval(`!document.querySelector('.player-ban')`), 'The vote banned the player by itself');

                await browser.click('a[href="#ban-report-ban-modal"]', { settle: 100 });
                await browser.modalShown('#ban-report-ban-modal');
                expect(await browser.eval(`document.querySelector('#ban-report-ban-Servers').checked && document.querySelector('#ban-report-ban-SiteChat').checked && $('#ban-report-ban-duration').val() === '10080' && $('#ban-report-ban-reason').val() === 'Griefing'`), 'Applying the ban does not bring what was voted');
                await browser.fill({ '#ban-report-note': 'Thank you all' });
                await browser.submit('#ban-report-ban-modal [type=submit]');
                await ok(browser, 'Applying the ban');
                await as(browser, null, `/player/${accused.id}`);
                expect(await browser.eval(`!!document.querySelector('.player-ban')`), 'The banned player has no warning on the page');
                await browser.open('/bans');
                expect(await browser.eval(`!!document.querySelector('#ban-details-' + Array.from(document.querySelectorAll('template[id^="ban-details-"]')).map(item => item.id.replace('ban-details-', ''))[0])`), 'The bans page has no details');
                await browser.open('/bans?tab=closed');
                expect(await browser.eval(`!!document.querySelector('#tab-closed .ban-report-row[data-report-id="${voting}"]')`), 'The closed request is not public');
                await browser.open(`/bans/requests/${voting}`);
                expect(await says(browser, 'Thank you all') && await says(browser, 'Ban applied'), 'The page of the request does not show the decision');
                await shot(browser, context, 'ban-requests-closed');
            }
        },
        {
            name: 'ban-requests-block',
            run: async browser => {
                await ask(browser, requester, fixtures.players[6], 'One more');

                const id = await reportOf(browser, fixtures.players[6]);

                await browser.open(`/bans/requests/${id}`);
                await browser.click('a.ban-report-block', { navigates: true });
                await browser.modalShown('#ban-add-modal');
                expect(await browser.eval(`$('#ban-player').val() === ${quote(requester.id)} && document.querySelector('#ban-add-BanRequests').checked && !document.querySelector('#ban-add-Servers').checked && $('#ban-add-requests').is(':visible') && $('#ban-add-votes').is(':hidden')`), 'Blocking a requester does not bring the player and the choice');
                await browser.eval(`document.querySelector('#ban-add-requests').click()`);
                await browser.fill({ '#ban-add-reason': 'Too many requests', '#ban-add-duration': '10080' });
                await shot(browser, context, 'ban-requests-block');
                await browser.submit('#ban-add-modal [type=submit]');
                await ok(browser, 'Blocking a requester');
                expect(await says(browser, 'Pending requests refused: 1.'), 'The pending request was not refused');
                await as(browser, requester.id, '/bans');
                expect(await browser.eval(`!document.querySelector('#ban-report-modal')`) && await says(browser, 'The administration blocked you from asking for bans.'), 'A blocked player can ask for a ban');
                await browser.open('/bans');
                expect(await says(browser, 'You have active bans') && await says(browser, 'Too many requests'), 'The blocked player does not see the own ban');
                await as(browser, null, '/bans');
                expect(!await says(browser, 'Too many requests'), 'A ban that is not from the servers is on the public list');
            }
        },
        {
            name: 'ban-scopes',
            run: async browser => {
                const scopes = ['SiteChat', 'CommunityVotes', 'NameRequests', 'SkinPurchases'];

                await as(browser, fixtures.admin, '/admin/bans');
                await browser.click('button[data-ban-add=""]', { settle: 100 });
                await browser.modalShown('#ban-add-modal');
                await browser.eval(`document.querySelector('#ban-add-Servers').click(); ${scopes.map(scope => `document.querySelector('#ban-add-${scope}').click()`).join(';')}`);
                expect(await browser.eval(`$('#ban-add-votes').is(':visible')`), 'Blocking the votes does not offer to delete them');
                await browser.fill({ '#ban-player': scoped.id, '#ban-add-reason': 'E2E scopes' });
                await browser.submit('#ban-add-modal [type=submit]');
                await ok(browser, 'Banning from four things');
                expect(await browser.eval(`document.querySelector('.ban-row[data-community-id="${scoped.id}"] template').content.querySelectorAll('.ban-scope').length`) === 4 && await browser.eval(`document.querySelector('.ban-row[data-community-id="${scoped.id}"] .ban-what .ban-scope-more').innerText`) === '+1', 'The list does not show what the ban blocks');
                await shot(browser, context, 'ban-scopes-list');
                await as(browser, fixtures.admin, '/admin/bans', phone);

                const small = await browser.eval(`(() => { const row = document.querySelector('.ban-row[data-community-id="${scoped.id}"]'); return { name: row.querySelector('.ban-player').getBoundingClientRect().width, tags: Array.from(row.querySelectorAll('td .label')).filter(label => label.getBoundingClientRect().width > 0).length, height: row.getBoundingClientRect().height }; })()`);

                expect(small.name > 150 && small.tags === 2 && small.height < 90, `A ban from many things on a phone shows ${JSON.stringify(small)}`);
                await noHorizontalScroll(browser, 'The bans with many tags');

                for (const [address, selector, text] of [['/name-requests', '[data-banned-from="NameRequests"]', 'You cannot ask for a new name.'], ['/skins', '[data-banned-from="SkinPurchases"]', 'You can no longer buy skins.']]) {
                    await as(browser, scoped.id, address);
                    expect(await browser.eval(`!!document.querySelector('${selector}')`) && await says(browser, text) && await says(browser, 'E2E scopes'), `${address} does not tell the banned player`);
                }

                await browser.open('/community/vote');
                expect(await says(browser, 'You can no longer vote in the community ranking.') && await says(browser, 'E2E scopes'), 'The voting page does not tell the banned player');
                await browser.open('/servers');
                expect(await contains(browser, 'You have been banned from the chat.') && await browser.eval(`!document.querySelector('#chatForm')`), 'The chat takes messages of a banned player');

                await as(browser, fixtures.admin, '/admin/bans');
                await browser.eval(`$('.ban-filter').val('SkinPurchases').trigger('change')`);
                await browser.until(`location.search.includes('blocks=SkinPurchases') && document.querySelector('.ban-filter') && document.readyState === 'complete'`, 'the filtered list');
                expect(await browser.eval(`Array.from(document.querySelectorAll('#tab-active .ban-row')).every(row => row.querySelector('template').content.textContent.includes('Skin purchases')) && !!document.querySelector('.ban-row[data-community-id="${scoped.id}"]')`), 'The filter does not show only the chosen bans');
                await openDetails(browser, `.ban-row[data-community-id="${scoped.id}"]`);
                await browser.click('#details-modal [data-ban-edit]', { settle: 100 });
                await browser.modalShown('#ban-edit-modal');
                expect(await browser.eval(`${quote(scopes)}.every(scope => document.querySelector('#ban-edit-' + scope).checked) && !document.querySelector('#ban-edit-Servers').checked`), 'The edit window does not bring what the ban blocks');
                await browser.eval(`document.querySelector('#ban-edit-SkinPurchases').click()`);
                await browser.submit('#ban-edit-modal [type=submit]');
                await ok(browser, 'Editing what a ban blocks');
                await as(browser, scoped.id, '/skins');
                expect(await browser.eval(`!document.querySelector('[data-banned-from]')`), 'Skins are still blocked after the edit');

                await as(browser, fixtures.admin, '/admin/bans');
                await openDetails(browser, `.ban-row[data-community-id="${scoped.id}"]`);
                await browser.click('#details-modal [data-ban-lift]', { settle: 100 });
                await browser.modalShown('#ban-lift-modal');
                await browser.submit('#ban-lift-modal [type=submit]');
                await as(browser, scoped.id, '/name-requests');
                expect(await browser.eval(`!document.querySelector('[data-banned-from]') && !document.querySelector('[data-target="#name-request-modal"]').disabled`), 'The lifted ban still blocks');
            }
        },
        {
            name: 'pauses',
            timeout: 240000,
            run: async browser => {
                for (const pause of pauses) {
                    await setPause(browser, pause, false, `E2E pause ${pause.action}`);

                    await shot(browser, context, `pause-${pause.action}`);

                    await as(browser, pause.user || fixtures.players[7].id, pause.page);
                    expect(await browser.eval(`!!document.querySelector('[data-paused="${pause.action}"]')`) && await says(browser, pause.text) && await says(browser, `E2E pause ${pause.action}`), `${pause.page} does not say that ${pause.action} is paused`);

                    if (pause.action === 'CommunityVotes') {
                        await browser.open('/community/vote');
                        expect(await browser.eval(`!document.querySelector('.ballot')`), 'The paused voting still takes votes');
                        await browser.open('/community');
                        expect(await browser.eval(`!document.querySelector('.vote-invite') && document.querySelectorAll('#table-community tbody tr, table tbody tr').length > 0`), 'The paused voting hides the ranking or keeps the invitation');
                        await shot(browser, context, 'pause-community');
                    }

                    if (pause.action === 'Everything') {
                        for (const address of ['/community/vote', '/name-requests', '/skins']) {
                            await browser.open(address);
                            expect(await browser.eval(`document.querySelectorAll('[data-paused]').length === 1`), `${address} shows ${await browser.eval(`document.querySelectorAll('[data-paused]').length`)} warnings in the read-only mode`);
                        }

                        await browser.open('/name-requests');
                        expect(await browser.eval(`document.querySelector('[data-target="#name-request-modal"]').disabled`), 'A name can be asked for in the read-only mode');
                    }

                    await setPause(browser, pause, true);
                    await as(browser, pause.user || fixtures.players[7].id, pause.page);
                    expect(await browser.eval(`!document.querySelector('[data-paused]')`), `${pause.page} is still paused`);
                }

                await as(browser, fixtures.admin, '/admin/site-chat?tab=pause');
                await browser.eval(`document.querySelector('#pause-SiteChat-allowed').click()`);
                await browser.submit('#pause-form [type=submit]');
                await ok(browser, 'Pausing the chat');
                expect(await browser.eval(`$('#tab-pause').is(':visible')`), 'Pausing the chat does not return to its tab');
                await as(browser, fixtures.players[7].id);
                await browser.open('/servers');
                expect(await browser.eval(`!document.querySelector('#chatForm')`) && await contains(browser, 'The chat is paused right now.'), 'The paused chat takes messages');
                await as(browser, fixtures.admin, '/servers');
                expect(await browser.eval(`!!document.querySelector('#chatForm')`), 'The administrators cannot write in the paused chat');
                await browser.open('/admin/site-chat?tab=pause');
                await browser.eval(`document.querySelector('#pause-SiteChat-allowed').click()`);
                await browser.submit('#pause-form [type=submit]');
            }
        },
        {
            name: 'ban-requests-looks',
            timeout: 180000,
            run: async browser => {
                try {
                    for (const language of languages) {
                        await as(browser, voters[0].id, `/language?culture=${language.culture}&returnUrl=/bans`);
                        expect(await browser.eval(`document.querySelector('h4').innerText`) === language.title, `The requests are not translated to ${language.culture}`);

                        for (const width of [desktop, phone])
                            for (const address of ['/bans', '/bans?tab=open', '/bans?tab=closed', '/bans?tab=mine', `/bans/requests/${voting}`]) {
                                await as(browser, voters[0].id, address, width);
                                await ok(browser, address);
                                await noHorizontalScroll(browser, `${address} in ${language.culture}`);
                            }
                    }
                } finally {
                    await browser.open('/language?culture=en-US&returnUrl=/');
                }

                for (const address of ['/admin/bans', '/admin/bans?tab=ended', '/admin/bans?tab=alerts', '/admin/bans/requests', '/admin/bans/requests?tab=settings', '/admin/site-chat', '/admin/site-chat?tab=limits', '/admin/community', '/admin/modules', ...pauses.map(pause => pause.admin), `/bans/requests/${voting}`]) {
                    await as(browser, fixtures.admin, address, phone);
                    await ok(browser, address);
                    await noHorizontalScroll(browser, address);
                }

                await shot(browser, context, 'ban-requests-phone');

                try {
                    await browser.theme('light');
                    await as(browser, voters[0].id, `/bans/requests/${voting}`);
                    await shot(browser, context, 'ban-requests-light');
                } finally {
                    await browser.theme('default');
                }
            }
        }
    ];
}

module.exports = { banRequestChecks };
