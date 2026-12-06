using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(BoxCollider2D), typeof(Rigidbody2D))]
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
    [SerializeField, Min(0.1f)] private float pullSpeed = 8f;

    private Animator anim;
    private BoxCollider2D hitbox;
    private Rigidbody2D body;

    private float targetX;
    private bool isAppearing;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        hitbox = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();

        body.bodyType = RigidbodyType2D.Kinematic;

        body.position = new Vector2(minX, body.position.y);
        targetX = PickNextTarget(body.position.x);
    }

    private void OnEnable()
    {
        SetAppear(false);
        StartCoroutine(AppearanceLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void FixedUpdate()
    {
        if (isAppearing)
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
        if (!isActiveAndEnabled)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.dead || player.isClimb)
            return;

        Rigidbody2D playerBody = player.rb;
        if (playerBody == null || playerBody.bodyType != RigidbodyType2D.Dynamic)
            return;
        player.boxCollider.isTrigger = true;
        Vector2 velocity = playerBody.linearVelocity;
        velocity.y = Mathf.Min(velocity.y, -pullSpeed);
        playerBody.linearVelocity = velocity;
    }
}