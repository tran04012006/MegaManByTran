public static class SceneNames
{
    public const string Welcome = "Welcome";
    public const string MainMenu = "MainMenu";
    public const string Setting = "Setting";
    public const string Choose = "Choose";
    public const string Story = "Story";
    public const string Replay = "Replay";
    public const string Checkpoint = "Checkpoint";

    public const string Level01 = "Level01";
    public const string Level02 = "Level02";
    public const string Level03 = "Level03";

    public static string GetLevel(int levelIndex)
    {
        switch (levelIndex)
        {
            case 0:
                return Level01;

            case 1:
                return Level02;

            case 2:
                return Level03;

            default:
                return null;
        }
    }
}