var draftBannerConfig = JSON.parse(document.getElementById("draft-banner-config").textContent);

(function () {
    var prefix = 'draft-banner-hidden-until-';

    function hiddenUntil(id) {
        try {
            return parseInt(localStorage.getItem(prefix + id) || '0', 10);
        } catch (e) {
            return 0;
        }
    }

    function hiddenFor(banner) {
        return banner.classList.contains('next-game-banner') ? draftBannerConfig.values.nextGameHiddenMilliseconds : draftBannerConfig.values.hiddenMilliseconds;
    }

    Array.prototype.forEach.call(document.querySelectorAll('[data-draft-banner]'), function (banner) {
        var id = banner.getAttribute('data-draft-banner');

        if (Date.now() >= hiddenUntil(id))
            banner.classList.remove('hidden');

        banner.querySelector('.draft-banner-close').addEventListener('click', function () {
            banner.classList.add('hidden');

            try {
                localStorage.setItem(prefix + id, String(Date.now() + hiddenFor(banner)));
            } catch (e) {
            }
        });
    });
})();
