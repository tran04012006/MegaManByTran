using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject story;
    public GameObject closeStory;

    [SerializeField] private Button continueButton;

    private void Start()
    {
        if (story != null)
            story.SetActive(false);
        if (closeStory != null)
            closeStory.SetActive(false);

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
        SoundManager.Instance?.PlayButtonClick();
        Application.Quit();
    }

    public void Setting()
    {
        SoundManager.Instance?.PlayButtonClick();
        SceneLoader.Load(SceneNames.Setting);
    }

    public void Story()
    {
        SoundManager.Instance?.PlayButtonClick();
        if (story != null)
            story.SetActive(true);
        if (closeStory != null)
            closeStory.SetActive(true);
    }

    public void CloseStory()
    {
        SoundManager.Instance?.PlayButtonClick();
        if (story != null)
            story.SetActive(false);
        if (closeStory != null)
            closeStory.SetActive(false);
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
