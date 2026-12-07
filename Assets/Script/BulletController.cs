using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 10f;
    public float lifeTime = 3f;
    public float damage;
    public int score;

    [Header("Impact VFX")]
    public GameObject particleEffect;

    private bool isRight;
    private bool hasImpacted;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void setDirection(bool isRight)
    {
        this.isRight = isRight;
        if (spriteRenderer != null)
            spriteRenderer.flipX = isRight;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasImpacted || PauseManager.IsGameplaySuspended)
            return;

        if (!other.CompareTag("Enemy") && !other.CompareTag("isGround"))
            return;

        hasImpacted = true;
        if (particleEffect != null)
        {
            Vector2 impactPosition = other.ClosestPoint(transform.position);
            Instantiate(particleEffect, impactPosition, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void Update()
    {
        if (hasImpacted || PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        Vector2 direction = isRight ? Vector2.right : Vector2.left;
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
}
