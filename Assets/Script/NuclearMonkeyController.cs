using System.Collections;
using UnityEngine;

public class NuclearMonkeyController : EnemyController
{
    [Header("References")]
    public PlayerController playerController;
    public GameObject particlePrefab;
    public GameObject afterDie_1;
    public GameObject afterDie_2;
    public Transform pos;
    public bool isRight;
    [SerializeField] private BossTelegraph telegraph;

    [Header("Ending Dialogue")]
    [SerializeField] private BossEndingDialogue endingDialogue;
    [SerializeField, Min(0f)] private float endingDialogueDelay = 0.5f;

    [Header("Boss Phase Thresholds")]
    [SerializeField, Range(0f, 1f)] private float phase2Threshold = 0.6f;
    [SerializeField, Range(0f, 1f)] private float phase3Threshold = 0.25f;

    [Header("Phase 1 - Normal")]
    [SerializeField, Min(0.1f)] private float phase1TelegraphTime = 0.8f;
    [SerializeField, Min(0.1f)] private float phase1RecoveryTime = 2.5f;

    [Header("Phase 2 - Aggressive")]
    [SerializeField, Min(0.1f)] private float phase2TelegraphTime = 0.7f;
    [SerializeField, Min(0.1f)] private float phase2RecoveryTime = 2.2f;

    [Header("Phase 3 - Critical")]
    [SerializeField, Min(0.1f)] private float phase3TelegraphTime = 0.65f;
    [SerializeField, Min(0.1f)] private float phase3RecoveryTime = 2f;

    [Header("Attack Settings")]
    [SerializeField, Min(0.1f)] private float attackDuration = 1f;

    [Header("Appearance")]
    [SerializeField, Min(0.1f)] private float appearDuration = 0.6f;
    [SerializeField, Min(0f)] private float teleportDelay = 0.4f;

    [Header("Boss Explosion Feedback")]
    [SerializeField, Min(0f)] private float smallExplosionShake = 0.12f;
    [SerializeField, Min(0f)] private float finalExplosionShake = 0.25f;

    private static readonly int Status = Animator.StringToHash("Status");
    private const int IdleStatus = 0;
    private const int AttackStatus = 1;

    private Animator animator;
    private MonkeyThrow monkeyThrow;
    private Collider2D[] bossColliders;
    private BoxCollider2D bodyCollider;
    private Vector2 originalColliderOffset;
    private Vector2 originalColliderSize;

    [Header("Right Side Collider")]
    [SerializeField]
    private Vector2 rightColliderCorrection = Vector2.zero;

    private bool[] originalColliderStates;
    private Vector3 originalPosition;
    private Coroutine battleCoroutine;
    private bool initialized;
    private bool battleStarted;
    private bool isDefeated;
    private bool directionLocked;
    private bool shotPending;
    private bool throwEventReceived;
    private bool atOriginalPosition = true;

    public enum BossPhase { Normal, Aggressive, Critical, Defeated }

    public BossPhase CurrentPhase { get; private set; } = BossPhase.Normal;

    private enum BattleState { Hidden, Appearing, Telegraph, Attacking, Recovery, Teleporting, Dead }

    private BattleState battleState;

    private void OnValidate()
    {
        phase2Threshold = Mathf.Clamp01(phase2Threshold);
        phase3Threshold = Mathf.Clamp(phase3Threshold, 0f, phase2Threshold);
    }

    protected override void Start()
    {
        InitializeBoss();

        if (!battleStarted)
        {
            SetBossColliders(false);
            sr.enabled = false;
            gameObject.SetActive(false);
        }
    }

    private void InitializeBoss()
    {
        if (initialized)
            return;

        base.Start();
        animator = GetComponent<Animator>();
        monkeyThrow = GetComponent<MonkeyThrow>();
        bodyCollider = GetComponent<BoxCollider2D>();
        if (bodyCollider != null)
        {
            originalColliderOffset = bodyCollider.offset;
            originalColliderSize = bodyCollider.size;
        }

        if (telegraph == null)
            telegraph = GetComponent<BossTelegraph>();

        bossColliders = GetComponentsInChildren<Collider2D>(true);
        originalColliderStates = new bool[bossColliders.Length];
        for (int i = 0; i < bossColliders.Length; i++)
            originalColliderStates[i] = bossColliders[i].enabled;

        originalPosition = transform.position;
        initialized = true;
    }

    private void Update()
    {
        if (!battleStarted || isDefeated)
            return;

        if (!CanFight())
        {
            StopBattle();
            return;
        }

        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        if (!directionLocked)
            LookAtPlayer();

        if (shotPending && throwEventReceived)
            ReleaseShot();
    }

    private void LookAtPlayer()
    {
        if (playerController == null)
            return;

        float differenceX =
            playerController.transform.position.x
            - transform.position.x;

        if (Mathf.Abs(differenceX) >= 0.01f)
        {
            isRight = differenceX > 0f;
            sr.flipX = isRight;
        }

        UpdateBossCollider();
    }

