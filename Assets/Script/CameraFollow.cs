using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private float lookAhead = 1.5f;
    [SerializeField] private float verticalOffset = -0.27f;
    [SerializeField] private float verticalDeadZone = 1.5f;
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float bossPanSpeed = 5f;
    [SerializeField] private float horizontalOffset = 0f;
    private Vector3? bossPosition;
    private Action onBossCameraArrived;

    private void Start()
    {
        Vector3 position = transform.position;
        position.x = GetFollowX();
        position.y = player.transform.position.y + verticalOffset;
        transform.position = position;
    }

    private void LateUpdate()
    {
        if (PauseManager.IsGameplaySuspended)
            return;

        if (bossPosition.HasValue)
        {
            Vector3 destination = bossPosition.Value;
            transform.position = Vector3.MoveTowards(
                transform.position, destination, bossPanSpeed * Time.deltaTime);

            if (transform.position == destination && onBossCameraArrived != null)
            {
                Action onArrived = onBossCameraArrived;
                onBossCameraArrived = null;
                onArrived.Invoke();
            }

            return;
        }

        Vector3 position = transform.position;
        float targetY = player.transform.position.y + verticalOffset;
        float verticalDifference = targetY - position.y;

        // Chỉ dịch camera theo Y khi player ra khỏi vùng giữa màn hình.
        float targetCameraY = position.y + verticalDifference
            - Mathf.Clamp(verticalDifference, -verticalDeadZone, verticalDeadZone);

        float follow = followSpeed * Time.deltaTime;
        position.x = Mathf.Lerp(position.x, GetFollowX(), follow);
        position.y = Mathf.Lerp(position.y, targetCameraY, follow);
        transform.position = position;
    }

    private float GetFollowX()
    {
        return player.transform.position.x + horizontalOffset;
    }

    public void FrameBossRoom(Transform anchor, Action onArrived)
    {
        Vector3 destination = anchor.position;
        destination.z = transform.position.z;

        bossPosition = destination;
        onBossCameraArrived = onArrived;
    }
}
