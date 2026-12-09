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
    [SerializeField]
    private LevelEntry[] levelEntries =
        System.Array.Empty<LevelEntry>();

    [SerializeField] private GameObject allStagesCleared;

    private bool isLoading;

    private void Start()
    {
        RefreshLevelButtons();
    }

    public void RefreshLevelButtons()
    {
        SaveData data = SaveManager.Load();

        if (GameManager.Instance != null)
            GameManager.Instance.ConsumeNewlyUnlockedLevel();

        for (int i = 0;
             i < levelEntries.Length &&
             i < data.highScores.Length;
             i++)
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

    private void SetButtonState(
        LevelEntry entry,
        int levelIndex,
        SaveData data)
    {
        bool isUnlocked =
            levelIndex <= data.highestUnlockedLevel;

        bool isCompleted =
            levelIndex < data.highestUnlockedLevel ||
            data.hasCompletedGame;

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
                    : new Color(
                        0.15f,
                        0.15f,
                        0.15f,
                        0.6f
                    );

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

    private void SelectLevel(
        int levelIndex,
        GameObject buttonPos)
    {
        if (isLoading ||
            SceneLoader.IsLoading ||
            !SaveManager.IsLevelUnlocked(levelIndex))
        {
            return;
        }

        isLoading = true;

        SoundManager.Instance?.PlayButtonClick();

        StartCoroutine(
            LoadLevel(levelIndex, buttonPos)
        );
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