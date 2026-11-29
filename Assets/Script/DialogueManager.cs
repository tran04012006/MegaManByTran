using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public GameObject playerDiaglouge;
    public GameObject dialogue;
    public GameObject enemyDialogue;
    public GameObject canvas;
    private bool finish = false;

    public SodierController sodierController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerDiaglouge.SetActive(false);
        dialogue.SetActive(false);
        enemyDialogue.SetActive(false);
        canvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (sodierController.isDead == true && finish == false)
        {
            playerDiaglouge.SetActive(true);
            dialogue.SetActive(true);
            enemyDialogue.SetActive(true);
            canvas.SetActive(true);
            finish = true;
        }
    }
}
