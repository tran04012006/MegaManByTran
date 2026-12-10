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

    [SerializeField, Min(0f)]
    private float holdDuration = 1.5f;

    [TextArea(2, 5)]
    [SerializeField] private string[] sentences =
    {
        "I'm not dead yet, Mega Man... I'll return and have my revenge!"
    };

    private bool isPlaying;

    private void Awake()
    {
        if (nextButton != null)
            nextButton.gameObject.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public IEnumerator PlayDialogue()
    {
        if (isPlaying || !isActiveAndEnabled)
            yield break;

        if (dialoguePanel == null || dialogueText == null)
            yield break;

        isPlaying = true;

        dialoguePanel.SetActive(true);

        // Hide Next button permanently.
        if (nextButton != null)
            nextButton.gameObject.SetActive(false);

        WaitForSecondsRealtime characterDelay =
            new WaitForSecondsRealtime(typingSpeed);

        foreach (string sentence in sentences)
        {
            if (!isPlaying)
                yield break;

            dialogueText.text = sentence;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();

            int totalCharacters =
                dialogueText.textInfo.characterCount;

            if (typingSource != null)
                typingSource.Play();

            // Display each character.
            for (int i = 1; i <= totalCharacters; i++)
            {
                if (!isPlaying)
                    yield break;

                dialogueText.maxVisibleCharacters = i;

                if (i < totalCharacters)
                    yield return characterDelay;
            }

            dialogueText.maxVisibleCharacters = int.MaxValue;

            if (typingSource != null)
                typingSource.Stop();

            // Give the player time to read.
            if (holdDuration > 0f)
            {
                yield return new WaitForSecondsRealtime(
                    holdDuration
                );
            }
        }

        // Finish automatically.
        CloseDialogue();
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
}