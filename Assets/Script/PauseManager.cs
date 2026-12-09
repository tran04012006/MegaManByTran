using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    public static bool IsPaused { get; private set; }
    public static bool IsHitStopped => Instance != null && Instance.isHitStopped;
    public static event Action<bool> OnPauseChanged;

    internal static bool IsGameplaySuspended => IsPaused || SceneLoader.IsLoading;

    private float previousTimeScale = 1f;
    private bool previousAudioPause;
    private bool isHitStopped;
    private float hitStopEndTime;
    private float timeScaleBeforeHitStop = 1f;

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
        if (isHitStopped && Time.unscaledTime >= hitStopEndTime)
            CancelHitStop();

        if (!Application.isFocused || SceneLoader.IsLoading || Keyboard.current?.escapeKey.wasPressedThisFrame != true)
            return;

        if (IsPaused)
        {
            KeyboardNavigation.MarkKeyboardInput();
            PauseMenuUI pauseUI = FindAnyObjectByType<PauseMenuUI>();
            if (pauseUI != null && pauseUI.IsSettingsOpen)
            {
                pauseUI.BackToPauseMenu();
                return;
            }

            Resume();
        }
        else if (CanPause())
        {
            KeyboardNavigation.MarkKeyboardInput();
            Pause();
        }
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

    public static void RequestHitStop(float duration)
    {
        if (Instance == null || IsGameplaySuspended ||
            duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration))
            return;

        GameManager game = GameManager.Instance;
        if (game != null && !game.IsLevelEnding)
            Instance.BeginHitStop(duration);
    }

    private void BeginHitStop(float duration)
    {
        if (isHitStopped || Time.timeScale <= 0f)
            return;

        timeScaleBeforeHitStop = Time.timeScale;
        hitStopEndTime = Time.unscaledTime + Mathf.Clamp(duration, 0.01f, 0.12f);
        isHitStopped = true;
        Time.timeScale = 0f;
    }

    private void CancelHitStop()
    {
        if (!isHitStopped)
            return;

        isHitStopped = false;
        hitStopEndTime = 0f;
        if (!IsPaused)
            Time.timeScale = timeScaleBeforeHitStop;
    }

    public void Pause()
    {
        if (IsPaused || !CanPause())
            return;

        CancelHitStop();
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
        if (Instance != null)
        {
            Instance.CancelHitStop();
            Instance.previousTimeScale = 1f;
            Instance.previousAudioPause = false;
        }

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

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
