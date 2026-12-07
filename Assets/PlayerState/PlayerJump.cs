using UnityEngine;

public class PlayerJump : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;

    public PlayerJump(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        animator.SetInteger("Status", 2);
    }

    public void Update()
    {
        if (player.dead || (player.moveY > 0f && player.TryStartClimb()))
            return;

        bool shootPressed = Input.GetKeyDown(KeyCode.Space);
        if (player.isGround)
        {
            if (Input.GetKeyDown(KeyCode.W) && player.TryGroundJump())
            {
                if (shootPressed)
                    player.ChangeState(player.playerJumpShoot);
                return;
            }

            if (shootPressed)
                player.ChangeState(player.playerShoot);
            else
                player.ReturnToLocomotion();

            return;
        }

        if (shootPressed)
            player.ChangeState(player.playerJumpShoot);
    }

    public void Exit()
    {
    }
}