    private void UpdateBossCollider()
    {
        if (bodyCollider == null)
            return;

        bodyCollider.size = originalColliderSize;

        Vector2 offset = new Vector2(
            sr.flipX
                ? -originalColliderOffset.x
                : originalColliderOffset.x,
            originalColliderOffset.y
        );

        bool isOnRightSide =
            pos != null &&
            transform.position.x >
            (originalPosition.x + pos.position.x) / 2f;

        if (isOnRightSide)
        {
            offset += rightColliderCorrection;
        }

        bodyCollider.offset = offset;
    }

    public void Appear()
    {
        if (battleStarted || isDefeated || SceneLoader.IsLoading)
            return;

        InitializeBoss();
        if (playerController == null)
            playerController = FindAnyObjectByType<PlayerController>();

        if (playerController == null || playerController.dead || animator == null || monkeyThrow == null)
            return;

        battleStarted = true;
        gameObject.SetActive(true);
        PlayBossMusic();
        battleCoroutine = StartCoroutine(BattleLoop());
    }

    private bool CanFight()
    {
        GameManager game = GameManager.Instance;
        return battleStarted && !isDefeated && playerController != null && !playerController.dead &&
               !SceneLoader.IsLoading && (game == null || !game.IsLevelEnding);
    }

    private IEnumerator BattleLoop()
    {
        yield return AppearRoutine();

        while (CanFight())
        {
            UpdateBossPhase();
            yield return AttackRoutine();

            if (!CanFight())
                break;

            yield return TeleportRoutine();
        }

        battleCoroutine = null;
        StopBattle();
    }

    private void UpdateBossPhase()
    {
        float health = HealthPercentage;
        BossPhase nextPhase = BossPhase.Normal;
        if (health <= phase3Threshold)
            nextPhase = BossPhase.Critical;
        else if (health <= phase2Threshold)
            nextPhase = BossPhase.Aggressive;

        if (CurrentPhase == nextPhase)
            return;

        CurrentPhase = nextPhase;
        CameraShake.Play(0.12f, 0.05f);
    }

    private IEnumerator AttackRoutine()
{
    (float telegraphTime, float recoveryTime) = CurrentPhase switch
    {
        BossPhase.Aggressive =>
            (phase2TelegraphTime, phase2RecoveryTime),

        BossPhase.Critical =>
            (phase3TelegraphTime, phase3RecoveryTime),

        _ => (phase1TelegraphTime, phase1RecoveryTime)
    };

    battleState = BattleState.Telegraph;

    LookAtPlayer();

    directionLocked = true;

    animator.SetInteger(Status, IdleStatus);

    telegraph?.Show();

    yield return new WaitForSeconds(telegraphTime);

    telegraph?.Hide();

    if (!CanFight())
        yield break;

    battleState = BattleState.Attacking;

    shotPending = true;
    throwEventReceived = false;

    // Restore original boss attack sound
    SoundManager.Instance?.PlaySfx(
        SoundManager.SoundID.BossAttack
    );

    animator.SetInteger(Status, AttackStatus);

    yield return new WaitForSeconds(attackDuration);

    shotPending = false;
    throwEventReceived = false;

    animator.SetInteger(Status, IdleStatus);

    if (!CanFight())
        yield break;

    battleState = BattleState.Recovery;

    directionLocked = false;

    yield return new WaitForSeconds(recoveryTime);
}
    // Called by the combat Attack clip.
    public void Throw()
    {
        if (!CanFight() || battleState != BattleState.Attacking || !shotPending)
            return;

        throwEventReceived = true;
        if (!PauseManager.IsGameplaySuspended && !PauseManager.IsHitStopped)
            ReleaseShot();
    }

   private void ReleaseShot()
{
    shotPending = false;
    throwEventReceived = false;

    monkeyThrow.TryThrowBullet(isRight, bossColliders);
}

    private IEnumerator AppearRoutine()
    {
        battleState = BattleState.Appearing;
        directionLocked = true;
        SetBossColliders(false);
        animator.SetInteger(Status, IdleStatus);
        SpawnEffect(particlePrefab);
        PlayAppearSound();

        float elapsed = 0f;
        while (elapsed < appearDuration && CanFight())
        {
            sr.enabled = Mathf.FloorToInt(elapsed / 0.1f) % 2 != 0;
            yield return null;
            elapsed += Time.deltaTime;
        }

        sr.enabled = true;
        if (CanFight())
        {
            LookAtPlayer();
            SetBossColliders(true);
            PushPlayerAwayOnSpawn();
        }

        directionLocked = false;
    }

