using UnityEngine;

public class BulletUFOcontroller : MonoBehaviour
{
    public PlayerController player;
    public float moveSpeed = 5f;

    [Header("Damage & Effects")]
    [Min(1)] public int damage = 1;
    public GameObject particleEffect;

    private Rigidbody2D rg;
    private EnemyController owner;
    private bool hasDropped;
    private bool hasHit;

    private void Awake()
    {
        rg = GetComponent<Rigidbody2D>();
        owner = GetComponentInParent<EnemyController>();
    }

    public void SetOwner(EnemyController enemy)
    {
        owner = enemy;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasDropped || hasHit ||
            PauseManager.IsGameplaySuspended)
            return;

        // 1. Bomb hits Player
        PlayerController hitPlayer =
            other.GetComponentInParent<PlayerController>();

        if (hitPlayer != null)
        {
            hasHit = true;

            hitPlayer.TakeDamage(
                damage,
                transform.position
            );

            Explode();
            return;
        }

        // 2. Bomb hits Ground
        if (other.gameObject.CompareTag("isGround"))
        {
            hasHit = true;
            Explode();
            return;
        }

        // 3. Bomb hits another Enemy
        EnemyController enemy =
            other.GetComponentInParent<EnemyController>();

        if (enemy == null || enemy == owner)
            return;

        hasHit = true;

        enemy.TakeDamage();

        Explode();
    }

    private void Explode()
    {
        if (particleEffect != null)
        {
            Instantiate(
                particleEffect,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }

    public void DropBomb()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        rg.bodyType = RigidbodyType2D.Dynamic;
    }
}
