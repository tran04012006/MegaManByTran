using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossEndingDialogue : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button nextButton;

    [Header("Audio")]
    [SerializeField] private AudioSource typingSource;

    [Header("Typing Settings")]
    [SerializeField, Min(0.01f)]
    private float typingSpeed = 0.035f;

    [TextArea(2, 5)]
    [SerializeField] private string[] sentences =
    {
        "I'm not dead yet, Mega Man... I'll return and have my revenge!"
    };

    private bool isPlaying;
    private bool nextPressed;

    private void Awake()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
            nextButton.onClick.AddListener(Next);
    }

    public IEnumerator PlayDialogue()
    {
        if (isPlaying || !isActiveAndEnabled)
            yield break;

        if (dialoguePanel == null ||
            dialogueText == null ||
            nextButton == null)
        {
            yield break;
        }

        isPlaying = true;
        nextPressed = false;

        dialoguePanel.SetActive(true);
        nextButton.Select();

        WaitForSecondsRealtime characterDelay =
            new WaitForSecondsRealtime(typingSpeed);

        foreach (string sentence in sentences)
        {
            if (nextPressed || !isPlaying)
                break;

            dialogueText.text = sentence;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();

            if (typingSource != null)
                typingSource.Play();

            int totalCharacters =
                dialogueText.textInfo.characterCount;

            for (int i = 1; i <= totalCharacters; i++)
            {
                if (nextPressed || !isPlaying)
                    break;

                dialogueText.maxVisibleCharacters = i;

                if (i < totalCharacters)
                    yield return characterDelay;
            }

            if (typingSource != null)
                typingSource.Stop();

            if (nextPressed || !isPlaying)
                break;

            dialogueText.maxVisibleCharacters = int.MaxValue;
        }

        yield return new WaitUntil(
            () => nextPressed || !isPlaying
        );

        CloseDialogue();
    }

    public void Next()
    {
        if (!isPlaying || nextPressed)
            return;

        nextPressed = true;

        if (typingSource != null)
            typingSource.Stop();

        SoundManager.Instance?.PlayButtonClick();
    }

    private void CloseDialogue()
    {
        isPlaying = false;

        if (typingSource != null)
            typingSource.Stop();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void OnDisable()
    {
        CloseDialogue();
    }

    private void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(Next);
    }
}