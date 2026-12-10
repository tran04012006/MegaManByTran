using UnityEngine;

public class ScoreUpdate : MonoBehaviour
{
    public ScoreUI scoreUI;

    public static ScoreUpdate Instance;

    private GameManager gameManager;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        BindGameManager();
    }

    private void Start()
    {
        BindGameManager();
    }

    private void BindGameManager()
    {
        GameManager current = GameManager.Instance;

        if (current == null)
            return;

        if (gameManager != current)
        {
            UnbindGameManager();

            gameManager = current;
            gameManager.onScoreChange += UpdateScore;
        }

        UpdateScore(gameManager.score);
    }

    private void OnDisable()
    {
        UnbindGameManager();
    }

    private void UnbindGameManager()
    {
        if (gameManager != null)
        {
            gameManager.onScoreChange -= UpdateScore;
        }

        gameManager = null;
    }

    private void OnDestroy()
    {
        UnbindGameManager();

        if (Instance == this)
            Instance = null;
    }

    public void UpdateScore(int totalScore)
    {
        if (scoreUI == null)
            return;

        scoreUI.SetScore(totalScore);
    }
}
