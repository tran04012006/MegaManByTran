using System;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    public const int LevelCount = 3;
    public const int CurrentVersion = 1;

#if UNITY_WEBGL && !UNITY_EDITOR
    private const string ProgressKey = "GameProgress";
#else
    private static string SavePath => Path.Combine(Application.persistentDataPath, "GameProgress.json");
#endif

    public static SaveData Load()
    {
        try
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!PlayerPrefs.HasKey(ProgressKey))
                return new SaveData();
            string json = PlayerPrefs.GetString(ProgressKey);
#else
            string path = SavePath;
            if (!File.Exists(path))
                return new SaveData();
            string json = File.ReadAllText(path);
#endif
            var data = new SaveData { version = 0, highScores = null };
            JsonUtility.FromJsonOverwrite(json, data);
            if (data.version != CurrentVersion ||
                data.currentLevel < 0 || data.highestUnlockedLevel < data.currentLevel ||
                data.highestUnlockedLevel >= LevelCount ||
                data.highScores == null || data.highScores.Length != LevelCount ||
                Array.Exists(data.highScores, score => score < 0) ||
                (data.hasCompletedGame && (!data.hasStartedGame || data.currentLevel != LevelCount - 1)) ||
                (!data.hasStartedGame && data.highestUnlockedLevel != 0))
            {
                throw new InvalidDataException("Invalid game progress.");
            }

            return data;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not load game progress: {exception.Message}");
            return new SaveData();
        }
    }

    private static bool Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.SetString(ProgressKey, json);
            PlayerPrefs.Save();
#else
            string path = SavePath;
            string temporaryPath = path + ".tmp";
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temporaryPath, json);
            if (File.Exists(path))
                File.Replace(temporaryPath, path, null);
            else
                File.Move(temporaryPath, path);
#endif
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not save game progress: {exception.Message}");
            return false;
        }
    }

    public static bool NewGame()
    {
        return Save(new SaveData
        {
            hasStartedGame = true,
            highScores = Load().highScores
        });
    }

    public static bool TryGetContinueLevel(out int levelIndex)
    {
        SaveData data = Load();
        levelIndex = data.currentLevel;
        return data.hasStartedGame && !data.hasCompletedGame;
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex >= 0 && levelIndex < LevelCount && levelIndex <= Load().highestUnlockedLevel;
    }

    public static bool CompleteLevel(int levelIndex, int score)
    {
        return CompleteLevel(levelIndex, score, out _);
    }

    internal static bool CompleteLevel(int levelIndex, int score, out int newlyUnlockedLevel)
    {
        newlyUnlockedLevel = -1;
        SaveData data = Load();
        if (levelIndex < 0 || levelIndex > data.highestUnlockedLevel)
            return false;

        int previouslyUnlockedLevel = data.highestUnlockedLevel;
        data.hasStartedGame = true;
        data.highScores[levelIndex] = Mathf.Max(data.highScores[levelIndex], score);
        if (levelIndex == LevelCount - 1)
        {
            data.hasCompletedGame = true;
        }
        else
        {
            int nextLevel = levelIndex + 1;
            data.currentLevel = Mathf.Max(data.currentLevel, nextLevel);
            data.highestUnlockedLevel = Mathf.Max(data.highestUnlockedLevel, nextLevel);
        }

        if (!Save(data))
            return false;

        if (data.highestUnlockedLevel > previouslyUnlockedLevel)
            newlyUnlockedLevel = data.highestUnlockedLevel;

        return true;
    }
}
