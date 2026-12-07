using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    public static bool IsPaused { get; private set; }
    public static event Action<bool> OnPauseChanged;

    internal static bool IsGameplaySuspended => IsPaused || SceneLoader.IsLoading;

    private float previousTimeScale = 1f;
    private bool previousAudioPause;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        IsPaused = false;
        OnPauseChanged = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance == null)
            new GameObject(nameof(PauseManager)).AddComponent<PauseManager>();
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

    private void Update()
    {
#if UNITY_EDITOR || !UNITY_WEBGL
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
#endif
    }

    private static bool CanPause()
    {
        GameManager game = GameManager.Instance;
        if (SceneLoader.IsLoading || game == null || game.IsLevelEnding)
            return false;

        string sceneName = SceneManager.GetActiveScene().name;
        return sceneName == SceneNames.Level01 ||
               sceneName == SceneNames.Level02 ||
               sceneName == SceneNames.Level03;
    }

    public void Pause()
    {
        if (IsPaused || !CanPause())
            return;

        previousTimeScale = Time.timeScale;
        previousAudioPause = AudioListener.pause;
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Debug.Log("GAME PAUSED");
        OnPauseChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;
        Debug.Log("GAME RESUMED");
        OnPauseChanged?.Invoke(false);
    }

    public void TogglePause()
    {
        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void RestartLevel()
    {
        if (IsPaused && !SceneLoader.IsLoading && GameManager.Instance != null)
            GameManager.Instance.ReplayLevel();
    }

    public void MainMenu()
    {
        if (IsPaused && !SceneLoader.IsLoading)
            SceneLoader.Load(SceneNames.MainMenu);
    }

    public static void ResetPauseState()
    {
        bool wasPaused = IsPaused;
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (Instance != null)
        {
            Instance.previousTimeScale = 1f;
            Instance.previousAudioPause = false;
        }

        if (wasPaused)
            OnPauseChanged?.Invoke(false);
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        ResetPauseState();
        Instance = null;
    }
}
