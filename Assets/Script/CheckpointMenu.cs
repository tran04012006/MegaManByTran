using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CheckpointMenu : MonoBehaviour
{
    private AudioSource audioSource;

    public AudioClip audioClip;
    public AudioClip press;
    public Text number;
    public Text level;
    [SerializeField] private Text highScoreText;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = true;
        audioSource.Play();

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
            highScoreText.text += "\nSave failed. Select Next to retry.";
    }

    public void Next()
    {
        audioSource.PlayOneShot(press);
        GameManager game = GameManager.Instance;
        if (game == null)
            return;

        game.Next();
        if (!game.ProgressSaved)
            ShowHighScore(game);
    }

    public void Replay()
    {
        audioSource.PlayOneShot(press);
        if (GameManager.Instance != null)
            GameManager.Instance.ReplayLevel();
    }

    public void MainMenu()
    {
        audioSource.PlayOneShot(press);
        SceneManager.LoadScene("MainMenu");
    }
}
