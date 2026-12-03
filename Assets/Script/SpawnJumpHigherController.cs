using System.Collections;
using UnityEngine;

public class SpawnJumpHigherController : MonoBehaviour
{
    public GameObject appearEffect;

    public GameObject JumpHigherPrefab;
    public float waitTime = 10f;

    private JumpHigherController jumpHigherController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jumpHigherController = JumpHigherPrefab.GetComponent<JumpHigherController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpHigherController.disappearBool == true)
        {
            StartCoroutine(Spawn());
        }
    }

    IEnumerator Spawn()
    {
        yield return new WaitForSeconds(waitTime);
        Instantiate(appearEffect, gameObject.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(0.5f);
        Instantiate(JumpHigherPrefab, gameObject.transform.position,Quaternion.identity);
    }
}
