using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private AudioSource _audioSource;

    public GameObject story;
    public GameObject closeStory;
    
    public AudioClip background;
    public AudioClip press;
    [SerializeField] private Button continueButton;

    private void Start()
    {
        closeStory.SetActive(false); //ban dau thi tat nut nay
        story.SetActive(false); //ban dau thi xoa story
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = background;
        _audioSource.loop = true;
        _audioSource.Play();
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
        _audioSource.PlayOneShot(press);
        if (SaveManager.NewGame())
            SceneManager.LoadScene("Story");
    }

    public void ContinueGame()
    {
        if (!SaveManager.TryGetContinueLevel(out int levelIndex))
            return;

        _audioSource.PlayOneShot(press);
        GameManager.LoadLevel(levelIndex);
    }

    public void ChooseLevel()
    {
        _audioSource.PlayOneShot(press);
        SceneManager.LoadScene("Choose");
    }

    public void Exit()
    {        
        _audioSource.PlayOneShot(press);        
        Application.Quit();

    }

    public void Setting()
    {
        _audioSource.PlayOneShot(press);        
        SceneManager.LoadScene("Setting");
        //chuyen sang scene Setting
    }
    
    public void Story()
    {
        _audioSource.PlayOneShot(press);        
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
        _audioSource.PlayOneShot(press);
        if (story.activeSelf == true)
        {
            //neu story dang active (co dau tick) thi dat no lai thanh false
            story.SetActive(false);
            closeStory.SetActive(false);

        }
    }

	public void ReplayButoon()
    {
        _audioSource.PlayOneShot(press);
        string scene = GameManager.Instance.currentScene;
        SceneManager.LoadScene(scene);
    }

    public void Menu()
    {
        _audioSource.PlayOneShot(press);
        SceneManager.LoadScene("MainMenu");
    }
    
}
