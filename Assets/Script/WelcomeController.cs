using System.Collections;
using Unity.Loading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WelcomeController : MonoBehaviour
{
    public Slider slider;
    private AudioSource audioSource;
    public AudioClip audioClip;

    public GameObject welcomeParticle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Loading());
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    IEnumerator Loading()
    {
        while (slider.value < slider.maxValue)
        {
            slider.value += 0.1f;
            yield return new WaitForSeconds(0.2f);
        }

        Instantiate(welcomeParticle, Vector2.zero, Quaternion.identity);
        
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("MainMenu");
    }
}
