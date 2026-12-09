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
            IsLoading = false;
            Progress = 0f;
            if (previousEventSystem != null)
                previousEventSystem.enabled = true;

            yield break;
        }

        OnLoadingStarted?.Invoke(sceneName);

        while (!operation.isDone)
        {
            Progress = Mathf.Clamp01(
                operation.progress / 0.9f
            );

            OnLoadingProgress?.Invoke(Progress);

            yield return null;
        }

        Progress = 1f;

        OnLoadingProgress?.Invoke(Progress);

        IsLoading = false;
        if (previousEventSystem != null)
            previousEventSystem.enabled = true;

        OnLoadingCompleted?.Invoke(sceneName);
    }
}
