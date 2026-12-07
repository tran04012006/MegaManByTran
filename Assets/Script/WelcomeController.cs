using UnityEngine;
using UnityEngine.UI;

public class WelcomeController : MonoBehaviour
{
    public Slider slider;



    public GameObject welcomeParticle;

    private void Start()
    {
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