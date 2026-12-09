(function () {
    // Unity plays this same track for the embedded menu and result screens.
    if (window.parent !== window) return;

    const music = document.getElementById("menu-music");
    const gestures = ["pointerdown", "keydown"];

    function playMusic() {
        music.play().then(() => {
            for (const gesture of gestures) window.removeEventListener(gesture, playMusic);
        }).catch(() => {});
    }

    for (const gesture of gestures) window.addEventListener(gesture, playMusic);
    playMusic();
})();
