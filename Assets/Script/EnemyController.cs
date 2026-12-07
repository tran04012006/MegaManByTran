using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    protected SpriteRenderer sr;
    private Hurt h;
    public Action<float> HPEnemyChange;
    public float score;
    private const float damageOfPlayer = 5;
    public GameObject particleEffect;
    public EnemyItem enemyData;
    private float damage;
    public float hp;
    public float MaxHP { get; private set; }
    public float HealthPercentage => MaxHP > 0f ? Mathf.Clamp01(hp / MaxHP) : 0f;

    [Header("Hit Feedback")]
    [SerializeField, Min(0f)] private float normalHitStop = 0.03f;
    [SerializeField, Min(0f)] private float deathHitStop = 0.05f;
    private bool isDefeatedByDamage;

    [Header("Death Feedback")]
    [SerializeField, Min(0f)] private float deathShakeDuration = 0.1f;
    [SerializeField, Min(0f)] private float deathShakeStrength = 0.04f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        h = GetComponent<Hurt>();
        damage = enemyData.damage;
        MaxHP = enemyData.hp;
        hp = MaxHP;
    }
    

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (PauseManager.IsGameplaySuspended || isDefeatedByDamage)
            return;

        if (other.gameObject.CompareTag("Bullet"))
        {
            TakeDamage();
            return;
        }

        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponentInParent<PlayerController>();
            if (playerController != null)
                playerController.TakeDamage(damage, transform.position);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (PauseManager.IsGameplaySuspended || isDefeatedByDamage)
            return;

        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.gameObject.GetComponentInParent<PlayerController>();
            if (playerController != null)
                playerController.TakeDamage(damage, transform.position);
        }
    }
    
    public void TakeDamage()
    {
        if (PauseManager.IsGameplaySuspended || isDefeatedByDamage || hp <= 0f)
            return;

        hp = Mathf.Max(0f, hp - damageOfPlayer);
        bool lethal = hp <= 0f;
        if (lethal)
            isDefeatedByDamage = true;

        HPEnemyChange?.Invoke(hp);

        if (lethal)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.addScore(10);

            CameraShake.Play(deathShakeDuration, deathShakeStrength);
            IsDead();
            PauseManager.RequestHitStop(deathHitStop);
            return;
        }

        if (!isDefeatedByDamage && h != null)
            h.getHurt();

        PauseManager.RequestHitStop(normalHitStop);
    }

    public virtual void IsDead()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SoundID.Enemy_Disappear);

        Instantiate(particleEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    
}
