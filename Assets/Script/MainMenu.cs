using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject quitButton;

    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (quitButton != null)
            quitButton.SetActive(false);
#endif

        if (continueButton != null)
            continueButton.interactable = SaveManager.TryGetContinueLevel(out _);
    }

    public void Play() => ChooseLevel();

    // The existing Play button is wired to this method.
    public void NewGame() => Play();

    public void ContinueGame()
    {
        if (SceneLoader.IsLoading || !SaveManager.TryGetContinueLevel(out int levelIndex))
            return;

        SoundManager.Instance?.PlayButtonClick();
        GameManager.LoadLevel(levelIndex);
    }

    public void ChooseLevel()
    {
        if (SceneLoader.IsLoading)
            return;

        SoundManager.Instance?.PlayButtonClick();
        SceneLoader.Load(SceneNames.Choose);
    }

    public void Exit()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        SoundManager.Instance?.PlayButtonClick();
        Application.Quit();
#endif
    }

    public void Setting()
    {
        SoundManager.Instance?.PlayButtonClick();
        SceneLoader.Load(SceneNames.Setting);
    }

    public void ReplayButoon()
    {
        SoundManager.Instance?.PlayButtonClick();
        GameManager.Instance?.ReplayLevel();
    }

    public void Menu()
    {
        SoundManager.Instance?.PlayButtonClick();
        SceneLoader.Load(SceneNames.MainMenu);
    }
}
