using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int numberOfScene;
    public string currentScene;
    public string[] level = { "Level01", "Level02", "Level03" };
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
    public bool ProgressSaved { get; private set; }
    internal bool IsLevelEnding => levelCompleted || gameOverPending || isGameOver;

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
            SceneManager.sceneLoaded += OnSceneLoad;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        int levelIndex = Array.IndexOf(level, scene.name);
        if (levelIndex >= 0)
        {
            numberOfScene = levelIndex;
            currentScene = scene.name;
            score = 0;
            hp = maxHP;
            isGameOver = false;
            gameOverPending = false;
            levelCompleted = false;
            ProgressSaved = false;
        }

        onScoreChange?.Invoke(score);
    }

    public bool CompleteCurrentLevel()
    {
        if (IsLevelEnding || numberOfScene < 0 || numberOfScene >= level.Length ||
            SceneManager.GetActiveScene().name != level[numberOfScene])
            return false;

        levelCompleted = true;
        SaveLevelResult();
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.ReachCheckpoint);
        return true;
    }

    private void SaveLevelResult()
    {
        ProgressSaved = SaveManager.CompleteLevel(numberOfScene, score);
    }

    public void addScore(int amount)
    {
        if (IsLevelEnding)
            return;

        score += amount;
        onScoreChange?.Invoke(score);
    }

    public void minusScore(int amount)
    {
        if (IsLevelEnding)
            return;

        score = Mathf.Max(0, score - amount);
        onScoreChange?.Invoke(score);
    }

    internal bool BeginGameOver()
    {
        if (IsLevelEnding)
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
        if (!levelCompleted)
            return;

        if (!ProgressSaved)
            SaveLevelResult();
        if (!ProgressSaved)
            return;

        int nextLevel = numberOfScene + 1;
        if (nextLevel < level.Length)
            LoadLevel(nextLevel);
        else
            CompleteGame();
    }

    private void CompleteGame()
    {
        SaveData data = SaveManager.Load();
        if (!data.hasCompletedGame)
        {
            Debug.LogError("Game completion is not saved!");
            return;
        }

        Debug.Log("GAME COMPLETED!");
        OnGameCompleted?.Invoke();

#if UNITY_EDITOR
        SceneManager.LoadScene("MainMenu");
#endif
    }

    public void ReplayLevel()
    {
        if (!string.IsNullOrEmpty(currentScene))
            SceneManager.LoadScene(currentScene);
    }

    public static void LoadLevel(int levelIndex)
    {
        if (!SaveManager.IsLevelUnlocked(levelIndex))
            return;

        string sceneName = Instance != null && levelIndex < Instance.level.Length
            ? Instance.level[levelIndex]
            : $"Level{levelIndex + 1:00}";
        SceneManager.LoadScene(sceneName);
    }
}
