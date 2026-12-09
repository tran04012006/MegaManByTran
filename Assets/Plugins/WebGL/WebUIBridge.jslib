mergeInto(LibraryManager.library, {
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
