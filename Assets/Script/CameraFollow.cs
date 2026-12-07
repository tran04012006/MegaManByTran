using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private PlayerController player;

    [Header("Follow Settings")]
    [SerializeField, Min(0.01f)] private float followSpeed = 8f;
    [SerializeField] private float horizontalOffset;
    [SerializeField] private float verticalOffset = -0.27f;

    [Header("Dead Zone")]
    [SerializeField, Min(0f)] private float horizontalDeadZone = 0.5f;
    [SerializeField, Min(0f)] private float verticalDeadZone = 1.5f;

    [Header("Look Ahead")]
    [SerializeField] private bool useLookAhead;
    [SerializeField, Min(0f)] private float lookAhead = 1.5f;
    [SerializeField, Min(0f)] private float movementThreshold = 0.1f;

    [Header("Camera Boundaries")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Transform bottomLeft;
    [SerializeField] private Transform topRight;

    [Header("Boss Camera")]
    [SerializeField, Min(0.01f)] private float bossPanSpeed = 5f;

    [Header("Screen Shake")]
    [SerializeField] private bool enableScreenShake = true;
    [SerializeField, Range(0f, 2f)] private float shakeMultiplier = 1f;

    private Camera mainCamera;
    private float previousPlayerX;
    private float currentLookAhead;
    private Vector3 basePosition;
    private Vector3? bossPosition;
    private Action onBossCameraArrived;
    private float shakeDuration;
    private float shakeRemaining;
    private float shakeStrength;
    private bool initialized;

    public bool IsBossCameraLocked => bossPosition.HasValue;

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();
        basePosition = transform.position;
    }

    private void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();

        if (player == null)
        {
            Debug.LogWarning("CameraFollow: Player not found.", this);
            return;
        }

        Vector3 position = player.transform.position;
        previousPlayerX = position.x;
        position.x += horizontalOffset;
        position.y += verticalOffset;
        position.z = transform.position.z;
        basePosition = ClampToBounds(position);
        transform.position = basePosition;
        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        if (PauseManager.IsGameplaySuspended || player == null || player.dead)
        {
            StopShake();
            return;
        }

        Action onArrived = null;
        if (!PauseManager.IsHitStopped)
        {
            if (bossPosition.HasValue)
            {
                onArrived = UpdateBossCamera();
            }
            else
            {
                Vector3 target = player.transform.position;
                UpdateLookAhead(target.x);
                FollowPlayer(target);
            }
        }

        basePosition = ClampToBounds(basePosition);
        transform.position = ClampToBounds(basePosition + UpdateShake());
        onArrived?.Invoke();
    }

    private void UpdateLookAhead(float playerX)
    {
        float deltaX = playerX - previousPlayerX;
        previousPlayerX = playerX;
        if (!useLookAhead)
        {
            currentLookAhead = 0f;
            return;
        }

        if (Time.deltaTime <= 0f)
            return;

        float actualSpeedX = deltaX / Time.deltaTime;
        if (Mathf.Abs(actualSpeedX) > movementThreshold)
            currentLookAhead = Mathf.Sign(actualSpeedX) * lookAhead;
    }

    private void FollowPlayer(Vector3 target)
    {
        Vector3 position = basePosition;
        target.x += horizontalOffset + currentLookAhead;
        target.y += verticalOffset;

        float differenceX = target.x - position.x;
        float differenceY = target.y - position.y;
        var destination = new Vector3(
            target.x - Mathf.Clamp(differenceX, -horizontalDeadZone, horizontalDeadZone),
            target.y - Mathf.Clamp(differenceY, -verticalDeadZone, verticalDeadZone),
            position.z);

        float smoothing = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        basePosition = Vector3.Lerp(position, ClampToBounds(destination), smoothing);
    }

    private Vector3 ClampToBounds(Vector3 position)
    {
        if (!useBounds || bottomLeft == null || topRight == null ||
            mainCamera == null || !mainCamera.orthographic)
        {
            return position;
        }

        Vector3 min = Vector3.Min(bottomLeft.position, topRight.position);
        Vector3 max = Vector3.Max(bottomLeft.position, topRight.position);
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        position.x = ClampAxis(position.x, min.x, max.x, halfWidth);
        position.y = ClampAxis(position.y, min.y, max.y, halfHeight);
        return position;
    }

    private static float ClampAxis(float position, float min, float max, float viewExtent)
    {
        return min + viewExtent <= max - viewExtent
            ? Mathf.Clamp(position, min + viewExtent, max - viewExtent)
            : (min + max) * 0.5f;
    }

    public void Shake(float duration, float strength)
    {
        if (!initialized || !isActiveAndEnabled || !enableScreenShake || shakeMultiplier <= 0f ||
            PauseManager.IsGameplaySuspended || player == null || player.dead ||
            duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration) ||
            strength <= 0f || float.IsNaN(strength) || float.IsInfinity(strength))
            return;

        shakeStrength = shakeRemaining > 0f ? Mathf.Max(shakeStrength, strength) : strength;
        shakeRemaining = Mathf.Max(shakeRemaining, duration);
        shakeDuration = shakeRemaining;
    }

    private Vector3 UpdateShake()
    {
        if (!enableScreenShake || shakeMultiplier <= 0f || shakeRemaining <= 0f)
        {
            shakeRemaining = 0f;
            shakeDuration = 0f;
            shakeStrength = 0f;
            return Vector3.zero;
        }

        float strength = shakeStrength * shakeMultiplier * (shakeRemaining / shakeDuration);
        Vector2 offset = UnityEngine.Random.insideUnitCircle * strength;
        shakeRemaining = Mathf.Max(0f, shakeRemaining - Time.unscaledDeltaTime);
        return new Vector3(offset.x, offset.y, 0f);
    }

    public void StopShake()
    {
        shakeRemaining = 0f;
        shakeDuration = 0f;
        shakeStrength = 0f;
        if (initialized)
            transform.position = basePosition;
    }

    public void SetScreenShakeMultiplier(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            return;

        shakeMultiplier = Mathf.Clamp(value, 0f, 2f);
        if (shakeMultiplier <= 0f)
            StopShake();
    }

    private void OnDisable()
    {
        StopShake();
    }

    public void FrameBossRoom(Transform anchor, Action onArrived)
    {
        if (anchor == null)
        {
            Debug.LogWarning("Boss camera anchor is null.", this);
            return;
        }

        Vector3 destination = anchor.position;
        destination.z = basePosition.z;
        bossPosition = destination;
        onBossCameraArrived = onArrived;
    }

    private Action UpdateBossCamera()
    {
        Vector3 destination = ClampToBounds(bossPosition.Value);
        basePosition = Vector3.MoveTowards(basePosition, destination, bossPanSpeed * Time.deltaTime);
        if ((basePosition - destination).sqrMagnitude > 0.0001f)
            return null;

        basePosition = destination;
        Action callback = onBossCameraArrived;
        onBossCameraArrived = null;
        return callback;
    }

    public void UnlockBossCamera()
    {
        bossPosition = null;
        onBossCameraArrived = null;
        currentLookAhead = 0f;
        if (player != null)
            previousPlayerX = player.transform.position.x;
    }

    private void OnDrawGizmosSelected()
    {
        if (!useBounds || bottomLeft == null || topRight == null)
            return;

        Vector3 min = Vector3.Min(bottomLeft.position, topRight.position);
        Vector3 max = Vector3.Max(bottomLeft.position, topRight.position);
        Vector3 size = max - min;
        size.z = 0.1f;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((min + max) * 0.5f, size);
    }
}
