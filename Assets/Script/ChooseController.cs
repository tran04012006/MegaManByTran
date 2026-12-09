using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChooseController : MonoBehaviour
{
    [Header("Selection Animation")]
    public GameObject chosen;

    [SerializeField, Min(0f)]
    private float selectionDuration = 1f;

    [System.Serializable]
    private struct LevelEntry
    {
        public Button button;
        public GameObject completedIcon;
    }

    [Header("Level Progress")]
    [SerializeField] private LevelEntry[] levelEntries = new LevelEntry[6];
    [SerializeField] private GameObject allStagesCleared;

    [Header("Locked Level Appearance")]
    [SerializeField, Range(0f, 1f)] private float lockedOpacity = 0.65f;

    [Header("Coming Soon")]
    [SerializeField] private Text comingSoonText;
    [SerializeField, Min(0.1f)] private float messageDuration = 3f;

    private Coroutine messageCoroutine;
    private bool isLoading;

    private void Start()
    {
        if (comingSoonText != null)
        {
            comingSoonText.raycastTarget = false;
            comingSoonText.gameObject.SetActive(false);
        }

        RefreshLevelButtons();
    }

    public void RefreshLevelButtons()
    {
        SaveData data = SaveManager.Load();

        if (GameManager.Instance != null)
            GameManager.Instance.ConsumeNewlyUnlockedLevel();

        for (int i = 0; i < levelEntries.Length; i++)
        {
            SetButtonState(levelEntries[i], i, data);
        }

        if (allStagesCleared != null)
        {
            allStagesCleared.SetActive(
                data.hasCompletedGame
            );
        }
    }

    private static bool IsLevelUnlocked(int levelIndex, SaveData data)
    {
        if (levelIndex < 0)
            return false;

        if (levelIndex < SaveManager.LevelCount)
            return levelIndex <= data.highestUnlockedLevel;

        return levelIndex == SaveManager.LevelCount && data.hasCompletedGame;
    }

    private void SetButtonState(
        LevelEntry entry,
        int levelIndex,
        SaveData data)
    {
        bool isUnlocked = IsLevelUnlocked(levelIndex, data);
        bool isCompleted = levelIndex < SaveManager.LevelCount &&
                           (levelIndex < data.highestUnlockedLevel || data.hasCompletedGame);

        // Configure level button
        if (entry.button != null)
        {
            entry.button.transition =
                Selectable.Transition.None;

            entry.button.interactable = isUnlocked;

            if (entry.button.targetGraphic != null)
            {
                entry.button.targetGraphic.color =
                    isUnlocked
                    ? Color.clear
                    : new Color(0f, 0f, 0f, lockedOpacity);

                entry.button.targetGraphic.raycastTarget = true;
            }
        }

        // Show completed GameObject
        if (entry.completedIcon != null)
        {
            entry.completedIcon.SetActive(isCompleted);

            foreach (Graphic graphic in
                entry.completedIcon
                    .GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }
        }
    }

    public void Level1(GameObject buttonPos)
    {
        SelectLevel(0, buttonPos);
    }

    public void Level2(GameObject buttonPos)
    {
        SelectLevel(1, buttonPos);
    }

    public void Level3(GameObject buttonPos)
    {
        SelectLevel(2, buttonPos);
    }

    public void Level4(GameObject buttonPos) => SelectLevel(3, buttonPos);
    public void Level5(GameObject buttonPos) => SelectLevel(4, buttonPos);
    public void Level6(GameObject buttonPos) => SelectLevel(5, buttonPos);

    private void SelectLevel(
        int levelIndex,
        GameObject buttonPos)
    {
        if (isLoading || SceneLoader.IsLoading || !IsLevelUnlocked(levelIndex, SaveManager.Load()))
            return;

        SoundManager.Instance?.PlayButtonClick();

        if (levelIndex >= SaveManager.LevelCount)
        {
            ShowComingSoon(levelIndex + 1);
            return;
        }

        isLoading = true;
        StartCoroutine(LoadLevel(levelIndex, buttonPos));
    }

    private void ShowComingSoon(int levelNumber)
    {
        if (comingSoonText == null)
            return;

        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(ComingSoonRoutine(levelNumber));
    }

    private IEnumerator ComingSoonRoutine(int levelNumber)
    {
        comingSoonText.text = $"Level {levelNumber} is currently under development. Coming soon!";
        comingSoonText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(messageDuration);

        comingSoonText.gameObject.SetActive(false);
        messageCoroutine = null;
    }

    private IEnumerator LoadLevel(
        int levelIndex,
        GameObject buttonPos)
    {
        GameObject selection = null;

        if (chosen != null && buttonPos != null)
        {
            selection = Instantiate(
                chosen,
                buttonPos.transform.position,
                Quaternion.identity
            );

            if (selection.TryGetComponent(
                out Animator animator))
            {
                animator.updateMode =
                    AnimatorUpdateMode.UnscaledTime;
            }
        }

        yield return new WaitForSecondsRealtime(
            selectionDuration
        );

        if (levelIndex == 0)
        {
            SceneLoader.Load(SceneNames.Story);
        }
        else
        {
            GameManager.LoadLevel(levelIndex);
        }

        if (selection != null && !SceneLoader.IsLoading)
        {
            Destroy(selection);
        }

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
