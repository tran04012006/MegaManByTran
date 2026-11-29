using System;
using System.Collections;
using UnityEngine;

public class StaircaseController : MonoBehaviour
{
    bool isClimb = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") &&
            other.TryGetComponent(out PlayerController player))
        {
            player.isClimb = true;
        }
    }

    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") &&
            other.TryGetComponent(out PlayerController player))
        {
            player.canClimb = false;
            player.OnLeaveLadder();
        }
    }
}
