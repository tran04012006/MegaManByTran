using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using Random = System.Random;

public class SodierController : MonoBehaviour
{
    private Animator anim;

    public bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(Attack());
        StartCoroutine(Dead());
    }

    IEnumerator Attack()
    {
        anim.SetInteger("Status", 2);
        float time = UnityEngine.Random.Range(0f, 0.6f);
        yield return new WaitForSeconds(time);

        anim.SetInteger("Status", 0);
        yield return new WaitForSeconds(0.6f);
        
        anim.SetInteger("Status", 1);
        Destroy(gameObject, 1.25f);
    }

    IEnumerator Dead()
    {
        yield return new WaitForSeconds(1.7f);
        isDead = true;
    }
}
