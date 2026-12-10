using UnityEngine;

public class BulletUFOcontroller : MonoBehaviour
{
    public PlayerController player;
    public float moveSpeed = 5f;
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
        if (!hasDropped || hasHit || PauseManager.IsGameplaySuspended)
            return;

        if (other.gameObject.CompareTag("Player"))
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy == null || enemy == owner)
            return;

        hasHit = true;
        enemy.TakeDamage();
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
