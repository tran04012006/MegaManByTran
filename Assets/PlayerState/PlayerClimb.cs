using UnityEngine;

public class PlayerClimb : IPlayerState
{
    private const float HandSwitchInterval = 0.1f;

    private readonly PlayerController player;
    private readonly Animator animator;

    private float handTimer;
    private int handPose;

    public PlayerClimb(PlayerController player)
    {
        this.player = player;
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        handTimer = 0f;
        handPose = 4;
        animator.SetInteger("Status", handPose);
    }

    public void Update()
    {
        if (player.dead || PauseManager.IsGameplaySuspended)
            return;

        if (!player.isClimb)
        {
            player.ReturnToLocomotion();
            return;
        }

        if (player.TryFinishClimbAtTop())
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.ChangeState(player.playerClimbShoot);
            return;
        }

        if (Mathf.Abs(player.moveY) < 0.01f)
        {
            handTimer = 0f;
            handPose = 4;
            animator.SetInteger("Status", handPose);
            return;
        }

        handTimer += Time.deltaTime;
        if (handTimer >= HandSwitchInterval)
        {
            handTimer -= HandSwitchInterval;
            handPose = handPose == 4 ? 9 : 4;
        }

        animator.SetInteger("Status", handPose);
    }

    public void Exit()
    {
        handTimer = 0f;
    }
}
