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
    let progressLabel;
    let progressBar;
    let loadingMessage;
    let retryButton;
    let booting = true;
    let fadeAlpha = 0;
    let frameListening = false;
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
            return;
        }

        hide();
        state = nextState;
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
            frameListening = true;
            iframe.style.visibility = "visible";
            sendState();
        } else if (data.type === "megaman-ui-rendered" && frameListening && !frameReady) {
            clearTimeout(readyTimeout);
            frameReady = true;
            sendToUnity("HtmlReady");
            syncFrameInput();
        } else if (frameReady && data.type === protocol + "action" && screens.get(state.screen).actions.includes(data.action)) {
            if (isFading()) {
                sendState();
                return;
            }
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
        if (event.target === retryButton && event.type === "keydown" && !event.repeat &&
            (event.key === "Enter" || event.key === " ")) retryButton.click();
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
        fadeAlpha = Math.max(0, Math.min(1, Number(alpha) || 0));
        const value = booting ? 1 : fadeAlpha;
        overlay.style.opacity = String(value);
        overlay.style.pointerEvents = value > 0 ? "auto" : "none";
        syncFrameInput();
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

    function createLoadingCover() {
        if (loadingCover) return;
        const style = document.createElement("style");
        style.textContent = `
            @import url('https://fonts.googleapis.com/css2?family=Press+Start+2P&display=swap');
            #megaman-loading[hidden], #megaman-loading [hidden] { display:none }
            #megaman-loading { position:fixed; inset:0; z-index:100001; display:grid; place-items:center;
                background:#06090e; color:#fcfcfc; font:12px 'Press Start 2P', monospace; text-align:center }
            #megaman-loading .mission { width:min(36rem, 84vw); display:grid; justify-items:center; gap:1.25rem }
            #megaman-loading .percent { font-size:clamp(1.5rem, 5vw, 3rem); color:#3cbcfc }
            #megaman-loading progress { appearance:none; width:100%; height:24px; border:3px solid #fcfcfc;
                box-shadow:4px 4px #7c7c7c; background:#142336; color:#3cbcfc }
            #megaman-loading progress::-webkit-progress-bar { background:#142336 }
            #megaman-loading progress::-webkit-progress-value { background:#3cbcfc }
            #megaman-loading progress::-moz-progress-bar { background:#3cbcfc }
            #megaman-loading .message { margin:0; line-height:1.8 }
            #megaman-loading button { font:inherit; color:#06090e; background:#3cbcfc; padding:0.9rem 1.15rem;
                border:3px solid #fcfcfc; box-shadow:4px 4px #7c7c7c; cursor:pointer }
            #megaman-loading button:focus-visible { outline:3px solid #f8b800; outline-offset:5px }
        `;
        document.head.appendChild(style);

        loadingCover = document.createElement("div");
        loadingCover.id = "megaman-loading";
        loadingCover.innerHTML = `<div class="mission">
            <span class="percent" aria-hidden="true" hidden></span>
            <progress max="100" aria-label="Mission loading"></progress>
            <p class="message" role="status">PREPARING YOUR NEXT MISSION...</p>
            <button type="button" hidden>RETRY</button>
        </div>`;
        progressLabel = loadingCover.querySelector(".percent");
        progressBar = loadingCover.querySelector("progress");
        loadingMessage = loadingCover.querySelector(".message");
        retryButton = loadingCover.querySelector("button");
        retryButton.addEventListener("click", () => sendToUnity("RetryHtml"));
        document.body.appendChild(loadingCover);
    }

    function setLoading(progress, message, canRetry) {
        createLoadingCover();
        loadingCover.hidden = !message;
        if (!message) {
            booting = false;
            setFade(fadeAlpha);
            return;
        }

        const percent = Math.round(Math.max(0, Math.min(1, progress)) * 100);
        progressLabel.hidden = false;
        progressLabel.textContent = percent + "%";
        progressBar.value = percent;
        loadingMessage.textContent = message;
        const focusRetry = canRetry && retryButton.hidden;
        retryButton.hidden = !canRetry;
        if (focusRetry) retryButton.focus({ preventScroll: true });
        syncFrameInput();
    }

    function coverStartup() {
        createLoadingCover();
        setFade(0);
    }

    if (document.body) coverStartup();
    else document.addEventListener("DOMContentLoaded", coverStartup, { once: true });

    window.MegaWebUI = {
        init(instance) {
            unityInstance = instance;
            createFadeOverlay();
            sendToUnity("BrowserReady");
        },
        show,
        hide,
        setFade,
        setLoading
    };
})();
