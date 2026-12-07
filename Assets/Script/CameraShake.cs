using UnityEngine;

public static class CameraShake
{
    public static void Play(float duration, float strength)
    {
        Camera camera = Camera.main;
        if (camera != null && camera.TryGetComponent(out CameraFollow follow))
            follow.Shake(duration, strength);
    }
}
