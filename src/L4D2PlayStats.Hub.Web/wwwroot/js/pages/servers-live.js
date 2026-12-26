var serversLiveConfig = JSON.parse(document.getElementById("servers-live-config").textContent);

var serverUrl = serversLiveConfig.values.serversUrl + '/' + serversLiveConfig.values.publicId;
var serverPublicId = serversLiveConfig.values.publicId;
var refreshInterval = serversLiveConfig.values.refreshInterval;
var safetyRefreshInterval = serversLiveConfig.values.livePageSafetyRefreshInMilliseconds;
var liveHubUrl = serversLiveConfig.values.liveHubUrl;
var liveHubRetry = serversLiveConfig.values.liveHubRetryInMilliseconds;
var requestTimeout = serversLiveConfig.values.livePageRequestTimeoutInMilliseconds;
var maxFeedItems = serversLiveConfig.values.livePageMaxFeedItems;
var broadcastHiddenKey = serversLiveConfig.values.broadcastVideoHiddenStorageKey;
var broadcastPlayerRetries = serversLiveConfig.values.broadcastPlayerRetries;
var broadcastPlayerRetry = serversLiveConfig.values.broadcastPlayerRetryInMilliseconds;
var broadcastVideo = null;
var broadcastPlayer = null;
var broadcastHidden = null;
var broadcastRetries = 0;
var broadcastRetryTimer = null;
var youTubePlayerApiRequested = false;
var feedAfter = 0;
var pushConnected = false;
var dd = new diffDOM.DiffDOM();

function sync(current, html) {
    var source = document.createElement('div');
    source.id = current.id;
    source.innerHTML = html;

    var diffs = dd.diff(current, source);
    dd.apply(current, diffs);
}

function createRefresher(load, interval) {
    var refresher = { timer: null, busy: false, pending: false };

    refresher.run = function () {
        clearTimeout(refresher.timer);
        refresher.timer = null;

        if (refresher.busy) {
            refresher.pending = true;
            return;
        }

        refresher.busy = true;
        refresher.pending = false;

        load(function () {
            refresher.busy = false;
            refresher.timer = setTimeout(refresher.run, refresher.pending ? 0 : pushConnected ? safetyRefreshInterval : interval);
        });
    };

    return refresher;
}

function isBroadcastHidden() {
    if (broadcastHidden !== null)
        return broadcastHidden;

    broadcastHidden = false;

    try {
        broadcastHidden = localStorage.getItem(broadcastHiddenKey) === '1';
    } catch (err) {
        console.warn('Unable to access localStorage:', err);
    }

    return broadcastHidden;
}

function showBroadcastLink() {
    if (broadcastPlayer) {
        broadcastPlayer.destroy();
        broadcastPlayer = null;
    }

    $('#live-broadcast-player').addClass('hidden');
    $('#live-broadcast-link').removeClass('hidden');

    // YouTube refuses a broadcast until it is allowed on other sites, which comes moments after it goes on the air: the player is tried again a few times.
    if (broadcastRetries >= broadcastPlayerRetries)
        return;

    broadcastRetries++;
    broadcastRetryTimer = setTimeout(renderBroadcast, broadcastPlayerRetry);
}

function startBroadcastPlayer() {
    if (!broadcastVideo || broadcastPlayer || isBroadcastHidden())
        return;

    // A channel that YouTube does not let play on other sites answers with an error: the visitor gets the picture of the broadcast and the way to YouTube.
    broadcastPlayer = new YT.Player('live-broadcast-player', {
        videoId: broadcastVideo,
        width: '100%',
        height: '100%',
        playerVars: { playsinline: 1, rel: 0 },
        events: { onError: showBroadcastLink }
    });
}

function loadBroadcastPlayer() {
    if (window.YT && window.YT.Player) {
        startBroadcastPlayer();
        return;
    }

    if (youTubePlayerApiRequested)
        return;

    youTubePlayerApiRequested = true;
    window.onYouTubeIframeAPIReady = startBroadcastPlayer;

    // A script from another site that is blocked never says so: without a time limit the visitor would be left with an empty panel.
    $.ajax({ url: serversLiveConfig.values.youTubePlayerApiUrl, dataType: 'script', cache: true, timeout: requestTimeout }).fail(function () {
        youTubePlayerApiRequested = false;
        showBroadcastLink();
    });
}

