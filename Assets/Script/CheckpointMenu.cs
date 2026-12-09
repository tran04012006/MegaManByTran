using UnityEngine;
using UnityEngine.UI;

public class CheckpointMenu : MonoBehaviour
{

    public Text number;
    public Text level;
    [SerializeField] private Text highScoreText;

    private void Start()
    {

        GameManager game = GameManager.Instance;
        if (game == null)
            return;

        number.text = game.score.ToString();
        level.text = game.level[game.numberOfScene];
        ShowHighScore(game);
    }

    private void ShowHighScore(GameManager game)
    {
        if (highScoreText == null)
            return;

        int highScore = SaveManager.Load().highScores[game.numberOfScene];
        highScoreText.text = $"High score: {highScore}";
        if (!game.ProgressSaved)
            highScoreText.text += "\nSave failed. Press Level Select to retry.";
    }

    public void Next()
    {
        SoundManager.Instance?.PlayButtonClick();
        GameManager game = GameManager.Instance;
        if (game == null)
            return;

        game.Next();
        if (!game.ProgressSaved)
            ShowHighScore(game);
    }

    public void Replay()
    {
        SoundManager.Instance?.PlayButtonClick();
        if (GameManager.Instance != null)
            GameManager.Instance.ReplayLevel();
    }

    public void MainMenu()
{
    SoundManager.Instance?.PlayButtonClick();

    SceneLoader.Load(SceneNames.MainMenu);
}
}
