using System.Collections;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class UFOController : MonoBehaviour
{
    public Transform up, dropPointPosition;
    public float flySpeed = 0.1f;
    private bool isUp = false;
    public BulletUFOcontroller bomb;
    private Animator anim;
    private EnemyController _enemyController;
    private bool dropBomb = false;
    private AudioSource _audioSource;
    public AudioClip UFO_Fly;

    private enum UFOstate
    {
        Fly = 0,
        DropBomb = 1
    }

    private UFOstate currentState = UFOstate.Fly;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        _enemyController = GetComponent<EnemyController>();
        if (bomb != null)
            bomb.SetOwner(_enemyController);

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource != null)
        {
            _audioSource.clip = UFO_Fly;
            _audioSource.loop = true;
            _audioSource.playOnAwake = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.IsGameplaySuspended || PauseManager.IsHitStopped)
            return;

        UpdateState(currentState);
        if (transform.position == dropPointPosition.position)
        {
            //khi di den vi tri nay thi se tha bom
            currentState = UFOstate.DropBomb;
        }
    }

    void UpdateState(UFOstate currentState)
    {
        switch ( currentState)
        {
            case UFOstate.Fly:
                //bay len dau
                anim.SetInteger("Status", (int)currentState);
                if (isUp == false)
                {
                    gameObject.transform.position = Vector2.MoveTowards(transform.position,
                        up.position, flySpeed * Time.deltaTime);
                    if (gameObject.transform.position == up.position)
                    {
                        isUp = true;
                    }
                }
                
                else
                {   //bay den player
                    gameObject.transform.position = Vector2.MoveTowards(transform.position,
                        dropPointPosition.position, flySpeed * Time.deltaTime);
                }
                break;
            
            case UFOstate.DropBomb:
                if (dropBomb == false)
                {
                    dropBomb = true;
                    anim.SetInteger("Status", (int)currentState);
                    if (bomb != null)
                        bomb.DropBomb();
                    StartCoroutine(Wait());
                }
                break;
        }
        
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(2f);
        _enemyController.IsDead();
    }
}
