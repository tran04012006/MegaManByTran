using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TutorialTrigger : MonoBehaviour
{
    [Serializable]
    public class TutorialStep
    {
        [TextArea(2, 4)] public string message;
        public KeyCode[] requiredKeys;
        public bool requireAllKeys;
    }

    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private Type typewriter;

    [Header("Tutorial Completion")]
    [SerializeField] private TutorialCompletion tutorialCompletion;

    [Header("Tutorial Settings")]
    [SerializeField, Min(0f)] private float transitionDelay = 0.3f;

    [Header("Tutorial Steps")]
    [SerializeField] private TutorialStep[] steps =
    {
        new TutorialStep { message = "Press A or D to move.", requiredKeys = new[] { KeyCode.A, KeyCode.D } },
        new TutorialStep { message = "Press W to jump.", requiredKeys = new[] { KeyCode.W } },
        new TutorialStep { message = "Press SPACE to shoot enemies.", requiredKeys = new[] { KeyCode.Space } }
    };

    private bool hasTriggered;
    private Coroutine tutorial;
    private Coroutine typing;

    private void Start()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !isActiveAndEnabled || PauseManager.IsGameplaySuspended)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.dead)
            return;

        if (tutorialPanel == null || typewriter == null ||
            typewriter.TypingSource == null || typewriter.textMeshPro == null)
        {
            Debug.LogError("Tutorial references are missing.", this);
            return;
        }

        hasTriggered = true;
        tutorial = StartCoroutine(PlayTutorial(player));
    }

    private IEnumerator PlayTutorial(PlayerController player)
    {
        tutorialPanel.SetActive(true);

        // Let Type.Start initialize the typing audio.
        yield return null;

        foreach (TutorialStep step in steps ?? Array.Empty<TutorialStep>())
        {
            if (!CanContinue(player))
                break;
            if (step?.requiredKeys == null || step.requiredKeys.Length == 0)
                continue;

            typing = StartCoroutine(typewriter.TypeSentence(step.message ?? string.Empty));
            var pressed = new bool[step.requiredKeys.Length];
            int remaining = pressed.Length;
            while (CanContinue(player))
            {
                if (!PauseManager.IsGameplaySuspended && !PauseManager.IsHitStopped &&
                    KeyboardNavigation.LastUIInputFrame != Time.frameCount &&
                    ReadStepInput(step, pressed, ref remaining))
                    break;

                yield return null;
            }

            ClearStep();
            if (!CanContinue(player))
                break;

            // Read input from a later frame for the next step.
            yield return null;
            for (float elapsed = 0f; elapsed < transitionDelay && CanContinue(player); elapsed += Time.deltaTime)
                yield return null;
        }

        FinishTutorial();
        if (CanContinue(player))
            tutorialCompletion?.MarkTutorialCompleted();
    }

    private static bool ReadStepInput(TutorialStep step, bool[] pressed, ref int remaining)
    {
        for (int i = 0; i < pressed.Length; i++)
        {
            if (pressed[i] || !Input.GetKeyDown(step.requiredKeys[i]))
                continue;

            pressed[i] = true;
            remaining--;
            if (!step.requireAllKeys || remaining == 0)
                return true;
        }

        return false;
    }

    private static bool CanContinue(PlayerController player) =>
        player != null && !player.dead && !SceneLoader.IsLoading;

    private void ClearStep()
    {
        if (typing != null)
        {
            StopCoroutine(typing);
            typing = null;
        }

        if (typewriter == null)
            return;

        if (typewriter.TypingSource != null)
            typewriter.TypingSource.Stop();

        if (typewriter.textMeshPro != null)
            typewriter.textMeshPro.text = "";

        typewriter.finish = true;
    }

    private void FinishTutorial()
    {
        ClearStep();
        tutorial = null;
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    private void OnDisable()
    {
        if (tutorial == null)
            return;

        StopCoroutine(tutorial);
        FinishTutorial();
    }
}
