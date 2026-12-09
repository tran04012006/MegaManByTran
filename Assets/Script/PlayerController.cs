using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
/*
 private enum PlayerState
    {
        Idle = 0, +/////
        Jump = 2, +/////
        Hurt = 3, +/////
        Climb_Idle = 4, 
        Shoot = 5, +////
        Run = 1, +/////
        Die = 6, //////
        Crouch = 7,
        Climb_Move = 9,//////
        Climb_End_Point = 10, /////
        Climb_Shoot= 11 //////default = left
        JumpShoot = 12 +//////
    }
 */


public class PlayerController : MonoBehaviour
{
    private readonly List<Collider2D> nearbyLadders = new List<Collider2D>();
    private readonly List<Collider2D> nearbyLadderTops = new List<Collider2D>();
    private readonly RaycastHit2D[] ladderGroundHits = new RaycastHit2D[8];

    private Collider2D activeLadder;
    private RigidbodyType2D originalBodyType;
    private float ladderX;
    private float climbTopY;
    
    [Header("Movement")]
    public float moveX, moveY;
    public float speed = 10f;
    public float swimSpeed = 4f;
    public float jumpForce = 4f;
    public float climSpeed = 10f;
    public bool canClimb = false;
    public Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    public bool isRight = true;
    public bool IsFacingRight => isRight;
    public BoxCollider2D boxCollider;
    [Header("Combat")]
    private Transform firePoint; //quyet dinh vi tri cua firePoint
    public GameObject bulletPrefab;
    [Header("Shooting VFX")]
    [SerializeField] private GameObject muzzleFlashPrefab;
    public bool isShooting = false;
    private TentawalController tentawalGrabber;
    [Header("PlayerStatus")]
    public IPlayerState currentState;
    
    public bool isClimb = false;
    public bool dead = false;
    public Action<float> onHpChange;
    public bool isGround = true;
    public bool isMoving = false;
    public bool isClimbEnd = false;

