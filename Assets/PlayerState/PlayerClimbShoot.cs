using UnityEngine;

public class PlayerClimbShoot : IPlayerState
{
    private readonly PlayerController player;
    private readonly Animator animator;
    private const float Duration = 0.25f;
    private float timer;

    public PlayerClimbShoot(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

   public void Enter()
{
    timer = 0f;

    player.PrepareShot();

    animator.SetInteger("Status", 11);
}

    public void Update()
    {
        if (player.dead)
            return;

        timer += Time.deltaTime;
        if (timer >= Duration)
            player.ChangeState(player.playerClimb);
    }

    
public void Exit()
{
    player.CancelShot();
}
}
