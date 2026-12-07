using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private PlayerController player;

    [Header("Follow Settings")]
    [SerializeField, Min(0.01f)]
    private float followSpeed = 8f;

    [SerializeField]
    private float horizontalOffset;

    [SerializeField]
    private float verticalOffset = -0.27f;

    [Header("Dead Zone")]
    [SerializeField, Min(0f)]
    private float horizontalDeadZone = 0.5f;

    [SerializeField, Min(0f)]
    private float verticalDeadZone = 1.5f;

    [Header("Look Ahead")]
    [SerializeField]
    private bool useLookAhead;

    [SerializeField, Min(0f)]
    private float lookAhead = 1.5f;

    [SerializeField, Min(0f)]
    private float movementThreshold = 0.1f;

    [Header("Level Camera Boundaries")]
    [SerializeField] private bool useBounds;

    [SerializeField] private Transform bottomLeft;

    [SerializeField] private Transform topRight;

    [Header("Boss Camera")]
    [SerializeField, Min(0.01f)]
    private float bossPanSpeed = 5f;

    [Header("Boss Area Boundaries")]
    [SerializeField]
    private Transform bossBottomLeft;

    [SerializeField]
    private Transform bossTopRight;

    [Header("Boss Follow Settings")]
    [SerializeField, Min(0.01f)]
    private float bossFollowSpeed = 8f;

    [SerializeField, Min(0f)]
    private float bossHorizontalDeadZone = 0.3f;

    [SerializeField, Min(0f)]
    private float bossVerticalDeadZone = 1.5f;

    [SerializeField]
    private bool bossFollowVertical = false;

    [Header("Screen Shake")]
    [SerializeField]
    private bool enableScreenShake = true;

    [SerializeField, Range(0f, 2f)]
    private float shakeMultiplier = 1f;

    private Camera mainCamera;

    private float previousPlayerX;
    private float currentLookAhead;

    private Vector3 basePosition;

    private Vector3? bossPosition;

    private Action onBossCameraArrived;

    private bool isBossAreaActive;

    private float bossFixedY;

    private float shakeDuration;
    private float shakeRemaining;
    private float shakeStrength;

    private bool initialized;

    public bool IsBossCameraLocked =>
        bossPosition.HasValue || isBossAreaActive;

    public bool IsBossAreaActive =>
        isBossAreaActive;

    // ======================================
    // INITIALIZATION
    // ======================================

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();

        basePosition = transform.position;
    }

    private void Start()
    {
        if (player == null)
        {
            player =
                FindAnyObjectByType<PlayerController>();
        }

        if (player == null)
        {
            Debug.LogWarning(
                "CameraFollow: Player not found.",
                this
            );

            return;
        }

        Vector3 position =
            player.transform.position;

        previousPlayerX = position.x;

        position.x += horizontalOffset;

        position.y += verticalOffset;

        position.z = transform.position.z;

        basePosition = ClampToBounds(position);

        transform.position = basePosition;

        initialized = true;
    }

    // ======================================
    // CAMERA UPDATE
    // ======================================

    private void LateUpdate()
    {
        if (!initialized)
            return;

        if (PauseManager.IsGameplaySuspended ||
            player == null ||
            player.dead)
        {
            StopShake();

            return;
        }

        Action onArrived = null;

        if (!PauseManager.IsHitStopped)
        {
            if (bossPosition.HasValue)
            {
                // Giai đoạn di chuyển vào Boss Area.
                onArrived = UpdateBossCamera();
            }
            else if (isBossAreaActive)
            {
                // Theo player trong Boss Area.
                FollowPlayerInBossArea();
            }
            else
            {
                // Theo player trong level bình thường.
                Vector3 target =
                    player.transform.position;

                UpdateLookAhead(target.x);

                FollowPlayer(target);
            }
        }

        basePosition =
            ClampToBounds(basePosition);

        transform.position = ClampToBounds(
            basePosition + UpdateShake()
        );

        onArrived?.Invoke();
    }

    // ======================================
    // LOOK AHEAD
    // ======================================

    private void UpdateLookAhead(float playerX)
    {
        float deltaX =
            playerX - previousPlayerX;

        previousPlayerX = playerX;

        if (!useLookAhead)
        {
            currentLookAhead = 0f;

            return;
        }

        if (Time.deltaTime <= 0f)
            return;

        float actualSpeedX =
            deltaX / Time.deltaTime;

        if (Mathf.Abs(actualSpeedX) >
            movementThreshold)
        {
            currentLookAhead =
                Mathf.Sign(actualSpeedX) *
                lookAhead;
        }
    }

    // ======================================
    // NORMAL FOLLOW
    // ======================================

    private void FollowPlayer(Vector3 target)
    {
        Vector3 position = basePosition;

        target.x +=
            horizontalOffset + currentLookAhead;

        target.y += verticalOffset;

        float differenceX =
            target.x - position.x;

        float differenceY =
            target.y - position.y;

        Vector3 destination = new Vector3(
            target.x - Mathf.Clamp(
                differenceX,
                -horizontalDeadZone,
                horizontalDeadZone
            ),
            target.y - Mathf.Clamp(
                differenceY,
                -verticalDeadZone,
                verticalDeadZone
            ),
            position.z
        );

        float smoothing =
            1f - Mathf.Exp(
                -followSpeed * Time.deltaTime
            );

        basePosition = Vector3.Lerp(
            position,
            ClampToBounds(destination),
            smoothing
        );
    }

    // ======================================
    // BOSS AREA FOLLOW
    // ======================================

    private void FollowPlayerInBossArea()
    {
        Vector3 target =
            player.transform.position;

        Vector3 position = basePosition;

        // Không sử dụng Look Ahead trong Boss Area.
        currentLookAhead = 0f;

        target.x += horizontalOffset;

        target.y += verticalOffset;

        float differenceX =
            target.x - position.x;

        float differenceY =
            target.y - position.y;

        float destinationX =
            target.x - Mathf.Clamp(
                differenceX,
                -bossHorizontalDeadZone,
                bossHorizontalDeadZone
            );

        float destinationY;

        if (bossFollowVertical)
        {
            destinationY =
                target.y - Mathf.Clamp(
                    differenceY,
                    -bossVerticalDeadZone,
                    bossVerticalDeadZone
                );
        }
        else
        {
            // Chỉ theo player trên trục X.
            destinationY = bossFixedY;
        }

        Vector3 destination = new Vector3(
            destinationX,
            destinationY,
            position.z
        );

        float smoothing =
            1f - Mathf.Exp(
                -bossFollowSpeed * Time.deltaTime
            );

        basePosition = Vector3.Lerp(
            position,
            ClampToBossBounds(destination),
            smoothing
        );
    }

    // ======================================
    // CAMERA BOUNDARIES
    // ======================================

    private Vector3 ClampToBounds(
        Vector3 position)
    {
        // Boss Area có giới hạn riêng.
        if (isBossAreaActive)
        {
            return ClampToBossBounds(position);
        }

        return ClampToLevelBounds(position);
    }

    private Vector3 ClampToLevelBounds(
        Vector3 position)
    {
        if (!useBounds)
            return position;

        return ClampPosition(
            position,
            bottomLeft,
            topRight
        );
    }

    private Vector3 ClampToBossBounds(
        Vector3 position)
    {
        if (bossBottomLeft == null ||
            bossTopRight == null)
        {
            return ClampToLevelBounds(position);
        }

        return ClampPosition(
            position,
            bossBottomLeft,
            bossTopRight
        );
    }

    private Vector3 ClampPosition(
        Vector3 position,
        Transform minPoint,
        Transform maxPoint)
    {
        if (minPoint == null ||
            maxPoint == null ||
            mainCamera == null ||
            !mainCamera.orthographic)
        {
            return position;
        }

        Vector3 min = Vector3.Min(
            minPoint.position,
            maxPoint.position
        );

        Vector3 max = Vector3.Max(
            minPoint.position,
            maxPoint.position
        );

        float halfHeight =
            mainCamera.orthographicSize;

        float halfWidth =
            halfHeight * mainCamera.aspect;

        position.x = ClampAxis(
            position.x,
            min.x,
            max.x,
            halfWidth
        );

        position.y = ClampAxis(
            position.y,
            min.y,
            max.y,
            halfHeight
        );

        return position;
    }

    private static float ClampAxis(
        float position,
        float min,
        float max,
        float viewExtent)
    {
        return min + viewExtent <= max - viewExtent

            ? Mathf.Clamp(
                position,
                min + viewExtent,
                max - viewExtent
            )

            : (min + max) * 0.5f;
    }

    // ======================================
    // BOSS CAMERA TRANSITION
    // ======================================

    public void FrameBossRoom(
        Transform anchor,
        Action onArrived)
    {
        if (anchor == null)
        {
            Debug.LogWarning(
                "Boss camera anchor is null.",
                this
            );

            return;
        }

        if (bossBottomLeft == null ||
            bossTopRight == null)
        {
            Debug.LogWarning(
                "Boss Area Bounds are not assigned.",
                this
            );
        }

        StopShake();

        isBossAreaActive = false;

        currentLookAhead = 0f;

        Vector3 destination = anchor.position;

        destination.z = basePosition.z;

        bossPosition = destination;

        onBossCameraArrived = onArrived;
    }

    private Action UpdateBossCamera()
    {
        Vector3 destination =
            ClampToBossBounds(
                ClampToLevelBounds(
                    bossPosition.Value
                )
            );

        basePosition = Vector3.MoveTowards(
            basePosition,
            destination,
            bossPanSpeed * Time.deltaTime
        );

        if ((basePosition - destination)
                .sqrMagnitude > 0.0001f)
        {
            return null;
        }

        basePosition = destination;

        bossFixedY = destination.y;

        // Kết thúc camera transition.
        bossPosition = null;

        // Bắt đầu theo player trong Boss Area.
        isBossAreaActive = true;

        currentLookAhead = 0f;

        if (player != null)
        {
            previousPlayerX =
                player.transform.position.x;
        }

        Action callback =
            onBossCameraArrived;

        onBossCameraArrived = null;

        return callback;
    }

    public void UnlockBossCamera()
    {
        bossPosition = null;

        onBossCameraArrived = null;

        isBossAreaActive = false;

        currentLookAhead = 0f;

        if (player != null)
        {
            previousPlayerX =
                player.transform.position.x;
        }
    }

    // ======================================
    // SCREEN SHAKE
    // ======================================

    public void Shake(
        float duration,
        float strength)
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            !enableScreenShake ||
            shakeMultiplier <= 0f ||
            PauseManager.IsGameplaySuspended ||
            player == null ||
            player.dead ||
            duration <= 0f ||
            float.IsNaN(duration) ||
            float.IsInfinity(duration) ||
            strength <= 0f ||
            float.IsNaN(strength) ||
            float.IsInfinity(strength))
        {
            return;
        }

        shakeStrength = shakeRemaining > 0f

            ? Mathf.Max(shakeStrength, strength)

            : strength;

        shakeRemaining = Mathf.Max(
            shakeRemaining,
            duration
        );

        shakeDuration = shakeRemaining;
    }

    private Vector3 UpdateShake()
    {
        if (!enableScreenShake ||
            shakeMultiplier <= 0f ||
            shakeRemaining <= 0f)
        {
            shakeRemaining = 0f;
            shakeDuration = 0f;
            shakeStrength = 0f;

            return Vector3.zero;
        }

        float strength =
            shakeStrength *
            shakeMultiplier *
            (shakeRemaining / shakeDuration);

        Vector2 offset =
            UnityEngine.Random.insideUnitCircle *
            strength;

        shakeRemaining = Mathf.Max(
            0f,
            shakeRemaining -
            Time.unscaledDeltaTime
        );

        return new Vector3(
            offset.x,
            offset.y,
            0f
        );
    }

    public void StopShake()
    {
        shakeRemaining = 0f;
        shakeDuration = 0f;
        shakeStrength = 0f;

        if (initialized)
        {
            transform.position = basePosition;
        }
    }

    public void SetScreenShakeMultiplier(
        float value)
    {
        if (float.IsNaN(value) ||
            float.IsInfinity(value))
        {
            return;
        }

        shakeMultiplier =
            Mathf.Clamp(value, 0f, 2f);

        if (shakeMultiplier <= 0f)
        {
            StopShake();
        }
    }

    private void OnDisable()
    {
        StopShake();
    }

    // ======================================
    // EDITOR GIZMOS
    // ======================================

    private void OnDrawGizmosSelected()
    {
        if (useBounds)
        {
            DrawBounds(
                bottomLeft,
                topRight,
                Color.green
            );
        }

        DrawBounds(
            bossBottomLeft,
            bossTopRight,
            Color.yellow
        );
    }

    private void DrawBounds(
        Transform minPoint,
        Transform maxPoint,
        Color color)
    {
        if (minPoint == null ||
            maxPoint == null)
        {
            return;
        }

        Vector3 min = Vector3.Min(
            minPoint.position,
            maxPoint.position
        );

        Vector3 max = Vector3.Max(
            minPoint.position,
            maxPoint.position
        );

        Vector3 size = max - min;

        size.z = 0.1f;

        Gizmos.color = color;

        Gizmos.DrawWireCube(
            (min + max) * 0.5f,
            size
        );
    }
}