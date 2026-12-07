using UnityEngine;

public class Replay : MonoBehaviour
{



    public static Replay Instance;
    public void ReplayButoon()
    {
        SoundManager.Instance?.PlayButtonClick();
        GameManager.Instance.ReplayLevel();
    }

   public void Menu()
{
    SoundManager.Instance?.PlayButtonClick();

    SceneLoader.Load(SceneNames.MainMenu);
}
}