function renderBroadcast() {
    var hidden = isBroadcastHidden();
    var thumbnail = $('#live-broadcast-thumbnail');

    clearTimeout(broadcastRetryTimer);

    if (broadcastPlayer) {
        broadcastPlayer.destroy();
        broadcastPlayer = null;
    }

    $('#live-broadcast-player').remove();
    $('#live-broadcast-video').prepend('<div id="live-broadcast-player"></div>').toggleClass('hidden', hidden);
    $('#live-broadcast-link').addClass('hidden').attr('href', serversLiveConfig.values.youTubeWatchUrl + broadcastVideo);
    $('#live-broadcast-toggle').text(serversLiveConfig.texts[hidden ? "Show video" : "Hide video"]);
    $('#live-broadcast').toggleClass('hidden', !broadcastVideo);

    if (!broadcastVideo || hidden)
        return;

    // YouTube answers a picture it does not have with a tiny grey one, not with an error.
    thumbnail.off('load').one('load', function () {
        if (thumbnail[0].naturalWidth <= serversLiveConfig.values.youTubeMissingThumbnailWidth)
            thumbnail.attr('src', serversLiveConfig.values.youTubeSmallLiveThumbnailUrl.replace('{0}', broadcastVideo));
    });
    thumbnail.attr('src', serversLiveConfig.values.youTubeLiveThumbnailUrl.replace('{0}', broadcastVideo));

    loadBroadcastPlayer();
}

function syncBroadcast() {
    var video = $('#live-broadcast-video-id').val() || null;

    if (video === broadcastVideo)
        return;

    broadcastVideo = video;
    broadcastRetries = 0;
    renderBroadcast();
}

function toggleBroadcast() {
    broadcastHidden = !isBroadcastHidden();

    // A browser that keeps nothing still hides and shows the video on this visit.
    try {
        localStorage.setItem(broadcastHiddenKey, broadcastHidden ? '1' : '0');
    } catch (err) {
        console.warn('Unable to access localStorage:', err);
    }

    renderBroadcast();
}

function turnFullscreenBroadcast() {
    var fullscreen = document.fullscreenElement;

    if (!fullscreen || !$.contains(document.getElementById('live-broadcast'), fullscreen))
        return;

    if (!screen.orientation || !screen.orientation.lock)
        return;

    // A phone held upright shows the fullscreen video as a strip across the middle of the screen. Where the browser cannot turn the screen (a computer, an iPhone), the visitor turns the device; the browser frees the screen by itself when fullscreen ends.
    screen.orientation.lock('landscape').catch($.noop);
}

function loadHeader(done) {
    $.ajax({
        url: serverUrl + '/header',
        type: 'GET',
        timeout: requestTimeout,
        success: function (html) {
            var target = document.getElementById('game-info-header');
            sync(target, html);
            syncBroadcast();
        },
        complete: done
    });
}

function loadPlayers(done) {
    $.ajax({
        url: serverUrl + '/players',
        type: 'GET',
        timeout: requestTimeout,
        success: function (html) {
            var target = document.getElementById('game-info-players');
            var follow = document.getElementById('game-info-follow');
            var source = document.createElement('div');
            source.innerHTML = html;

            var template = source.querySelector('template[data-live-follow]');

            if (template)
                template.parentNode.removeChild(template);

            sync(target, source.innerHTML);

            if (follow)
                sync(follow, template ? template.innerHTML : '');

            $('.game-info-chat-own').toggle(!$(target).children('div').first().hasClass('hidden'));
        },
        complete: done
    });
}

function applyFeedFilter() {
    var mode = 'all';

    try { 
        mode = localStorage.getItem('feedFilter') || 'all'; 
    } catch (err) {
        console.warn('Unable to access localStorage:', err);
    }

    $('#feed p[data-feed-kind]').each(function () {
        var kind = $(this).attr('data-feed-kind');
        var show = mode === 'all'
            || (mode === 'events' && kind === 'event')
            || (mode === 'messages' && kind === 'message');
        $(this).toggle(show);
    });
}

function lastFeedSequence(items) {
    var last = 0;

    items.each(function () {
        last = Math.max(last, Number($(this).attr('data-feed-sequence')) || 0);
    });

    return last;
}

function loadFeed(done) {
    var after = feedAfter;

    $.ajax({
        url: serverUrl + '/feed?after=' + after,
        type: 'GET',
        timeout: requestTimeout,
        success: function (html, status) {
            if (!html || status == "nocontent")
                return;

            var feed = $('#feed');
            var scrollDown = feed[0].scrollHeight - feed.scrollTop() === feed.outerHeight();

            feedAfter = lastFeedSequence($('<div>').html(html).find('p[data-feed-sequence]')) || feedAfter;

            feed.append(html);

            $('#feed p[data-feed-when]').each(function () {
                var feedWhen = $(this).data('feed-when');
                if (feedWhen) {
                    var $duplicates = $('#feed p[data-feed-when="' + feedWhen + '"]').slice(1);
                    $duplicates.remove();
                }
            });

            var $items = $('#feed p[data-feed-when]');
            if ($items.length > maxFeedItems)
                $items.slice(0, $items.length - maxFeedItems).remove();

            applyFeedFilter();

            if (scrollDown)
                feed.scrollTop(feed[0].scrollHeight);
        },
        complete: done
    });
}

