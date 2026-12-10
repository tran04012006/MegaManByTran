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

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        startPos = transform.position;
    }

    void Wait()
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Drop()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (PauseManager.IsGameplaySuspended)
            return;

        // Damage Player
        PlayerController playerController =
            other.GetComponentInParent<PlayerController>();

        if (playerController != null)
        {
            playerController.TakeDamage(
                damage,
                transform.position
            );

            return;
        }

        // Collision with ground
        if (other.gameObject.CompareTag("isGround"))
        {
            Instantiate(
                particleEffect,
                other.gameObject.transform.position,
                Quaternion.identity
            );

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;

            anim.SetInteger("Status", 1);

            Destroy(gameObject, delay ? 1.1f : 0.6f);

            StartCoroutine(WaitBeforeAppear());
        }
    }

    IEnumerator WaitBeforeAppear()
    {
        if (delay == false)
        {
            yield return new WaitForSeconds(0.5f);
        }

        if (delay == true)
        {
            yield return new WaitForSeconds(1f);
        }

        Instantiate(
            gameObject,
            startPos,
            Quaternion.identity
        );
    }
}