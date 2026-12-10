using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text valueText;
    [SerializeField] TMP_Text shadowText;

    [SerializeField] Color normalColor = Color.white;

    [SerializeField] Color flashColor =
        new Color(1f, 0.92f, 0.3f);

    private Coroutine flashRoutine;

    private int currentScore = -1;

    public void SetScore(int score)
    {
        if (valueText == null)
            return;

        bool scoreChanged = currentScore != score;
        currentScore = score;

        string formattedScore = score.ToString("D6");

        valueText.text = formattedScore;

        if (shadowText != null)
            shadowText.text = formattedScore;

        if (!scoreChanged || !isActiveAndEnabled)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        for (int i = 0; i < 2; i++)
        {
            valueText.color = flashColor;

            yield return new WaitForSecondsRealtime(0.06f);

            valueText.color = normalColor;

            yield return new WaitForSecondsRealtime(0.06f);
        }

        flashRoutine = null;
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = null;

        if (valueText != null)
            valueText.color = normalColor;
    }
}