var refreshers = {};

refreshers[serversLiveConfig.values.liveChangeHeader] = createRefresher(loadHeader, refreshInterval);
refreshers[serversLiveConfig.values.liveChangePlayers] = createRefresher(loadPlayers, refreshInterval);
refreshers[serversLiveConfig.values.liveChangeFeed] = createRefresher(loadFeed, refreshInterval / 2);

function refreshAll() {
    $.each(refreshers, function (name, refresher) {
        refresher.run();
    });
}

function refreshFeed() {
    refreshers[serversLiveConfig.values.liveChangeFeed].run();
}

function setPushConnected(connected) {
    if (pushConnected === connected)
        return;

    pushConnected = connected;
    refreshAll();
}

function startPush() {
    if (typeof signalR === 'undefined' || !window.Promise)
        return;

    var connection;

    try {
        connection = new signalR.HubConnectionBuilder()
            .withUrl(liveHubUrl)
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.None)
            .build();
    } catch (err) {
        return;
    }

    function watch() {
        return connection.invoke(serversLiveConfig.values.watchMethod, serverPublicId)
            .then(function (watching) {
                setPushConnected(watching === true);
            })
            .catch(function () {
                setPushConnected(false);
            });
    }

    var retryTimer = null;

    function retry() {
        if (retryTimer)
            return;

        retryTimer = setTimeout(function () {
            retryTimer = null;
            connect();
        }, liveHubRetry);
    }

    function connect() {
        if (connection.state !== signalR.HubConnectionState.Disconnected)
            return;

        connection.start().then(watch, retry);
    }

    connection.on(serversLiveConfig.values.liveHubChangedMethod, function (changes) {
        $.each(changes || [], function (index, change) {
            var refresher = refreshers[change];

            if (refresher)
                refresher.run();
        });
    });

    connection.onreconnecting(function () {
        setPushConnected(false);
    });

    connection.onreconnected(watch);

    connection.onclose(function () {
        setPushConnected(false);
        retry();
    });

    connect();
}

function sendMessage() {
    var message = $('#message').val().trim();
    if (!message)
        return;

    $.ajax({
        url: serverUrl + '/chat',
        type: 'POST',
        data: { message: message, __RequestVerificationToken: $('#chatForm input[name="__RequestVerificationToken"]').val() },
        success: function (result, statusCode) {
            if (result?.success || statusCode == 'nocontent') {
                refreshFeed();
                $('#message').val('');
                $('button[type="submit"]').prop('disabled', true);
            } else {
                alert(result?.errorMessage ?? statusCode);
            }
        },
        error: function (jqXHR) {
            if (jqXHR.status === 403) {
                alert(jqXHR.responseJSON?.errorMessage ?? serversLiveConfig.texts["You have been banned from the chat."]);
                location.reload();
            } else {
                alert(jqXHR.responseJSON?.errorMessage ?? jqXHR.statusText);
            }
        }
    });
}

terminal.apply = function (command) {
    $('#message').val(command);
    $('button[type="submit"]').prop('disabled', false);

    Hub.confirm(serversLiveConfig.texts["Are you sure you want to execute the following command?"] + '\n\n' + command).done(function (accepted) {
        if (accepted)
            $("#chatForm").submit();
    });

    return true;
};

$(document).ready(function () {
    feedAfter = lastFeedSequence($('#feed p[data-feed-sequence]'));

    $('#live-broadcast-toggle').on('click', toggleBroadcast);
    $(document).on('fullscreenchange', turnFullscreenBroadcast);
    syncBroadcast();

    refreshAll();
    startPush();

    var savedFilter = 'all';

    try { 
        savedFilter = localStorage.getItem('feedFilter') || 'all'; 
    } 
    catch (err) {
        console.warn('Unable to access localStorage:', err);
    }

    $('#feed-filter-label').text($('#feed-filter-menu a[data-filter="' + savedFilter + '"]').text());

    applyFeedFilter();

    $('#feed').scrollTop($('#feed')[0].scrollHeight);

    $('#feed-filter-menu a').on('click', function (e) {
        e.preventDefault();

        var mode = $(this).data('filter');

        try {
            localStorage.setItem('feedFilter', mode);
        } catch (err) {
            console.warn('Unable to access localStorage:', err);
        }

        $('#feed-filter-label').text($(this).text());
        applyFeedFilter();
        $('#feed').scrollTop($('#feed')[0].scrollHeight);
    });

     $('#chatForm').on('submit', function () {
        sendMessage();
    });

     $('#message').on('keypress', function (e) {
        if (e.which === 13) {
            e.preventDefault();
            sendMessage();
        }
    });

    $('#message').on('input', function() {
        var message = $('#message').val().trim();
        $('button[type="submit"]').prop('disabled', message.length === 0);
    });
});
