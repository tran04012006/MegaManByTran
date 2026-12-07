using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BarrelBotNoBarrelController : MonoBehaviour
{
    private bool meetPlayer = false;
    private Animator _animator;
    private bool attackPattern = false;
    public PlayerController playerController;
    private SpriteRenderer sr;
    public bool isRight = false;
    private BoxCollider2D _boxCollider2D;
    public Slider slider;
    private bool firstAppear = true;
    public bool cowork = false;
    public BarrelBotNoBarrelController partner;

    public enum EnemyState
    {
        Idle = 0,
        Shoot = 1
    }

    private EnemyState currentState = EnemyState.Idle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        slider.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        if (meetPlayer == true && attackPattern == false)
        {
            attackPattern = true;
            slider.gameObject.SetActive(true);
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.Appear);
            AttackPattern();
            if (cowork == true)
            {
                StartCoroutine(Cowork());
                
            }
        }
        
        //con nay se luon xoay theo player
        if (playerController.transform.position.x - gameObject.transform.position.x < 0f)
        {
            //neu player o ben trai enemy
            isRight = false;
            sr.flipX = false;
        }

        else
        {
            isRight = true;
            sr.flipX = true;
        }
    }

    IEnumerator Cowork()
    {
        yield return new WaitForSeconds(2f);
        if (partner != null)
        {
            partner.meetPlayer = true;
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            meetPlayer = true;
        }
    }

    void AttackPattern()
    {
        _animator.SetInteger("Status", (int)EnemyState.Shoot);
    }

    void ColliderDown()
    {
        _boxCollider2D.enabled = false;
        //_boxCollider2D.offset = new Vector2(_boxCollider2D.offset.x, -2);
    }
    
    public void ColliderDownFirst()
    {
        _boxCollider2D.offset = new Vector2(_boxCollider2D.offset.x, -2);
    }
    
    void ColliderUp()
    {
        _boxCollider2D.enabled = true;
        _boxCollider2D.offset = new Vector2(_boxCollider2D.offset.x, -0.7f);
    }
}
