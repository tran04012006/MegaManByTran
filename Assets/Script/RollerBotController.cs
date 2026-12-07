using System.Collections;
using UnityEngine;

public class RollerBotController : EnemyController
{
    public PlayerController player;
    private Animator anim;
    private AutoMove _autoMove;
    public float area = 10f;
    bool playerIsNear = false;
    private bool isRight = false;
    private float originalSpeed;
    private Transform originalPosition;
    
    private enum RollerBotState
    {
        Appear = 1,
        Disappear = 0
    }

    private RollerBotState currentState = RollerBotState.Disappear;
    //co che: xoay vong vong, thay player di vao pham vi thi ban player
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        base.Start();
        anim = GetComponent<Animator>();
        _autoMove = GetComponent<AutoMove>();
        originalSpeed = _autoMove.speed;
        //ban dau la ko xuat hien
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        //Debug.Log("currentState cua rollerbot: " + currentState);
        updateState(currentState);
    }

    void appear()
    {
        //xuat hien len
        _autoMove.speed = 0;
        // anim.SetInteger("Status", 0);
    }

    void disappear()
    {
        _autoMove.speed = originalSpeed;
    }

    void updateState(RollerBotState currentState)
    {
        switch (currentState)
        {
            //chi ban trong 3s
            case RollerBotState.Appear:
                appear();
                if (_autoMove.isRight == isRight)
                {
                    sr.flipX = true;
                }
                else
                {
                    sr.flipX = false;
                }
                anim.SetInteger("Status", (int)currentState);
                StartCoroutine(wait());
                break;
            
            case RollerBotState.Disappear:
                disappear();
                anim.SetInteger("Status", (int)currentState);
                StartCoroutine(wait());
                break;
                
        }
    }

    IEnumerator wait()
    {
        if (currentState == RollerBotState.Disappear)
        {
            yield return new WaitForSeconds(1f);
            currentState = RollerBotState.Appear;
        }
        
        if (currentState == RollerBotState.Appear)
        {
            yield return new WaitForSeconds(1f);
            currentState = RollerBotState.Disappear;
        }
    }
}
