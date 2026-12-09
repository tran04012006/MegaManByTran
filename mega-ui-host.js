(function () {
    "use strict";

    const screens = new Map([
        ["main-menu", { page: "UI/main-menu.html", actions: ["Play", "ContinueGame", "Setting"] }],
        ["lose", { page: "UI/lose_enemy_taunt.html", actions: ["ReplayButoon", "Menu"] }],
        ["checkpoint", { page: "UI/checkpoint_hero_reply.html", actions: ["Next", "Replay"] }]
    ]);

    const origin = window.location.origin;
    let unityInstance;
    let state;
    let iframe;
    let loadingCover;
    let frameReady = false;
    let readyTimeout;
    let canvasInput;
    let fadeOverlay;

    function sendToUnity(method, argument) {
        if (!unityInstance) return;

        if (argument === undefined) {
            unityInstance.SendMessage("WebUIBridge", method);
        } else {
            unityInstance.SendMessage("WebUIBridge", method, argument);
        }
    }

    function disableUnityInput() {
        const canvas = document.getElementById("unity-canvas");
        if (!canvas || canvasInput) return;

        canvasInput = { canvas, pointerEvents: canvas.style.pointerEvents, tabIndex: canvas.getAttribute("tabindex") };
        canvas.style.pointerEvents = "none";
        canvas.tabIndex = -1;
        canvas.blur();
    }

    function restoreUnityInput() {
        if (!canvasInput) return;

        const { canvas, pointerEvents, tabIndex } = canvasInput;
        canvasInput = null;
        canvas.style.pointerEvents = pointerEvents;
        if (tabIndex === null) {
            canvas.focus({ preventScroll: true });
            canvas.removeAttribute("tabindex");
        } else {
            canvas.setAttribute("tabindex", tabIndex);
            canvas.focus({ preventScroll: true });
        }
    }

    function sendState() {
        if (!frameReady || !iframe?.contentWindow || !state) return;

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
        loadingCover?.remove();
        loadingCover = null;
        iframe?.remove();
        iframe = null;
        state = null;
        frameReady = false;
        restoreUnityInput();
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
            if (frameReady) {
                sendToUnity("HtmlReady");
                sendState();
            }
            return;
        }

        hide();
        state = nextState;
        if (document.fullscreenElement && !document.fullscreenElement.contains(fadeOverlay)) {
            document.exitFullscreen().catch(error => console.warn("Unable to exit canvas fullscreen", error));
        }
        disableUnityInput();

        loadingCover = document.createElement("div");
        loadingCover.setAttribute("role", "status");
        loadingCover.style.cssText = "position:fixed;inset:0;display:grid;place-items:center;z-index:99998;background:#06090e;color:#fff;font:1rem monospace";
        loadingCover.textContent = "Loading…";
        document.body.appendChild(loadingCover);

        iframe = document.createElement("iframe");
        iframe.id = "megaman-web-ui";
        iframe.title = "Mega Man " + state.screen;
        iframe.style.cssText = "position:fixed;inset:0;width:100%;height:100%;border:0;z-index:99999;visibility:hidden;background:#06090e";
        iframe.src = screen.page;
        document.body.appendChild(iframe);

        const loadingFrame = iframe;
        readyTimeout = setTimeout(function () {
            if (iframe !== loadingFrame || frameReady) return;

            console.warn("HTML UI did not become ready:", nextState.screen);
            hide();
            sendToUnity("HtmlFailed");
        }, 8000);
    }

    window.addEventListener("message", function (event) {
        if (!iframe || !state || event.source !== iframe.contentWindow || event.origin !== origin) return;

        const data = event.data;
        if (!data || typeof data !== "object") return;

        const isMain = state.screen === "main-menu";
        if (!isMain && data.scene !== state.screen) return;

        const protocol = isMain ? "megaman-menu-" : "megaman-result-";
        if (data.type === protocol + "ready") {
            clearTimeout(readyTimeout);
            if (!frameReady) {
                frameReady = true;
                sendToUnity("HtmlReady");
                iframe.style.visibility = "visible";
                iframe.focus();
                loadingCover?.remove();
                loadingCover = null;
            }
            sendState();
        } else if (frameReady && data.type === protocol + "action" && screens.get(state.screen).actions.includes(data.action)) {
            if (isFading()) {
                sendState();
                return;
            }
            sendToUnity("HandleAction", data.action);
        }
    });

    function isFading() {
        return Number(fadeOverlay?.style.opacity) > 0;
    }

    function blockKeyboard(event) {
        if (!loadingCover && !isFading()) return;

        event.preventDefault();
        event.stopImmediatePropagation();
    }

    window.addEventListener("keydown", blockKeyboard, true);
    window.addEventListener("keyup", blockKeyboard, true);

    function createFadeOverlay() {
        if (!fadeOverlay) {
            fadeOverlay = document.createElement("div");
            fadeOverlay.id = "megaman-scene-transition";
            fadeOverlay.setAttribute("aria-hidden", "true");
            fadeOverlay.style.cssText = "position:fixed;inset:0;background:#000;opacity:0;pointer-events:none;z-index:100000";
            document.body.appendChild(fadeOverlay);
        }
        return fadeOverlay;
    }

    function setFade(alpha) {
        const overlay = createFadeOverlay();
        const value = Math.max(0, Math.min(1, Number(alpha) || 0));
        overlay.style.opacity = String(value);
        overlay.style.pointerEvents = value > 0 ? "auto" : "none";
        return !document.fullscreenElement || document.fullscreenElement.contains(overlay);
    }

    window.MegaWebUI = {
        init(instance) {
            unityInstance = instance;
            createFadeOverlay();
            sendToUnity("BrowserReady");
        },
        show,
        hide,
        setFade
    };
})();
