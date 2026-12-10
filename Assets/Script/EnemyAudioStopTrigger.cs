using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class EnemyAudioStopTrigger : MonoBehaviour
{
    [Header("Enemies To Mute")]
    [SerializeField] private GameObject[] targetEnemies;

    private bool hasTriggered = false;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryMuteEnemies(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryMuteEnemies(other);
    }

    private void TryMuteEnemies(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        hasTriggered = true;

        Debug.Log("[EnemyAudioStopTrigger] Player entered!");

        foreach (GameObject enemy in targetEnemies)
        {
            if (enemy == null)
                continue;

            // 1. Stop shooting sounds from SoundManager.
            Shooting[] shootingControllers =
                enemy.GetComponentsInChildren<Shooting>(true);

            foreach (Shooting shooting in shootingControllers)
            {
                shooting.MuteSound();
            }

            // 2. Stop visibility-based audio.
            EnemyVisibilityAudio[] controllers =
                enemy.GetComponentsInChildren<EnemyVisibilityAudio>(true);

            foreach (EnemyVisibilityAudio controller in controllers)
            {
                controller.MutePermanently();
            }

            // 3. Stop local AudioSources.
            AudioSource[] sources =
                enemy.GetComponentsInChildren<AudioSource>(true);

            foreach (AudioSource source in sources)
            {
                source.Stop();
                source.playOnAwake = false;
                source.mute = true;
            }

            Debug.Log(
                "[EnemyAudioStopTrigger] Muted: " + enemy.name
            );
        }
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        if (box == null)
            return;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
        Gizmos.DrawCube(box.offset, box.size);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(box.offset, box.size);
    }
}