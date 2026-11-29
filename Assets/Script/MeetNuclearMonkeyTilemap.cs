using System;
using UnityEngine;

public class MeetNuclearMonkeyTilemap : MonoBehaviour
{
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            rb.linearVelocity = new Vector2(0, -9);
            //roi xuong
            Destroy(gameObject,2f);
        }
    }
    
}
