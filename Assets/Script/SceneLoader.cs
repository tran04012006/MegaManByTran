using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance
    {
        get;
        private set;
    }

    public static bool IsLoading
    {
        get;
        private set;
    }

    public static float Progress
    {
        get;
        private set;
    }

    public static event Action<string> OnLoadingStarted;
    public static event Action<float> OnLoadingProgress;
    public static event Action<string> OnLoadingCompleted;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        IsLoading = false;
        Progress = 0f;

        OnLoadingStarted = null;
        OnLoadingProgress = null;
        OnLoadingCompleted = null;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject loader =
            new GameObject("SceneLoader");

        loader.AddComponent<SceneLoader>();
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

    public static bool Load(string sceneName)
    {
        if (IsLoading)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Scene name is invalid.");
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(
                sceneName))
        {
            Debug.LogError(
                "Scene not available: " + sceneName
            );

            return false;
        }

        if (Instance == null)
        {
            Initialize();
        }

        IsLoading = true;
        Progress = 0f;

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem != null)
            eventSystem.enabled = false;

        Instance.StartCoroutine(
            Instance.LoadRoutine(sceneName, eventSystem)
        );

        return true;
    }

    private IEnumerator LoadRoutine(string sceneName, EventSystem previousEventSystem)
    {
        PauseManager.ResetPauseState();

        SceneTransition transition = SceneTransition.Instance;
        if (transition != null)
        {
            yield return transition.FadeOut();
            transition.ShowLoading();
            yield return null;
        }

        AsyncOperation operation = null;

        try
        {
            operation = SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Scene loading failed: " +
                exception.Message
            );
        }

        if (operation == null)
        {
            Progress = 0f;
            if (transition != null)
            {
                transition.HideLoading();
                yield return transition.FadeIn();
            }

            IsLoading = false;
            if (previousEventSystem != null)
                previousEventSystem.enabled = true;
            WebUIBridge.Instance?.FinishTransition("Unable to continue. Please try again.");

            yield break;
        }

        EventSystem nextEventSystem = null;
        bool previousNavigation = false;
        void BlockNavigation(Scene scene, LoadSceneMode mode)
        {
            nextEventSystem = EventSystem.current;
            if (nextEventSystem != null)
            {
                previousNavigation = nextEventSystem.sendNavigationEvents;
                nextEventSystem.sendNavigationEvents = false;
            }
        }

        SceneManager.sceneLoaded += BlockNavigation;
        OnLoadingStarted?.Invoke(sceneName);

        while (!operation.isDone)
        {
            Progress = Mathf.Clamp01(
                operation.progress / 0.9f
            );

            transition?.SetProgress(Progress);
            OnLoadingProgress?.Invoke(Progress);

            yield return null;
        }

        SceneManager.sceneLoaded -= BlockNavigation;
        Progress = 1f;

        transition?.SetProgress(Progress);
        OnLoadingProgress?.Invoke(Progress);

        // Let the new scene run Start before revealing it.
        yield return null;

        if (WebUIBridge.Instance != null)
            yield return WebUIBridge.Instance.WaitUntilScreenReady();

        if (transition != null)
        {
            transition.HideLoading();
            yield return transition.FadeIn();
        }

        IsLoading = false;
        if (nextEventSystem != null)
            nextEventSystem.sendNavigationEvents = previousNavigation;
        if (previousEventSystem != null)
            previousEventSystem.enabled = true;
        WebUIBridge.Instance?.FinishTransition();

        OnLoadingCompleted?.Invoke(sceneName);
    }
}
