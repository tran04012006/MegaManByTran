using System;
using System.Collections;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    private bool isRight = false;

    public GameObject bullet;

    private Transform point;
    private SpriteRenderer sr;

    // NEW: Control enemy shooting sound.
    private bool isSoundMuted = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // NEW: Called by EnemyAudioStopTrigger.
    public void MuteSound()
    {
        isSoundMuted = true;
    }

    public void shoot()
    {
        if (sr.flipX == false)
        {
            isRight = false;
            point = gameObject.transform.GetChild(0);
        }

        if (sr.flipX == true)
        {
            isRight = true;
            point = gameObject.transform.GetChild(1);
        }

        // Spawn bullet normally.
        GameObject newBullet = Instantiate(
            bullet,
            point.position,
            point.rotation
        );

        // Only play sound when not muted.
        if (!isSoundMuted)
        {
            SoundManager.Instance?.PlaySfx(
                SoundManager.SoundID.EnemyShoot
            );
        }

        EnemyBulletController bc =
            newBullet.GetComponent<EnemyBulletController>();

        bc.setDirection(isRight);
    }
}