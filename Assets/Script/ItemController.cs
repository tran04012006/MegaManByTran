using System;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public GameObject particlePrefab;
    public Health health;
    public PlayerController playerController;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Cham vao item");
            //gui event tang mau cho nhan vat
            health.changeHP(GameManager.Instance.maxHP); // tang mau cho vat
            //xuat hien hieu ung particle system tren player
            GameObject par = Instantiate(particlePrefab, playerController.transform.position, transform.rotation);
            Destroy(par, 0.3f); // xoa hieu ung sau 2 giay
            Destroy(gameObject);
        }    
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
