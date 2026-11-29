using System;
using UnityEngine;

public class UFO_No_Bot_Controller : MonoBehaviour
{
    public PlayerController playerController;
    public GameObject playerPos;
    private AutoMove _autoMove;

    private bool touchPlayer = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _autoMove = GetComponent<AutoMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if (touchPlayer == true)
        {
            
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && touchPlayer == false)
        {
                foreach (ContactPoint2D point in other.contacts)
                {
                    if (point.normal.y < -0.5f)
                    {
                        Debug.Log("Player leo len ufo");
                        //neu player nhay len UFO
                        touchPlayer = true;
                        other.gameObject.transform.position += new Vector3(_autoMove.distance.x,
                                _autoMove.distance.y, 0f);
                        break;
                    }
                }
            
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Player muon ra khoi UFO");
    }
}
