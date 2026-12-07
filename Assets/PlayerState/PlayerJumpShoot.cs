using UnityEngine;

public class PlayerJumpShoot : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;
    private const float Duration = 0.2f;
    private float timer;

    public PlayerJumpShoot(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

   public void Enter()
{
    timer = 0f;

    player.PrepareShot();

    animator.SetInteger("Status", 12);
}

    public void Update()
    {
        if (player.dead)
            return;

        if (player.isGround)
        {
            if (Input.GetKeyDown(KeyCode.W) && player.TryGroundJump())
                player.ChangeState(player.playerJump);
            else
                player.ReturnToLocomotion();

            return;
        }

        timer += Time.deltaTime;
        if (timer >= Duration)
            player.ChangeState(player.playerJump);
    }

   public void Exit()
{
    player.CancelShot();
}
}
