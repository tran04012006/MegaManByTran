using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialCompletion : MonoBehaviour
{
    [Header("First Enemy")]
    [SerializeField] private EnemyController firstEnemy;

    [Header("Completion UI")]
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI completionText;
    [SerializeField] private string message = "NOW YOU'RE READY TO FIGHT!";

    [Header("Audio")]
    [SerializeField] private AudioClip completionSound;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float appearDuration = 0.3f;
    [SerializeField, Min(0f)] private float displayDuration = 3f;
    [SerializeField, Min(0f)] private float fadeDuration = 0.6f;
    [SerializeField, Min(0f)] private float typingSpeed = 0.035f;

    private bool tutorialCompleted;
    private bool enemyDefeated;
    private bool hasShown;

    private void Awake()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (firstEnemy != null)
            firstEnemy.HPEnemyChange += OnEnemyHPChanged;
    }

    private void OnDisable()
    {
        if (firstEnemy != null)
            firstEnemy.HPEnemyChange -= OnEnemyHPChanged;

        StopAllCoroutines();
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    public void MarkTutorialCompleted()
    {
        tutorialCompleted = true;
        TryShowCompletion();
    }

    private void OnEnemyHPChanged(float hp)
    {
        if (hp > 0f)
            return;

        enemyDefeated = true;
        TryShowCompletion();
    }

    private void TryShowCompletion()
    {
        if (hasShown || !tutorialCompleted || !enemyDefeated || SceneLoader.IsLoading ||
            SceneManager.GetActiveScene().name != SceneNames.Level01)
            return;

        if (completionPanel == null || canvasGroup == null || completionText == null)
        {
            Debug.LogError("Tutorial Completion references are missing.", this);
            return;
        }

        hasShown = true;
        StartCoroutine(ShowCompletion());
    }

    private IEnumerator ShowCompletion()
    {
        Transform panelTransform = completionPanel.transform;
        canvasGroup.alpha = 0f;
        panelTransform.localScale = Vector3.one * 0.7f;
        completionText.maxVisibleCharacters = 0;
        completionText.text = message;
        completionPanel.SetActive(true);
        completionText.outlineColor = Color.black;
        completionText.outlineWidth = 0.16f;
        completionText.ForceMeshUpdate();

        if (completionSound != null)
            SoundManager.Instance?.PlaySound(completionSound, false);

        for (float elapsed = 0f; elapsed < appearDuration; elapsed += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / appearDuration);
            canvasGroup.alpha = progress;
            panelTransform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1f, progress);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        panelTransform.localScale = Vector3.one;

        int characterCount = completionText.textInfo.characterCount;
        if (typingSpeed > 0f)
        {
            WaitForSeconds characterDelay = new WaitForSeconds(typingSpeed);
            for (int visible = 1; visible < characterCount; visible++)
            {
                completionText.maxVisibleCharacters = visible;
                yield return characterDelay;
            }
        }
        completionText.maxVisibleCharacters = characterCount;

        yield return new WaitForSeconds(displayDuration);

        for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.deltaTime)
        {
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        completionPanel.SetActive(false);
    }
}
