(function () {
    const music = document.getElementById("menu-music");
    const prompt = document.getElementById("music-prompt");
    const isGamePlayer = music.hasAttribute("data-game-music");

    if (!isGamePlayer && window.parent !== window) return;

    const volumeKey = "megaman-menu-music-volume";
    let active = true;
    music.volume = isGamePlayer ? 0.3 : 0.6;

    if (isGamePlayer) {
        try {
            const savedVolume = window.localStorage.getItem(volumeKey);
            const volume = Number(savedVolume);
            if (savedVolume !== null && volume >= 0 && volume <= 1) music.volume = volume;
        } catch {
            // Audio still works when storage is unavailable.
        }
    }

    function showPrompt(show) {
        if (prompt) prompt.hidden = !show;
    }

    function play() {
        if (!active || !music.paused || music.volume === 0) return;

        music.play().then(() => showPrompt(false)).catch(error => {
            if (active && music.paused && music.volume > 0 && error.name === "NotAllowedError") showPrompt(true);
        });
    }

    window.addEventListener("click", play, true);
    window.addEventListener("keydown", play, true);

    if (isGamePlayer) {
        window.MegaMenuMusic = {
            get active() { return active; },
            play,
            setActive(enabled) {
                if (active === enabled) return;

                active = enabled;
                if (active) {
                    play();
                } else {
                    music.pause();
                    showPrompt(false);
                }
            },
            setVolume(volume) {
                music.volume = volume;
                try {
                    window.localStorage.setItem(volumeKey, String(volume));
                } catch {
                    // The current session still uses the updated volume.
                }
                if (volume === 0) showPrompt(false);
                else play();
            }
        };
    }

    play();
})();
