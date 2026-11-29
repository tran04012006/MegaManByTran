using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class StaircaseController : MonoBehaviour
{
    private BoxCollider2D ladder;

    private void Awake()
    {
        ladder = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.RegisterLadder(ladder);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.UnregisterLadder(ladder);
    }
}