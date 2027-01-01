const desktop = 1280;
const phone = 390;
const quote = value => JSON.stringify(value);

function expect(condition, message) {
    if (!condition)
        throw new Error(message);
}

async function as(browser, user, width = desktop, address = null) {
    await browser.signIn(user);
    await browser.page.viewport(width, width < 700 ? 844 : 800);

    if (address)
        await browser.open(address);
}

async function ok(browser, label) {
    const state = await browser.eval(`(() => { const entry = performance.getEntriesByType('navigation')[0]; const alert = document.querySelector('.main-container > .alert-danger:not(.player-ban):not(.bans-mine)'); return { status: entry ? entry.responseStatus : 200, error: alert ? alert.innerText.trim() : null }; })()`);

    expect(!state.status || state.status < 400, `${label} answered ${state.status}`);
    expect(!state.error, `${label} showed the error: ${state.error}`);
}

async function noHorizontalScroll(browser, label) {
    const sizes = await browser.eval(`({ scroll: document.documentElement.scrollWidth, client: document.documentElement.clientWidth })`);

    expect(sizes.scroll <= sizes.client + 1, `${label} scrolls sideways at ${sizes.client}px: the page is ${sizes.scroll}px wide`);
}

async function successText(browser) {
    return browser.eval(`Array.from(document.querySelectorAll('.alert-success')).map(alert => alert.innerText.trim()).join(' | ')`);
}

module.exports = { as, desktop, expect, noHorizontalScroll, ok, phone, quote, successText };
