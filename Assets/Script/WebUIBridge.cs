using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

[Preserve]
public class WebUIBridge : MonoBehaviour
{
    public static WebUIBridge Instance { get; private set; }

    internal IEnumerator WaitUntilScreenReady()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        float deadline = Time.realtimeSinceStartup + 9f;
        while (waitingForHtml && Time.realtimeSinceStartup < deadline)
            yield return null;

        if (waitingForHtml)
        {
            Debug.LogWarning("HTML UI timeout. Returning to Unity UI.");
            HideWebUI();
        }
#else
        yield break;
#endif
    }

    internal void FinishTransition(string message = "")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (htmlVisible)
            ShowCurrentScreen(message);
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private string currentScreen;
    private bool browserReady;
    private bool htmlVisible;
    private bool waitingForHtml;
    private bool previousKeyboardCapture;

    [Serializable]
    private class WebUIState
    {
        public string screen;
        public bool canContinue;
        public string level;
        public int score;
        public int highScore;
        public string message;
    }

    [DllImport("__Internal")]
    private static extern void WebUI_Show(string json);

    [DllImport("__Internal")]
    private static extern void WebUI_Hide();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance == null)
            new GameObject(nameof(WebUIBridge)).AddComponent<WebUIBridge>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this)
            HideWebUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => RefreshScreen(scene.name);

    [Preserve]
    public void BrowserReady()
    {
        browserReady = true;
        SceneTransition.Instance?.RefreshOverlay();
        RefreshScreen(SceneManager.GetActiveScene().name);
    }

    private void RefreshScreen(string sceneName)
    {
        if (!browserReady)
            return;

        string screen = sceneName switch
        {
            SceneNames.MainMenu => "main-menu",
            SceneNames.Replay => "lose",
            SceneNames.Checkpoint => "checkpoint",
            _ => null
        };

        if (screen != currentScreen || screen == null)
            HideWebUI();

        currentScreen = screen;
        if (currentScreen != null)
            ShowCurrentScreen();
    }

    private void ShowCurrentScreen(string message = "")
    {
        WebUIState state = new WebUIState { screen = currentScreen, message = message };
        if (currentScreen == "main-menu")
            state.canContinue = SaveManager.TryGetContinueLevel(out _);

        GameManager game = GameManager.Instance;
        if (currentScreen == "checkpoint" && game != null)
        {
            int index = game.numberOfScene;
            state.level = $"LEVEL {index + 1:00}";
            state.score = game.score;

            SaveData data = SaveManager.Load();
            if (index >= 0 && index < data.highScores.Length)
                state.highScore = data.highScores[index];

            if (!game.ProgressSaved && string.IsNullOrEmpty(message))
                state.message = "Save failed. Press Level Select to retry.";
        }

        waitingForHtml = !htmlVisible;
        WebUI_Show(JsonUtility.ToJson(state));
    }

    [Preserve]
    public void HtmlReady()
    {
        if (!browserReady || currentScreen == null || !waitingForHtml)
            return;

        waitingForHtml = false;
        previousKeyboardCapture = WebGLInput.captureAllKeyboardInput;
        WebGLInput.captureAllKeyboardInput = false;
        htmlVisible = true;
        Cursor.visible = true;
    }

    [Preserve]
    public void HtmlFailed() => HideWebUI();

    private void HideWebUI()
    {
        waitingForHtml = false;
        if (htmlVisible)
        {
            htmlVisible = false;
            WebGLInput.captureAllKeyboardInput = previousKeyboardCapture;
        }

        if (browserReady)
            WebUI_Hide();
    }

    [Preserve]
    public void HandleAction(string action)
    {
        if (!browserReady || !htmlVisible || SceneLoader.IsLoading)
            return;

        try
        {
            switch (currentScreen)
            {
                case "main-menu":
                    HandleMainMenu(action);
                    break;
                case "lose":
                    HandleLose(action);
                    break;
                case "checkpoint":
                    HandleCheckpoint(action);
                    break;
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            ShowCurrentScreen("Unable to complete action.");
            return;
        }

        if (SceneLoader.IsLoading)
            return;

        if (currentScreen == "checkpoint" && action == "Next" && GameManager.Instance?.ProgressSaved == false)
            ShowCurrentScreen();
        else
            ShowCurrentScreen("Unable to continue. Please try again.");
    }

    private static void HandleMainMenu(string action)
    {
        MainMenu menu = FindAnyObjectByType<MainMenu>();
        if (menu == null)
            return;

        switch (action)
        {
            case "Play": menu.Play(); break;
            case "ContinueGame": menu.ContinueGame(); break;
            case "Setting": menu.Setting(); break;
        }
    }

    private static void HandleLose(string action)
    {
        Replay replay = FindAnyObjectByType<Replay>();
        if (replay == null)
            return;

        switch (action)
        {
            case "ReplayButoon": replay.ReplayButoon(); break;
            case "Menu": replay.Menu(); break;
        }
    }

    private static void HandleCheckpoint(string action)
    {
        CheckpointMenu checkpoint = FindAnyObjectByType<CheckpointMenu>();
        if (checkpoint == null)
            return;

        switch (action)
        {
            case "Next": checkpoint.Next(); break;
            case "Replay": checkpoint.Replay(); break;
        }
    }
#endif
}
