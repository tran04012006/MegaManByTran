using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPointController : MonoBehaviour
{
    public int numberOfScene;

    public int checkPoint; //moi checkpoint se co mot so rieng
    private Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("player cham vao checkpoint!!!!");
            //bao cho GameManager 
            animator.SetInteger("Status", 1);
            GameManager.Instance.ReachCheckPoint(checkPoint);
            StartCoroutine(Wait());
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Checkpoint");
    }
}
