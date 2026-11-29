using System;
using UnityEngine;

public class MonkeyThrow : MonoBehaviour
{
    private Transform bulletPos;
    public GameObject bulletPosRight;
    public GameObject bulletPosLeft;
    public GameObject nuclearMonkeyBullet;
    private Animator _animator;

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ThrowBullet(bool isRight)
    {
        //nem qua luu dan
        if (isRight == true)
        {
            bulletPos = bulletPosRight.transform;
        }
        else
        {
            bulletPos = bulletPosLeft.transform;
        }
        Instantiate(nuclearMonkeyBullet, bulletPos.position, Quaternion.identity);
    }
    
    public void ThrowBulletNoParameter()
    {
        //nem qua luu dan
        bulletPos = bulletPosLeft.transform;
        Instantiate(nuclearMonkeyBullet, bulletPos.position, Quaternion.identity);
        _animator.SetInteger("Status", 0);
    }

    public void Attack()
    {
        _animator.SetInteger("Status", 1);
    }
}
