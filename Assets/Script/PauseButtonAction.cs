using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PauseButtonAction : MonoBehaviour
{
    public void Pause()
    {
        PauseManager manager = PauseManager.Instance;
        if (manager == null || PauseManager.IsPaused)
            return;

        manager.Pause();
        if (PauseManager.IsPaused)
            SoundManager.Instance?.PlayButtonClick();
    }
}
