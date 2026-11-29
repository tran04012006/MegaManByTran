using UnityEngine;
using UnityEngine.SceneManagement;

public class Replay : MonoBehaviour
{
    private AudioSource _audioSource;

    public AudioClip audioClip;

    public AudioClip press;

    public static Replay Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = audioClip;
        _audioSource.loop = true;
        _audioSource.Play();
    }

    public void ReplayButoon()
    {
        _audioSource.PlayOneShot(press);
        string scene = GameManager.Instance.currentScene;
        SceneManager.LoadScene(scene);
    }

    public void Menu()
    {
        _audioSource.PlayOneShot(press);
        SceneManager.LoadScene("MainMenu");
    }
}
