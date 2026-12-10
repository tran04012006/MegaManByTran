using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[DefaultExecutionOrder(100)]
public class EnemyVisibilityAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private AudioSource audioSource;

    [Header("Visibility")]
    [SerializeField, Min(0f)] private float visibilityPadding;

    [Header("Audio Fade")]
    [SerializeField, Min(0f)] private float fadeInDuration = 0.15f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.15f;

    private readonly Plane[] frustumPlanes = new Plane[6];
    private float originalVolume;
    private bool permanentlyMuted = false;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<SpriteRenderer>();

        originalVolume = audioSource.volume;
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        StopImmediately();
    }

    private void LateUpdate()
    {
        if (permanentlyMuted)
            return;

        if (SceneLoader.IsLoading)
        {
            StopImmediately();
            return;
        }

        if (PauseManager.IsPaused)
            return;

        if (gameplayCamera == null || !gameplayCamera.isActiveAndEnabled)
            gameplayCamera = Camera.main;

        if (gameplayCamera == null)
        {
            StopImmediately();
            return;
        }

        bool visible = IsInsideCamera();
        if (!audioSource.isPlaying)
        {
            if (!visible || audioSource.clip == null)
                return;

            audioSource.Play();
        }

        float targetVolume = visible ? originalVolume : 0f;
        float duration = visible ? fadeInDuration : fadeOutDuration;
        audioSource.volume = duration <= 0f
            ? targetVolume
            : Mathf.MoveTowards(audioSource.volume, targetVolume,
                originalVolume * Time.unscaledDeltaTime / duration);

        if (!visible && audioSource.volume <= 0f)
            StopImmediately();
    }

    private bool IsInsideCamera()
    {
        if (targetRenderer != null && (!targetRenderer.enabled || !targetRenderer.gameObject.activeInHierarchy))
            return false;

        Bounds bounds = targetRenderer != null
            ? targetRenderer.bounds
            : new Bounds(transform.position, Vector3.one * 0.1f);
        bounds.Expand(visibilityPadding * 2f);
        GeometryUtility.CalculateFrustumPlanes(gameplayCamera, frustumPlanes);
        return GeometryUtility.TestPlanesAABB(frustumPlanes, bounds);
    }

    public void MutePermanently()
    {
        permanentlyMuted = true;
        StopImmediately();
    }

    private void StopImmediately()
    {
        if (audioSource == null)
            return;

        audioSource.Stop();
        audioSource.volume = 0f;
    }

    private void OnDisable() => StopImmediately();
}
