using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseController : MonoBehaviour
{
    public GameObject chosen;
    public AudioClip _audioClip;
    public AudioClip press;
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    private AudioSource audioSource;
    private bool isLoading;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = _audioClip;
        audioSource.loop = true;
        audioSource.Play();

        int highestUnlockedLevel = SaveManager.Load().highestUnlockedLevel;
        SetButtonState(level1Button, 0, highestUnlockedLevel);
        SetButtonState(level2Button, 1, highestUnlockedLevel);
        SetButtonState(level3Button, 2, highestUnlockedLevel);
    }

    private static void SetButtonState(Button button, int levelIndex, int highestUnlockedLevel)
    {
        if (button == null)
            return;

        button.interactable = levelIndex <= highestUnlockedLevel;
        if (button.TryGetComponent(out Image image) && !button.interactable)
            image.color = new Color(0.12f, 0.12f, 0.16f, 0.55f);
    }

    public void Level1(GameObject buttonPos) => SelectLevel(0, buttonPos);
    public void Level2(GameObject buttonPos) => SelectLevel(1, buttonPos);
    public void Level3(GameObject buttonPos) => SelectLevel(2, buttonPos);

    private void SelectLevel(int levelIndex, GameObject buttonPos)
    {
        if (isLoading ||
    SceneLoader.IsLoading ||
    !SaveManager.IsLevelUnlocked(levelIndex))
{
    return;
}

        isLoading = true;
        audioSource.PlayOneShot(press);
        StartCoroutine(LoadLevel(levelIndex, buttonPos));
    }

    private IEnumerator LoadLevel(int levelIndex, GameObject buttonPos)
    {
        if (chosen != null && buttonPos != null)
            Instantiate(chosen, buttonPos.transform.position, Quaternion.identity);

        yield return new WaitForSeconds(1f);
        GameManager.LoadLevel(levelIndex);
        isLoading = false;
    }

   public void Back()
{
    audioSource.PlayOneShot(press);

    SceneLoader.Load(SceneNames.MainMenu);
}
}
