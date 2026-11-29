using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlayController : MonoBehaviour
{
    public TextMeshProUGUI textMessPro;
    public SpriteRenderer megaMan, megaManText;
    
    private Type _type;

    public GameObject pointA;
    public PlayerController player;
    
    private string[] sentences = new[]
    {
        "Press A,D to turn left or right",
        "Press W to jump",
        "Press 'Space' to shoot"
    };
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _type = GetComponent<Type>();

        ShowText(sentences[0]);
        megaMan.enabled = true;
        megaManText.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("distance: " + Vector2.Distance(player.transform.position, pointA.transform.position));
        if (Vector2.Distance(player.transform.position, pointA.transform.position) <= 1.5f)
        {
            Debug.Log("Player di toi point a!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            //neu player di toi diem A
            Destroy(pointA);
            ShowText(sentences[1]);
        }
    }

    void ShowText(string sentence)
    {
        StartCoroutine(_type.TypeSentence(sentence));
    }
    
}
