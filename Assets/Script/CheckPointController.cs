using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPointController : MonoBehaviour
{
    public int numberOfScene;
    public int checkPoint;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !GameManager.Instance.CompleteCurrentLevel())
            return;

        animator.SetInteger("Status", 1);
        StartCoroutine(ShowResults());
    }

    private IEnumerator ShowResults()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Checkpoint");
    }
}
