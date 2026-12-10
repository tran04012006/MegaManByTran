mergeInto(LibraryManager.library, {
    WebUI_HasHost: function () {
        return window.MegaWebUI ? 1 : 0;
    },

    WebUI_IsMenuMusicActive: function () {
        return window.MegaWebUI && window.MegaWebUI.isMenuMusicActive && window.MegaWebUI.isMenuMusicActive() ? 1 : 0;
    },

    WebUI_SetMenuMusicVolume: function (volume) {
        if (window.MegaWebUI && window.MegaWebUI.setMenuMusicVolume) {
            window.MegaWebUI.setMenuMusicVolume(volume);
        }
    },

    WebUI_SetLoading: function (progress, messagePtr, canRetry) {
        if (window.MegaWebUI && typeof window.MegaWebUI.setLoading === "function") {
            window.MegaWebUI.setLoading(progress, UTF8ToString(messagePtr), canRetry !== 0);
        }
    },

    WebUI_Show: function (jsonPtr) {
        if (window.MegaWebUI) {
            window.MegaWebUI.show(UTF8ToString(jsonPtr));
        } else {
            console.error("MegaWebUI host is not available.");
        }
    },

    WebUI_Hide: function () {
        if (window.MegaWebUI) {
            window.MegaWebUI.hide();
        }
    },

    WebUI_SetFade: function (alpha) {
        if (!window.MegaWebUI || typeof window.MegaWebUI.setFade !== "function") {
            return 0;
        }

        return window.MegaWebUI.setFade(alpha) === false ? 0 : 1;
    }
});
