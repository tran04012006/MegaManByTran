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

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.AddForce(
            new Vector2(x, y) * speed,
            ForceMode2D.Impulse
        );

        StartCoroutine(ParticleEffect());
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        DamagePlayer(other.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    private void DamagePlayer(Collider2D other)
    {
        if (PauseManager.IsGameplaySuspended)
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null || player.dead)
            return;

        player.TakeDamage(
            damage,
            transform.position
        );
    }

    private IEnumerator ParticleEffect()
    {
        yield return new WaitForSeconds(lifeTime);

        if (nuclearBomb != null)
        {
            Instantiate(
                nuclearBomb,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}