using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance
    {
        get;
        private set;
    }

    public int numberOfScene;
    public string currentScene;

    public string[] level =
    {
        SceneNames.Level01,
        SceneNames.Level02,
        SceneNames.Level03
    };

    public int score { get; set; }

    public float hp = 17;
    public int maxHP = 17;

    public bool isGameOver;
    public Text scoreCamera;

    public Action<int> onScoreChange;

    public event Action OnGameOver;
    public event Action OnGameCompleted;

    private bool levelCompleted;
    private bool gameOverPending;
    private bool victoryNotified;
    private int newlyUnlockedLevel = -1;

    public bool ProgressSaved
    {
        get;
        private set;
    }

    internal bool IsLevelEnding =>
        levelCompleted ||
        gameOverPending ||
        isGameOver;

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
        {
            SceneManager.sceneLoaded += OnSceneLoad;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void ResetLevelState()
    {
        PauseManager.ResetPauseState();

        score = 0;
        hp = maxHP;

        isGameOver = false;
        gameOverPending = false;
        levelCompleted = false;
        victoryNotified = false;

        ProgressSaved = false;
    }

    private void OnSceneLoad(
        Scene scene,
        LoadSceneMode mode)
    {
        int levelIndex = Array.IndexOf(
            level,
            scene.name
        );

        if (levelIndex >= 0)
        {
            numberOfScene = levelIndex;
            currentScene = scene.name;

            ResetLevelState();
        }

        onScoreChange?.Invoke(score);
    }

    public bool CompleteCurrentLevel()
    {
        if (PauseManager.IsGameplaySuspended ||
            IsLevelEnding ||
            numberOfScene < 0 ||
            numberOfScene >= level.Length ||
            SceneManager.GetActiveScene().name
                != level[numberOfScene])
        {
            return false;
        }

        levelCompleted = true;

        SaveLevelResult();

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(
                SoundManager.SoundID.ReachCheckpoint
            );
        }

        return true;
    }

    private void SaveLevelResult()
    {
        ProgressSaved = SaveManager.CompleteLevel(numberOfScene, score, out int unlockedLevel);
        if (unlockedLevel >= 0)
            newlyUnlockedLevel = unlockedLevel;
    }

    internal int ConsumeNewlyUnlockedLevel()
    {
        int unlockedLevel = newlyUnlockedLevel;
        newlyUnlockedLevel = -1;
        return unlockedLevel;
    }

    public void addScore(int amount)
    {
        if (IsLevelEnding || PauseManager.IsGameplaySuspended)
            return;

        score += amount;

        Debug.Log($"[SCORE] +{amount} | Total: {score}");

        onScoreChange?.Invoke(score);
    }

    public void minusScore(int amount)
    {
        if (IsLevelEnding || PauseManager.IsGameplaySuspended)
            return;

        score = Mathf.Max(0, score - amount);

        onScoreChange?.Invoke(score);
    }

    internal bool BeginGameOver()
    {
        if (IsLevelEnding || PauseManager.IsGameplaySuspended)
            return false;

        gameOverPending = true;

        return true;
    }

    public void gameOver()
    {
        if (isGameOver || levelCompleted)
            return;

        gameOverPending = false;
        isGameOver = true;

        Debug.Log("GAME OVER");

        OnGameOver?.Invoke();
    }

    public void Next()
    {
        if (!levelCompleted || SceneLoader.IsLoading)
        {
            return;
        }

        if (!ProgressSaved)
        {
            SaveLevelResult();
        }

        if (!ProgressSaved)
        {
            return;
        }

        int nextLevel = numberOfScene + 1;

        if (nextLevel < level.Length)
        {
            SceneLoader.Load(SceneNames.Choose);
        }
        else
        {
            CompleteGame();
        }
    }

    private void CompleteGame()
    {
        if (!victoryNotified)
        {
            SaveData data = SaveManager.Load();
            if (!data.hasCompletedGame)
            {
                Debug.LogError("Game completion is not saved!");
                return;
            }

            victoryNotified = true;
            Debug.Log("GAME COMPLETED!");
            OnGameCompleted?.Invoke();
        }

        SceneLoader.Load(SceneNames.Choose);
    }

    public void ReplayLevel()
    {
        if (Array.IndexOf(level, currentScene) < 0)
        {
            Debug.LogWarning(
                "No valid level to replay."
            );

            return;
        }

        SceneLoader.Load(currentScene);
    }

    public static void LoadLevel(int levelIndex)
    {
        if (SceneLoader.IsLoading)
            return;

        if (!SaveManager.IsLevelUnlocked(levelIndex))
            return;

        string sceneName = Instance != null &&
                           levelIndex >= 0 &&
                           levelIndex < Instance.level.Length

            ? Instance.level[levelIndex]
            : SceneNames.GetLevel(levelIndex);

        SceneLoader.Load(sceneName);
    }
}
