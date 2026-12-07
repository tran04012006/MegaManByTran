using UnityEngine;

public class PlayerIdle : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;

    public PlayerIdle(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        animator.SetInteger("Status", 0);
    }

    public void Update()
    {
        if (player.TryStartClimb())
            return;

        bool jumpPressed = Input.GetKeyDown(KeyCode.W);
        bool shootPressed = Input.GetKeyDown(KeyCode.Space);

        if ((jumpPressed && player.TryGroundJump()) || !player.isGround)
        {
            player.ChangeState(shootPressed ? (IPlayerState)player.playerJumpShoot : player.playerJump);
            return;
        }

        if (shootPressed)
        {
            player.ChangeState(player.playerShoot);
            return;
        }

        if (Mathf.Abs(player.moveX) > 0.01f)
            player.ChangeState(player.playerRun);
    }

    public void Exit()
    {
    }
}
