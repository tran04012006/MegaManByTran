using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChooseController : MonoBehaviour
{
    public GameObject chosen;

    private AudioSource _audioSource;

    public AudioClip _audioClip;
    public AudioClip press;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = _audioClip;
        _audioSource.loop = true;
        _audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Level1(GameObject buttonPos)
    {
        _audioSource.PlayOneShot(press);
        StartCoroutine(LoadScene("Story", buttonPos));
    }
    
    public void Level2(GameObject buttonPos)
    {
        _audioSource.PlayOneShot(press);
        StartCoroutine(LoadScene("Level02", buttonPos));
    }
    
    public void Level3(GameObject buttonPos)
    {
        _audioSource.PlayOneShot(press);
        StartCoroutine(LoadScene("Level03", buttonPos));
    }

    IEnumerator LoadScene(string scene, GameObject buttonPos)
    {
        Instantiate(chosen, buttonPos.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(scene);
    }
}
