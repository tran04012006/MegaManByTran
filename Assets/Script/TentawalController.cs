using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(BoxCollider2D), typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class TentawalController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float minX = 43.68f;
    [SerializeField] private float maxX = 70.68f;
    [SerializeField, Min(0.1f)] private float moveSpeed = 3f;
    [SerializeField, Min(0.1f)] private float minTravelDistance = 3f;

    [Header("Appear")]
    [SerializeField, Min(0.1f)] private float minIdleTime = 1f;
    [SerializeField, Min(0.1f)] private float maxIdleTime = 3f;
    [SerializeField, Min(0.1f)] private float appearTime = 1.5f;

    [Header("Grab")]
    [SerializeField] private Transform grabPoint;
    [SerializeField, Min(0.1f)] private float grabDuration = 1.2f;
    [SerializeField, Min(0.1f)] private float grabDistance = 2f;
    [SerializeField, Min(0.1f)] private float companionSpacing = 0.9f;
    [SerializeField, Min(0f)] private float grabHoldTime = 0.6f;
    private bool canPull;
    private Animator anim;
    private BoxCollider2D hitbox;
    private Rigidbody2D body;

    private float targetX;
    private bool isAppearing;
    private SpriteRenderer spriteRenderer;
    private readonly SpriteRenderer[] companions = new SpriteRenderer[2];
    private PlayerController grabbedPlayer;
    private Vector2 grabStart;
    private Vector2 grabbedPlayerOffset;
    private float grabElapsed;
    private bool grabCompleted;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        hitbox = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        hitbox.isTrigger = true;
        hitbox.enabled = true;

        body.bodyType = RigidbodyType2D.Kinematic;

        body.position = new Vector2(minX, body.position.y);
        targetX = PickNextTarget(body.position.x);
    }

    private void OnEnable()
    {
        if (grabCompleted)
            return;

        SetAppear(false);
        StartCoroutine(AppearanceLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (grabbedPlayer != null)
        {
            grabbedPlayer.EndTentawalGrab(this, lethal: false);
            body.position = grabStart;
        }

        grabbedPlayer = null;
        foreach (SpriteRenderer companion in companions)
        {
            if (companion != null)
                companion.gameObject.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        if (grabbedPlayer != null)
        {
            if (canPull)
                AdvanceGrab();

            return;
        }
        if (isAppearing || grabCompleted)
            return;

        Vector2 position = body.position;

        if (position.x == targetX)
            targetX = PickNextTarget(position.x);
            
        position.x = Mathf.MoveTowards(
            position.x,
            targetX,
            moveSpeed * Time.fixedDeltaTime);

        body.MovePosition(position);
    }

    private float PickNextTarget(float currentX)
    {
        if (maxX <= minX)
            return currentX;

        float distance = Mathf.Min(
            minTravelDistance, (maxX - minX) * 0.5f);

        bool canGoLeft = currentX - minX >= distance;
        bool canGoRight = maxX - currentX >= distance;

        if (canGoLeft && (!canGoRight || Random.value < 0.5f))
            return Random.Range(minX, currentX - distance);

        return Random.Range(currentX + distance, maxX);
    }

    private IEnumerator AppearanceLoop()
    {
        while (true)
        {
            float idleTime = Random.Range(minIdleTime, maxIdleTime);
            yield return new WaitForSeconds(idleTime);

            SetAppear(true);
            yield return new WaitForSeconds(appearTime);

            SetAppear(false);
        }
    }

    private void SetAppear(bool appearing)
    {
        isAppearing = appearing;
        anim.SetInteger("Status", appearing ? 1 : 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || grabbedPlayer != null || grabCompleted)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || !player.TryBeginTentawalGrab(this))
            return;

        grabbedPlayer = player;
        grabStart = body.position;
        Vector2 grabPosition = grabPoint != null
            ? (Vector2)grabPoint.position
            : (Vector2)hitbox.bounds.center;

// Đảm bảo vị trí mới thấp hơn vị trí player lúc chạm Tentawal.
        grabPosition.y = Mathf.Min(grabPosition.y, player.transform.position.y) - 0.5f;

        grabbedPlayerOffset = grabPosition - grabStart;
        grabbedPlayer.MoveWithTentawal(this, grabPosition);
        grabElapsed = 0f;
        canPull = false;

        StopAllCoroutines();
        isAppearing = true;
        anim.SetInteger("Status", 2);
        ShowCompanion(0, -companionSpacing);
        ShowCompanion(1, companionSpacing);

        StartCoroutine(WaitBeforePull());
    }
    
    private IEnumerator WaitBeforePull()
    {
        yield return new WaitForSeconds(grabHoldTime);
        canPull = true;
    }

    private void AdvanceGrab()
    {
        grabElapsed += Time.fixedDeltaTime;
        float progress = Mathf.Clamp01(grabElapsed / grabDuration);
        float distance = Mathf.SmoothStep(0f, grabDistance, progress);
        Vector2 position = grabStart + Vector2.down * distance;

        body.position = position;
        grabbedPlayer.MoveWithTentawal(this, position + grabbedPlayerOffset);

        if (progress >= 1f)
        {
            grabCompleted = true;
            grabbedPlayer.EndTentawalGrab(this, lethal: true);
            grabbedPlayer = null;
        }
    }

    private void ShowCompanion(int index, float offset)
    {
        SpriteRenderer companion = companions[index];
        if (companion == null)
        {
            GameObject visual = new GameObject("Tentawal Companion");
            visual.layer = gameObject.layer;
            visual.transform.SetParent(transform, false);

            companion = visual.AddComponent<SpriteRenderer>();
            companion.sharedMaterial = spriteRenderer.sharedMaterial;
            companion.sortingLayerID = spriteRenderer.sortingLayerID;
            companion.sortingOrder = spriteRenderer.sortingOrder;
            companion.color = spriteRenderer.color;
            companions[index] = companion;
        }

        companion.transform.localPosition = new Vector3(offset, 0f, 0f);
        companion.sprite = spriteRenderer.sprite;
        companion.flipX = spriteRenderer.flipX;
        companion.flipY = spriteRenderer.flipY;
        companion.gameObject.SetActive(true);
    }

    private void LateUpdate()
    {
        foreach (SpriteRenderer companion in companions)
        {
            if (companion == null || !companion.gameObject.activeSelf)
                continue;

            companion.sprite = spriteRenderer.sprite;
            companion.flipX = spriteRenderer.flipX;
            companion.flipY = spriteRenderer.flipY;
        }
    }
}
