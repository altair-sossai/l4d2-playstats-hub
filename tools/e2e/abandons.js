const fixtures = require('./fixtures');
const { call } = require('./clips');
const { openDetails } = require('./phone');
const { as, desktop, expect, noHorizontalScroll, ok, phone, successText } = require('./admin');

const player = fixtures.players[6];
const rules = 'E2E rule of the servers';
const textOf = browser => browser.eval('document.body.innerText');

function report(context) {
    return call(context, 'POST', '/api/abandons', context.token, { communityId: player.id, name: player.name, map: 'c2m1_highway', kind: 'Quit', secondsAgo: 300 });
}

function abandonChecks(context) {
    return [
        {
            name: 'abandons',
            run: async browser => {
                await as(browser, fixtures.admin, desktop, '/admin/rules');
                await ok(browser, 'The rules of the administration');
                await browser.fill({ '#Rules': `## ${rules}` });
                await browser.submit('#Rules');
                await ok(browser, 'Saving the rules');

                await browser.open('/rules');
                expect((await textOf(browser)).includes(rules), 'The Rules page does not show the text of the administration');
                expect(await browser.eval(`!!document.querySelector('#abandons .alert-info')`), 'The Rules page does not say that the abandons are only recorded');

                await browser.open('/admin/abandons?tab=settings');
                await browser.fill({ '#Mode': 'Apply', '#FirstPoints': '120' });
                await browser.submit('#FirstPoints');
                await ok(browser, 'Saving the settings of the abandons');

                const answer = await report(context);
                const again = await report(context);

                expect(answer.outcome === 'Applied' && answer.points === 120 && answer.banInHours === 24, `The abandon answered ${JSON.stringify(answer)}`);
                expect(again.outcome === 'Repeated', `The abandon sent again answered ${JSON.stringify(again)}`);

                for (const width of [desktop, phone]) {
                    await as(browser, null, width, '/rules');
                    expect(await browser.eval(`!document.querySelector('#abandons .alert-info') && document.querySelector('.rules-steps').innerText.includes('-120 XP')`), `The Rules page does not show the values in force at ${width}px`);
                    await noHorizontalScroll(browser, `The Rules page at ${width}px`);

                    await browser.open('/bans');
                    expect((await textOf(browser)).includes(player.name), `The ban of the abandon is not public at ${width}px`);

                    await browser.open(`/player/${player.id}`);
                    expect(await browser.eval(`!!document.querySelector('.nav-tabs a[href="#punishments"]')`), `The page of the player does not show the punishment at ${width}px`);

                    await as(browser, fixtures.admin, width, '/admin/abandons');
                    expect(await browser.eval(`document.querySelectorAll('tr[data-abandon-id]').length`) === 1, `The list does not have only one abandon at ${width}px`);

                    for (const address of ['/admin/abandons', '/admin/abandons?tab=settings', '/admin/rules']) {
                        await browser.open(address);
                        await noHorizontalScroll(browser, `${address} at ${width}px`);
                    }
                }

                await as(browser, fixtures.admin, desktop, '/admin/abandons');
                expect((await openDetails(browser, 'tr[data-abandon-id]')).includes('-120 XP'), 'The details of the abandon do not show the punishment');
                await browser.fill({ '#details-modal input[name="reason"]': 'E2E power failure' });
                await browser.submit('#details-modal input[name="reason"]');
                await ok(browser, 'Undoing the abandon');
                expect(!!(await successText(browser)), 'Undoing the abandon shows no confirmation');

                await as(browser, null, desktop, '/bans');
                expect(!(await textOf(browser)).includes(player.name), 'The ban is still in force after undoing the abandon');

                const next = await report(context);

                expect(next.outcome === 'Repeated', `The abandon that was undone answered ${JSON.stringify(next)}`);
            }
        }
    ];
}

module.exports = { abandonChecks };
