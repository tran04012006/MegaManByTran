using System.Collections;
using UnityEngine;

public class MonkeyWelcomeController : MonoBehaviour
{
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        
        _animator.SetInteger("Status", 1);
        StartCoroutine(AttackCoroutine());
    }

    IEnumerator AttackCoroutine()
    {

        yield return new WaitForSeconds(0.7f);
        
        _animator.SetInteger("Status", 0);
    }
    
}
