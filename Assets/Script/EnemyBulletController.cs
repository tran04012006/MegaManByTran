using System;
using System.Collections;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

public class EnemyBulletController : MonoBehaviour
{
    public float speed = 10f;

    public float lifeTime = 3f;

    private bool isRight = false;

    private SpriteRenderer sr;

    public int damage;
    public GameObject particleEffect;
    public PlayerController playerController;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //khi sinh ra la bi destroy luon
        Destroy(gameObject, lifeTime);
        sr = GetComponent<SpriteRenderer>();
    }

    public void setDirection(bool isRight)
    {
        //cai nay se quyet dinh huong cua nhan vat
        this.isRight = isRight;
        
    }
    
    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        //enemy ban dan vao player
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("dung player");
            //thong bao cho player biet can phai tru hp
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            playerController.TakeDamage(damage, transform.position);
            Instantiate(particleEffect, transform.position, Quaternion.identity);
        }

        if (other.gameObject.CompareTag("isGround"))
        {
            Instantiate(particleEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    
    // Update is called once per frame
    public virtual void Update()
    {
        //cau lenh di chuyen nhan vat kha hay
        //Debug.Log(isRight);
        if (isRight == true) //di ve ben phai
        {
            sr.flipX = true;
            //dua dan di sang ben phai
            if (playerController == null)
               transform.Translate(Vector2.right * speed * Time.deltaTime);
            else
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                transform.position = Vector2.MoveTowards(transform.position,
                    player.transform.position,
                    speed * Time.deltaTime);
            }
        }
        else if (isRight == false)
        {
            sr.flipX = false;
            //dua dan di sang ben trai
            if (playerController == null) 
                transform.Translate(Vector2.left * speed * Time.deltaTime);
            else
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                transform.position = Vector2.MoveTowards(transform.position,
                    player.transform.position,
                    speed * Time.deltaTime);
            }
        }
        
    }
}