    [Header("Jump Assistance")]
    [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.15f;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool jumpConsumed;

    [Header("Damage & Invincibility")]
    [SerializeField, Min(0.4f)] private float invincibilityDuration = 1f;
    [SerializeField, Min(0.01f)] private float blinkInterval = 0.1f;
    [SerializeField, Min(0f)] private float knockbackForceX = 4f;
    [SerializeField, Min(0f)] private float knockbackForceY = 3f;
    [SerializeField, Min(0f)] private float knockbackDuration = 0.2f;
    private float invincibilityCounter;
    private float blinkCounter;
    private float knockbackCounter;
    private float knockbackDirection;

    [Header("Boss Spawn Knockback")]
    [SerializeField, Min(0f)] private float bossKnockbackForceX = 12f;
    [SerializeField, Min(0f)] private float bossKnockbackForceY = 5f;
    [SerializeField, Min(0.01f)] private float bossKnockbackDuration = 0.4f;
    private float activeKnockbackForceX;

    [Header("Damage Feedback")]
    [SerializeField, Min(0f)] private float damageShakeDuration = 0.18f;
    [SerializeField, Min(0f)] private float damageShakeStrength = 0.15f;

    public bool IsInvincible => invincibilityCounter > 0f;
    internal bool HasActiveKnockback => knockbackCounter > 0f;
    
    [Header("Sound")]
    public bool playerDieSound = false;


    [Header("Effect")]
    public GameObject foot;
    public GameObject up;
    public GameObject down;
    
    
    [Header("Boss")]
    private NuclearMonkeyController nuclearMonkeyController;
    public bool nuclearMonkeyAppear = false;

    [Header("Camera")]
    public Transform cameraPos;
    [SerializeField] private CameraFollow cameraFollow;
    private bool bossCameraStarted;

    [Header("Dialogue")]
    public TypewriterText typeWriterText;

    [Header("IPlayerState")] 
    public PlayerIdle _playerIdle;
    public PlayerRun playerRun;
    public PlayerShoot playerShoot;
    public PlayerJump playerJump;
    public PlayerJumpShoot playerJumpShoot;
    public PlayerClimb playerClimb;
    public PlayerHurt playerHurt;
    public ClimbEndPoint climbEndPoint;
    public PlayerClimbShoot playerClimbShoot;
    public PlayerDie playerDie;


private bool pendingShot;
    private void Start()
    {
        _playerIdle = new PlayerIdle(this);
        playerRun = new PlayerRun(this);
        playerShoot = new PlayerShoot(this);
        playerJump = new PlayerJump(this);
        playerJumpShoot = new PlayerJumpShoot(this);
        playerClimb = new PlayerClimb(this);
        playerHurt = new PlayerHurt(this);
        climbEndPoint = new ClimbEndPoint(this);
        playerClimbShoot = new PlayerClimbShoot(this);
        playerDie = new PlayerDie(this);

        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        
        nuclearMonkeyController = FindAnyObjectByType<NuclearMonkeyController>(FindObjectsInactive.Include);

        isGround = rb.linearVelocity.y <= 0.05f && HasGroundBelow(0.06f);
        jumpConsumed = !isGround;
        coyoteTimeCounter = isGround ? coyoteTime : 0f;
        ChangeState(isGround ? (IPlayerState)_playerIdle : playerJump);
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F8))
        {
            Debug.Log(
                $"State: {currentState?.GetType().Name}\n" +
                $"Animator Status: {anim.GetInteger("Status")}\n" +
                $"isClimb: {isClimb}\n" +
                $"canClimb: {canClimb}\n" +
                $"isGround: {isGround}\n" +
                $"moveY: {moveY}\n" +
                $"BodyType: {rb.bodyType}\n" +
                $"Nearby Ladders: {nearbyLadders.Count}", this);
        }
#endif
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped || dead || tentawalGrabber != null ||
            GameManager.Instance?.IsLevelEnding == true || KeyboardNavigation.LastUIInputFrame == Time.frameCount ||
            Input.GetKeyDown(KeyCode.Escape))
            return;

        UpdateInvincibility();
        Movement();
        
        if (!isClimb)
            Direction();

        /*
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGround == true)
            {
                ChangeState(playerShoot);
            }
            
    
            else
            {
                if (isClimb == false)
                    ChangeState(playerJumpShoot);
                else
                {
                    ChangeState(playerClimbShoot);
                }
            }
        }
        */
        if (moveX == 0)
        {
            isMoving = false;
        }
        else
        {
            isMoving = true;
        }
        
        /*
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (isClimb == true)
            {
                ChangeState(playerClimb);
            }
            
            if (isClimb == false && isGround == true)
            {
                isGround = false;
                Jump();
                ChangeState(playerJump);
            }
        }
        */
        UpdateJumpAssistance();
        currentState.Update();
        
        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("nhan w!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Debug.Log(
                "------------------------------------" +
                $"[LADDER W] state={currentState}, moveY={moveY}, " +
                $"canClimb={canClimb}, ladders={nearbyLadders.Count}, " +
                $"tops={nearbyLadderTops.Count}, ground={isGround}, " +
                $"isClimb={isClimb}, dead={dead}", this);
            Debug.Log("---------------------------------");
        }
    }
    public void PrepareShot()
{
    pendingShot = true;
    isShooting = true;
}

public void CancelShot()
{
    pendingShot = false;
    isShooting = false;
}

public void FireAnimationEvent()
{
    if (!pendingShot ||
        dead ||
        PauseManager.IsPaused ||
        SceneLoader.IsLoading)
    {
        return;
    }

    if (currentState != playerShoot &&
        currentState != playerJumpShoot &&
        currentState != playerClimbShoot)
    {
        return;
    }

    pendingShot = false;

    ShootBullet();
}
    public void RegisterLadder(Collider2D ladder)
{
    if (!nearbyLadders.Contains(ladder))
        nearbyLadders.Add(ladder);

    canClimb = nearbyLadders.Count > 0;
}

public void UnregisterLadder(Collider2D ladder)
{
    nearbyLadders.Remove(ladder);
    canClimb = nearbyLadders.Count > 0;
}

