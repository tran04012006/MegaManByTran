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

    private bool levelCompleted;
    public bool ProgressSaved { get; private set; }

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
            levelCompleted = false;
            ProgressSaved = false;
        }

        onScoreChange?.Invoke(score);
    }

    public bool CompleteCurrentLevel()
    {
        if (levelCompleted || numberOfScene < 0 || numberOfScene >= level.Length ||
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
        if (levelCompleted)
            return;

        score += amount;
        onScoreChange?.Invoke(score);
    }

    public void minusScore(int amount)
    {
        if (levelCompleted)
            return;

        score = Mathf.Max(0, score - amount);
        onScoreChange?.Invoke(score);
        if (score == 0)
            gameOver();
    }

    public void gameOver()
    {
        isGameOver = true;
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
            SceneManager.LoadScene("MainMenu");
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
