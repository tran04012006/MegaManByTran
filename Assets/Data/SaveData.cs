using System;

[Serializable]
public class SaveData
{
    public int version = SaveManager.CurrentVersion;
    public bool hasStartedGame;
    public bool hasCompletedGame;
    public int currentLevel;
    public int highestUnlockedLevel;
    public int[] highScores = new int[SaveManager.LevelCount];
}
