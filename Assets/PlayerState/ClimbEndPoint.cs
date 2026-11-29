using UnityEngine;

public class ClimbEndPoint : IPlayerState
{
    private readonly Animator animator;

    public ClimbEndPoint(PlayerController player)
    {
        animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        animator.SetInteger("Status", 10);
    }

    public void Update() { }

    public void Exit() { }
}