using System;
using System.Collections;
using UnityEngine;

public class JumpHigherController : MonoBehaviour
{
    private SpriteRenderer sr;
    public GameObject particleEffect;
    public GameObject disapear;
    public bool disappearBool = false;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            disappearBool = true;
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            StartCoroutine(JumpHigher(playerController));
            sr.enabled = false;
            Collider2D collider2D = gameObject.GetComponent<BoxCollider2D>();
            collider2D.enabled = false;
            Instantiate(disapear, transform.position, Quaternion.identity);
        }
    }

    IEnumerator JumpHigher(PlayerController playerController)
    {
        
        playerController.jumpForce += 10f;
        GameObject tmp = Instantiate(particleEffect, playerController.transform.position, Quaternion.identity);
        tmp.transform.SetParent(playerController.transform);        
        
        yield return new WaitForSeconds(5f);
        playerController.jumpForce -= 10f;
        tmp.transform.SetParent(null);
        Destroy(tmp);
        Destroy(gameObject);
    }

}
