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

    private Camera mainCamera;
    private float previousPlayerX;
    private float currentLookAhead;
    private Vector3? bossPosition;
    private Action onBossCameraArrived;

    public bool IsBossCameraLocked => bossPosition.HasValue;

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();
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
        transform.position = ClampToBounds(position);
    }

    private void LateUpdate()
    {
        if (PauseManager.IsGameplaySuspended)
            return;

        if (player == null || player.dead)
            return;

        if (bossPosition.HasValue)
        {
            UpdateBossCamera();
            return;
        }

        Vector3 target = player.transform.position;
        UpdateLookAhead(target.x);
        FollowPlayer(target);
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
        Vector3 position = transform.position;
        target.x += horizontalOffset + currentLookAhead;
        target.y += verticalOffset;

        float differenceX = target.x - position.x;
        float differenceY = target.y - position.y;
        var destination = new Vector3(
            target.x - Mathf.Clamp(differenceX, -horizontalDeadZone, horizontalDeadZone),
            target.y - Mathf.Clamp(differenceY, -verticalDeadZone, verticalDeadZone),
            position.z);

        float smoothing = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        transform.position = ClampToBounds(Vector3.Lerp(position, ClampToBounds(destination), smoothing));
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

    public void FrameBossRoom(Transform anchor, Action onArrived)
    {
        if (anchor == null)
        {
            Debug.LogWarning("Boss camera anchor is null.", this);
            return;
        }

        Vector3 destination = anchor.position;
        destination.z = transform.position.z;
        bossPosition = destination;
        onBossCameraArrived = onArrived;
    }

    private void UpdateBossCamera()
    {
        Vector3 destination = ClampToBounds(bossPosition.Value);
        Vector3 position = Vector3.MoveTowards(transform.position, destination, bossPanSpeed * Time.deltaTime);
        transform.position = position;
        if ((position - destination).sqrMagnitude > 0.0001f)
            return;

        transform.position = destination;
        Action callback = onBossCameraArrived;
        onBossCameraArrived = null;
        callback?.Invoke();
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
