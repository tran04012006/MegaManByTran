using UnityEngine;

public class DieController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null && !player.dead)
            player.Dead();
    }
}
