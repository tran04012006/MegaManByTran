using UnityEngine;

public class PlayerRun : IPlayerState
{
    private PlayerController player;
    private Animator _animator;

    //constructure
    public PlayerRun(PlayerController player)
    {
        this.player = player;
        _animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 1);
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

        if (!player.isMoving)
        {
            player.ChangeState(player._playerIdle);
            return;
        }

        if (player.isGround)
            SoundManager.Instance.StartPlayerRun();
        else
            SoundManager.Instance.StopPlayerRun();
    }

    public void Exit()
    {
        SoundManager.Instance.StopPlayerRun();
    }
}
