using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CheckpointMenu : MonoBehaviour
{

    private AudioSource _audioSource;

    public AudioClip audioClip;
    public AudioClip press;
    public Text number;
    public Text level;

    private string scene; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = audioClip;
        _audioSource.loop = true;
        _audioSource.Play();
        
        //cap nhat number
        number.text = "" + GameManager.Instance.score;
    }

    // Update is called once per frame
    void Update()
    {
        scene = GameManager.Instance.level[GameManager.Instance.numberOfScene];
        level.text = "" + scene;

    }

    public void Next()
    {
        _audioSource.PlayOneShot(press);
        GameManager.Instance.Next();
    }

    public void Replay()
    {
        _audioSource.PlayOneShot(press);
        Debug.Log("scene: " + scene);
        SceneManager.LoadScene(scene);
    }
}
