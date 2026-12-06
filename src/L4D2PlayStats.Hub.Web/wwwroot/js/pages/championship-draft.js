var championshipDraftConfig = JSON.parse(document.getElementById("championship-draft-config").textContent);

(function () {
    var values = championshipDraftConfig.values;
    var target = document.getElementById('draft-board');
    var dd = new diffDOM.DiffDOM();
    var state = { timer: null, busy: false, pending: false, push: false };
    var title = document.title;
    var flashTimer = null;
    var flashKey = 'championship-draft-turn';

    if (!target)
        return;

    function board() {
        return target.querySelector('.draft-board');
    }

    function mine() {
        var element = board();

        return !!element && element.getAttribute('data-draft-mine') === 'true';
    }

    function stopFlash() {
        if (!flashTimer)
            return;

        clearInterval(flashTimer);
        flashTimer = null;
        document.title = title;
    }

    function flash() {
        if (flashTimer || document.hasFocus())
            return;

        flashTimer = setInterval(function () {
            document.title = document.title === title ? championshipDraftConfig.texts["Your turn!"] : title;
        }, 1000);
    }

    function remember() {
        try {
            sessionStorage.setItem(flashKey, '1');
        } catch (e) {
        }
    }

    function remembered() {
        try {
            var value = sessionStorage.getItem(flashKey);

            sessionStorage.removeItem(flashKey);

            return value === '1';
        } catch (e) {
            return false;
        }
    }

    function sync(html) {
        var source = document.createElement('div');
        source.id = target.id;
        source.innerHTML = html;

        dd.apply(target, dd.diff(target, source));
    }

    function schedule(delay) {
        clearTimeout(state.timer);
        state.timer = setTimeout(refresh, delay);
    }

    function refresh() {
        clearTimeout(state.timer);
        state.timer = null;

        if (state.busy) {
            state.pending = true;
            return;
        }

        if (document.querySelector('.modal.in')) {
            schedule(1000);
            return;
        }

        state.busy = true;
        state.pending = false;

        var wasMine = mine();

        $.ajax({
            url: values.boardUrl + window.location.search,
            type: 'GET',
            cache: false,
            timeout: values.requestTimeout,
            success: function (html) {
                sync(html);

                if (wasMine === mine())
                    return;

                if (mine())
                    remember();

                window.location.reload();
            },
            complete: function () {
                state.busy = false;
                schedule(state.pending ? 0 : state.push ? values.safetyRefreshInterval : values.pollInterval);
            }
        });
    }

    function setPush(connected) {
        state.push = connected;
        refresh();
    }

    function startPush() {
        if (typeof signalR === 'undefined' || !window.Promise)
            return;

        var connection;
        var retryTimer = null;

        try {
            connection = new signalR.HubConnectionBuilder()
                .withUrl(values.liveHubUrl)
                .withAutomaticReconnect()
                .configureLogging(signalR.LogLevel.None)
                .build();
        } catch (err) {
            return;
        }

        function watch() {
            return connection.invoke(values.watchMethod, values.slug)
                .then(function (watching) {
                    setPush(watching === true);
                })
                .catch(function () {
                    setPush(false);
                });
        }

        function retry() {
            if (retryTimer)
                return;

            retryTimer = setTimeout(function () {
                retryTimer = null;
                connect();
            }, values.retryInterval);
        }

        function connect() {
            if (connection.state !== signalR.HubConnectionState.Disconnected)
                return;

            connection.start().then(watch, retry);
        }

        connection.on(values.changedMethod, refresh);

        connection.onreconnecting(function () {
            state.push = false;
        });

        connection.onreconnected(watch);

        connection.onclose(function () {
            state.push = false;
            retry();
        });

        connect();
    }

    window.addEventListener('focus', stopFlash);
    document.addEventListener('visibilitychange', function () {
        if (!document.hidden && document.hasFocus())
            stopFlash();
    });

    if (remembered() && mine())
        flash();

    schedule(values.pollInterval);
    startPush();
})();