public bool TryStartClimb()
{
    if (dead || isClimb || !canClimb || moveY == 0f)
        return false;

    Collider2D nearest = null;
    float nearestDistance = float.PositiveInfinity;

    foreach (Collider2D ladder in nearbyLadders)
    {
        if (ladder == null)
            continue;

        float distance = Mathf.Abs(ladder.bounds.center.x - rb.position.x);
        if (distance < nearestDistance)
        {
            nearest = ladder;
            nearestDistance = distance;
        }
    }

    if (nearest == null)
        return false;

    Collider2D top = FindLadderTop(nearest);

    // Bắt đầu đi xuống từ vùng miệng thang.
    if (moveY < 0f && top == null)
        return false;

    // Đang đứng trên miệng thang thì W vẫn có thể dùng để nhảy.
    if (moveY > 0f && isGround && top != null)
        return false;

    activeLadder = nearest;
    ladderX = nearest.bounds.center.x;
    originalBodyType = rb.bodyType;

    rb.bodyType = RigidbodyType2D.Kinematic;
    rb.linearVelocity = Vector2.zero;
    rb.position = new Vector2(ladderX, rb.position.y);

    isGround = false;
    isClimb = true;
    ClearJumpAssistance();
    ChangeState(playerClimb);
    return true;
}

private Collider2D FindLadderTop(Collider2D ladder)
{
    if (ladder == null)
        return null;

    float centerX = ladder.bounds.center.x;
    foreach (Collider2D top in nearbyLadderTops)
    {
        if (top != null && centerX >= top.bounds.min.x && centerX <= top.bounds.max.x)
            return top;
    }

    return null;
}

public bool TryFinishClimbAtTop()
{
    Collider2D top = FindLadderTop(activeLadder);
    if (moveY <= 0f || top == null)
        return false;

    Collider2D playerCollider = GetComponent<Collider2D>();
    float feetOffset = rb.position.y - playerCollider.bounds.min.y;

    climbTopY = Mathf.Max(rb.position.y, top.bounds.max.y + feetOffset);
    isClimbEnd = true;
    rb.linearVelocity = Vector2.zero;

    ChangeState(climbEndPoint);
    return true;
}

private bool HasGroundBelow(float distance)
{
    ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
    int count = rb.Cast(Vector2.down, filter, ladderGroundHits, distance);

    for (int i = 0; i < count; i++)
    {
        RaycastHit2D hit = ladderGroundHits[i];
        if (hit.collider.CompareTag("isGround") && hit.normal.y > 0.5f)
            return true;
    }

    return false;
}

public void ExitClimb()
{
    isGround = HasGroundBelow(0.06f);
    ClearJumpAssistance();
    jumpConsumed = !isGround;
    ReturnToLocomotion();
}

