using System.Collections;
using UnityEngine;

public class MainBossController : MonoBehaviour
{
    private Animator _animator;
    public GameObject bomb;
    public Transform holdBombLeft, holdBombRight;
    
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GameObject tmp;
    
    
    public float speedRun = 15f;
    public float jump = 15f;
    public float speedThrow = 4f;
    private float moveX;
    private bool isRight;
    public GameObject player;


    enum State
    {
        Idle = 0,
        Run = 1,
        ThrowBomb = 2
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        moveX = 1;
        isRight = false;
        StartCoroutine(AttackPattern());
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null || PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        LookAtPlayer();
        Direction();
    }

    IEnumerator AttackPattern()
    {
        while (true)
        {
            if (tmp != null)
                Destroy(tmp);

            //idle
            _animator.SetInteger("Status", (int)State.Idle);
            if (isRight == false)
            {
                tmp = Instantiate(bomb, holdBombLeft.position, Quaternion.identity);
                tmp.transform.SetParent(gameObject.transform);
            }
            else
            {
                tmp = Instantiate(bomb, holdBombRight.position, Quaternion.identity);
                tmp.transform.SetParent(gameObject.transform);
            }
            yield return new WaitForSeconds(1f);
            
            //run
            _animator.SetInteger("Status", (int)State.Run);
            rb.linearVelocity = new Vector2(moveX * speedRun, 0);

            yield return new WaitForSeconds(1f);
        
            //throw
            _animator.SetInteger("Status", (int)State.ThrowBomb);
            rb.linearVelocity = new Vector2(0, jump);
        
            yield return new WaitForSeconds(2f);

        }
        
    }

    void Direction()
    {
        if (isRight == false)
        {
            moveX = -1;
        }
        else
        {
            moveX = 1;
        }
    }

    void Throw()
    {
        if (tmp == null || player == null || PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        GameObject thrownBomb = tmp;
        tmp = null;
        thrownBomb.transform.SetParent(null);
        if (thrownBomb.TryGetComponent(out Animator animatorBomb))
            animatorBomb.SetInteger("Status", 1);

        StartCoroutine(ThrowCoroutine(thrownBomb, player.transform.position));
    }

    IEnumerator ThrowCoroutine(GameObject thrownBomb, Vector2 targetPosition)
    {
        while (thrownBomb != null && !SceneLoader.IsLoading)
        {
            if (!PauseManager.IsGameplaySuspended && !PauseManager.IsHitStopped)
            {
                Transform bombTransform = thrownBomb.transform;
                Vector2 nextPosition = Vector2.MoveTowards(bombTransform.position, targetPosition,
                    speedThrow * Time.deltaTime);
                bombTransform.position = new Vector3(nextPosition.x, nextPosition.y, bombTransform.position.z);
                if ((nextPosition - targetPosition).sqrMagnitude <= 0.05f * 0.05f)
                    yield break;
            }

            yield return null;
        }
    }

    void LookAtPlayer()
    {
        if (gameObject.transform.position.x - player.transform.position.x < 0)
        {
            //xoay sang phai
            isRight = true;
            sr.flipX = true;
        }
        else
        {
            //xoay sang trai
            isRight = false;
            sr.flipX = false;
        }
    }
}
