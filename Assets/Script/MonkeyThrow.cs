using UnityEngine;

public class MonkeyThrow : MonoBehaviour
{
    public GameObject bulletPosRight;
    public GameObject bulletPosLeft;
    public GameObject nuclearMonkeyBullet;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ThrowBullet(bool isRight) => TryThrowBullet(isRight);

    internal bool TryThrowBullet(bool isRight, Collider2D[] ownerColliders = null)
    {
        GameObject firePoint = isRight ? bulletPosRight : bulletPosLeft;
        if (firePoint == null || nuclearMonkeyBullet == null)
            return false;

        GameObject bullet = Instantiate(nuclearMonkeyBullet, firePoint.transform.position, Quaternion.identity);
        if (ownerColliders != null && bullet.TryGetComponent(out Collider2D bulletCollider))
        {
            foreach (Collider2D ownerCollider in ownerColliders)
            {
                if (ownerCollider != null && ownerCollider.isActiveAndEnabled)
                    Physics2D.IgnoreCollision(bulletCollider, ownerCollider);
            }
        }

        if (bullet.TryGetComponent(out BulletMoneyController bomb))
            bomb.SetDirection(isRight);
        else if (bullet.TryGetComponent(out EnemyBulletController otherBullet))
            otherBullet.setDirection(isRight);

        return true;
    }

    public void ThrowBulletNoParameter()
    {
        ThrowBullet(false);
        if (animator != null)
            animator.SetInteger("Status", 0);
    }

    public void Attack()
    {
        if (animator != null)
            animator.SetInteger("Status", 1);
    }
}
