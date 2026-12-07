using UnityEngine;

public class PlayerRun : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;

    public PlayerRun(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        animator.SetInteger("Status", 1);
        if (player.isGround && SoundManager.Instance != null)
            SoundManager.Instance.StartPlayerRun();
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

        if (Mathf.Abs(player.moveX) <= 0.01f)
            player.ChangeState(player._playerIdle);
    }

    public void Exit()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.StopPlayerRun();
    }
}
