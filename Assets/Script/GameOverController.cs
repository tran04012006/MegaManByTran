using System;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    public static GameOverController Instance;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void gameOver()
    {
        gameObject.SetActive(true);

    }
}
