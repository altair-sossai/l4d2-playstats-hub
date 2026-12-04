const fixtures = require('./fixtures');
const { closeDetails, openDetails } = require('./phone');
const { as, desktop, expect, noHorizontalScroll, ok, phone, quote, successText } = require('./admin');

async function rowText(browser, pane) {
    return browser.eval(`Array.from(document.querySelectorAll('#tab-${pane} tbody tr')).map(row => row.innerText).join(' | ')`);
}

function punishmentChecks() {
    return [
        {
            name: 'punishments',
            run: async browser => {
                const player = fixtures.players[1].id;
                const playerPage = `/player/${player}`;
                const punish = `a[href="/admin/punishments?add=${player}"]`;

                await as(browser, fixtures.admin, desktop, '/admin/punishments');
                await ok(browser, 'The punishments page');
                expect(await browser.eval(`!!document.querySelector('.admin-menu a[href="/admin/punishments"]')`), 'The administration menu has no Punishments item');
                expect(await browser.eval(`document.querySelectorAll('.field-help').length`) > 0, 'The punishments page has no help icons');

                await browser.open(playerPage);
                expect(await browser.eval(`!document.querySelector('a[href="#punishments"][data-toggle="tab"], .nav-tabs a[href="#punishments"]')`), 'A player with no punishment shows the Punishments tab');
                await browser.click(punish, { navigates: true, settle: 200 });
                await browser.modalShown('#punishment-save-modal');
                expect(await browser.eval(`$('#punishment-player').val() === ${quote(player)} && Number($('#punishment-points').val()) > 0 && !!$('#punishment-applies').val()`), 'The Punish link does not open the form with the player, the default points and the date');
                await browser.fill({ '#punishment-points': '25', '#punishment-reason': 'E2E left early' });
                await browser.submit('#punishment-save-modal [type=submit]');
                await ok(browser, 'Punishing a player');

                expect((await successText(browser)).includes('The punishment was saved'), 'Punishing shows no confirmation');
                expect((await rowText(browser, 'active')).includes('E2E left early'), 'The new punishment is not in force');

                await openDetails(browser, '#tab-active tbody tr');
                await browser.click('#details-modal [data-punishment-edit]', { settle: 100 });
                await browser.modalShown('#punishment-save-modal');
                expect(await browser.eval(`$('#punishment-reason').val() === 'E2E left early' && $('#punishment-points').val() === '25' && $('#punishment-player-group').is(':hidden')`), 'The edit window does not bring the punishment');
                await browser.fill({ '#punishment-points': '30' });
                await browser.submit('#punishment-save-modal [type=submit]');
                await ok(browser, 'Editing a punishment');
                expect((await rowText(browser, 'active')).includes('-30'), 'The edited punishment does not show the new points');

                await openDetails(browser, '#tab-active tbody tr');
                await browser.click('#details-modal [data-punishment-remove="revoke"]', { settle: 100 });
                await browser.modalShown('#punishment-remove-modal');
                await browser.fill({ '#punishment-remove-reason': 'E2E apologized' });
                await browser.submit('#punishment-remove-modal [type=submit]');
                await ok(browser, 'Revoking a punishment');
                expect(!(await rowText(browser, 'active')).includes('E2E left early'), 'The revoked punishment is still in force');

                await browser.page.viewport(phone, 844);
                await browser.open('/admin/punishments?tab=removed');
                expect((await openDetails(browser, '#tab-removed tbody tr')).includes('E2E apologized'), 'The Removed tab does not show why the punishment was revoked');
                await closeDetails(browser);
                await noHorizontalScroll(browser, 'The punishments page of the administration on a phone');

                await as(browser, null, phone, playerPage);
                expect(await browser.eval(`!!document.querySelector('a[href="#punishments"]') && !document.querySelector(${quote(punish)})`), 'A visitor does not see the Punishments tab, or sees the Punish link');
                await browser.click('.nav-tabs a[href="#punishments"]', { settle: 300 });
                expect(await browser.eval(`$('#punishments').is(':visible') && document.querySelector('#punishments').innerText.includes('-0 XP')`), 'The Punishments tab does not show the total of the punishments in force');
                expect((await openDetails(browser, '#punishments tbody tr')).includes('E2E apologized'), 'The details of a revoked punishment do not show why');
                await closeDetails(browser);
                await noHorizontalScroll(browser, 'The Punishments tab of the player page on a phone');
            }
        }
    ];
}

module.exports = { punishmentChecks };
