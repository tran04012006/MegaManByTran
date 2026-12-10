(function () {
    "use strict";

    const screens = new Map([
        ["main-menu", { page: "UI/main-menu.html", actions: ["Play", "ContinueGame", "Setting"] }],
        ["lose", { page: "UI/lose_enemy_taunt.html", actions: ["ReplayButoon", "Menu"] }],
        ["checkpoint", { page: "UI/checkpoint_hero_reply.html", actions: ["Next", "Replay"] }]
    ]);

    const origin = window.location.origin;
    const loadingCover = document.getElementById("megaman-loading");
    const fadeOverlay = document.getElementById("megaman-scene-transition");
    const overlay = document.getElementById("megaman-overlay");
    const menuMusic = window.MegaMenuMusic;
    let unityInstance;
    let state;
    let iframe;
    let loadingState = { visible: true, progress: 0, message: "Loading", canRetry: false };
    let startupFailed = false;
    let booting = true;
    let fadeAlpha = 0;
    let frameListening = false;
    let frameReady = false;
    let readyTimeout;

    function sendToUnity(method, argument) {
        if (!unityInstance) return;

        if (argument === undefined) {
            unityInstance.SendMessage("WebUIBridge", method);
        } else {
            unityInstance.SendMessage("WebUIBridge", method, argument);
        }
    }

    function focusUnity() {
        document.getElementById("unity-canvas")?.focus({ preventScroll: true });
    }

    function forwardAudioGesture() {
        menuMusic.play();
        if (!unityInstance) return;

        // Unity's audio unlock listener lives in the parent window.
        window.dispatchEvent(new Event("mousedown"));
    }

    function connectAudioGestures(frame) {
        frame.contentWindow.addEventListener("click", forwardAudioGesture, true);
        frame.contentWindow.addEventListener("keydown", forwardAudioGesture, true);
    }

    function syncMenuMusic() {
        const active = loadingState.visible || state !== null;
        if (menuMusic.active === active) return;

        menuMusic.setActive(active);
        queueMicrotask(() => {
            if (menuMusic.active === active) sendToUnity("SetBrowserMusicActive", active ? "1" : "0");
        });
    }

    function disableUnityInput() {
        const canvas = document.getElementById("unity-canvas");
        if (!canvas) return;

        canvas.style.pointerEvents = "none";
        canvas.tabIndex = -1;
    }

    function restoreUnityInput() {
        const canvas = document.getElementById("unity-canvas");
        if (!canvas) return;

        canvas.style.pointerEvents = "auto";
        canvas.tabIndex = 0;
        if (!isFading()) focusUnity();
    }

    function sendState() {
        if (!frameListening || !iframe?.contentWindow || !state) return;

        const message = state.message || "";
        const payload = state.screen === "main-menu"
            ? { type: "megaman-menu-state", canContinue: !!state.canContinue, message }
            : {
                type: "megaman-result-state",
                scene: state.screen,
                level: state.level,
                score: state.score,
                highScore: state.highScore,
                message
            };
        iframe.contentWindow.postMessage(payload, origin);
    }

    function hide() {
        clearTimeout(readyTimeout);
        iframe?.remove();
        iframe = null;
        state = null;
        frameReady = false;
        frameListening = false;
        restoreUnityInput();
        queueMicrotask(syncMenuMusic);
    }

    function show(rawState) {
        let nextState;
        try {
            nextState = typeof rawState === "string" ? JSON.parse(rawState) : rawState;
        } catch (error) {
            console.error("Invalid Web UI state", error);
            return;
        }

        const screen = screens.get(nextState?.screen);
        if (!screen) {
            hide();
            return;
        }

        if (iframe && state?.screen === nextState.screen) {
            state = nextState;
            sendState();
            if (frameReady && !isFading()) iframe.focus();
            return;
        }

        hide();
        state = nextState;
        syncMenuMusic();
        if (document.fullscreenElement && !document.fullscreenElement.contains(fadeOverlay)) {
            document.exitFullscreen().catch(error => console.warn("Unable to exit canvas fullscreen", error));
        }
        disableUnityInput();

        iframe = document.createElement("iframe");
        iframe.id = "megaman-web-ui";
        iframe.title = "Mega Man " + state.screen;
        iframe.style.cssText = "position:fixed;inset:0;width:100%;height:100%;border:0;z-index:99999;visibility:hidden;pointer-events:none;background:#06090e";
        iframe.src = screen.page;
        document.body.appendChild(iframe);

        const loadingFrame = iframe;
        function fail() {
            if (iframe !== loadingFrame || frameReady) return;

            console.warn("HTML UI did not become ready:", nextState.screen);
            hide();
            sendToUnity("HtmlFailed");
        }
        iframe.addEventListener("error", fail);
        iframe.addEventListener("load", () => {
            if (iframe !== loadingFrame) return;

            if (!frameListening && !loadingFrame.contentDocument?.querySelector(".menu-btn")) {
                fail();
            }
        });
        readyTimeout = setTimeout(fail, 45000);
    }

    window.addEventListener("message", function (event) {
        if (event.origin === origin && event.source === loadingCover.contentWindow && event.data?.type === "megaman-loading-retry") {
            if (!loadingState.canRetry) return;
            if (startupFailed) window.location.reload();
            else {
                focusUnity();
                sendToUnity("RetryHtml");
            }
            return;
        }

        if (!iframe || !state || event.source !== iframe.contentWindow || event.origin !== origin) return;

        const data = event.data;
        if (!data || typeof data !== "object") return;

        const isMain = state.screen === "main-menu";
        if (!isMain && data.scene !== state.screen) return;

        const protocol = isMain ? "megaman-menu-" : "megaman-result-";
        if (data.type === protocol + "ready") {
            connectAudioGestures(iframe);
            frameListening = true;
            iframe.style.visibility = "visible";
            sendState();
        } else if (data.type === "megaman-ui-rendered" && data.scene === state.screen && frameListening && !frameReady) {
            clearTimeout(readyTimeout);
            frameReady = true;
            sendToUnity("HtmlReady");
            syncFrameInput();
        } else if (frameReady && data.type === protocol + "action" && screens.get(state.screen).actions.includes(data.action)) {
            if (isFading()) {
                sendState();
                return;
            }
            focusUnity();
            sendToUnity("HandleAction", data.action);
        }
    });

    function isFading() {
        return booting || fadeAlpha > 0 || loadingCover?.hidden === false;
    }

    function blockKeyboard(event) {
        if (!isFading()) return;

        event.preventDefault();
        event.stopImmediatePropagation();
    }

    window.addEventListener("keydown", blockKeyboard, true);
    window.addEventListener("keyup", blockKeyboard, true);

    function setFade(alpha) {
        fadeAlpha = Math.max(0, Math.min(1, Number(alpha) || 0));
        const value = booting ? 1 : fadeAlpha;
        fadeOverlay.style.opacity = String(value);
        fadeOverlay.style.pointerEvents = value > 0 ? "auto" : "none";
        syncFrameInput();
        if (!iframe && !isFading()) restoreUnityInput();
        return !document.fullscreenElement || document.fullscreenElement.contains(overlay);
    }

    function syncFrameInput() {
        if (!frameReady) return;
        const interactive = !isFading();
        const pointerEvents = interactive ? "auto" : "none";
        if (iframe.style.pointerEvents === pointerEvents) return;
        iframe.style.pointerEvents = pointerEvents;
        if (interactive) iframe.focus();
    }

    function syncLoadingFrame() {
        const view = loadingCover.contentWindow;
        if (typeof view?.setLoadingState !== "function") return;
        const { visible, progress, message, canRetry } = loadingState;
        view.setLoadingState(visible, progress, message, canRetry);
    }

    function connectLoadingFrame() {
        if (typeof loadingCover.contentWindow?.setLoadingState !== "function") return;

        connectAudioGestures(loadingCover);
        syncLoadingFrame();
    }

    loadingCover.addEventListener("load", connectLoadingFrame);
    connectLoadingFrame();

    function setLoading(progress, message, canRetry) {
        loadingState = { visible: !!message, progress, message, canRetry };
        loadingCover.hidden = !loadingState.visible;
        loadingCover.style.pointerEvents = loadingState.visible ? "auto" : "none";
        if (!message) booting = false;
        syncLoadingFrame();
        if (loadingState.visible) syncMenuMusic();
        else queueMicrotask(syncMenuMusic);
        setFade(fadeAlpha);
    }

    function whenLoadingReady() {
        if (typeof loadingCover.contentWindow?.setLoadingState === "function") return Promise.resolve();
        return new Promise(resolve => loadingCover.addEventListener("load", resolve, { once: true }));
    }

    window.MegaWebUI = {
        init(instance) {
            unityInstance = instance;
            sendToUnity("SetBrowserMusicActive", menuMusic.active ? "1" : "0");
            syncLoadingFrame();
            focusUnity();
            sendToUnity("BrowserReady");
        },
        show,
        hide,
        setFade,
        setLoading,
        isMenuMusicActive: () => menuMusic.active,
        setMenuMusicVolume: menuMusic.setVolume,
        whenLoadingReady,
        failStartup() {
            startupFailed = true;
            setLoading(loadingState.progress, "UNABLE TO START UNITY", true);
        }
    };
})();
