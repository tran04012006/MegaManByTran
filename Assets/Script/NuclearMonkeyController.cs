using System;
using System.Collections;
using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class NuclearMonkeyController : EnemyController
{
    public PlayerController playerController;
    private SpriteRenderer sr;
    private Animator _animator;
    private bool attack = false;
    public GameObject particlePrefab;
    public GameObject afterDie_1;
    public GameObject afterDie_2;
    private Collider2D _collider2D;
    public bool isRight = false;
    public Transform pos;
    private UnityEngine.Vector2 originalPos;
    private MonkeyThrow _monkeyThrow;
    private bool isDefeated;

    [Header("Boss Explosion Feedback")]
    [SerializeField, Min(0f)] private float smallExplosionShake = 0.12f;
    [SerializeField, Min(0f)] private float finalExplosionShake = 0.25f;


    private enum MonkeyState
    {
        Idle,
        Attack 
    }

    private MonkeyState currentState = MonkeyState.Idle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        gameObject.SetActive(false);
        sr = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider2D = GetComponent<BoxCollider2D>();
        originalPos = gameObject.transform.position;
        _monkeyThrow = GetComponent<MonkeyThrow>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        //cho monkey luon xoay theo player
        if (gameObject.transform.position.x - playerController.transform.position.x < 0)
        {
            //monkey ben trai player
            sr.flipX = true;
            isRight = true;
        }
        else
        {
            sr.flipX = false;
            isRight = false;
        }
    }
    

    public void Appear()
    {
        Debug.Log("appear");
        gameObject.SetActive(true);

        SoundManager.Instance.MeetNuclearMonkey();

        sr.enabled = false;
        StartCoroutine(ParitcleEffect());
        StartCoroutine(BlinkOnAppear());
    }
    IEnumerator ParitcleEffect()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SoundID.BossAppear);
        Instantiate(particlePrefab, gameObject.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
    }

    IEnumerator BlinkOnAppear()
    {
        yield return new WaitForSeconds(0.1f);
        sr.enabled = false;
        yield return new WaitForSeconds(0.1f);
        sr.enabled = true;

        yield return new WaitForSeconds(0.1f);
        sr.enabled = false;
        yield return new WaitForSeconds(0.1f);
        sr.enabled = true;
        
        yield return new WaitForSeconds(0.1f);
        sr.enabled = false;
        yield return new WaitForSeconds(0.1f);
        sr.enabled = true;

        currentState = MonkeyState.Attack;
        
        StartCoroutine(AttackPattern());

    }
    

    IEnumerator AttackPattern()
    {
        while (true)
        {
            //attack 3 lan
            for (int i=0 ; i<1 ; i++)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SoundID.BossAttack);
                _animator.SetInteger("Status", (int)MonkeyState.Attack); //attack
                yield return new WaitForSeconds(1f);
            
                _animator.SetInteger("Status", (int)MonkeyState.Idle); //idle
                yield return new WaitForSeconds(3f);
            }
            
            //sau do doi vi tr
            Disappear();
            ChangePosition();
            Appear();

        }
    }

    public void Throw()
    {
        _monkeyThrow.ThrowBullet(isRight);
    }
    
    void ChangePosition()
    {
        if (gameObject.transform.position == pos.position)
        {
            gameObject.transform.position = originalPos;
        }
        else
        {
            gameObject.transform.position = pos.position;
        }
        
        
    }
    
    public override void IsDead()
    {
        if (isDefeated)
            return;

        isDefeated = true;
        StopAllCoroutines();
        Debug.Log("chay cua nuclear monkey");
        _animator.SetInteger("Status", (int)MonkeyState.Idle); //idle
        //cho cac hieu ung no nay no
        SoundManager.Instance.PlaySfx(SoundManager.SoundID.BossDie);
        StartCoroutine(Dead());
    }

    

    private IEnumerator Dead()
    {
        if (_collider2D != null)
            _collider2D.enabled = false;

        for (int i = 0; i < 3; i++)
        {
            if (afterDie_1 != null)
                Instantiate(afterDie_1, transform.position, Quaternion.identity);

            CameraShake.Play(0.15f, smallExplosionShake);
            yield return new WaitForSeconds(0.5f);
        }

        if (afterDie_2 != null)
            Instantiate(afterDie_2, transform.position, Quaternion.identity);

        CameraShake.Play(0.35f, finalExplosionShake);
        yield return new WaitForSeconds(0.6f);

        GameManager game = GameManager.Instance;
        if (gameObject.scene.name == SceneNames.Level03 && game != null && game.CompleteCurrentLevel())
        {
            SceneLoader.Load(SceneNames.Checkpoint);
            yield break;
        }

        Destroy(gameObject);
    }
    
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (isDefeated)
            return;

        base.OnTriggerEnter2D(other);
        if (other.gameObject.CompareTag("Bullet"))
        {
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.BossDamage);
        }
    }

    void Disappear()
    {
        Instantiate(particlePrefab, gameObject.transform.position, Quaternion.identity);
        gameObject.SetActive(false);
    }
    
}
