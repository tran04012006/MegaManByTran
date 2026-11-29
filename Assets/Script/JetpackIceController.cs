using UnityEngine;
using UnityEngine.UI;

public class JetpackIceController : EnemyControllerNew
{
    public float distance = 5f;
    private bool movingRight = true;
    public float detectDistance = 4f;

    private Vector2 oldPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        oldPos = transform.position;
        SetMoveStrategy(new MoveStrategy(this, Vector2.right));
        SetEnemyTrigger(new SeePlayer(this, player, detectDistance));
    }

    // Update is called once per frame
    
    void Update()
    {
        base.Update();
        Direction();
        Debug.Log("oldPos: !!!!!!!!!!!!!!!!!!!!!! " + oldPos);
        Debug.Log("transform.position.x - oldPos.x: !!!!!!!!!!! " + (transform.position.x - oldPos.x));
        Patrol();

        if (_enemyTrigger.Trigger() == true)
        {
            anim.SetInteger("Status", 1);
        }
    }

    void Direction()
    {
        if (movingRight == true)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
    }

    void Patrol()
    {
        if (movingRight == true)
        {
            if (transform.position.x - oldPos.x >= distance)
            {
                movingRight = false;
                SetMoveStrategy(new MoveStrategy(this, Vector2.left));
            }
        }
        else
        {
            if (transform.position.x - oldPos.x <= 0.1)
            {
                movingRight = true;
                SetMoveStrategy(new MoveStrategy(this, Vector2.right));
            }
        }
    }
}
