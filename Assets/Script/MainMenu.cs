using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    public GameObject story;
    public GameObject closeStory;
    
    [SerializeField] private Button continueButton;

    private void Start()
    {
        closeStory.SetActive(false); //ban dau thi tat nut nay
        story.SetActive(false); //ban dau thi xoa story
        if (continueButton != null)
            continueButton.interactable = SaveManager.TryGetContinueLevel(out _);
    }

    // khai bao story xong thi ko can getcomponent, vi ta chi can thao tac tren GameObject
    // ta chi getcomponent khi can lay mot component cua gameobject
    // vi du, neu A co a1,a2,a3, ta can a1 thi getcomponent, neu chi can A thi ko can getcomponent
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Play()
    {
        NewGame();
    }

    public void NewGame()
{
    if (SceneLoader.IsLoading)
        return;

    SoundManager.Instance?.PlayButtonClick();

    if (SaveManager.NewGame())
    {
        SceneLoader.Load(SceneNames.Story);
    }
}

    public void ContinueGame()
    {
        if (!SaveManager.TryGetContinueLevel(out int levelIndex))
            return;

        SoundManager.Instance?.PlayButtonClick();
        GameManager.LoadLevel(levelIndex);
    }

   public void ChooseLevel()
{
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
        Debug.Log("Story");
        //tim trong tat ca GameObject dang active trong scene, cai nao co tag la story
        //thi gan cai do vao story
        if (story.activeSelf == false)
        {
            //neu story dang active (co dau tick) thi dat no lai thanh false
            story.SetActive(true);
            closeStory.SetActive(true);
        }
        
    }

    public void CloseStory()
    {
        SoundManager.Instance?.PlayButtonClick();
        if (story.activeSelf == true)
        {
            //neu story dang active (co dau tick) thi dat no lai thanh false
            story.SetActive(false);
            closeStory.SetActive(false);

        }
    }

	public void ReplayButoon()
{
    SoundManager.Instance?.PlayButtonClick();

    if (GameManager.Instance != null)
    {
        GameManager.Instance.ReplayLevel();
    }
}

    public void Menu()
{
    SoundManager.Instance?.PlayButtonClick();

    SceneLoader.Load(SceneNames.MainMenu);
}
    
}
