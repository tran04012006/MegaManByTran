using System;
using UnityEngine;

public class ToxicBarrelBotController : MonoBehaviour
{
    private Shooting _shooting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _shooting = GetComponent<Shooting>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            //neu bi player ban thi con nay ban lai
            _shooting.shoot();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
