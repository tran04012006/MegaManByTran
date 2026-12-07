using UnityEngine;
using UnityEngine.UI;

public class WelcomeController : MonoBehaviour
{
    public Slider slider;

    private AudioSource audioSource;

    public AudioClip audioClip;

    public GameObject welcomeParticle;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null && audioClip != null)
        {
            audioSource.clip = audioClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;
        }

        if (welcomeParticle != null)
        {
            Instantiate(
                welcomeParticle,
                Vector2.zero,
                Quaternion.identity
            );
        }

        SceneLoader.Load(SceneNames.MainMenu);
    }

    private void Update()
    {
        if (slider != null)
        {
            slider.value = SceneLoader.Progress;
        }
    }
}