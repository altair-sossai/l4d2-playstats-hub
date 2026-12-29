var clipConfig = JSON.parse(document.getElementById('clips-details-config').textContent).values;
var clipPlayer = null;
var clipPosition = null;
var clipTimer = null;

// Until the first frame plays, a broadcast still on the air opens at its live edge: the player is taken to the clip as soon as it starts.
var clipMustSeek = true;

function clipStart() {
    return Math.max(0, Math.floor(clipConfig.moment - clipConfig.secondsBefore));
}

function clipEnd() {
    return Math.ceil(clipConfig.moment + clipConfig.secondsAfter);
}

function playClip() {
    if (!clipPlayer || !clipPlayer.seekTo)
        return;

    clipMustSeek = false;
    clipPosition = null;
    clipPlayer.seekTo(clipStart(), true);
    clipPlayer.playVideo();
}

function checkClip() {
    var position = clipPlayer.getCurrentTime();
    var before = clipPosition;

    clipPosition = position;

    // The clip stops where it ends. Whoever goes past the end by choice keeps watching the match.
    if (before !== null && before < clipEnd() && position >= clipEnd() && position - before <= clipConfig.seekToleranceInSeconds)
        clipPlayer.pauseVideo();
}

function onClipState(event) {
    clearInterval(clipTimer);

    if (event.data !== YT.PlayerState.PLAYING)
        return;

    if (clipMustSeek) {
        clipMustSeek = false;

        if (Math.abs(clipPlayer.getCurrentTime() - clipStart()) > clipConfig.seekToleranceInSeconds)
            clipPlayer.seekTo(clipStart(), true);
    }

    clipTimer = setInterval(checkClip, clipConfig.checkInMilliseconds);
}

function onClipError() {
    $('#clip-video, #clip-replay').addClass('hidden');
    $('#clip-unavailable').removeClass('hidden');
}

function createClipPlayer() {
    clipPlayer = new YT.Player('clip-video', {
        videoId: clipConfig.videoId,
        playerVars: { start: clipStart(), playsinline: 1, rel: 0 },
        events: { onStateChange: onClipState, onError: onClipError }
    });
}

function readClipSeconds(id, current) {
    var input = document.getElementById(id);
    var seconds = parseInt(input.value, 10);

    return isNaN(seconds) || !input.checkValidity() ? current : seconds;
}

function loadClipPlayer() {
    $('#clip-waiting').addClass('hidden');
    $('#clip-footer').removeClass('hidden');
    window.onYouTubeIframeAPIReady = createClipPlayer;

    // A script from another site that is blocked never says so: without a time limit the visitor would be left with an empty panel.
    $.ajax({ url: clipConfig.youTubePlayerApiUrl, dataType: 'script', cache: true, timeout: clipConfig.requestTimeoutInMilliseconds }).fail(onClipError);
}

function openClipWhenReady() {
    if (clipConfig.readyInSeconds === 0) {
        loadClipPlayer();
        return;
    }

    // The page is not loaded again, so what the author is writing about the clip is not lost.
    setTimeout(function () {
        loadClipPlayer();
        $('#clip-feed').load(location.pathname + ' #clip-feed > *');
    }, (clipConfig.readyInSeconds + clipConfig.prepareIntervalInSeconds + 1) * 1000);
}

$(function () {
    if (!clipConfig.videoId)
        return;

    openClipWhenReady();

    $('#clip-replay').on('click', playClip);

    $('#SecondsBefore, #SecondsAfter').on('change', function () {
        clipConfig.secondsBefore = readClipSeconds('SecondsBefore', clipConfig.secondsBefore);
        clipConfig.secondsAfter = readClipSeconds('SecondsAfter', clipConfig.secondsAfter);
        playClip();
    });
});