private void ReleaseLadder()
{
    rb.bodyType = originalBodyType;
    rb.linearVelocity = Vector2.zero;
    activeLadder = null;
    isClimb = false;
    isClimbEnd = false;
}


    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("ClimbEndPoint"))
            nearbyLadderTops.Remove(other);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("ClimbEndPoint") && !nearbyLadderTops.Contains(other))
            nearbyLadderTops.Add(other);
        if (other.CompareTag("ChangeCamera") && !bossCameraStarted
    && cameraFollow != null && cameraPos != null)
{
    bossCameraStarted = true;

    // Switch background music to boss music
    SoundManager.Instance?.MeetNuclearMonkey();

    cameraFollow.FrameBossRoom(cameraPos, () =>
    {
        if (nuclearMonkeyController != null && !nuclearMonkeyAppear)
        {
            nuclearMonkeyController.Appear();
            nuclearMonkeyAppear = true;
        }
    });
}
    }
    
    public void OnLeaveLadder()
    {
        if (currentState == playerClimb)
        {
            ExitClimb();
        }
    }

    void Movement()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");
    }

    void Direction()
    {
        if (moveX == -1)
        {
            //di sang trai
            isRight = false;
            sr.flipX = false;
        }
        
        if (moveX == 1)
        {
            //di sang phai
            isRight = true;
            sr.flipX = true;
        }
    }

    public void ChangeState(IPlayerState newState)
    {
        if (newState == null || currentState == newState || (dead && newState != playerDie))
            return;

        currentState?.Exit();
    
        if (isClimb &&
            newState != playerClimb &&
            newState != playerClimbShoot &&
            newState != climbEndPoint)
        {
            ReleaseLadder();
        }
    
        currentState = newState;
        if (newState == playerHurt || newState == playerDie)
            ClearJumpAssistance();

        currentState.Enter();
    }

    public void ReturnToLocomotion()
    {
        if (dead)
            return;

        if (!isGround)
        {
            ChangeState(playerJump);
            return;
        }

        ChangeState(Mathf.Abs(moveX) > 0.01f ? (IPlayerState)playerRun : _playerIdle);
    }

    private void ClearJumpAssistance()
    {
        coyoteTimeCounter = 0f;
        jumpBufferCounter = 0f;
        jumpConsumed = true;
    }

    private void UpdateJumpAssistance()
    {
        if (dead || isClimb || currentState == playerHurt || tentawalGrabber != null)
        {
            ClearJumpAssistance();
            return;
        }

        coyoteTimeCounter = isGround && !jumpConsumed
            ? coyoteTime
            : Mathf.Max(0f, coyoteTimeCounter - Time.deltaTime);
        jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.W))
            jumpBufferCounter = jumpBufferTime;
    }

    public bool TryGroundJump()
    {
        if (dead || isClimb || jumpConsumed || tentawalGrabber != null ||
            currentState == playerHurt || PauseManager.IsGameplaySuspended)
            return false;

        bool canJump = isGround || coyoteTimeCounter > 0f;
        bool hasJumpInput = jumpBufferCounter > 0f || Input.GetKeyDown(KeyCode.W);
        if (!canJump || !hasJumpInput)
            return false;

        ClearJumpAssistance();
        isGround = false;
        Jump();
        return true;
    }

    public void ResetJumpAfterHurt()
    {
        ClearJumpAssistance();
        jumpConsumed = !isGround;
    }

    private void UpdateGroundState()
    {
        bool wasGrounded = isGround;
        isGround = rb.linearVelocity.y <= 0.05f && HasGroundBelow(0.06f);

        if (!wasGrounded && isGround)
        {
            jumpConsumed = false;
            if (foot != null && down != null)
                Instantiate(foot, down.transform.position, Quaternion.identity);
        }
    }

    public void FixedUpdate()
    {
        if (PauseManager.IsGameplaySuspended || dead || tentawalGrabber != null || rb == null || !rb.simulated)
            return;

        if (GameManager.Instance?.IsLevelEnding == true)
        {
            if (isClimb)
                ReleaseLadder();

            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (!isClimb)
        {
            UpdateGroundState();
            float horizontalSpeed = moveX * speed;
            if (currentState == playerHurt)
            {
                horizontalSpeed = knockbackCounter > 0f ? knockbackDirection * activeKnockbackForceX : 0f;
                knockbackCounter = Mathf.Max(0f, knockbackCounter - Time.fixedDeltaTime);
            }
            else
            {
                knockbackCounter = 0f;
            }

            rb.linearVelocity = new Vector2(horizontalSpeed, rb.linearVelocity.y);
            return;
        }

        if (currentState == climbEndPoint)
        {
            if (Mathf.Approximately(rb.position.y, climbTopY))
            {
                ExitClimb();
                return;
            }

            float nextY = Mathf.MoveTowards(
                rb.position.y, climbTopY, climSpeed * Time.fixedDeltaTime);

            rb.MovePosition(new Vector2(ladderX, nextY));
            return;
        }

        if (activeLadder == null || !nearbyLadders.Contains(activeLadder))
        {
            if (currentState != playerClimb || !TryFinishClimbAtTop())
                ExitClimb();

            return;
        }

        float verticalSpeed = currentState == playerClimb ? moveY * climSpeed : 0f;

        // Chỉ dò sàn ở nửa dưới thang để có thể đi qua mép sàn trên.
        if (verticalSpeed < 0f &&
            rb.position.y <= activeLadder.bounds.center.y &&
            HasGroundBelow(-verticalSpeed * Time.fixedDeltaTime))
        {
            ExitClimb();
            return;
        }

        rb.linearVelocity = new Vector2(0f, verticalSpeed);
    }

    public void ShootBullet()
    {
        if (PauseManager.IsGameplaySuspended || dead || bulletPrefab == null ||
            GameManager.Instance?.IsLevelEnding == true || KeyboardNavigation.LastUIInputFrame == Time.frameCount)
            return;

        firePoint = transform.GetChild(isRight ? 1 : 0);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        if (bullet.TryGetComponent(out BulletController bulletController))
            bulletController.setDirection(isRight);

        if (muzzleFlashPrefab != null)
        {
            Quaternion flashRotation = isRight ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);
            Instantiate(muzzleFlashPrefab, firePoint.position, flashRotation);
        }

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.Shoot);
    }

    public void Jump()
    {
        if (PauseManager.IsGameplaySuspended || dead)
            return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        SoundManager.Instance.PlaySfx(SoundManager.SoundID.Jump);
    }

    public void Climb()
    {
        if (PauseManager.IsGameplaySuspended || dead)
            return;

        rb.linearVelocity = new Vector2(0, moveY * climSpeed);
        rb.bodyType = RigidbodyType2D.Kinematic;
        if (moveY != 0)
        {
            StartCoroutine(ClimbCoroutine());
        }
    }

    IEnumerator ClimbCoroutine()
    {
        anim.SetInteger("Status", 9);
        yield return new WaitForSeconds(0.25f);
        anim.SetInteger("Status", 4);
    }
    
    public bool TryBeginTentawalGrab(TentawalController grabber)
    {
        if (dead || isClimb || tentawalGrabber != null || playerHurt == null ||
            rb == null || !rb.simulated || rb.bodyType != RigidbodyType2D.Dynamic)
            return false;

        tentawalGrabber = grabber;
        isGround = false;
        StopInvincibility();
        knockbackCounter = 0f;
        CancelShot();
        ClearJumpAssistance();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        ChangeState(playerHurt);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.PlayerHurt);

        return true;
    }

    public void MoveWithTentawal(TentawalController grabber, Vector2 position)
    {
        if (tentawalGrabber != grabber)
            return;

        Vector3 worldPosition = transform.position;
        worldPosition.x = position.x;
        worldPosition.y = position.y;
        transform.position = worldPosition;
    }

    public void EndTentawalGrab(TentawalController grabber, bool lethal)
    {
        if (tentawalGrabber != grabber)
            return;

        tentawalGrabber = null;

        if (lethal)
        {
            Dead();
            if (dead)
                return;
        }

        rb.position = transform.position;
        rb.simulated = true;
        isGround = HasGroundBelow(0.06f);
        jumpConsumed = !isGround;

        if (isGround)
            ChangeState(_playerIdle);
        else
            ChangeState(playerJump);
    }

    private void StartInvincibility()
    {
        invincibilityCounter = invincibilityDuration;
        blinkCounter = 0f;
        if (sr != null)
            sr.enabled = true;
    }

    private void UpdateInvincibility()
    {
        if (!IsInvincible)
            return;

        invincibilityCounter = Mathf.Max(0f, invincibilityCounter - Time.deltaTime);
        if (!IsInvincible)
        {
            StopInvincibility();
            return;
        }

        blinkCounter += Time.deltaTime;
        if (blinkCounter >= blinkInterval)
        {
            blinkCounter = 0f;
            if (sr != null)
                sr.enabled = !sr.enabled;
        }
    }

    private void StopInvincibility()
    {
        invincibilityCounter = 0f;
        blinkCounter = 0f;
        if (sr != null)
            sr.enabled = true;
    }

    private void ApplyKnockback(Vector2 sourcePosition)
    {
        if (rb == null || !rb.simulated || rb.bodyType != RigidbodyType2D.Dynamic)
            return;

        float differenceX = rb.position.x - sourcePosition.x;
        knockbackDirection = Mathf.Abs(differenceX) < 0.01f
            ? (isRight ? -1f : 1f)
            : Mathf.Sign(differenceX);
        activeKnockbackForceX = knockbackForceX;
        knockbackCounter = knockbackDuration;
        isGround = false;
        rb.linearVelocity = new Vector2(knockbackDirection * activeKnockbackForceX, knockbackForceY);
    }

    public void TakeDamage(float damage)
    {
        Vector2 position = rb != null ? rb.position : (Vector2)transform.position;
        TakeDamage(damage, position + Vector2.right * (isRight ? 1f : -1f));
    }

    public void TakeDamage(float damage, Vector2 sourcePosition)
    {
        if (PauseManager.IsGameplaySuspended || dead || tentawalGrabber != null ||
            IsInvincible || damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage))
            return;

        GameManager game = GameManager.Instance;
        if (game == null || game.IsLevelEnding)
            return;

        float oldHP = game.hp;
        game.hp = Mathf.Max(0f, oldHP - damage);
        if (game.hp <= 0f)
        {
            onHpChange?.Invoke(game.hp - oldHP);
            Dead();
            return;
        }

        StartInvincibility();
        onHpChange?.Invoke(game.hp - oldHP);
        CancelShot();
        ClearJumpAssistance();
        ChangeState(playerHurt);
        ApplyKnockback(sourcePosition);
        CameraShake.Play(damageShakeDuration, damageShakeStrength);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.PlayerHurt);

        PauseManager.RequestHitStop(0.06f);
    }

    public void TakeBossSpawnDamage(float damage, Vector2 bossPosition, float direction, float minimumDistance)
    {
        if (dead || PauseManager.IsGameplaySuspended || tentawalGrabber != null || rb == null || !rb.simulated)
            return;

        TakeDamage(damage, bossPosition);
        if (dead)
            return;

        if (isClimb)
            ReleaseLadder();

        if (rb.bodyType != RigidbodyType2D.Dynamic)
            return;

        CancelShot();
        ClearJumpAssistance();
        ChangeState(playerHurt);

        knockbackDirection = direction >= 0f ? 1f : -1f;
        knockbackCounter = Mathf.Max(bossKnockbackDuration, 0.01f);
        activeKnockbackForceX = Mathf.Max(bossKnockbackForceX, minimumDistance / knockbackCounter);
        isGround = false;
        rb.linearVelocity = new Vector2(knockbackDirection * activeKnockbackForceX, bossKnockbackForceY);
    }

    public void Dead()
    {
        GameManager game = GameManager.Instance;
        if (tentawalGrabber != null || dead || game == null || !game.BeginGameOver())
            return;

        dead = true;
        StopInvincibility();
        knockbackCounter = 0f;
        CancelShot();
        ClearJumpAssistance();
        if (game.hp > 0f)
        {
            float remainingHP = game.hp;
            game.hp = 0f;
            onHpChange?.Invoke(-remainingHP);
        }

        moveX = 0f;
        moveY = 0f;
        isMoving = false;
        isShooting = false;
        rb.linearVelocity = Vector2.zero;
        StopAllCoroutines();
        ChangeState(playerDie);

        if (SoundManager.Instance != null)
            SoundManager.Instance.StopPlayerRun();

        StartCoroutine(GameOver(game));
    }

    private IEnumerator GameOver(GameManager game)
    {
        if (!playerDieSound && SoundManager.Instance != null)
        {
            playerDieSound = true;
            SoundManager.Instance.PlaySfx(SoundManager.SoundID.GameOver);
        }

        yield return new WaitForSecondsRealtime(1f);
        game.currentScene = SceneManager.GetActiveScene().name;
        game.gameOver();
SceneLoader.Load(SceneNames.Replay);    
}
}
