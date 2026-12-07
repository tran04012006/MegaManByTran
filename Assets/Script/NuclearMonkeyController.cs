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

    [Header("Attack Settings")]
    [SerializeField, Min(0.1f)] private float singleTelegraphTime = 0.55f;
    [SerializeField, Min(0.1f)] private float tripleTelegraphTime = 0.8f;
    [SerializeField, Min(0.1f)] private float attackDuration = 1f;
    [SerializeField, Min(0.01f)] private float attackInterval = 0.25f;
    [SerializeField, Min(0.1f)] private float singleRecoveryTime = 1.2f;
    [SerializeField, Min(0.1f)] private float tripleRecoveryTime = 1.8f;
    [SerializeField, Range(0f, 1f)] private float tripleAttackChance = 0.4f;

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
    private bool previousAttackWasTriple;

    private enum BattleState { Hidden, Appearing, Telegraph, Attacking, Recovery, Teleporting, Dead }

    private BattleState battleState;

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
        float differenceX = playerController.transform.position.x - transform.position.x;
        if (Mathf.Abs(differenceX) < 0.01f)
            return;

        isRight = differenceX > 0f;
        sr.flipX = isRight;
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
        SoundManager.Instance?.MeetNuclearMonkey();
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
            bool triple = !previousAttackWasTriple && Random.value < tripleAttackChance;
            previousAttackWasTriple = triple;
            yield return AttackRoutine(triple);

            if (!CanFight())
                break;

            yield return TeleportRoutine();
        }

        battleCoroutine = null;
        StopBattle();
    }

    private IEnumerator AttackRoutine(bool triple)
    {
        battleState = BattleState.Telegraph;
        LookAtPlayer();
        directionLocked = true;
        telegraph?.Show();
        yield return new WaitForSeconds(triple ? tripleTelegraphTime : singleTelegraphTime);
        telegraph?.Hide();

        int throwCount = triple ? 3 : 1;
        for (int i = 0; i < throwCount; i++)
        {
            if (!CanFight())
                yield break;

            battleState = BattleState.Attacking;
            shotPending = true;
            throwEventReceived = false;
            animator.SetInteger(Status, AttackStatus);
            yield return new WaitForSeconds(attackDuration);

            shotPending = false;
            animator.SetInteger(Status, IdleStatus);
            if (i + 1 < throwCount)
                yield return new WaitForSeconds(attackInterval);
        }

        battleState = BattleState.Recovery;
        directionLocked = false;
        yield return new WaitForSeconds(triple ? tripleRecoveryTime : singleRecoveryTime);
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
        if (monkeyThrow.TryThrowBullet(isRight, bossColliders))
            SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossAttack);
    }

    private IEnumerator AppearRoutine()
    {
        battleState = BattleState.Appearing;
        directionLocked = true;
        SetBossColliders(false);
        animator.SetInteger(Status, IdleStatus);
        SpawnEffect(particlePrefab);
        SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossAppear);

        float elapsed = 0f;
        while (elapsed < appearDuration && CanFight())
        {
            sr.enabled = Mathf.FloorToInt(elapsed / 0.1f) % 2 != 0;
            yield return null;
            elapsed += Time.deltaTime;
        }

        sr.enabled = true;
        if (CanFight())
            SetBossColliders(true);

        directionLocked = false;
    }

    private IEnumerator TeleportRoutine()
    {
        battleState = BattleState.Teleporting;
        directionLocked = true;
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
        if (!CanFight() || battleState == BattleState.Appearing || battleState == BattleState.Teleporting ||
            PauseManager.IsGameplaySuspended)
            return;

        float previousHP = hp;
        base.OnTriggerEnter2D(other);
        if (other.CompareTag("Bullet") && !isDefeated && hp < previousHP)
            SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossDamage);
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
        battleState = BattleState.Dead;
        StopBattle();
        sr.enabled = true;
        SoundManager.Instance?.PlaySfx(SoundManager.SoundID.BossDie);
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

        GameManager game = GameManager.Instance;
        if (gameObject.scene.name == SceneNames.Level03 && game != null && game.CompleteCurrentLevel())
        {
            SceneLoader.Load(SceneNames.Checkpoint);
            yield break;
        }

        Destroy(gameObject);
    }

    private void SpawnEffect(GameObject prefab)
    {
        if (prefab != null)
            Instantiate(prefab, transform.position, Quaternion.identity);
    }

    private void OnDisable() => StopBattle();
}
