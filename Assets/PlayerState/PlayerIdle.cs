using UnityEngine;

public class PlayerIdle : IPlayerState
{
    private PlayerController player;
    private Animator _animator;

    //constructure
    public PlayerIdle(PlayerController player)
    {
        this.player = player;
        _animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 0);
    }

    public void Update()
    {
        if (player.TryStartClimb())
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (player.isGround)
                player.ChangeState(player.playerShoot);
            else
                player.ChangeState(player.playerJumpShoot);

            return;
        }

        if (Input.GetKeyDown(KeyCode.W) && player.isGround)
        {
            player.isGround = false;
            player.Jump();
            player.ChangeState(player.playerJump);
            return;
        }

        if (player.moveX != 0f)
            player.ChangeState(player.playerRun);
    }

    public void Exit()
    {

    }
}
