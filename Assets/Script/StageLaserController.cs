using System;
using System.Collections;
using UnityEngine;

public class StageLaserController : MonoBehaviour
{
    public GameObject pointA, pointB;

    public float speed = 3f;
    public float damage = 1f;
    private Hurt h;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        h = GetComponent<Hurt>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponent<PlayerController>();
            playerController.TakeDamage(damage, transform.position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        
        if (Vector2.Distance(transform.position, pointB.transform.position) <= 0.1f)
        {
            transform.position = pointA.transform.position;
        }
        
        else
        {
            transform.position = Vector2.MoveTowards(transform.position,
                pointB.transform.position, speed * Time.deltaTime);
        }
    }
}
