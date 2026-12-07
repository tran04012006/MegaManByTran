using System;
using UnityEngine;

public class EnemyControllerNew : MonoBehaviour
{
    [Header("Same characterestics")]
    public int hp;
    public float damage;
    public EnemyItem data;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Animator anim;
    
    [Header("Spec")]
    public float moveSpeed = 4f;
    
    [Header("Player")]
    public GameObject player;
    

    [Header("Strategy")] 
    public IEnemyMoveStrategy _moveStrategy;
    public IEnemyTrigger _enemyTrigger;

    public void Start()
    {
        damage = data.damage;
        hp = data.hp;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }
    
    public void SetMoveStrategy(IEnemyMoveStrategy _moveStrategy)
    {
        this._moveStrategy = _moveStrategy;
    }
    
    public void SetEnemyTrigger(IEnemyTrigger _enemyTrigger)
    {
        this._enemyTrigger = _enemyTrigger;
    }

    public void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        _moveStrategy?.Move();
        _enemyTrigger?.Trigger();
    }
}
