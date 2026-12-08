using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChooseController : MonoBehaviour
{
    [Header("Selection Animation")]
    public GameObject chosen;
    [SerializeField, Min(0f)] private float selectionDuration = 1f;

    [Header("Level Buttons")]
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    [Header("Level Completed Objects")]
    [SerializeField] private GameObject level1Done;
    [SerializeField] private GameObject level2Done;
    [SerializeField] private GameObject level3Done;

    private bool isLoading;

    private void Start() => RefreshLevelButtons();

    public void RefreshLevelButtons()
    {
        SaveData data = SaveManager.Load();
        SetButtonState(level1Button, level1Done, 0, data);
        SetButtonState(level2Button, level2Done, 1, data);
        SetButtonState(level3Button, level3Done, 2, data);
    }

    private static void SetButtonState(Button button, GameObject doneObject, int levelIndex, SaveData data)
    {
        bool isUnlocked = levelIndex <= data.highestUnlockedLevel;
        bool isCompleted = levelIndex < data.highestUnlockedLevel || data.hasCompletedGame;

        if (button != null)
        {
            button.transition = Selectable.Transition.None;
            button.interactable = isUnlocked;
        }

        if (doneObject != null)
            doneObject.SetActive(isCompleted);
    }

    public void Level1(GameObject buttonPos) => SelectLevel(0, buttonPos);
    public void Level2(GameObject buttonPos) => SelectLevel(1, buttonPos);
    public void Level3(GameObject buttonPos) => SelectLevel(2, buttonPos);

    private void SelectLevel(int levelIndex, GameObject buttonPos)
    {
        if (isLoading || SceneLoader.IsLoading || !SaveManager.IsLevelUnlocked(levelIndex))
            return;

        isLoading = true;
        SoundManager.Instance?.PlayButtonClick();
        StartCoroutine(LoadLevel(levelIndex, buttonPos));
    }

    private IEnumerator LoadLevel(int levelIndex, GameObject buttonPos)
    {
        GameObject selection = null;
        if (chosen != null && buttonPos != null)
        {
            selection = Instantiate(chosen, buttonPos.transform.position, Quaternion.identity);
            if (selection.TryGetComponent(out Animator animator))
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        yield return new WaitForSecondsRealtime(selectionDuration);

        if (levelIndex == 0)
            SceneLoader.Load(SceneNames.Story);
        else
            GameManager.LoadLevel(levelIndex);

        if (selection != null && !SceneLoader.IsLoading)
            Destroy(selection);
        isLoading = false;
    }

    public void Back()
    {
        if (isLoading || SceneLoader.IsLoading)
            return;

        SoundManager.Instance?.PlayButtonClick();
        SceneLoader.Load(SceneNames.MainMenu);
    }
}