    private void PushPlayerAwayOnSpawn()
    {
        if (playerController == null || playerController.dead || bodyCollider == null || !bodyCollider.enabled)
            return;

        BoxCollider2D playerCollider = playerController.GetComponent<BoxCollider2D>();
        if (playerCollider == null || !playerCollider.enabled)
            return;

        Physics2D.SyncTransforms();

        Bounds playerBounds = playerCollider.bounds;
        Bounds monkeyBounds = bodyCollider.bounds;
        if (!monkeyBounds.Intersects(playerBounds))
            return;

        float arenaCenterX = pos != null ? (originalPosition.x + pos.position.x) / 2f : transform.position.x;
        float direction = transform.position.x >= arenaCenterX ? -1f : 1f;

        const float padding = 0.25f;
        float minimumDistance = direction < 0f
            ? playerBounds.max.x - monkeyBounds.min.x + padding
            : monkeyBounds.max.x - playerBounds.min.x + padding;

        playerController.TakeBossSpawnDamage(enemyData.damage, monkeyBounds.center, direction,
            Mathf.Max(0f, minimumDistance));
    }

    private IEnumerator TeleportRoutine()
    {
        battleState = BattleState.Teleporting;
        directionLocked = true;
        shotPending = false;
        throwEventReceived = false;
        SetBossColliders(false);
        sr.enabled = false;
        SpawnEffect(particlePrefab);
        yield return new WaitForSeconds(teleportDelay);

        if (!CanFight())
            yield break;

        if (pos != null)
        {
            atOriginalPosition = !atOriginalPosition;
            transform.position = atOriginalPosition ? originalPosition : pos.position;
        }

        yield return AppearRoutine();
    }

    private void SetBossColliders(bool active)
    {
        if (bossColliders == null)
            return;

        for (int i = 0; i < bossColliders.Length; i++)
        {
            if (bossColliders[i] != null)
                bossColliders[i].enabled = active && originalColliderStates[i];
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (!CanFight() ||
            battleState == BattleState.Teleporting ||
            PauseManager.IsGameplaySuspended)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            if (!player.dead && !player.IsInvincible)
                player.TakeDamage(enemyData.damage, transform.position);

            return;
        }

        if (battleState == BattleState.Appearing)
            return;

        float previousHP = hp;
        base.OnTriggerEnter2D(other);
        if (other.CompareTag("Bullet") && !isDefeated && hp < previousHP)
            PlayHurtSound();
    }

    private void StopBattle()
    {
        if (battleCoroutine != null)
        {
            StopCoroutine(battleCoroutine);
            battleCoroutine = null;
        }

        battleStarted = false;
        shotPending = false;
        throwEventReceived = false;
        telegraph?.Hide();
        SetBossColliders(false);

        if (animator != null && animator.isActiveAndEnabled)
            animator.SetInteger(Status, IdleStatus);
    }

    public override void IsDead()
{
    if (isDefeated)
        return;

    isDefeated = true;

    CurrentPhase = BossPhase.Defeated;
    battleState = BattleState.Dead;

    StopBattle();

    sr.enabled = true;

    // Restore original boss death sound
    SoundManager.Instance?.PlaySfx(
        SoundManager.SoundID.BossDie
    );

    StartCoroutine(DeathRoutine());
}

    private IEnumerator DeathRoutine()
{
    for (int i = 0; i < 3; i++)
    {
        SpawnEffect(afterDie_1);
        CameraShake.Play(0.15f, smallExplosionShake);

        yield return new WaitForSeconds(0.5f);
    }

    SpawnEffect(afterDie_2);
    CameraShake.Play(0.35f, finalExplosionShake);

    yield return new WaitForSeconds(0.6f);

    sr.enabled = false;
    SetBossColliders(false);

    GameManager game = GameManager.Instance;
    SoundManager sound = SoundManager.Instance;

    if (gameObject.scene.name == SceneNames.Level03 &&
        game != null)
    {
        sound?.StopBackgroundMusic();

        if (game.CompleteCurrentLevel())
        {
            if (endingDialogue != null)
            {
                if (endingDialogueDelay > 0f)
                {
                    yield return new WaitForSecondsRealtime(
                        endingDialogueDelay
                    );
                }

                yield return endingDialogue.PlayDialogue();
            }

            // Load Checkpoint immediately after Next.
            if (!SceneLoader.Load(SceneNames.Checkpoint))
            {
                Debug.LogError(
                    "Could not load Checkpoint scene.",
                    this
                );
            }

            yield break;
        }
    }

    Destroy(gameObject);
}

    private void SpawnEffect(GameObject prefab)
    {
        if (prefab != null)
            Instantiate(prefab, transform.position, Quaternion.identity);
    }

    private void PlayBossMusic() => SoundManager.Instance?.MeetNuclearMonkey();

    private void PlayAppearSound() => SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossAppear);

    private void PlayAttackSound() => SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossAttack);

    private void PlayHurtSound() => SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossDamage);

    private void PlayDieSound() => SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossDie);

    private void OnDisable() => StopBattle();
}
