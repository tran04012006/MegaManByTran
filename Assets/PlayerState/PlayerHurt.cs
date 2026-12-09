using UnityEngine;

public class PlayerHurt : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;
    private const float Duration = 0.4f;
    private float timer;

    public PlayerHurt(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        timer = 0f;
        animator.SetInteger("Status", 3);
    }

    public void Update()
    {
        if (player.dead)
            return;

        timer += Time.deltaTime;
        if (timer >= Duration && !player.HasActiveKnockback)
        {
            player.ResetJumpAfterHurt();
            player.ReturnToLocomotion();
        }
    }

    public void Exit()
    {
    }
}
