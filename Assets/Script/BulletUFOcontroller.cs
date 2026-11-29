using System;
using Unity.VisualScripting;
using UnityEngine;

public class BulletUFOcontroller : MonoBehaviour
{
    public PlayerController player;
    public float moveSpeed = 5f;
    private Rigidbody2D rg;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            return;
        }
    }


    public void DropBomb()
    {
        rg.bodyType = RigidbodyType2D.Dynamic;
    }
}
