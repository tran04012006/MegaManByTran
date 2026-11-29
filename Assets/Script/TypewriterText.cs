using System;
using System.Collections;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TypewriterText : MonoBehaviour
{
    public GameObject nuclearDisappear;
    public GameObject enemy2;
    
    [Header("Character--")]
    public GameObject player, enemy;
    public SpriteRenderer[] playerPicture;
    
    [Header("Button---")]
    public Button finish;
    public SpriteRenderer dialogue;

    public static TypewriterText Instance;
    private Type _type;

    public string[] sentence = new[]
    {
        "Nuclear Monkey! Stop this madness before it’s too late!",
        "Too late, Mega Man. Soon, this entire world will belong to me!",
        "Then I’ll stop you here and now!",
        "Hahahaaaa"
    };

    private bool next = true;

    private AudioSource _audioSource;
    
    public AudioClip audioClip;
    public AudioClip press;

    [Header("External audio source")] public AudioSource TypingSource;    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Start()
    {
        Instance = this;
        
        //Debug.Log(sentence[i]);
        player.gameObject.SetActive(false);
        enemy.gameObject.SetActive(true);

        dialogue.enabled = false;
        
        
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = audioClip;
        _audioSource.loop = true;
        _audioSource.Play();
        


        finish.gameObject.SetActive(false);
        
        _type = GetComponent<Type>();
        StartCoroutine(Dialogue());


    }

    IEnumerator Dialogue()
    {
        dialogue.enabled = true;
        for (int i = 0; i < sentence.Length; i++)
        {
            next = false;
            player.gameObject.SetActive(!player.gameObject.activeSelf);
            enemy.gameObject.SetActive(!enemy.gameObject.activeSelf);
            //go cau 1
            //cho coroutine chay xong thi moi tiep tuc
            yield return StartCoroutine(_type.TypeSentence(sentence[i]));
            
            //cho den khi nguoi choi bam next
            yield return new WaitUntil(() => next == true);

        }
        finish.gameObject.SetActive(true);
        Instantiate(nuclearDisappear, enemy.transform.position, Quaternion.identity);
        if (enemy2 != null)
            Instantiate(nuclearDisappear, enemy2.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(0.1f);
        Destroy(enemy);
        if (enemy2 != null)
            Destroy(enemy2);

    }
    

    public void Next()
    {
        _audioSource.PlayOneShot(press);
        next = true;
    }

    public void Finish()
    {
        _audioSource.PlayOneShot(press);
        SceneManager.LoadScene("Level01");
    }
}
