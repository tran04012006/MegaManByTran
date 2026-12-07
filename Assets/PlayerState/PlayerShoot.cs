using UnityEngine;

public class PlayerShoot : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;
    private const float Duration = 0.25f;
    private float timer;

    public PlayerShoot(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

 public void Enter()
{
    timer = 0f;

    player.PrepareShot();

    animator.SetInteger("Status", 5);
}

    public void Update()
    {
        if (player.dead)
            return;

        if (player.TryStartClimb())
            return;

        if ((Input.GetKeyDown(KeyCode.W) && player.TryGroundJump()) || !player.isGround)
        {
            player.ChangeState(player.playerJump);
            return;
        }

        timer += Time.deltaTime;
        if (timer >= Duration)
            player.ReturnToLocomotion();
    }

   public void Exit()
{
    player.CancelShot();
}
}
