using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Read the cursor's UI hit after CursorManager updates it in LateUpdate.
[DefaultExecutionOrder(10)]
public class ChooseController : MonoBehaviour
{
    [Header("Selection Animation")]
    public GameObject chosen;

    [SerializeField, Min(0f)]
    private float selectionDuration = 1f;

    [Header("Choose Frame")]
    [SerializeField] private GameObject chooseFrame;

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

    [SerializeField, Min(0.1f)]
    private float messageDuration = 3f;

    [SerializeField, Min(0.05f)]
    private float blinkInterval = 0.4f;

    private Coroutine messageCoroutine;
    private bool isLoading;
    private RectTransform chooseFrameRect;

    private void Start()
    {
        if (comingSoonText != null)
        {
            comingSoonText.raycastTarget = false;
            comingSoonText.gameObject.SetActive(false);
        }

        if (chooseFrame != null)
        {
            chooseFrameRect = chooseFrame.GetComponent<RectTransform>();
            foreach (Graphic graphic in chooseFrame.GetComponentsInChildren<Graphic>(true))
                graphic.raycastTarget = false;

            chooseFrame.SetActive(false);
        }

        RefreshLevelButtons();
    }

    private void LateUpdate()
    {
        if (chooseFrameRect == null)
            return;

        if (SceneLoader.IsLoading)
        {
            chooseFrame.SetActive(false);
            return;
        }

        if (isLoading)
            return;

        Button targetButton;
        if (KeyboardNavigation.IsKeyboardMode)
        {
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            targetButton = selected != null ? selected.GetComponent<Button>() : null;
        }
        else
        {
            targetButton = CursorManager.Instance?.HoveredSelectable as Button;
        }

        if (targetButton != null && targetButton.transform is RectTransform target)
        {
            foreach (LevelEntry entry in levelEntries)
            {
                if (entry.button == targetButton)
                {
                    ShowChooseFrame(target);
                    return;
                }
            }
        }

        chooseFrame.SetActive(false);
    }

    private void ShowChooseFrame(RectTransform target)
    {
        if (chooseFrameRect == null)
            return;

        if (chooseFrameRect.parent != target)
        {
            chooseFrameRect.SetParent(target, false);
            chooseFrameRect.anchorMin = Vector2.zero;
            chooseFrameRect.anchorMax = Vector2.one;
            chooseFrameRect.pivot = new Vector2(0.5f, 0.5f);
            chooseFrameRect.anchoredPosition3D = Vector3.zero;
            chooseFrameRect.sizeDelta = Vector2.zero;
            chooseFrameRect.localScale = Vector3.one;
            chooseFrameRect.localRotation = Quaternion.identity;
            chooseFrameRect.SetAsLastSibling();
        }

        chooseFrame.SetActive(true);
    }

    private void OnDisable()
    {
        if (chooseFrame != null)
            chooseFrame.SetActive(false);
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
        if (buttonPos != null && buttonPos.transform is RectTransform target)
            ShowChooseFrame(target);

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
        comingSoonText.text = "COMING SOON";
        comingSoonText.gameObject.SetActive(true);
        comingSoonText.enabled = true;

        float endTime = Time.unscaledTime + messageDuration;

        while (Time.unscaledTime < endTime)
        {
            comingSoonText.enabled = true;

            yield return new WaitForSecondsRealtime(
                Mathf.Min(
                    blinkInterval,
                    Mathf.Max(0f, endTime - Time.unscaledTime)
                )
            );

            if (Time.unscaledTime >= endTime)
                break;

            comingSoonText.enabled = false;

            yield return new WaitForSecondsRealtime(
                Mathf.Min(
                    blinkInterval,
                    Mathf.Max(0f, endTime - Time.unscaledTime)
                )
            );
        }

        comingSoonText.enabled = true;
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

        GameManager.LoadLevel(levelIndex);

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
