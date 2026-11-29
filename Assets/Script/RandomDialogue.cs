using System.Collections;
using TMPro;
using UnityEngine;

public class RandomDialogue : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro;
    public GameObject background;

    private Type _type;
    private string sentence;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sentence = textMeshPro.text;
        _type = GetComponent<Type>();
        StartCoroutine(Typing());
    }

    // Update is called once per frame
    IEnumerator Typing()
    {
        yield return StartCoroutine(_type.TypeSentence(sentence));
        Destroy(textMeshPro, 0.5f);
        Destroy(background, 0.5f);
    }
}
