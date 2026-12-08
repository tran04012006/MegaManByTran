using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TutorialTrigger : MonoBehaviour
{
    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private Type typewriter;

    [Header("Tutorial Messages")]
    [TextArea(2, 4)]
    [SerializeField] private string[] sentences =
    {
        "Use A and D to move. Use W and S to climb ladders.",
        "Press W to jump over obstacles.",
        "Press SPACE to shoot enemies."
    };

    [Header("Tutorial Settings")]
    [SerializeField, Min(0f)] private float displayDuration = 3f;

    private bool hasTriggered;
    private Coroutine tutorial;

    private void Start()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player") || tutorialPanel == null || typewriter == null)
            return;

        hasTriggered = true;
        tutorial = StartCoroutine(PlayTutorial());
    }

    private IEnumerator PlayTutorial()
    {
        tutorialPanel.SetActive(true);

        // Let Type.Start initialize the typing audio when the panel opens.
        yield return null;

        foreach (string sentence in sentences)
        {
            yield return typewriter.TypeSentence(sentence);
            yield return new WaitForSeconds(displayDuration);
        }

        tutorialPanel.SetActive(false);
        tutorial = null;
    }

    private void OnDisable()
    {
        if (tutorial == null)
            return;

        StopCoroutine(tutorial);
        tutorial = null;
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }
}
