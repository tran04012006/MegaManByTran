using UnityEngine;

public class PlayerDie : IPlayerState
{
    private PlayerController player;
    private Animator _animator;

    public PlayerDie(PlayerController player)
    {
        this.player = player;
        _animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        Debug.Log("Player Die");

        _animator.SetInteger("Status", 6);

        // Camera shake when player dies
        CameraShake.Play(0.25f, 0.1f);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
