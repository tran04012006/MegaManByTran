using System;
using System.Collections;
using UnityEngine;

public class ToxicGoopStatus : MonoBehaviour
{
    private Rigidbody2D rb;

    private Animator anim;

    private Vector2 startPos;

    public GameObject toxicGoopPrefab;
    public GameObject particleEffect;
    public bool delay = false;

    public float damage = 2f;
// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        startPos = gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void Wait()
    {
        if (rb == null)
        {
            Debug.Log("ko co rb");
        }
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Drop()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("isGround"))
        {
            Instantiate(particleEffect, other.gameObject.transform.position, Quaternion.identity);
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            anim.SetInteger("Status", 1); //dropping
            Destroy(gameObject, delay ? 1.1f : 0.6f);
            StartCoroutine(WaitBeforeAppear());
        }

        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            //playerController.isAttack(damage);
        }
    }

    IEnumerator WaitBeforeAppear()
    {
        if (delay == false)
        yield return new WaitForSeconds(0.5f);
        if (delay == true)
        {
            yield return new WaitForSeconds(1f);
        }
        Instantiate(gameObject, startPos, Quaternion.identity);
    }
}
