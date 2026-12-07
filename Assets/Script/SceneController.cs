using UnityEngine;

public class SceneController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReplayButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReplayLevel();
        }
    }
}
