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
    [SerializeField, Min(0.01f)] private float typingSpeed = 0.035f;

    [TextArea(2, 5)]
    [SerializeField] private string[] sentences =
    {
        "You think you've defeated me?",
        "I'm not dead yet, Mega Man.",
        "I'll return... and have my revenge!"
    };

    private bool isPlaying;
    private bool nextPressed;
    private bool isTyping;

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

        if (dialoguePanel == null || dialogueText == null || nextButton == null ||
            !nextButton.enabled || !nextButton.interactable)
        {
            Debug.LogWarning("Boss ending dialogue needs a panel, text and an interactable Next button.", this);
            yield break;
        }

        isPlaying = true;
        dialoguePanel.SetActive(true);
        nextButton.Select();
        WaitForSecondsRealtime characterDelay = new WaitForSecondsRealtime(typingSpeed);

        foreach (string sentence in sentences)
        {
            nextPressed = false;
            isTyping = true;
            dialogueText.text = sentence;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();

            if (typingSource != null)
                typingSource.Play();

            int totalCharacters = dialogueText.textInfo.characterCount;
            for (int i = 1; i <= totalCharacters && isPlaying && !nextPressed; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                if (i < totalCharacters)
                    yield return characterDelay;
            }

            if (!isPlaying)
                yield break;

            dialogueText.maxVisibleCharacters = int.MaxValue;
            if (typingSource != null)
                typingSource.Stop();

            isTyping = false;
            nextPressed = false;
            yield return new WaitUntil(() => nextPressed || !isPlaying);

            if (!isPlaying)
                yield break;
        }

        CloseDialogue();
    }

    public void Next()
    {
        if (!isPlaying || nextPressed)
            return;

        nextPressed = true;
        if (!isTyping)
            SoundManager.Instance?.PlayButtonClick();
    }

    private void CloseDialogue()
    {
        isPlaying = false;
        isTyping = false;
        nextPressed = false;

        if (typingSource != null)
            typingSource.Stop();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void OnDisable() => CloseDialogue();

    private void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(Next);
    }
}
