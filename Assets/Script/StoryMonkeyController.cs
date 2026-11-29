using System.Collections;
using UnityEngine;

public class StoryMonkeyController : MonoBehaviour
{
    private Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetInteger("Status", 0); //idle

    }
}
