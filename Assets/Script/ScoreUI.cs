using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text valueText;
    [SerializeField] TMP_Text shadowText;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color flashColor = new Color(1f, 0.92f, 0.3f);

    Coroutine flashRoutine;

    void Start() => UpdateText(0);

    public void SetScore(int score)
    {
        UpdateText(score);

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(Flash());
    }

    void UpdateText(int score)
    {
        string s = score.ToString("D6"); // 000000 style
        valueText.text = s;
        if (shadowText != null) shadowText.text = s;
    }

    IEnumerator Flash()
    {
        for (int i = 0; i < 2; i++)
        {
            valueText.color = flashColor;
            yield return new WaitForSecondsRealtime(0.06f);
            valueText.color = normalColor;
            yield return new WaitForSecondsRealtime(0.06f);
        }
    }
}