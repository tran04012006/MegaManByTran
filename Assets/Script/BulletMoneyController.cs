using System;
using System.Collections;
using UnityEngine;

public class BulletMoneyController : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 8f;

    public float x = -0.7f;

    public int y = -1;
    public float damage = 2f;
    public float lifeTime = 3f;

    public GameObject attackPlayer;

    public GameObject nuclearBomb;

    public void SetDirection(bool isRight)
    {
        x = Mathf.Abs(x) * (isRight ? 1f : -1f);
    }

    //public GameObject touchGround;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(new Vector2(x,y) * speed, ForceMode2D.Impulse);
        StartCoroutine(ParticleEffect());
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            //playerController.isAttack(damage);
        }

        if (other.gameObject.CompareTag("isGround"))
        {
            Vector2 pos = new Vector2(transform.position.x, transform.position.y - 4);
            //Instantiate(touchGround, pos, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ParticleEffect()
    {
        yield return new WaitForSeconds(lifeTime);
        Instantiate(nuclearBomb, gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
