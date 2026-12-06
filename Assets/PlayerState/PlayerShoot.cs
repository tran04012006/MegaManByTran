using UnityEngine;
using System;

public class PlayerShoot : IPlayerState
{
    private PlayerController player;
    private Animator _animator;
    private GameObject bulletPrefab;
    private float timer;
    private float duration = 0.25f;

    //constructure
    public PlayerShoot(PlayerController player)
    {
        this.player = player;
        this.bulletPrefab = bulletPrefab;
        _animator = player.GetComponent<Animator>();
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 5);
        player.ShootBullet();
        timer = 0;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) && player.isGround)
        {
            player.isGround = false;
            player.Jump();
            player.ChangeState(player.playerJump);
            return;
        }

        timer += Time.deltaTime;

        if (timer >= duration)
        {
            player.ChangeState(
                player.moveX == 0f ? player._playerIdle : player.playerRun);
        }
    }
    public void Exit()
    {

    }
}
